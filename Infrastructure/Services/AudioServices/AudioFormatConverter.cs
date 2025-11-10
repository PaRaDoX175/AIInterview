using System.Diagnostics;
using Core.Interfaces;
using Microsoft.AspNetCore.Http;

public class AudioFormatConverter : IAudioFormatConverter
{
    private const string ffmpegPath = "C:\\ffmpeg\\ffmpeg-7.1-full_build\\bin\\ffmpeg.exe";

    public async Task<string> Convert(IFormFile file, string inputFilePath)
    {
        File.Delete($"C:\\Ruslan\\AIInterview\\Infrastructure\\Audio\\output\\{file.FileName}");
        var outputPath = Path.Combine("C:\\Ruslan\\AIInterview\\Infrastructure\\Audio\\output", file.FileName);


        var args = $"-i \"{inputFilePath}\" -ac 1 -ar 16000 \"{outputPath}\"";

        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = ffmpegPath,
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            }
        };

        process.Start();
        await process.WaitForExitAsync();
        return outputPath;
    }
}