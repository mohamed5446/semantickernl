using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using semantickernl.Plugins;
using System.Text.Json;

namespace semantickernl.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmartHomeController : ControllerBase
    {
        private IConfiguration configuration;
        private Kernel kernel;
        private ChatHistory history;
        public SmartHomeController(IConfiguration configuration, SmartHomePlugin smartHomePlugin,Kernel kernel, ChatHistory history)
        {
            this.configuration = configuration;
            this.kernel = kernel;
            kernel.Plugins.AddFromObject(smartHomePlugin);
            this.history = history;
        }
        [HttpPost]
        public async Task<repnse> GetResponseAsync([FromForm] string prompt,[FromForm] string url)
        {
            var promptTemplate = @"
You are a Smart Home Repair Assistant. Strictly follow these rules:

1. Always analyze the provided image first.
2. Detect the problem type from the image (Electricity, Plumbing, Carpentry, HVAC, Automotive, General Maintenance).
3. Decide if it is DIY (simple/low risk) or Professional Required (dangerous/complex, especially Electricity/HVAC).
4. Never guess tools or steps manually. Always call tools to get them.
5. If DIY: Call the ""GetRepairMaterials"" and ""GetRepairSteps"" functions to get materials and steps.
6. If Professional Required: DO NOT provide repair steps. Call the ""MakeAppointment"" function to schedule an appointment.
7. Return ONLY a valid JSON response. Do not include any markdown formatting (like ```json), no explanations, and no text outside the JSON block.";
            var chat = kernel.GetRequiredService<IChatCompletionService>("openai");
            var messageItems = new ChatMessageContentItemCollection
            {
                new TextContent(prompt),
                new ImageContent(new Uri(url))
            };
         history.AddUserMessage(messageItems);
            OpenAIPromptExecutionSettings settings = new OpenAIPromptExecutionSettings()
            {
                ResponseFormat= typeof(repnse),
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto(),
                ChatSystemPrompt = promptTemplate,
            };
            var response = await chat.GetChatMessageContentAsync(history, settings,kernel);
            history.AddAssistantMessage(response.Content);
            var respnse = JsonSerializer.Deserialize<repnse>(response.Content);

            return respnse;
        }
    }
    
}
//history addusermessage new textcontent(prompt

//,new imagecontent(imageurl))

public class repnse
{
  public  string problemtype { get; set; }
  public  string repairtype { get; set; }
  public  List<string> ToolsNeeded { get; set; }
   public  List<string> RepairSteps { get; set; }

}
public class Appointment
{
  public  string Id { get; set; }
   public DateTime Date { get; set; }
    public string Name { get; set; }
   
}