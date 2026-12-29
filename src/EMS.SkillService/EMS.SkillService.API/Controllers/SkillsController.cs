using EMS.SkillService.Application.Skills.Commands;
using EMS.SkillService.Application.Skills.Queries;
using Microsoft.AspNetCore.Mvc;


namespace EMS.SkillService.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class SkillsController : ControllerBase
    {
        private readonly CreateSkillHandler _createSkillHandler;

        private readonly GetSkillsHandler _getSkillsHandler;

        private readonly GetSkillByIdHandler _getSkillByIdHandler;
        private readonly UpdateSkillHandler _updateSkillHandler;
        private readonly DeactivateSkillHandler _deactivateSkillHandler;


    

        public SkillsController(
        CreateSkillHandler createSkillHandler,
        GetSkillsHandler getSkillsHandler,
        GetSkillByIdHandler getSkillByIdHandler,
        UpdateSkillHandler updateSkillHandler,
        DeactivateSkillHandler deactivateSkillHandler)
        {
            _createSkillHandler = createSkillHandler;
            _getSkillsHandler = getSkillsHandler;
            _getSkillByIdHandler = getSkillByIdHandler;
            _updateSkillHandler = updateSkillHandler;
            _deactivateSkillHandler = deactivateSkillHandler;
        }

        [HttpPost]
        public async Task<IActionResult> CreateSkill(
            [FromBody] CreateSkillCommand command,
            CancellationToken cancellationToken)
        {
            var result = await _createSkillHandler.HandleAsync(
                command, cancellationToken);

            return StatusCode(StatusCodes.Status201Created, result);
        }






        [HttpGet]
        public async Task<IActionResult> GetAllSkills(CancellationToken cancellationToken)
        {
            var result = await _getSkillsHandler.HandleAsync(cancellationToken);

            return Ok(result);
        }


        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetSkillById(Guid id,CancellationToken cancellationToken)
        {
            var result = await _getSkillByIdHandler.HandleAsync(
                id, cancellationToken);

            return Ok(result);
        }



        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateSkill(
    Guid id,
    [FromBody] UpdateSkillCommand command,
    CancellationToken cancellationToken)
        {
            command.Id = id;

            var result = await _updateSkillHandler.HandleAsync(
                command, cancellationToken);

            return Ok(result);
        }

         [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeactivateSkill(
    Guid id,
    CancellationToken cancellationToken)
        {
            await _deactivateSkillHandler.HandleAsync(
                id, cancellationToken);

            return NoContent();
        }





       



    }
}




