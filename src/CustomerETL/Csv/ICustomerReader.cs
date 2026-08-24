namespace CustomerETL.Csv;

public interface ICustomerReader
{
    IEnumerable<CustomerCsvRow> Read(string caminhoArquivo);
}