using Microsoft.ML.Data;

namespace APIMLTemperatura.Models
{
    // Declara a classe 'PrevisaoTemperatura', que representa o
    // resultado da previsão feita pelo modelo de Machine Learning.
    public class PrevisaoTemperatura
    {
        // Indica que a propriedade 'Score' será mapeada para a
        // coluna chamada "Score" no resultado do modelo de ML.
        [ColumnName("Score")]
        // Propriedade que armazena o valor previsto pelo modelo,
        // geralmente a temperatura média estimada.
        public float Score { get; set; }
    }
}
