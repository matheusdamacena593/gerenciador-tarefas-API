using Microsoft.AspNetCore.Mvc;
using To_Do_List.Application.UseCases.Task.Delete;
using To_Do_List.Application.UseCases.Task.GetAll;
using To_Do_List.Application.UseCases.Task.GetById;
using To_Do_List.Application.UseCases.Task.Register;
using To_Do_List.Application.UseCases.Task.Update;
using To_Do_List.Communication.Requests;
using To_Do_List.Communication.Responses;

namespace To_Do_List.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly RegisterTaskUseCase _registerTaskUseCase;
        private readonly UpdateTaskUseCase _updateTaskUseCase;
        private readonly GetAllTasksUseCase _getAllTaskUseCase;
        private readonly GetTaskByIdUseCase _getTaskByIdUseCase;
        private readonly DeleteTaskByIdUseCase _deleteTaskByIdUseCase;

        public TaskController(
            RegisterTaskUseCase registerTaskUseCase,
            UpdateTaskUseCase updateTaskUseCase,
            GetAllTasksUseCase getAllTaskUseCase,
            GetTaskByIdUseCase getTaskByIdUseCase,
            DeleteTaskByIdUseCase deleteTaskByIdUseCase)
        {
            _registerTaskUseCase = registerTaskUseCase;
            _updateTaskUseCase = updateTaskUseCase;
            _getAllTaskUseCase = getAllTaskUseCase;
            _getTaskByIdUseCase = getTaskByIdUseCase;
            _deleteTaskByIdUseCase = deleteTaskByIdUseCase;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
        public IActionResult Register([FromBody] RequestTaskJson request)
        {
            try
            {
                var response = _registerTaskUseCase.Execute(request);

                if (response == null)
                {
                    BadRequest(new ResponseErrorsJson
                    {
                        Errors = new List<string> { "Não foi possivel cadastrar tarefa." }
                    });
                }

                return Created(string.Empty, response);
            }
            catch (To_Do_List.Application.Exceptions.ValidationException ex)
            {
                return BadRequest(new ResponseErrorsJson
                {
                    Errors = ex.Errors
                });
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
        public IActionResult Update([FromRoute] Guid id, [FromBody] RequestTaskJson request)
        {
            try
            {
                var updated = _updateTaskUseCase.Execute(id, request);

                if (!updated)
                {
                    return NotFound(new ResponseErrorsJson
                    {
                        Errors = new List<string> { "Tarefa não encontrada." }
                    });
                }

                return NoContent();
            }
            catch (To_Do_List.Application.Exceptions.ValidationException ex)
            {
                return BadRequest(new ResponseErrorsJson
                {
                    Errors = ex.Errors
                });
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(ResponseAllTasksJson), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult GetAll()
        {
            var response = _getAllTaskUseCase.Execute();

            if (response.Tasks.Any())
                return Ok(response);

            return NoContent();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
        public IActionResult Get(Guid id)
        {
            var response = _getTaskByIdUseCase.Execute(id);

            if (response != null)
                return Ok(response);

            return NotFound(new ResponseErrorsJson
            {
                Errors = new List<string> { "Tarefa não encontrada." }
            });
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorsJson), StatusCodes.Status404NotFound)]
        public IActionResult Delete(Guid id)
        {
            var response = _deleteTaskByIdUseCase.Execute(id);

            if (!response)
            {
                NotFound(new ResponseErrorsJson
                {
                    Errors = new List<string> { "Tarefa não encontrada." }
                });
            }

            return NoContent();
        }
    }
}
