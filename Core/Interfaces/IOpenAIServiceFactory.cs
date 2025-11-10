public interface IOpenAIServiceFactory
{
    IAddressOpenAI GetAddressOpenAIService(string type);
}