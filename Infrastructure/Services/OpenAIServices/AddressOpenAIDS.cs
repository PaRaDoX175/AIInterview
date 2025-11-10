
using System.Text.RegularExpressions;
using Azure;
using Azure.AI.Inference;
using OpenAI.Chat;

public class AddressOpenAIDS : IAddressOpenAI
{
    public async Task<List<string>> AskAI(string userInput)
    {
        var credential = new AzureKeyCredential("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");
        var client = new ChatCompletionsClient(new Uri("https://models.inference.ai.azure.com"), credential);

        var requestOptions = new ChatCompletionsOptions()
        {
            Messages =
            {
                new ChatRequestUserMessage(userInput)
            },
            Model = "DeepSeek-R1",
            MaxTokens = 2048
        };

        var res = await client.CompleteAsync(requestOptions);
        System.Console.WriteLine(res);
        return Regex.Split(res.Value.Content, @"\s*\d+\.\s").Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
    }
}