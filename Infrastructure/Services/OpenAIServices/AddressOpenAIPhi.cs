
using System.Text.RegularExpressions;
using Azure;
using Azure.AI.Inference;

public class AddressOpenAIPhi : IAddressOpenAI
{
    private const string API_TOKEN = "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";
    public async Task<List<string>> AskAI(string userInput)
    {
        var credential = new AzureKeyCredential(API_TOKEN);

        var client = new ChatCompletionsClient(
            new Uri("https://models.inference.ai.azure.com"),
            credential);

        var requestOptions = new ChatCompletionsOptions()
        {
            Messages =
            {
                new ChatRequestSystemMessage(""),
                new ChatRequestUserMessage(userInput),
            },
            Model = "Phi-3.5-MoE-instruct",
            MaxTokens = 2048,
        };
        var res = await client.CompleteAsync(requestOptions);
        System.Console.WriteLine();
        return Regex.Split(res.Value.Content, @"\s*\d+\.\s").Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
    }
}