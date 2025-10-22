using APIMLTemperatura.Models;
using Microsoft.ML;

namespace APIMLTemperatura.Services
{
    // Declara a classe responsável por treinar o modelo de Machine Learning e
    // realizar previsões de temperatura.
    public class TreinamentoService
    {
        // Caminho do arquivo JSON que contém os dados de treinamento.
        private readonly string _jsonPath = "data/dadosTreinamento.json";
        // Caminho do arquivo onde o modelo treinado será salvo.
        private readonly string _modeloPath = "data/modelo_temperatura.zip";
        // Instância do contexto de Machine Learning, necessária para todas as
        // operações do ML.NET.
        private readonly MLContext _mlContext;
        // Variável que armazena o modelo treinado.
        // Pode ser nula (?) caso o modelo ainda não tenha sido treinado.
        private ITransformer? _modelo;

        // Construtor da classe, responsável por inicializar o
        // contexto de ML e treinar o modelo ao criar o serviço.
        public TreinamentoService()
        {
            // Inicializa o contexto de Machine Learning.
            _mlContext = new MLContext();
            // Chama o método para treinar o modelo assim que o serviço é instanciado.
            TreinarModelo();
        }

        // Método privado responsável por treinar o modelo de Machine Learning.
        private void TreinarModelo()
        {
            // Realiza a leitura do arquivo JSON contendo os dados históricos de temperatura e converte esse
            // conteúdo em uma lista de objetos 'DadosTemperatura'.
            // Isso significa que o código acessa o arquivo, interpreta o texto em formato JSON e
            // transforma cada registro em um objeto C#, permitindo que os dados sejam manipulados
            // diretamente pelo programa para o treinamento do modelo de Machine Learning.
            var dadosJson = System.Text.Json.JsonSerializer.Deserialize<List<DadosTemperatura>>(
                File.ReadAllText(_jsonPath)
            );

            // Carrega os dados desserializados em um formato que o ML.NET consegue manipular.
            var dados = _mlContext.Data.LoadFromEnumerable(dadosJson);

            // Cria o pipeline de transformação dos dados e treinamento do modelo:
            // O pipeline é uma sequência de etapas que prepara os dados para o aprendizado de máquina
            // e define como o modelo será treinado.

            // Ele é importante porque permite aplicar transformações (como codificação de variáveis categóricas)
            // e escolher o algoritmo de treinamento de forma organizada e automatizada.

            // Dessa forma, garante que os dados estejam no formato adequado para o modelo,
            // aumentando a precisão e facilitando a manutenção do código.
            // 1. Codifica a coluna 'Cidade' usando OneHotEncoding.
            // 2. Codifica a coluna 'Mes' usando OneHotEncoding.
            // 3. Junta as colunas codificadas em uma única coluna de 'Features'.
            // 4. Adiciona o algoritmo de regressão SDCA para treinar o modelo.
            var pipeline = _mlContext.Transforms.Categorical.OneHotEncoding("CidadeEncoded", "Cidade")//Evita que valores sejam interpretados como ordinais
                .Append(_mlContext.Transforms.Categorical.OneHotEncoding("MesEncoded", "Mes"))
                .Append(_mlContext.Transforms.Concatenate("Features", "CidadeEncoded", "MesEncoded"))//Feature: informações usadas para prever o valor alvo
                .Append(_mlContext.Regression.Trainers.Sdca(labelColumnName: "TemperaturaMedia", featureColumnName: "Features"));

            // Treina o modelo usando o pipeline e os dados carregados.
            _modelo = pipeline.Fit(dados);

            // Salva o modelo treinado em um arquivo para uso futuro.
            _mlContext.Model.Save(_modelo, dados.Schema, _modeloPath);
        }

        // Método público que recebe os dados do usuário e retorna a previsão de temperatura.
        public float PreverTemperatura(EntradaUsuario entrada)
        {
            // Verifica se o modelo foi treinado. Se não, lança uma exceção.
            if (_modelo == null)
                throw new Exception("Modelo não treinado");

            // Cria um objeto 'DadosTemperatura' com os dados recebidos do usuário.
            // O valor de 'TemperaturaMedia' é preenchido apenas para completar o objeto, não é usado na previsão.
            var dadosEntrada = new DadosTemperatura
            {
                Cidade = entrada.Cidade,
                Mes = entrada.Mes,
                TemperaturaMedia = 0 // Valor não usado, só para preencher o label
            };

            // Cria um mecanismo de predição usando o modelo treinado.
            var predEngine = _mlContext.Model.CreatePredictionEngine<DadosTemperatura, PrevisaoTemperatura>(_modelo);
            // Realiza a previsão com base nos dados de entrada e retorna o resultado.
            var resultado = predEngine.Predict(dadosEntrada);
            // Retorna o valor previsto (score), que representa a temperatura média estimada.
            return resultado.Score;
        }
    }
}
