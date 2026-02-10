using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using VectorChatbot.Core.Services.Interfaces;

namespace VectorChatbot.Core.Services
{
    public class EmbeddingService : IEmbeddingService
    {
        private readonly HttpClient httpClient;
        private readonly string apiKey;
        private readonly string apiUrl;
        private readonly string model;

        /// <summary>
        /// Initialize Embedding Service with custom API endpoint support (e.g., A4F API)
        /// </summary>
        /// <param name="apiKey">API key for authentication</param>
        /// <param name="model">Model name for embeddings</param>
        /// <param name="baseUrl">Base URL for API (defaults to OpenAI, can use "https://api.a4f.co/v1" for A4F)</param>
        public EmbeddingService(string apiKey, string model = "text-embedding-nomic-embed-text-v1.5", string baseUrl = "http://127.0.0.1:1234/v1")
        {
            httpClient = new HttpClient();
            this.apiKey = apiKey;
            this.apiUrl = $"{baseUrl.TrimEnd('/')}/embeddings";
            this.model = model;
        }

        public async Task<float[]> GetEmbedding(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Text cannot be empty");

            var requestBody = new
            {
                model = this.model,
                input = text
            };

            httpClient.DefaultRequestHeaders.Clear();
            //httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var content = new StringContent(
                JsonConvert.SerializeObject(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            try
            {
                var response = await httpClient.PostAsync(apiUrl, content);
                response.EnsureSuccessStatusCode();

                var responseString = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(responseString);

                var embeddingArray = result.data[0].embedding;
                float[] embedding = new float[embeddingArray.Count];

                for (int i = 0; i < embeddingArray.Count; i++)
                {
                    embedding[i] = (float)embeddingArray[i];
                }

                return embedding;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting embedding: {ex.Message}", ex);
            }
        }

        public async Task<List<float[]>> GetEmbeddings(List<string> texts)
        {
            var embeddings = new List<float[]>();

            foreach (var text in texts)
            {
                var embedding = await GetEmbedding(text);
                embeddings.Add(embedding);

                // Rate limiting
                await Task.Delay(100);
            }

            return embeddings;
        }
    }
}