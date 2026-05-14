    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.SemanticKernel;
    using Microsoft.SemanticKernel.ChatCompletion;
    using Microsoft.SemanticKernel.Connectors.OpenAI;
    using System.Text.Json;

    namespace semantickernl.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class HomeController : ControllerBase
        {
            private IConfiguration configuration;
            private Kernel kernel;
            private ChatHistory history;
            public HomeController(IConfiguration configuration, Kernel kernel, ChatHistory history)
            {
                this.configuration = configuration;
                this.kernel = kernel;
                this.history = history;
            }


            [HttpPost]
            public async Task<Recipe> GetResponseAsync([FromForm]string prompt)
            {
                var chat = kernel.GetRequiredService<IChatCompletionService>("openai");
                history.AddUserMessage(prompt);
                OpenAIPromptExecutionSettings settings = new OpenAIPromptExecutionSettings()
                {
                    ResponseFormat=typeof(Recipe),
                    Temperature = 0.7,
                    ChatSystemPrompt = @"Speaks like a real chef  only respond to food related questions and requests.
    Responds concisely or in detail
    •	Represent output like this
    o	Mealname
    o	Time
    o	Steps
    o	Difficulty can be high, medium, or low
    ",

                };
                var response = await chat.GetChatMessageContentAsync(history, settings);
                history.AddAssistantMessage(response.Content);

                var recipeObject = JsonSerializer.Deserialize<Recipe>(response.Content);
            return recipeObject;
            }
        }
    }
    public class Recipe {     
        public string Mealname { get; set; }
        public string Time { get; set; }
    public List<string> Steps { get; set; }
    public string Difficulty { get; set; }
    }