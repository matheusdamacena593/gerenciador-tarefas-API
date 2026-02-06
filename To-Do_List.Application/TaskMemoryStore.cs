using System.Collections.Concurrent;
using To_Do_List.Communication.Entities;

namespace To_Do_List.Application
{
    public class TaskMemoryStore
    {
        private readonly ConcurrentDictionary<Guid, TaskEntitie> _tasks = new();

        public IReadOnlyCollection<TaskEntitie> GetAll()
            => _tasks.Values.ToList();

        public TaskEntitie Add(TaskEntitie task)
        {
            if (task.Id == Guid.Empty)
                task.Id = Guid.NewGuid();

            _tasks[task.Id] = task;
            return task;
        }

        public bool Update(TaskEntitie updated)
        {
            if (!_tasks.ContainsKey(updated.Id))
                return false;

            _tasks[updated.Id] = updated;
            return true;
        }

        public bool Remove(Guid id)
            => _tasks.TryRemove(id, out _);

        public TaskEntitie Get (Guid id) => _tasks[id];
    }
}
