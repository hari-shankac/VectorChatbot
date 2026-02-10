using System;
using System.Configuration;

namespace VectorChatbot.Core.Utilities
{
    public static class ConfigManager
    {
        public static string GetOpenAIApiKey()
        {
            string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

            if (string.IsNullOrEmpty(apiKey))
            {
                apiKey = ConfigurationManager.AppSettings["OpenAI:ApiKey"];
            }

            if (string.IsNullOrEmpty(apiKey))
            {
                throw new Exception("OpenAI API Key not found. Set OPENAI_API_KEY environment variable or add to App.config");
            }

            return apiKey;
        }

        public static string GetConnectionString(string name)
        {
            return ConfigurationManager.ConnectionStrings[name]?.ConnectionString;
        }
    }
}