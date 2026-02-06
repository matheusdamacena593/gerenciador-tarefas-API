using System.Threading.Tasks;
using To_Do_List.Communication.Entities;
using To_Do_List.Communication.Requests;
using To_Do_List.Communication.Responses;

namespace To_Do_List.Application.UseCases.Task.GetAll
{
    public class GetAllTasksUseCase
    {
        private readonly TaskMemoryStore _store;

        public GetAllTasksUseCase(TaskMemoryStore store)
        {
            _store = store;
        }

        public ResponseAllTasksJson Execute()
        {
            var tasks = _store.GetAll();

            var response = new ResponseAllTasksJson
            {
                Tasks = new List<ResponseTaskJson>()
            };

            foreach (var item in tasks)
            {
                response.Tasks.Add(new ResponseTaskJson
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    Priority = item.Priority,
                    DueDate = item.DueDate,
                    Status = item.Status,
                });

            }

            return response;
        }
    }
}
