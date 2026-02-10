using System;
using System.Collections.Generic;
using VectorChatbot.Core.Models;

namespace VectorChatbot.Core.Services.Interfaces
{
    public interface IVectorStore
    {
        void AddChunk(DocumentChunk chunk);
        void Clear();
        List<SearchResult> SearchSimilar(float[] queryEmbedding, int topK = 3);
        int GetChunkCount();
    }
}