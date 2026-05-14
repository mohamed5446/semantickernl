
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using semantickernl.Controllers;
using semantickernl.Plugins;

namespace semantickernl
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddSingleton<ChatHistory>();
            builder.Services.AddScoped<SmartHomePlugin>();
            builder.Services.AddKernel().AddOpenAIChatCompletion("gpt-4o-mini", apiKey: builder.Configuration["OpenAIKey"],serviceId:"openai");
            builder.Services.AddOpenAITextEmbeddingGeneration(modelId:"text-embedding-3-small", apiKey: builder.Configuration["OpenAIKey"], serviceId: "embedding");
            builder.Services.AddQdrantVectorStore("localhost", port: 6334, https: false);
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
