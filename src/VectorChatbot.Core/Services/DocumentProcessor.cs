using System;
using System.IO;
using System.Text;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.parser;
using DocumentFormat.OpenXml.Packaging;
using VectorChatbot.Core.Services.Interfaces;


namespace VectorChatbot.Core.Services
{
    public class DocumentProcessor : IDocumentProcessor
    {
        public string ExtractText(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File not found: {filePath}");

            string extension = System.IO.Path.GetExtension(filePath).ToLower();

            switch (extension)
            {
                case ".pdf":
                    return ExtractTextFromPdf(filePath);
                case ".docx":
                    return ExtractTextFromDocx(filePath);
                case ".txt":
                    return File.ReadAllText(filePath);
                default:
                    throw new NotSupportedException($"File type {extension} not supported");
            }
        }

        public string ExtractTextFromPdf(string filePath)
        {
            StringBuilder text = new StringBuilder();

            try
            {
                using (PdfReader reader = new PdfReader(filePath))
                {
                    for (int page = 1; page <= reader.NumberOfPages; page++)
                    {
                        text.Append(PdfTextExtractor.GetTextFromPage(reader, page));
                        text.Append("\n\n");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error extracting text from PDF: {ex.Message}", ex);
            }

            return text.ToString();
        }

        public string ExtractTextFromDocx(string filePath)
        {
            StringBuilder text = new StringBuilder();

            try
            {
                using (WordprocessingDocument doc = WordprocessingDocument.Open(filePath, false))
                {
                    var body = doc.MainDocumentPart.Document.Body;
                    text.Append(body.InnerText);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error extracting text from DOCX: {ex.Message}", ex);
            }

            return text.ToString();
        }
    }
}
