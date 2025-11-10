using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Text;

namespace API.Tests.Controller
{
    public class AudioControllerTests
    {
        private readonly AudioController _sut;
        private readonly Mock<IAudioService> _audioService = new Mock<IAudioService>();
        public AudioControllerTests()
        {
            _sut = new AudioController(_audioService.Object);
        }

        [Fact]
        public async Task AudioController_ProcessAudio_ReturnTranscriptedAudio()
        {
            var fileName = "audio.wav";
            var content = "Audio File";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

            var formFileMock = new Mock<IFormFile>();

            formFileMock.Setup(x => x.FileName).Returns(fileName);
            formFileMock.Setup(x => x.OpenReadStream()).Returns(stream);
            formFileMock.Setup(x => x.Length).Returns(stream.Length);
            formFileMock.Setup(x => x.ContentType).Returns("audio/wav");

            _audioService.Setup(x => x.ProcessAudioAsync(formFileMock.Object)).ReturnsAsync("{\"text\": \"Hello\"}");

            var result = await _sut.ProcessAudio(formFileMock.Object);
            result.Value.Should().NotBeNull();
            result.Value.text.Should().Be("Hello");
            result.Should().NotBeNull();

        }

        [Fact]
        public async Task AudioController_ProcessAudio_ReturnBadRequest()
        {
            var result = await _sut.ProcessAudio(null);

            var badRequest = result.Result as BadRequestObjectResult;

            badRequest!.Value.Should().NotBeNull();
            badRequest.Value.Should().Be("File doesn`t upload");
        }
    }
}
