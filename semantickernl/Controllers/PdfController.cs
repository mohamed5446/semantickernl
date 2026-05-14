using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.VectorData;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Embeddings;
using Microsoft.SemanticKernel.Text;
using semantickernl.Loader;
using semantickernl.Models;

namespace semantickernl.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PdfController : ControllerBase
    {
        private IConfiguration configuration;
        private Kernel Kernel;
        public PdfController(IConfiguration _configuration, Kernel _kernel)
        {
            configuration = _configuration;
            Kernel = _kernel;
        }
        // upload pdf files, chunk ,generate embeddings , store in qdrant
        [HttpPost("upload-pdf")]
        public async Task<IActionResult> uploadPdf([FromForm]List<IFormFile>?files=null)
        {
            if (files == null || !files.Any())
                return BadRequest("No files uploaded.");
            //register services
            var embeddingService=Kernel.GetRequiredService<ITextEmbeddingGenerationService>("embedding");
            var qdrantStore = Kernel.GetRequiredService<VectorStore>();
            //Initialize the collection in qdrant
               var collection = qdrantStore.GetCollection<Guid, ChunkModel>("pdf_chunks");
                await collection.EnsureCollectionExistsAsync();

          //downlaod and load the pdf files
            var documents=new List<semantickernl.Models.Document>();
            foreach (var file in files)
            {
                dealWithPdf.downloadpdf(file);
                documents.Add(new Models.Document().PdfLoader(file.FileName));
            }
            //Convert each document to chunks and vectoes
            //Convert each chunk to vector
           
            foreach(var document in documents)
            {
                //chunking 
                var lines =TextChunker.SplitPlainTextLines(document.Content,maxTokensPerLine:80);
              var allchunks=(TextChunker.SplitPlainTextParagraphs(lines, 300, 50));
                foreach(var chunk in allchunks)
                {
                    //vectorizing the chunks
                    var vector=await embeddingService.GenerateEmbeddingAsync(chunk);
                    // mapping chunk to model
                    var documnetChunk = new ChunkModel
                    {
                        ChunkId= Guid.NewGuid(),
                        SourceDocument =document.FileName,
                       TextContent=chunk,
                       Embedding=vector,

                    };
                    //store model in qdrantdb
                    await collection.UpsertAsync(documnetChunk);
                }
            }
            return Ok("files uploaded ,chunked , embedded and stored in qdrant successfully");


        }
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
                return BadRequest("يرجى كتابة سؤال للبحث.");

            var embeddingService = Kernel.GetRequiredService<ITextEmbeddingGenerationService>("embedding"); 
            var qdrantStore = Kernel.GetRequiredService<VectorStore>();
            var chatCompletionService = Kernel.GetRequiredService<IChatCompletionService>("openai"); 

            var promptEmbedding = await embeddingService.GenerateEmbeddingAsync(prompt);

            var collection = qdrantStore.GetCollection<Guid, ChunkModel>("pdf_chunks");

            var retrievedChunks = await collection.SearchAsync<ReadOnlyMemory<float>>(promptEmbedding,  top: 3).ToListAsync();

           var context = string.Join("\n", retrievedChunks.Select(c => c.Record.TextContent));

            string systemPrompt = @"You are an AI assistant.
    Use ONLY the provided context to answer the question.
    If the answer is not in the context, say 'I don't know'.
    
    Context:
    {{$context}}

    Question:
    {{$question}}

    Answer:
    ";

            string finalPrompt = systemPrompt
                .Replace("{{$context}}", context)
                .Replace("{{$question}}", prompt);

            var history = new ChatHistory();
            history.AddUserMessage(finalPrompt);

            var response = await chatCompletionService.GetChatMessageContentAsync(history);

            return Ok(new
            {
                Answer = response.Content,
                Sources = retrievedChunks.Select(c => c.Record.SourceDocument).Distinct()
            });
        }

    }
}
