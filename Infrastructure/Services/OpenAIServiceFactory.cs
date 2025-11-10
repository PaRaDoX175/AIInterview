using Microsoft.Extensions.DependencyInjection;

public class OpenAIServiceFactory : IOpenAIServiceFactory
{
    private readonly IServiceProvider _serviceProvider;

    public OpenAIServiceFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IAddressOpenAI GetAddressOpenAIService(string type)
    {
        return type switch
        {
            "openAI" => _serviceProvider.GetRequiredService<AddressOpenAI>(),
            "deepSeek" => _serviceProvider.GetRequiredService<AddressOpenAIDS>(),
            "phi" => _serviceProvider.GetRequiredService<AddressOpenAIPhi>(),
            _ => throw new ArgumentNullException(nameof(type), "Incorrect type of service"),
        };
    }
}
