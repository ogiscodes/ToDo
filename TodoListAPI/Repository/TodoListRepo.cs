using Microsoft.EntityFrameworkCore;
using TodoListAPI.DBContext;
using TodoListAPI.Model.Domain;
using TodoListAPI.Model.DTO;

namespace TodoListAPI.Repository
{
    public class TodoListRepo : ITodoListRepo
    {
        private readonly AppDbContext _db;
        public TodoListRepo(AppDbContext db )
        {
                _db = db;
        }

        public async Task<TodoListDB> CreateTodoAsync(TodoListDB item)
        {
            await _db.ToDoLists.AddAsync(item);
            await _db.SaveChangesAsync();
            return item;

        }

       

        public async  Task<List<TodoListDB>>  GetListAsync()
        {
            return await _db.ToDoLists.ToListAsync();
        }
       

        public async  Task<TodoListDB> GetSingleListAsync(Guid id)
        {
            var findTodo = await _db.ToDoLists.FindAsync(id);
            if(findTodo == null)
            {
                return null;
            }

            return findTodo;
        }

        public async Task<TodoListDB?> UpdateListAsync(Guid id, TodoListDB item)
        {
            var find = await _db.ToDoLists.FindAsync(id);
            if (find == null)
            {
                return null;
            }
            find.Date = item.Date;
            find.Task1 = item.Task1;
            find.Task2 = item.Task2;
            find.Task3 = item.Task3;

            await _db.SaveChangesAsync();
            return find;

        }

        public async Task<TodoListDB?> DeleteToDoAsync(Guid id)
        {
            var searchitem = await _db.ToDoLists.FindAsync(id);
            if(searchitem == null)
            {
                return  null;
            }
            _db.ToDoLists.Remove(searchitem);
            await _db.SaveChangesAsync();

            return searchitem;
        }



    }
}
