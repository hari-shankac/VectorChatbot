using System;
using System.Threading.Tasks;

namespace VectorChatbot.Core.Services.Interfaces
{
    public interface ILLMService
    {
        Task<string> GenerateAnswer(string context, string question);
    }
}