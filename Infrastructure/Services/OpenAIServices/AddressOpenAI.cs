using System.ClientModel;
using System.Text.RegularExpressions;
using OpenAI;
using OpenAI.Chat;

public class AddressOpenAI : IAddressOpenAI
{
    private readonly string API_TOKEN = Environment.GetEnvironmentVariable("OPENAI_API_TOKEN");
    private string apiUrl = Environment.GetEnvironmentVariable("OPENAI_STRING");

    public async Task<List<string>> AskAI(string userInput)
    {
        var credential = new ApiKeyCredential(API_TOKEN);
        var openAI = new OpenAIClientOptions() { Endpoint = new Uri(apiUrl) };
        var client = new ChatClient("gpt-4o", credential, openAI);

        var messages = new List<ChatMessage>()
            {
                new SystemChatMessage("You are a helpful assistant who is a pro at programming. No matter what language, you know everything about it."),
                new UserChatMessage(userInput)
            };

        var requestOptions = new ChatCompletionOptions()
        {
            Temperature = 1.0f,
            TopP = 1.0f
        };
        var response = await client.CompleteChatAsync(messages, requestOptions);

        return SplitIntoAnArray(response.Value.Content[0].Text);

    }

    public List<string> SplitIntoAnArray(string input)
    {
        var list = Regex.Split(input, @"\s*\d+\.\s").Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        return list;
    }
}