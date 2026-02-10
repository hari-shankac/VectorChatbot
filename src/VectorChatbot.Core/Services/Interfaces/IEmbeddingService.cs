using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace VectorChatbot.Core.Services.Interfaces
{
    public interface IEmbeddingService
    {
        Task<float[]> GetEmbedding(string text);
        Task<List<float[]>> GetEmbeddings(List<string> texts);
    }
}