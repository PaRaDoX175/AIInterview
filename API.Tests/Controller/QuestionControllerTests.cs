using API.Dtos;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.ClientModel;

namespace API.Tests.Controller
{
    public class QuestionControllerTests
    {
        private readonly QuestionController _sut;
        private readonly Mock<IOpenAIServiceFactory> _factory = new();
        public QuestionControllerTests()
        {
            _sut = new QuestionController(_factory.Object);
        }

        [Fact]
        public async Task QuestionController_AskAi_ReturnAROpenAIResponseDto()
        {
            string type = "openAi";
            var questionToApi = new QuestionToApi()
            {
                Question = "What is OOP?"
            };
            var stringList = new List<string>() { "Answer" };

            var adressOpenAiMock = new Mock<IAddressOpenAI>();

            _factory.Setup(x => x.GetAddressOpenAIService(type)).Returns(adressOpenAiMock.Object);
            adressOpenAiMock.Setup(x => x.AskAI(questionToApi.Question)).ReturnsAsync(stringList);

            var result = await _sut.AskAi(type, questionToApi);
            var okResult = result?.Value?.Response;

            okResult.Should().NotBeNull();
            okResult.Should().BeEquivalentTo(stringList);
        }

        [Fact]
        public void QuestionController_AskAi_ReturnClientResultException()
        {
            var questionToApi = new QuestionToApi()
            {
                Question = "What is OOP?"
            };
            var exception = new ClientResultException("Client error");

            var adressOpenAiMock = new Mock<IAddressOpenAI>();

            _factory.Setup(x => x.GetAddressOpenAIService(It.IsAny<string>())).Returns(adressOpenAiMock.Object);
            adressOpenAiMock.Setup(x => x.AskAI(questionToApi.Question)).ThrowsAsync(exception);

            var result = _sut.AskAi("openAi", questionToApi);

            var badRequest = result.Result.Result as BadRequestObjectResult;
            badRequest.Should().NotBeNull();

            var response = badRequest.Value as ErrorDto;
            response.Should().NotBeNull();
            response!.Message.Should().Be("Client error");
            response.Stack.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task QuestionController_AskAi_ReturnArgumentNullException()
        {
            var exception = new ArgumentNullException("type", "Incorrect type of service");
            var question = new QuestionToApi { Question = "What is OOP?" };

            _factory.Setup(x => x.GetAddressOpenAIService(It.IsAny<string>())).Throws(exception);

            var result = await _sut.AskAi("InvalidType", question);

            var badRequest = result.Result as BadRequestObjectResult;
            badRequest.Should().NotBeNull();

            var errorDto = badRequest!.Value as ErrorDto;
            errorDto.Should().NotBeNull();
            errorDto!.Message.Should().Be(exception.Message);
            errorDto.Stack.Should().BeNull();
        }

        [Fact]
        public async Task QuestionController_AskAi_ReturnException()
        {
            var exception = new Exception("Unknown exception");
            var question = new QuestionToApi { Question = "What is OOP?" };

            _factory.Setup(x => x.GetAddressOpenAIService(It.IsAny<string>())).Throws(exception);

            var result = await _sut.AskAi("invalidType", question);

            var exResult = result.Result as ObjectResult;
            exResult.Should().NotBeNull();
            exResult.StatusCode.Should().Be(500);

            var error = exResult.Value as ErrorDto;
            error.Should().NotBeNull();
            error.Message.Should().Be(exception.Message);
        }
    }
}
