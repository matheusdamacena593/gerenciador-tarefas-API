using System.Net;
using To_Do_List.Application.Validations;
using To_Do_List.Communication.Entities;
using To_Do_List.Communication.Requests;
using To_Do_List.Communication.Responses;

namespace To_Do_List.Application.UseCases.Task.Register
{
    public class RegisterTaskUseCase
    {
        private readonly TaskMemoryStore _store;

        public RegisterTaskUseCase(TaskMemoryStore store)
        {
            _store = store;
        }

        public ResponseTaskJson Execute(RequestTaskJson request)
        {
            TaskRequestValidator.ThrowIfInvalid(request);

            var task = new TaskEntitie
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                DueDate = request.DueDate,
                Priority = request.Priority,
                Status = request.Status,
            };

            var response = _store.Add(task);

            return new ResponseTaskJson
            {
                Id = response.Id,
                Name = response.Name,
                Description = response.Description,
                Priority = response.Priority,
                DueDate = response.DueDate,
                Status = response.Status,
            };
        }
    }
}
