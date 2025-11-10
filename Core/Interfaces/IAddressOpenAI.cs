public interface IAddressOpenAI
{
    Task<List<string>> AskAI(string userInput);
}