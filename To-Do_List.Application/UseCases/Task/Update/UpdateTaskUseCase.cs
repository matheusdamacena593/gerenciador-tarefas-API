using To_Do_List.Application.Validations;
using To_Do_List.Communication.Entities;
using To_Do_List.Communication.Requests;
using To_Do_List.Communication.Responses;

namespace To_Do_List.Application.UseCases.Task.Update
{
    public class UpdateTaskUseCase
    {
        private readonly TaskMemoryStore _store;

        public UpdateTaskUseCase(TaskMemoryStore store)
        {
            _store = store;
        }

        public bool Execute(Guid id, RequestTaskJson request)
        {
            TaskRequestValidator.ThrowIfInvalid(request);

            var task = new TaskEntitie
            {
                Id = id,
                Name = request.Name,
                Description = request.Description,
                DueDate = request.DueDate,
                Priority = request.Priority,
                Status = request.Status,
            };

            return _store.Update(task);
        }
    }
}
