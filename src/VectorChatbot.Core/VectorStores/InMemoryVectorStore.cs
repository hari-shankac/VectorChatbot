using System;
using System.Collections.Generic;
using System.Linq;
using VectorChatbot.Core.Models;
using VectorChatbot.Core.Services.Interfaces;
using VectorChatbot.Core.Utilities;

namespace VectorChatbot.Core.VectorStores
{
    public class InMemoryVectorStore : IVectorStore
    {
        private List<DocumentChunk> chunks = new List<DocumentChunk>();

        public void AddChunk(DocumentChunk chunk)
        {
            if (chunk == null)
                throw new ArgumentNullException(nameof(chunk));

            chunks.Add(chunk);
        }

        public void Clear()
        {
            chunks.Clear();
        }

        public List<SearchResult> SearchSimilar(float[] queryEmbedding, int topK = 3)
        {
            if (queryEmbedding == null || queryEmbedding.Length == 0)
                throw new ArgumentException("Query embedding cannot be empty");

            var results = chunks
                .Select(chunk => new SearchResult
                {
                    Chunk = chunk,
                    Similarity = VectorMath.CosineSimilarity(queryEmbedding, chunk.Embedding)
                })
                .OrderByDescending(x => x.Similarity)
                .Take(topK)
                .ToList();

            return results;
        }

        public int GetChunkCount()
        {
            return chunks.Count;
        }
    }
}