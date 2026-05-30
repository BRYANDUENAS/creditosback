using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using CrediFlow.Application.Common.Interfaces;
using CrediFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CrediFlow.Infrastructure.Services;

/// <summary>
/// Text-to-SQL contra la BD de CrediFlow usando Groq (Llama 3.3 70B).
/// API gratis sin tarjeta: https://console.groq.com/keys
/// Si no hay API key configurada, devuelve respuestas demo deterministas.
/// </summary>
public class GroqAIService : IAIService
{
    private const string SchemaPrompt = @"Eres un asistente experto en SQL Server. Generas consultas SELECT seguras contra la BD 'Creditos'.

ESQUEMA:

TABLA Operaciones:
  OperacionID int PK
  Identificacion varchar(10)
  Nombre varchar(100)
  TipoCredito varchar(15) FK -> TipoCredito.Codigo
  Monto money
  FechaInicio date
  PlazoMeses int
  EstadoCodigo varchar(15) FK -> EstadoOperacion.Codigo
  FechaRegistro datetime

TABLA TipoCredito:
  Codigo varchar(15) PK ('001'=Corporativo, '002'=Consumo, '003'=Microcrédito)
  Nombre varchar(60)

TABLA EstadoOperacion:
  Codigo varchar(15) PK ('APR'=Aprobado, 'PEN'=Pendiente, 'REC'=Rechazado, 'REV'=En Revisión)
  Nombre varchar(60)
  Color varchar(7)

REGLAS ESTRICTAS:
- SOLO consultas SELECT. Nunca INSERT/UPDATE/DELETE/DROP/ALTER/EXEC/MERGE.
- Siempre usa TOP N para limitar (máximo 50 filas).
- Une las tablas cuando ayude a mostrar nombres legibles.
- Sintaxis SQL Server (TOP, GETDATE(), MONTH(), YEAR(), DATEDIFF).
- Responde ÚNICAMENTE con JSON válido sin markdown, con esta forma exacta:
{""sql"":""...consulta SELECT..."",""explicacion"":""breve explicación humana del resultado en español""}";

    private readonly HttpClient _http;
    private readonly CrediFlowDbContext _db;
    private readonly IConfiguration _cfg;
    private readonly ILogger<GroqAIService> _log;

    public GroqAIService(HttpClient http, CrediFlowDbContext db, IConfiguration cfg, ILogger<GroqAIService> log)
    {
        _http = http;
        _db = db;
        _cfg = cfg;
        _log = log;
    }

    public async Task<AIChatResult> PreguntarSobreDatosAsync(string pregunta, CancellationToken ct = default)
    {
        var apiKey = _cfg["Groq:ApiKey"];
        var model = _cfg["Groq:Model"] ?? "llama-3.3-70b-versatile";

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return DemoResponse(pregunta);
        }

        try
        {
            var body = new
            {
                model,
                messages = new object[]
                {
                    new { role = "system", content = SchemaPrompt },
                    new { role = "user", content = pregunta }
                },
                response_format = new { type = "json_object" },
                temperature = 0.2,
                max_tokens = 1024
            };

            var req = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions")
            {
                Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
            };
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            using var res = await _http.SendAsync(req, ct);
            res.EnsureSuccessStatusCode();
            using var stream = await res.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            var texto = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content").GetString() ?? "";

            int tokens = 0;
            if (doc.RootElement.TryGetProperty("usage", out var usage) &&
                usage.TryGetProperty("total_tokens", out var tt))
            {
                tokens = tt.GetInt32();
            }

            var (sql, explicacion) = ExtraerSqlYExplicacion(texto);
            object? datos = null;
            if (!string.IsNullOrWhiteSpace(sql) && EsSeguro(sql))
            {
                datos = await EjecutarSqlAsync(sql, ct);
            }

            return new AIChatResult(explicacion ?? texto, tokens, sql, datos);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Error consultando Groq");
            return new AIChatResult($"No pude consultar la IA en este momento ({ex.Message}).", null, null, null);
        }
    }

    public async Task<string> AnalizarRiesgoAsync(int operacionId, CancellationToken ct = default)
    {
        var op = await _db.Operaciones
            .Include(x => x.TipoCredito)
            .Include(x => x.Estado)
            .FirstOrDefaultAsync(x => x.OperacionID == operacionId, ct);
        if (op is null) return "Operación no encontrada.";

        var apiKey = _cfg["Groq:ApiKey"];
        var model = _cfg["Groq:Model"] ?? "llama-3.3-70b-versatile";

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            var nivel = op.Monto switch
            {
                > 500_000 => "ALTO",
                > 100_000 => "MEDIO",
                _ => "BAJO"
            };
            return $"Riesgo {nivel} (demo). Monto ${op.Monto:N0} en {op.TipoCredito?.Nombre} a {op.PlazoMeses} meses. Estado: {op.Estado?.Nombre}.";
        }

        var prompt = $@"Analiza brevemente el riesgo crediticio de esta operación y da una recomendación clara en máximo 3 frases. Responde solo el análisis en español, sin formato JSON ni markdown:
Cliente: {op.Nombre.Trim()} ({op.Identificacion})
Tipo: {op.TipoCredito?.Nombre}
Monto: ${op.Monto:N2}
Plazo: {op.PlazoMeses} meses
Fecha inicio: {op.FechaInicio:yyyy-MM-dd}
Estado actual: {op.Estado?.Nombre}";

        var body = new
        {
            model,
            messages = new object[]
            {
                new { role = "user", content = prompt }
            },
            temperature = 0.4,
            max_tokens = 400
        };

        var req = new HttpRequestMessage(HttpMethod.Post, "https://api.groq.com/openai/v1/chat/completions")
        {
            Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json")
        };
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        using var res = await _http.SendAsync(req, ct);
        res.EnsureSuccessStatusCode();
        using var doc = await JsonDocument.ParseAsync(await res.Content.ReadAsStreamAsync(ct), cancellationToken: ct);

        return doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content").GetString() ?? "Sin respuesta.";
    }

    private static (string sql, string? explicacion) ExtraerSqlYExplicacion(string texto)
    {
        var limpio = texto.Trim();
        limpio = Regex.Replace(limpio, @"^```(?:json)?\s*", "", RegexOptions.Multiline);
        limpio = Regex.Replace(limpio, @"\s*```$", "", RegexOptions.Multiline);

        var match = Regex.Match(limpio, @"\{[\s\S]*\}", RegexOptions.Multiline);
        if (match.Success)
        {
            try
            {
                using var doc = JsonDocument.Parse(match.Value);
                var sql = doc.RootElement.TryGetProperty("sql", out var s) ? s.GetString() ?? "" : "";
                var exp = doc.RootElement.TryGetProperty("explicacion", out var e) ? e.GetString() : null;
                return (sql, exp);
            }
            catch { }
        }
        return ("", texto);
    }

    private static bool EsSeguro(string sql)
    {
        var lower = sql.ToLowerInvariant();
        string[] prohibidas = { "insert ", "update ", "delete ", "drop ", "alter ", "exec ", "execute ", "truncate ", "create ", "merge ", ";--", "xp_" };
        if (prohibidas.Any(p => lower.Contains(p))) return false;
        return lower.TrimStart().StartsWith("select");
    }

    private async Task<List<Dictionary<string, object?>>> EjecutarSqlAsync(string sql, CancellationToken ct)
    {
        var conn = _db.Database.GetDbConnection();
        if (conn.State != System.Data.ConnectionState.Open)
            await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.CommandTimeout = 15;
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        var rows = new List<Dictionary<string, object?>>();
        int filas = 0;
        while (await reader.ReadAsync(ct) && filas < 50)
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }
            rows.Add(row);
            filas++;
        }
        return rows;
    }

    private AIChatResult DemoResponse(string pregunta)
    {
        var lower = pregunta.ToLowerInvariant();
        string sql;
        string exp;
        if (lower.Contains("aprob"))
        {
            sql = "SELECT TOP 50 o.OperacionID, o.Nombre, o.Monto, tc.Nombre AS Tipo FROM Operaciones o INNER JOIN TipoCredito tc ON o.TipoCredito=tc.Codigo WHERE o.EstadoCodigo='APR' ORDER BY o.Monto DESC";
            exp = "Listado de operaciones aprobadas ordenadas por monto descendente.";
        }
        else if (lower.Contains("mayor") || lower.Contains("grande") || lower.Contains("top"))
        {
            sql = "SELECT TOP 10 o.Nombre, o.Monto, tc.Nombre AS Tipo FROM Operaciones o INNER JOIN TipoCredito tc ON o.TipoCredito=tc.Codigo ORDER BY o.Monto DESC";
            exp = "Top 10 operaciones por monto.";
        }
        else
        {
            sql = "SELECT TOP 10 OperacionID, Nombre, Monto, FechaInicio FROM Operaciones ORDER BY FechaRegistro DESC";
            exp = "Últimas 10 operaciones registradas.";
        }
        try
        {
            var datos = EjecutarSqlAsync(sql, default).GetAwaiter().GetResult();
            return new AIChatResult($"[Modo demo] {exp}", null, sql, datos);
        }
        catch
        {
            return new AIChatResult($"[Modo demo] {exp}", null, sql, null);
        }
    }
}
