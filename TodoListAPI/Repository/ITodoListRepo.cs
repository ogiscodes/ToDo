using System.Threading.Tasks;
using TodoListAPI.Model.Domain;
using TodoListAPI.Model.DTO;

namespace TodoListAPI.Repository
{
    public interface ITodoListRepo
    {
        Task<List<TodoListDB>> GetListAsync();

        Task<TodoListDB?> GetSingleListAsync(Guid id);

        Task<TodoListDB> CreateTodoAsync(TodoListDB item);

        Task<TodoListDB?> UpdateListAsync(Guid id, TodoListDB item);
        Task<TodoListDB?> DeleteToDoAsync(Guid id);


    }
}
