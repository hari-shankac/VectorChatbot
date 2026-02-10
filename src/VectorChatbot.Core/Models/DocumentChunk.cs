using System;
namespace VectorChatbot.Core.Models
{
    public class DocumentChunk
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public float[] Embedding { get; set; }
        public string SourceDocument { get; set; }
        public int ChunkIndex { get; set; }
        public DateTime CreatedAt { get; set; }

        public DocumentChunk()
        {
            CreatedAt = DateTime.Now;
        }
    }
}