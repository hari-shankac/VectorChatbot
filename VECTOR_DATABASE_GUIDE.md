# Vector Database Guide - VectorChatbot Project

## 📚 Table of Contents
1. [How Vector Storage Works](#how-vector-storage-works)
2. [Current Implementation (In-Memory)](#current-implementation-in-memory)
3. [How Vector Search Works](#how-vector-search-works)
4. [Database Options for Persistent Storage](#database-options-for-persistent-storage)
5. [Implementation Examples](#implementation-examples)

---

## 🎯 How Vector Storage Works

### What are Vectors/Embeddings?

**Vectors (embeddings)** are numerical representations of text that capture semantic meaning. For example:

```
Text: "The cat sat on the mat"
Vector: [0.234, -0.567, 0.891, ..., 0.123]  // 768 or 1536 dimensions
```

Similar texts have similar vectors, which allows us to find semantically related content.

### Your Current Workflow

```
┌─────────────┐
│  Document   │
│  (PDF/DOCX) │
└──────┬──────┘
       │
       ▼
┌─────────────────┐
│ Extract Text    │  ← DocumentProcessor.cs
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Split into      │  ← TextChunker.cs
│ Chunks          │     (500 chars, 50 overlap)
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Generate        │  ← EmbeddingService.cs
│ Embeddings      │     (LM Studio: nomic-embed-text-v1.5)
└──────┬──────────┘
       │
       ▼
┌─────────────────┐
│ Store Vectors   │  ← InMemoryVectorStore.cs
│ in Database     │     (Currently: RAM only)
└─────────────────┘
```

---

## 🔧 Current Implementation (In-Memory)

### Data Model: `DocumentChunk.cs`

```csharp
public class DocumentChunk
{
    public int Id { get; set; }              // Unique identifier
    public string Content { get; set; }       // Original text chunk
    public float[] Embedding { get; set; }    // Vector representation
    public string SourceDocument { get; set; } // Source file path
    public int ChunkIndex { get; set; }       // Position in document
    public DateTime CreatedAt { get; set; }   // Timestamp
}
```

### Vector Store: `InMemoryVectorStore.cs`

**Current Storage:**
```csharp
private List<DocumentChunk> chunks = new List<DocumentChunk>();
```

**Problem:** Data is lost when the application closes! ❌

**Operations:**
- `AddChunk()` - Add a new vector to storage
- `SearchSimilar()` - Find similar vectors using cosine similarity
- `Clear()` - Remove all vectors
- `GetChunkCount()` - Get total count

---

## 🔍 How Vector Search Works

### Step-by-Step Process

When you ask a question: **"What is machine learning?"**

```
1. Convert Question to Vector
   ┌─────────────────────────────────────┐
   │ "What is machine learning?"         │
   └──────────┬──────────────────────────┘
              │ EmbeddingService
              ▼
   [0.123, -0.456, 0.789, ..., 0.234]
```

```
2. Compare with All Stored Vectors
   ┌──────────────────────────────────────────┐
   │ Chunk 1: "ML is a subset of AI..."      │
   │ Vector: [0.125, -0.450, 0.780, ...]      │
   │ Similarity: 0.92 ✓ (Very similar!)      │
   └──────────────────────────────────────────┘
   
   ┌──────────────────────────────────────────┐
   │ Chunk 2: "The weather is nice today"    │
   │ Vector: [-0.890, 0.234, -0.567, ...]     │
   │ Similarity: 0.12 ✗ (Not similar)         │
   └──────────────────────────────────────────┘
   
   ┌──────────────────────────────────────────┐
   │ Chunk 3: "Neural networks learn..."     │
   │ Vector: [0.120, -0.460, 0.795, ...]      │
   │ Similarity: 0.88 ✓ (Similar!)            │
   └──────────────────────────────────────────┘
```

```
3. Return Top K Results (default: 3)
   ┌──────────────────────────────────────────┐
   │ 1. Chunk 1 (Similarity: 0.92)            │
   │ 2. Chunk 3 (Similarity: 0.88)            │
   │ 3. Chunk 5 (Similarity: 0.75)            │
   └──────────────────────────────────────────┘
```

### Similarity Calculation: `VectorMath.cs`

**Cosine Similarity Formula:**

```
similarity = (A · B) / (||A|| × ||B||)

Where:
- A · B = dot product (sum of element-wise multiplication)
- ||A|| = magnitude of vector A
- ||B|| = magnitude of vector B

Result: -1 to 1 (1 = identical, 0 = unrelated, -1 = opposite)
```

**Code Implementation:**
```csharp
public static float CosineSimilarity(float[] a, float[] b)
{
    float dot = 0, magA = 0, magB = 0;
    
    for (int i = 0; i < a.Length; i++)
    {
        dot += a[i] * b[i];      // Dot product
        magA += a[i] * a[i];     // Magnitude A
        magB += b[i] * b[i];     // Magnitude B
    }
    
    return dot / (float)(Math.Sqrt(magA) * Math.Sqrt(magB));
}
```

---

## 💾 Database Options for Persistent Storage

### Option 1: SQLite (Recommended for Small Projects)

**Pros:**
- ✅ No server required (file-based)
- ✅ Easy to set up
- ✅ Good for < 1M vectors
- ✅ Cross-platform

**Cons:**
- ❌ Slower for large datasets
- ❌ No built-in vector indexing

**NuGet Package:**
```
System.Data.SQLite.Core
```

### Option 2: PostgreSQL + pgvector (Recommended for Production)

**Pros:**
- ✅ Excellent vector support with pgvector extension
- ✅ Fast similarity search with HNSW/IVFFlat indexes
- ✅ Handles millions of vectors
- ✅ ACID compliance

**Cons:**
- ❌ Requires PostgreSQL server
- ❌ More complex setup

**NuGet Package:**
```
Npgsql
```

### Option 3: Specialized Vector Databases

**Options:**
- **Qdrant** - Open source, Docker-based
- **Milvus** - Scalable, production-ready
- **Chroma** - Python-focused, has .NET clients
- **Pinecone** - Cloud-based (paid)

---

## 🛠️ Implementation Examples

### Example 1: SQLite Implementation

#### Step 1: Install NuGet Package

```bash
dotnet add package System.Data.SQLite.Core
```

#### Step 2: Create SQLiteVectorStore.cs

```csharp
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using VectorChatbot.Core.Models;
using VectorChatbot.Core.Services.Interfaces;
using VectorChatbot.Core.Utilities;

namespace VectorChatbot.Core.VectorStores
{
    public class SQLiteVectorStore : IVectorStore
    {
        private readonly string connectionString;

        public SQLiteVectorStore(string databasePath = "vectors.db")
        {
            connectionString = $"Data Source={databasePath};Version=3;";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS DocumentChunks (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Content TEXT NOT NULL,
                        Embedding BLOB NOT NULL,
                        SourceDocument TEXT,
                        ChunkIndex INTEGER,
                        CreatedAt TEXT
                    )";
                
                using (var command = new SQLiteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public void AddChunk(DocumentChunk chunk)
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                
                string insertQuery = @"
                    INSERT INTO DocumentChunks 
                    (Content, Embedding, SourceDocument, ChunkIndex, CreatedAt)
                    VALUES (@Content, @Embedding, @SourceDocument, @ChunkIndex, @CreatedAt)";
                
                using (var command = new SQLiteCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@Content", chunk.Content);
                    command.Parameters.AddWithValue("@Embedding", SerializeEmbedding(chunk.Embedding));
                    command.Parameters.AddWithValue("@SourceDocument", chunk.SourceDocument);
                    command.Parameters.AddWithValue("@ChunkIndex", chunk.ChunkIndex);
                    command.Parameters.AddWithValue("@CreatedAt", chunk.CreatedAt.ToString("o"));
                    
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<SearchResult> SearchSimilar(float[] queryEmbedding, int topK = 3)
        {
            var results = new List<SearchResult>();
            
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                
                string selectQuery = "SELECT * FROM DocumentChunks";
                
                using (var command = new SQLiteCommand(selectQuery, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var chunk = new DocumentChunk
                        {
                            Id = reader.GetInt32(0),
                            Content = reader.GetString(1),
                            Embedding = DeserializeEmbedding((byte[])reader["Embedding"]),
                            SourceDocument = reader.GetString(3),
                            ChunkIndex = reader.GetInt32(4),
                            CreatedAt = DateTime.Parse(reader.GetString(5))
                        };
                        
                        float similarity = VectorMath.CosineSimilarity(queryEmbedding, chunk.Embedding);
                        
                        results.Add(new SearchResult
                        {
                            Chunk = chunk,
                            Similarity = similarity
                        });
                    }
                }
            }
            
            return results
                .OrderByDescending(r => r.Similarity)
                .Take(topK)
                .ToList();
        }

        public void Clear()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                
                string deleteQuery = "DELETE FROM DocumentChunks";
                
                using (var command = new SQLiteCommand(deleteQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public int GetChunkCount()
        {
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                
                string countQuery = "SELECT COUNT(*) FROM DocumentChunks";
                
                using (var command = new SQLiteCommand(countQuery, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // Helper methods to serialize/deserialize float arrays
        private byte[] SerializeEmbedding(float[] embedding)
        {
            byte[] bytes = new byte[embedding.Length * sizeof(float)];
            Buffer.BlockCopy(embedding, 0, bytes, 0, bytes.Length);
            return bytes;
        }

        private float[] DeserializeEmbedding(byte[] bytes)
        {
            float[] embedding = new float[bytes.Length / sizeof(float)];
            Buffer.BlockCopy(bytes, 0, embedding, 0, bytes.Length);
            return embedding;
        }
    }
}
```

#### Step 3: Update Program.cs

```csharp
// Change this line:
IVectorStore vectorStore = new InMemoryVectorStore();

// To this:
IVectorStore vectorStore = new SQLiteVectorStore("chatbot_vectors.db");
```

---

### Example 2: PostgreSQL + pgvector Implementation

#### Step 1: Install PostgreSQL and pgvector

```bash
# Install PostgreSQL
# Then install pgvector extension:
CREATE EXTENSION vector;
```

#### Step 2: Install NuGet Package

```bash
dotnet add package Npgsql
```

#### Step 3: Create PostgresVectorStore.cs

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Npgsql;
using VectorChatbot.Core.Models;
using VectorChatbot.Core.Services.Interfaces;

namespace VectorChatbot.Core.VectorStores
{
    public class PostgresVectorStore : IVectorStore
    {
        private readonly string connectionString;

        public PostgresVectorStore(string connectionString)
        {
            this.connectionString = connectionString;
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                
                // Create table with vector column
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS document_chunks (
                        id SERIAL PRIMARY KEY,
                        content TEXT NOT NULL,
                        embedding vector(768),  -- Adjust dimension based on your model
                        source_document TEXT,
                        chunk_index INTEGER,
                        created_at TIMESTAMP
                    )";
                
                using (var command = new NpgsqlCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
                
                // Create index for fast similarity search
                string createIndexQuery = @"
                    CREATE INDEX IF NOT EXISTS embedding_idx 
                    ON document_chunks 
                    USING ivfflat (embedding vector_cosine_ops)
                    WITH (lists = 100)";
                
                using (var command = new NpgsqlCommand(createIndexQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public void AddChunk(DocumentChunk chunk)
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                
                string insertQuery = @"
                    INSERT INTO document_chunks 
                    (content, embedding, source_document, chunk_index, created_at)
                    VALUES (@content, @embedding, @source_document, @chunk_index, @created_at)";
                
                using (var command = new NpgsqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@content", chunk.Content);
                    command.Parameters.AddWithValue("@embedding", chunk.Embedding);
                    command.Parameters.AddWithValue("@source_document", chunk.SourceDocument);
                    command.Parameters.AddWithValue("@chunk_index", chunk.ChunkIndex);
                    command.Parameters.AddWithValue("@created_at", chunk.CreatedAt);
                    
                    command.ExecuteNonQuery();
                }
            }
        }

        public List<SearchResult> SearchSimilar(float[] queryEmbedding, int topK = 3)
        {
            var results = new List<SearchResult>();
            
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                
                // Use pgvector's built-in cosine similarity operator
                string searchQuery = @"
                    SELECT 
                        id, content, embedding, source_document, chunk_index, created_at,
                        1 - (embedding <=> @query_embedding) as similarity
                    FROM document_chunks
                    ORDER BY embedding <=> @query_embedding
                    LIMIT @top_k";
                
                using (var command = new NpgsqlCommand(searchQuery, connection))
                {
                    command.Parameters.AddWithValue("@query_embedding", queryEmbedding);
                    command.Parameters.AddWithValue("@top_k", topK);
                    
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var chunk = new DocumentChunk
                            {
                                Id = reader.GetInt32(0),
                                Content = reader.GetString(1),
                                Embedding = (float[])reader[2],
                                SourceDocument = reader.GetString(3),
                                ChunkIndex = reader.GetInt32(4),
                                CreatedAt = reader.GetDateTime(5)
                            };
                            
                            results.Add(new SearchResult
                            {
                                Chunk = chunk,
                                Similarity = reader.GetFloat(6)
                            });
                        }
                    }
                }
            }
            
            return results;
        }

        public void Clear()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                
                string deleteQuery = "DELETE FROM document_chunks";
                
                using (var command = new NpgsqlCommand(deleteQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public int GetChunkCount()
        {
            using (var connection = new NpgsqlConnection(connectionString))
            {
                connection.Open();
                
                string countQuery = "SELECT COUNT(*) FROM document_chunks";
                
                using (var command = new NpgsqlCommand(countQuery, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
    }
}
```

---

## 🚀 Quick Start Guide

### Using SQLite (Easiest)

1. **Install Package:**
   ```bash
   cd src/VectorChatbot.Core
   dotnet add package System.Data.SQLite.Core
   ```

2. **Create SQLiteVectorStore.cs** (copy code from Example 1 above)

3. **Update Program.cs:**
   ```csharp
   IVectorStore vectorStore = new SQLiteVectorStore("chatbot_vectors.db");
   ```

4. **Run your application** - vectors are now persisted! 🎉

### Using PostgreSQL (Production)

1. **Install PostgreSQL** and **pgvector extension**

2. **Install Package:**
   ```bash
   cd src/VectorChatbot.Core
   dotnet add package Npgsql
   ```

3. **Create PostgresVectorStore.cs** (copy code from Example 2 above)

4. **Update Program.cs:**
   ```csharp
   string connString = "Host=localhost;Database=chatbot;Username=postgres;Password=yourpassword";
   IVectorStore vectorStore = new PostgresVectorStore(connString);
   ```

---

## 📊 Performance Comparison

| Feature | In-Memory | SQLite | PostgreSQL + pgvector |
|---------|-----------|--------|----------------------|
| **Setup Complexity** | ⭐ Easy | ⭐⭐ Easy | ⭐⭐⭐ Medium |
| **Persistence** | ❌ No | ✅ Yes | ✅ Yes |
| **Search Speed (1K vectors)** | 🚀 Fast | 🏃 Medium | 🏃 Medium |
| **Search Speed (1M vectors)** | 🐌 Slow | 🐌 Slow | 🚀 Fast |
| **Scalability** | ❌ Limited | ⚠️ Medium | ✅ Excellent |
| **Concurrent Access** | ❌ No | ⚠️ Limited | ✅ Yes |
| **Vector Indexing** | ❌ No | ❌ No | ✅ Yes (HNSW/IVFFlat) |

---

## 🎓 Key Concepts Summary

1. **Embeddings** = Numerical representation of text
2. **Vector Store** = Database that stores embeddings
3. **Similarity Search** = Finding similar vectors using cosine similarity
4. **Chunking** = Breaking documents into smaller pieces
5. **RAG (Retrieval Augmented Generation)** = Your current workflow:
   - Retrieve relevant chunks using vector search
   - Augment the LLM prompt with retrieved context
   - Generate answer based on context

---

## 🔗 Additional Resources

- [pgvector Documentation](https://github.com/pgvector/pgvector)
- [Understanding Vector Embeddings](https://www.pinecone.io/learn/vector-embeddings/)
- [Cosine Similarity Explained](https://en.wikipedia.org/wiki/Cosine_similarity)
- [SQLite Documentation](https://www.sqlite.org/docs.html)

---

**Need help implementing? Let me know which database option you'd like to use!** 🚀
