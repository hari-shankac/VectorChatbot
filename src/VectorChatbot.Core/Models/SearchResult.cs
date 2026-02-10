using System;
namespace VectorChatbot.Core.Models
{
    public class SearchResult
    {
        public DocumentChunk Chunk { get; set; }
        public float Similarity { get; set; }
    }
}