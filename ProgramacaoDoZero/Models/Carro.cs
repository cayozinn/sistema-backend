namespace ProgramacaoDoZero.Models
{
    public class Carro : Veiculo
    {
        public Carro() 
        {
            QuantidadeDeRodas = 4;
        }
        public int QuantidadeDeRodas { get; set; }

        public override void Acelerar()
        {
            InjetarCobustivel(4);
        }

        private void InjetarCobustivel(int quantidadeCombustovel)
        {
            base.TanqueCombustivel = base.TanqueCombustivel - quantidadeCombustovel;
        }
    }
}
