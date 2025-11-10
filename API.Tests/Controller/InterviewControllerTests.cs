using System.Security.Claims;
using API.Controllers;
using API.Tests.Services;
using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace API.Tests.Controller
{
    public class InterviewControllerTests
    {
        private readonly InterviewController _sut;
        private readonly Mock<IInterviewsRepository> _repo = new();
        private readonly Mock<IMapper> _mapper = new();

        public InterviewControllerTests()
        {
            _sut = new InterviewController(_repo.Object, _mapper.Object);
        }

        [Fact]
        public async Task InterviewController_SaveData_ReturnPassedInterviewDto()
        {
            var userId = Guid.NewGuid();
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, userId.ToString()),
            };

            _sut.ControllerContext = new ControllerContext { HttpContext = MockHttpContextService.GetHttpContext(claims) };
            
            var passedInterview = new PassedInterview
            {
                NameOfProfession = "Software Engineer",
                Level = "Middle",
                Questions = new List<Question>()
            };

            var passedInterviewDto = new PassedInterviewDto
            {
                Id = passedInterview.Id,
                NameOfProfession = passedInterview.NameOfProfession,
                Level = passedInterview.Level,
            };

            _repo.Setup(x => x.Add(It.IsAny<PassedInterview>())).Returns(Task.CompletedTask);
            _mapper.Setup(x => x.Map<PassedInterview, PassedInterviewDto>(It.IsAny<PassedInterview>())).Returns(passedInterviewDto);

            var result = await _sut.SaveData(passedInterview);

            _repo.Verify(x => x.Add(It.Is<PassedInterview>(p => p.UserId == userId.ToString())), Times.Once);
            _mapper.Verify(x => x.Map<PassedInterview, PassedInterviewDto>(passedInterview), Times.Once);
            result.Should().BeOfType<PassedInterviewDto>();
            result.Should().BeEquivalentTo(passedInterviewDto);
        }

        [Fact]
        public async Task GetPassedInterviewsForUser_AuthorizeUser_ReturnListPassedInterviews()
        {
            var userId = Guid.NewGuid();
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, userId.ToString()),
            };
            
            var passedInterviews = new List<PassedInterview>();
            
            _sut.ControllerContext = new ControllerContext { HttpContext = MockHttpContextService.GetHttpContext(claims) };
            _repo.Setup(x => x.GetListForUser(It.IsAny<string>())).ReturnsAsync(passedInterviews);

            var result = await _sut.GetPassedInterviewsForUser();
            
            result.Should().BeOfType<ActionResult<List<PassedInterview>>>();
            result.Value.Should().BeEquivalentTo(passedInterviews);
        }
    }
}
