using System.ClientModel;
using API.Dtos;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class QuestionController : ControllerBase
{
    private readonly IOpenAIServiceFactory _factory;

    public QuestionController(IOpenAIServiceFactory factory)
    {
        _factory = factory;
    }

    [HttpPost("{type}")]
    public async Task<ActionResult<OpenAIResponseDto>> AskAi([FromRoute] string type, [FromBody] QuestionToApi userInput)
    {
        try
        {
            IAddressOpenAI aiService = _factory.GetAddressOpenAIService(type);
            List<string> res = await aiService.AskAI(userInput.Question);
            return new OpenAIResponseDto { Response = res };
        }
        catch (ClientResultException ex)
        {
            return BadRequest(new ErrorDto{ Message = ex.Message, Stack = ex.StackTrace });
        }
        catch (ArgumentNullException ex)
        {
            return BadRequest(new ErrorDto{ Message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ErrorDto{ Message = ex.Message });
        }
    }
}