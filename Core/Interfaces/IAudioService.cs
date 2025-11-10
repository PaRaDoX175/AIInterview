using Microsoft.AspNetCore.Http;

public interface IAudioService
{
    Task<string> ProcessAudioAsync(IFormFile file);
}