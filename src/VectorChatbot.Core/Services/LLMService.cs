using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using VectorChatbot.Core.Services.Interfaces;

namespace VectorChatbot.Core.Services
{
    public class LLMService : ILLMService
    {
        private readonly HttpClient httpClient;
        private readonly string apiKey;
        private readonly string model;
        private readonly string baseUrl;

        /// <summary>
        /// Initialize LLM Service with custom API endpoint support (e.g., A4F API)
        /// </summary>
        /// <param name="apiKey">API key for authentication</param>
        /// <param name="model">Model name (e.g., "provider-1/chatgpt-4o-latest" for A4F)</param>
        /// <param name="baseUrl">Base URL for API (defaults to OpenAI, can use "https://api.a4f.co/v1" for A4F)</param>
        public LLMService(string apiKey, string model = "openai/gpt-oss-120b", string baseUrl = "https://api.groq.com/openai/v1")
        {
            httpClient = new HttpClient();
            this.apiKey = apiKey;
            this.model = model;
            this.baseUrl = baseUrl.TrimEnd('/');
        }

        public async Task<string> GenerateAnswer(string context, string question)
        {
            var requestBody = new
            {
                model = this.model,
                messages = new[]
                {
                    new {
                        role = "system",
                        content = "You are a helpful assistant. Answer questions based only on the provided context. If the answer is not in the context, say 'I don't have enough information to answer that question.'"
                    },
                    new {
                        role = "user",
                        content = $"Context:\n{context}\n\nQuestion: {question}"
                    }
                },
                max_tokens = 500,
                temperature = 0.7
            };

            httpClient.DefaultRequestHeaders.Clear();
            httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

            var content = new StringContent(
                JsonConvert.SerializeObject(requestBody),
                Encoding.UTF8,
                "application/json"
            );

            try
            {
                var response = await httpClient.PostAsync(
                    $"{baseUrl}/chat/completions",
                    content
                );

                response.EnsureSuccessStatusCode();

                var responseString = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(responseString);

                return result.choices[0].message.content.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error generating answer: {ex.Message}", ex);
            }
        }
    }
}