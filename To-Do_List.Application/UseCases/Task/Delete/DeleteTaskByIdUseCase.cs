using To_Do_List.Communication.Responses;

namespace To_Do_List.Application.UseCases.Task.Delete
{
    public class DeleteTaskByIdUseCase
    {

        private readonly TaskMemoryStore _store;

        public DeleteTaskByIdUseCase(TaskMemoryStore store)
        {
            _store = store;
        }

        public bool Execute(Guid id)
        {
            return _store.Remove(id);
        }
    }
}
