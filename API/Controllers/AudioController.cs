using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AudioController : ControllerBase
{
    private readonly IAudioService _audioService;

    public AudioController(IAudioService audioService)
    {
        _audioService = audioService;
    }

    [HttpPost("process_audio")]
    public async Task<ActionResult<TranscriptedAudio>> ProcessAudio([FromForm] IFormFile file)
    {
        if (file == null) return BadRequest("File doesn`t upload");

        string text = await _audioService.ProcessAudioAsync(file);

        var serializedText = JsonSerializer.Deserialize<TranscriptedAudio>(text);

        return serializedText;
    }
}