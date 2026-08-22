namespace CustomerETL.Domain

{
    using System.Globalization;
    public class Customer
    {
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string? Telefone { get; private set; }
        public string? Cidade { get; private set; }
        public string? Uf { get; private set; }
        public DateOnly DataNascimento { get; private set; }
        
        private Customer(string nome, string email, string? telefone, string? cidade, string? uf, DateOnly dataNascimento)
        {
            Nome = nome;
            Email = email;
            Telefone = telefone;
            Cidade = cidade;
            Uf = uf;
            DataNascimento = dataNascimento;
        }
        

        public static bool TryCreate(
            string? nome,
            string? email,
            string? dataNascimentoBruta,
            string? telefone,
            string? cidade,
            string? uf,
            out Customer? customer,
            out string? motivoDescarte)
        {
            customer = null;
            motivoDescarte = null;

            nome = nome?.Trim(); // Retira espaços em branco das extremidades da string
            email = email?.Trim().ToLower(); // Retira os em branco e deixa minusculo


            // Validação de campos em branco ou nulos - TODOS OS CAMPOS

            if (string.IsNullOrWhiteSpace(nome))
            {
                motivoDescarte = "Nome inválido";
                return false;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                motivoDescarte = "Email inválido";
                return false;
            }
       

            if (string.IsNullOrWhiteSpace(dataNascimentoBruta))
            {
                motivoDescarte = "Data de nascimento inválida";
                return false;
            }

            // Validação do email

            if (!email.Contains("@")) // ! indica se não contém o @
            {
                motivoDescarte = "Email inválido";
                return false;
            }

            if (email.Count(c => c == '@') > 1) // Tem mais de 1 @
            { 
                motivoDescarte = "Email inválido"; 
                return false; 
            }

            if(email.Contains(" ")) // Contém espaço
            {
                motivoDescarte = "Email inválido, contém espaço em branco";
                return false;
            }


            if (uf != null && uf.Length != 2)
            {
                motivoDescarte = "UF inválida, deve conter 2 caracteres";
                return false;
            }

        
            string[] formatosAceitos = { "dd/MM/yyyy", "yyyy-MM-dd", "dd-MM-yyyy" };

            if (!DateOnly.TryParseExact(
                    dataNascimentoBruta,
                    formatosAceitos,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateOnly dataNascimento))
            {
                motivoDescarte = "Data de nascimento em formato inválido";
                return false;
            }

           customer = new Customer(nome, email, telefone, cidade, uf, dataNascimento);
            return true; 
    }
    }
}

