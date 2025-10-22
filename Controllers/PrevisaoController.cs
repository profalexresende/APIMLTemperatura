using APIMLTemperatura.Models;
using APIMLTemperatura.Services;
using Microsoft.AspNetCore.Mvc;

namespace APIMLTemperatura.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PrevisaoController : ControllerBase
    {
        // Declara uma variável somente leitura para acessar os métodos do serviço de treinamento.
        private readonly TreinamentoService _treinamento;
        public PrevisaoController()
        {
            // Instancia o serviço de treinamento, que será usado para prever temperaturas.
            _treinamento = new TreinamentoService();
        }
        [HttpPost]
        // Método que recebe os dados do usuário (cidade e mês) e retorna a previsão de temperatura.
        public IActionResult PreverTemperatura([FromBody] EntradaUsuario entrada)
        {
            // Chama o serviço de treinamento para obter a temperatura prevista com base nos dados recebidos.
            var temperaturaPrevista = _treinamento.PreverTemperatura(entrada);
            // Retorna uma resposta HTTP 200 (OK) contendo a temperatura prevista arredondada e uma mensagem explicativa.
            return Ok(new
            {
                // Propriedade que armazena a temperatura prevista, arredondada para uma casa decimal.
                temperaturaPrevista = Math.Round(temperaturaPrevista, 1),
                // Mensagem personalizada informando a cidade, mês e temperatura prevista.
                mensagem = $"Temperatura média prevista para {entrada.Cidade} no mês de {entrada.Mes}: {Math.Round(temperaturaPrevista, 1)}ºC"
            });
        }
    }
}
