using System.Text;
using ExcelDataReader;
using LogicaNegocio.InterfacesServicios;

namespace Infraestructura.Excel;

public class ClosedXmlExcelReader : ILectorExcel
{
    public List<Dictionary<string, object?>> Ejecutar(Stream fileStream, string[] columnasEsperadas)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        using var reader = ExcelReaderFactory.CreateReader(fileStream);

        var filas = new List<object?[]>();
        while (reader.Read())
        {
            var valores = new object?[reader.FieldCount];
            for (int i = 0; i < reader.FieldCount; i++)
                valores[i] = reader.GetValue(i);
            filas.Add(valores);
        }

        if (filas.Count == 0)
            throw new InvalidOperationException("La hoja de Excel está vacía");

        var indiceHeader = EncontrarFilaDeHeaders(filas, columnasEsperadas);
        if (indiceHeader == -1)
            throw new InvalidOperationException("No se pudo detectar la fila de encabezados en el archivo Excel");

        var headers = filas[indiceHeader]
            .Select(v => v?.ToString()?.Trim() ?? "")
            .ToList();

        var data = new List<Dictionary<string, object?>>();

        for (int i = indiceHeader + 1; i < filas.Count; i++)
        {
            var fila = filas[i];

            // filas completamente vacías
            if (fila.All(v => v == null || string.IsNullOrWhiteSpace(v.ToString())))
                continue;

            // encabezados repetidos más abajo en el archivo
            if (EsFilaDeHeaders(fila, columnasEsperadas))
                continue;

            var rowData = new Dictionary<string, object?>();
            for (int col = 0; col < headers.Count && col < fila.Length; col++)
            {
                if (string.IsNullOrEmpty(headers[col])) continue;
                rowData[headers[col]] = fila[col];
            }

            data.Add(rowData);
        }

        return data;
    }

    private int EncontrarFilaDeHeaders(List<object?[]> filas, string[] columnasEsperadas, int maxFilasABuscar = 15)
    {

        for (int i = 0; i < filas.Count; i++)
        {
            if (EsFilaDeHeaders(filas[i], columnasEsperadas))
                return i;
        }

        return -1;
    }

    private static bool EsFilaDeHeaders(object?[] fila, string[] columnasEsperadas)
    {
        var valores = fila
            .Select(v => v?.ToString()?.Trim() ?? "")
            .Where(v => v.Length > 0)
            .ToList();

        return columnasEsperadas.All(col =>
            valores.Any(v => string.Equals(v, col, StringComparison.OrdinalIgnoreCase)));
    }
}