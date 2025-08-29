using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Prompts.Commands;
using Application.Prompts.Queries;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PromptsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PromptsController> _logger;

        public PromptsController(IMediator mediator, ILogger<PromptsController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Prompt>>> GetAll()
        {
            _logger.LogInformation("GET request received for all prompts");
            var result = await _mediator.Send(new GetAllPromptsQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Prompt>> Get(Guid id)
        {
            _logger.LogInformation("GET request received for prompt with ID: {PromptId}", id);
            try
            {
                var result = await _mediator.Send(new GetPromptByIdQuery { Id = id });
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error retrieving prompt with ID: {PromptId}", id);
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Prompt>> Create(CreatePromptCommand command)
        {
            _logger.LogInformation("POST request received to create a new prompt");
            
            // Set the current user as the creator
            var username = User.Identity?.Name ?? "anonymous";
            command.CreatedBy = username;
            
            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<ActionResult> Update(Guid id, UpdatePromptCommand command)
        {
            _logger.LogInformation("PUT request received to update prompt with ID: {PromptId}", id);
            if (id != command.Id)
            {
                return BadRequest("ID mismatch");
            }

            try
            {
                await _mediator.Send(command);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error updating prompt with ID: {PromptId}", id);
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<ActionResult> Delete(Guid id)
        {
            _logger.LogInformation("DELETE request received for prompt with ID: {PromptId}", id);
            try
            {
                await _mediator.Send(new DeletePromptCommand { Id = id });
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error deleting prompt with ID: {PromptId}", id);
                return NotFound(ex.Message);
            }
        }
    }
}
