using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InterviewController : ControllerBase
    {
        private readonly IInterviewsRepository _repo;
        private readonly IMapper _mapper;

        public InterviewController(IInterviewsRepository repo, IMapper mapper)
        {
            _mapper = mapper;
            _repo = repo;
        }


        [Authorize]
        [HttpPost]
        public async Task<PassedInterviewDto> SaveData([FromBody] PassedInterview passedInterview)
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            passedInterview.UserId = userId;
            await _repo.Add(passedInterview);
            return _mapper.Map<PassedInterview, PassedInterviewDto>(passedInterview);
        }

        [AllowAnonymous]
        [HttpGet("get_user_list")]
        public async Task<ActionResult<List<PassedInterview>>> GetPassedInterviewsForUser()
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return null;
            return await _repo.GetListForUser(userId);
        }

    }
}