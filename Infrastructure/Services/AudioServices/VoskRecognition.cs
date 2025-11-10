
using Vosk;

public class VoskRecognition : IAudioRecognition
{
    public string RecognizeSpeech(string filePath)
    {
        VoskRecognizer rec = new VoskRecognizer(new Model("C:\\Ruslan\\AIInterview\\Infrastructure\\LanguageModel\\vosk-model-small-ru-0.22"), 16000.0f);
        using (Stream source = File.OpenRead(filePath))
        {
            byte[] buffer = new byte[4096];
            int bytesRead;
            while ((bytesRead = source.Read(buffer, 0, buffer.Length)) > 0)
            {
                float[] fbuffer = new float[bytesRead / 2];
                for (int i = 0, n = 0; i < fbuffer.Length; i++, n += 2)
                {
                    fbuffer[i] = BitConverter.ToInt16(buffer, n);
                }
                rec.AcceptWaveform(fbuffer, fbuffer.Length);
            }
        }
        var result = rec.FinalResult();
        System.Console.WriteLine($"_____________________________________________________{result}");
        return result;
    }
}