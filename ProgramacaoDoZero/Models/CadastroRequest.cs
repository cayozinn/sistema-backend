namespace ProgramacaoDoZero.Models
{
    public class CadastroRequest
    {
        public required string nome { get; set; }
        public required string sobrenome { get; set; }

        public required string email { get; set; }

        public required string telefone { get; set; }

        public required string senha { get; set; }

        public required string genero { get; set; }

    }
}
