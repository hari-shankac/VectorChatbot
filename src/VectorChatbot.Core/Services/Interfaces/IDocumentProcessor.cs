using System;

namespace VectorChatbot.Core.Services.Interfaces
{
    public interface IDocumentProcessor
    {
        string ExtractText(string filePath);
        string ExtractTextFromPdf(string filePath);
        string ExtractTextFromDocx(string filePath);
    }
}
   