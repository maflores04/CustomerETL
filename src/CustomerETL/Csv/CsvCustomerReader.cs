namespace CustomerETL.Csv;

public class CsvCustomerReader : ICustomerReader
{
    public IEnumerable<CustomerCsvRow> Read(string caminhoArquivo)
    {
        if (!File.Exists(caminhoArquivo))
        {
            throw new FileNotFoundException(
                "O arquivo CSV informado não foi encontrado.",
                caminhoArquivo);
        }

        var numeroLinha = 0;

        foreach (var linha in File.ReadLines(caminhoArquivo))
        {
            numeroLinha++;

            // Ignora o cabeçalho
            if (numeroLinha == 1)
            {
                continue;
            }

            // Ignora linhas completamente vazias
            if (string.IsNullOrWhiteSpace(linha))
            {
                continue;
            }

            var colunas = linha.Split(',');

            yield return new CustomerCsvRow(
                numeroLinha,
                GetColumn(colunas, 0),
                GetColumn(colunas, 1),
                GetColumn(colunas, 2),
                GetColumn(colunas, 3),
                GetColumn(colunas, 4),
                GetColumn(colunas, 5));
        }
    }

    private static string? GetColumn(string[] colunas, int indice)
    {
        return indice < colunas.Length
            ? colunas[indice]
            : null;
    }
}