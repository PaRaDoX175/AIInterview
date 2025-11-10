using Core.Interfaces;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using System.Text;

namespace Infrastructure.Tests.ServicesTests
{
    public class AudioServiceTests
    {
        private readonly IAudioService _sut;
        private readonly Mock<IAudioRecognition> _audioRecognition = new Mock<IAudioRecognition>();
        private readonly Mock<IAudioFormatConverter> _formatConverter = new Mock<IAudioFormatConverter>();
        public AudioServiceTests()
        {
            _sut = new AudioService(_audioRecognition.Object, _formatConverter.Object);
        }

        [Fact]  
        public async Task AudioService_ProcessAudioAsync_ReturnString()
        {
            var fileName = "audio.wav";
            var content = "Audio File";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

            var formFileMock = new Mock<IFormFile>();

            formFileMock.Setup(x => x.FileName).Returns(fileName);
            formFileMock.Setup(x => x.OpenReadStream()).Returns(stream);
            formFileMock.Setup(x => x.Length).Returns(stream.Length);
            formFileMock.Setup(x => x.ContentType).Returns("audio/wav");

            _formatConverter.Setup(x => x.Convert(formFileMock.Object, It.IsAny<string>())).ReturnsAsync("C:\\Ruslan\\AIInterview\\Infrastructure\\Audio\\output\\audio.wav");

            _audioRecognition.Setup(x => x.RecognizeSpeech(It.IsAny<string>())).Returns("This is an answer");

            var result = await _sut.ProcessAudioAsync(formFileMock.Object);

            result.Should().NotBeNull();
            result.Should().Be("This is an answer");
        }
    }
}
