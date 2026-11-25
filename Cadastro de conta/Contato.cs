using System;

namespace Cadastro_de_conta
{
    public class Contato
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string Local { get; set; } = string.Empty;
        public string Vip { get; set; } = string.Empty;
        public DateTime DataCadastro { get; set; } = DateTime.Today;
        public string Prospect { get; set; } = string.Empty;
    }
}