namespace CustomerETL.Csv;

public record CustomerCsvRow(
    int LinhaNumero,
    string? Nome,
    string? Email,
    string? DataNascimento,
    string? Telefone,
    string? Cidade,
    string? UF);
  