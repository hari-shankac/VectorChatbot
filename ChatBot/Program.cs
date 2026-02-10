using System;
using System.Threading.Tasks;
using VectorChatbot.Core.Models;
using VectorChatbot.Core.Services;
using VectorChatbot.Core.Services.Interfaces;
using VectorChatbot.Core.VectorStores;
using VectorChatbot.Core.Utilities;

namespace ChatBot
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Vector Chatbot ===\n");

            try
            {
                // Get API key
                string apiKey = ConfigManager.GetOpenAIApiKey();

                // Initialize services
                IDocumentProcessor documentProcessor = new DocumentProcessor();
                TextChunker textChunker = new TextChunker(chunkSize: 500, overlap: 50);
                IEmbeddingService embeddingService = new EmbeddingService(apiKey);
                IVectorStore vectorStore = new InMemoryVectorStore();
                ILLMService llmService = new LLMService(apiKey);

                // Load document
                Console.WriteLine("Enter path to your document (PDF or DOCX):");
                string filePath = Console.ReadLine();

                Console.WriteLine("\nLoading document...");
                await LoadDocument(filePath, documentProcessor, textChunker, embeddingService, vectorStore);

                // Chat loop
                Console.WriteLine("\n=== Chatbot Ready! ===");
                Console.WriteLine("Ask questions about your document (type 'exit' to quit)\n");

                while (true)
                {
                    Console.Write("You: ");
                    string question = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(question) || question.ToLower() == "exit")
                        break;

                    try
                    {
                        string answer = await AskQuestion(question, embeddingService, vectorStore, llmService);
                        Console.WriteLine($"Bot: {answer}\n");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}\n");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fatal error: {ex.Message}");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }

        static async Task LoadDocument(
            string filePath,
            IDocumentProcessor documentProcessor,
            TextChunker textChunker,
            IEmbeddingService embeddingService,
            IVectorStore vectorStore)
        {
            // Extract text
            Console.WriteLine("Extracting text...");
            string text = documentProcessor.ExtractText(filePath);

            // Chunk text
            Console.WriteLine("Chunking document...");
            var chunks = textChunker.ChunkText(text, filePath);
            Console.WriteLine($"Created {chunks.Count} chunks");

            // Generate embeddings
            Console.WriteLine("Generating embeddings...");
            for (int i = 0; i < chunks.Count; i++)
            {
                Console.Write($"\rProcessing chunk {i + 1}/{chunks.Count}");
                chunks[i].Embedding = await embeddingService.GetEmbedding(chunks[i].Content);
                vectorStore.AddChunk(chunks[i]);
            }

            Console.WriteLine("\nDocument loaded successfully!");
        }

        static async Task<string> AskQuestion(
            string question,
            IEmbeddingService embeddingService,
            IVectorStore vectorStore,
            ILLMService llmService)
        {
            // Get question embedding
            var questionEmbedding = await embeddingService.GetEmbedding(question);

            // Search for similar chunks
            var results = vectorStore.SearchSimilar(questionEmbedding, topK: 3);

            // Combine context
            string context = string.Join("\n\n---\n\n",
                results.ConvertAll(r => r.Chunk.Content));

            // Generate answer
            return await llmService.GenerateAnswer(context, question);
        }
    }
}