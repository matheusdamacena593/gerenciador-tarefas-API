using To_Do_List.Communication.Responses;

namespace To_Do_List.Application.UseCases.Task.GetById
{
    public class GetTaskByIdUseCase
    {
        private readonly TaskMemoryStore _store;

        public GetTaskByIdUseCase(TaskMemoryStore store)
        {
            _store = store;
        }

        public ResponseTaskJson Execute(Guid id)
        {
            var task = _store.Get(id);

            var response = new ResponseTaskJson
            {
                Id = task.Id,
                Name = task.Name,
                Description = task.Description,
                Priority = task.Priority,
                DueDate = task.DueDate,
                Status = task.Status,
            };

            return response;
        }
    }
}
