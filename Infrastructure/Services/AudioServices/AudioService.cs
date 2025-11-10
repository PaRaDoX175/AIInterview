using Core.Interfaces;
using Microsoft.AspNetCore.Http;

public class AudioService : IAudioService
{
    private readonly IAudioRecognition _audioRecognition;
    private readonly IAudioFormatConverter _formatConverter;

    public AudioService(IAudioRecognition audioRecognition, IAudioFormatConverter formatConverter)
    {
        _audioRecognition = audioRecognition;
        _formatConverter = formatConverter;
    }

    public async Task<string> ProcessAudioAsync(IFormFile file)
    {
        var filePath = Path.Combine("C:\\Ruslan\\AIInterview\\Infrastructure\\Audio", file.FileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
;
        var convertedAudioPath = _formatConverter.Convert(file, filePath);
        return _audioRecognition.RecognizeSpeech(convertedAudioPath.Result);
    }
}