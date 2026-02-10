using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VectorChatbot.Core.Models;

namespace VectorChatbot.Core.Services
{
    public class TextChunker
    {
        private readonly int chunkSize;
        private readonly int overlap;

        public TextChunker(int chunkSize = 500, int overlap = 50)
        {
            this.chunkSize = chunkSize;
            this.overlap = overlap;
        }

        public List<DocumentChunk> ChunkText(string text, string sourceDocument = null)
        {
            List<DocumentChunk> chunks = new List<DocumentChunk>();

            if (string.IsNullOrWhiteSpace(text))
                return chunks;

            // Split by paragraphs first
            string[] paragraphs = text.Split(new[] { "\n\n", "\r\n\r\n" },
                StringSplitOptions.RemoveEmptyEntries);

            StringBuilder currentChunk = new StringBuilder();
            int chunkIndex = 0;

            foreach (string paragraph in paragraphs)
            {
                string cleanParagraph = paragraph.Trim();

                if (string.IsNullOrWhiteSpace(cleanParagraph))
                    continue;

                if (currentChunk.Length + cleanParagraph.Length > chunkSize && currentChunk.Length > 0)
                {
                    chunks.Add(new DocumentChunk
                    {
                        Id = chunkIndex,
                        Content = currentChunk.ToString().Trim(),
                        SourceDocument = sourceDocument,
                        ChunkIndex = chunkIndex
                    });

                    chunkIndex++;

                    // Keep overlap
                    string overlapText = currentChunk.ToString();
                    if (overlapText.Length > overlap)
                    {
                        overlapText = overlapText.Substring(overlapText.Length - overlap);
                    }

                    currentChunk.Clear();
                    currentChunk.Append(overlapText);
                }

                currentChunk.Append(cleanParagraph);
                currentChunk.Append("\n\n");
            }

            // Add last chunk
            if (currentChunk.Length > 0)
            {
                chunks.Add(new DocumentChunk
                {
                    Id = chunkIndex,
                    Content = currentChunk.ToString().Trim(),
                    SourceDocument = sourceDocument,
                    ChunkIndex = chunkIndex
                });
            }

            return chunks;
        }
    }
}