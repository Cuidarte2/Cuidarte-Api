using System.Globalization;

public record MensualidadImportada(
    DateOnly Fecha,
    string? Concepto,
    string? NroTrxs,
    string? TipoTrxs,
    decimal Egresos,
    decimal Ingresos,
    decimal Disponible,
    string Nombre,
    string Apellido,
    string? Direccion,
    string? NumeroOCi)
{
    public decimal Monto => Ingresos;

    private static readonly CultureInfo Uy = new("es-UY");

    public bool EsCobro => Concepto?.Contains("cobro", StringComparison.OrdinalIgnoreCase) == true;

    public static MensualidadImportada DesdeFila(Dictionary<string, object?> fila)
    {
        var fecha = LeerFecha(fila.GetValueOrDefault("Fecha"));
        var concepto = fila.GetValueOrDefault("Concepto")?.ToString()?.Trim();
        var tipoTrxs = fila.GetValueOrDefault("Tipo Trxs")?.ToString()?.Trim();

        var esCobro = concepto?.Contains("cobro", StringComparison.OrdinalIgnoreCase) == true;

        // Solo los cobros traen "NOMBRE| APELLIDO| DIRECCION| NUMERO| relleno" en Tipo Trxs
        var partes = esCobro
            ? (tipoTrxs ?? "").Split('|').Select(p => p.Trim()).ToArray()
            : Array.Empty<string>();

        if (esCobro && (partes.Length < 2 || partes[0].Length == 0 || partes[1].Length == 0))
            throw new ArgumentException($"El dato del cliente no tiene el formato esperado: '{tipoTrxs}'");

        return new MensualidadImportada(
            fecha,
            concepto,
            fila.GetValueOrDefault("Nro. Trxs")?.ToString()?.Trim(),
            tipoTrxs,
            LeerDecimal(fila.GetValueOrDefault("Egresos")),
            LeerDecimal(fila.GetValueOrDefault("Ingresos")),
            LeerDecimal(fila.GetValueOrDefault("Disponible")),
            partes.ElementAtOrDefault(0) ?? "",
            partes.ElementAtOrDefault(1) ?? "",
            partes.ElementAtOrDefault(2),
            partes.ElementAtOrDefault(3));
    }
    private static DateOnly LeerFecha(object? v) => v switch
    {
        DateTime dt => DateOnly.FromDateTime(dt),
        string s when DateTime.TryParse(s, Uy, DateTimeStyles.None, out var dt) => DateOnly.FromDateTime(dt),
        _ => throw new ArgumentException("La fila no contiene una fecha válida.")
    };

    private static decimal LeerDecimal(object? v) => v switch
    {
        null => 0m,
        decimal d => d,
        double d => (decimal)d,
        string s when string.IsNullOrWhiteSpace(s) => 0m,
        string s when decimal.TryParse(s, NumberStyles.Any, Uy, out var d) => d,
        _ => throw new ArgumentException($"Valor numérico inválido: '{v}'")
    };
}