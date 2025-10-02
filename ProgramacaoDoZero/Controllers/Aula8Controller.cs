using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProgramacaoDoZero.Controllers
{
    [Route("api/aula8")]
    [ApiController]
    public class Aula8Controller : ControllerBase
    {
        [Route("olaMundo")]
        [HttpGet]
        public string OlaMundo()
        {
            var mensagem = "Olá mundo via API";

            return mensagem;
        }

        [Route("olaMundoPersonalizado")]
        [HttpGet]
        public string OlaMundoPersonalizado(string nome)
        {
            var mensagem = "Olá mundo via API " + nome;

            return mensagem;
        }

        [Route("somar")]
        [HttpGet]
        public string Somar(int valor1, int valor2)
        {
            var soma = valor1 + valor2;

            var mensagem = "A soma é " + soma;

            return mensagem;
        }

        [Route("media")]
        [HttpGet]
        public string Media (decimal numero1, decimal numero2)
        {
            var media = (numero1 + numero2) / 2;
            var mensagem = "A média é " + media;
            return mensagem;
        }

        [Route("terreno")]
        [HttpGet]
        public string Terreno(decimal largura, decimal comprimento, decimal valorM2)
        {
            var areaTerreno = largura * comprimento;
            var valorTerreno = areaTerreno * valorM2;
            var mensagem = "A área do terreno é " + areaTerreno + "m2";
            return mensagem;
        }

        [Route("troco")]
        [HttpGet]
        public string Troco(decimal precoUnitario, int quantidade, decimal valorPago)
        {
            var precoTotal = precoUnitario * quantidade;
            var troco = valorPago - precoTotal;
            var mensagem = "O troco é R$ " + troco;
            return mensagem;
        }


    }
}
