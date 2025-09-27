using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoListAPI.DBContext;
using TodoListAPI.Model.Domain;
using TodoListAPI.Model.DTO;
using TodoListAPI.Repository;

namespace TodoListAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoListController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ITodoListRepo _repo;
        public TodoListController(AppDbContext db, ITodoListRepo repo)
        {
            _db = db;
            _repo = repo;
        }

        //get endpoint
        [HttpGet]
        public async Task<IActionResult> GetAllToDoList()
        {
            var todolist =  await _repo.GetListAsync();

            var clientDto = new List<GetToDoListDTO>();
            foreach (var todo in todolist)
            {
                clientDto.Add(new GetToDoListDTO()
                {
                    Id = todo.Id,
                    Date = todo.Date,
                    Task1 = todo.Task1,
                    Task2 = todo.Task2,
                    Task3 = todo.Task3,
                });
            }

            return Ok(clientDto);
        }

        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetSingleToDo([FromRoute] Guid id)
        {
            var checkTodo = await _repo.GetSingleListAsync(id);
            if (checkTodo == null)
            {
                return BadRequest();
            }
            var clientdto = new GetToDoListDTO()
            {
                Id = checkTodo.Id,
                Date = checkTodo.Date,
                Task1 = checkTodo.Task1,
                Task2 = checkTodo.Task2,
                Task3 = checkTodo.Task3
            };

            return Ok(clientdto);
        }

        [HttpPost]
        public async Task<IActionResult> CreateToDo([FromBody] CreateToDoDto item)
        {
            var ToDoModel = new TodoListDB()
            {
                Date = item.Date,
                Task1 = item.Task1,
                Task2 = item.Task2,
                Task3 = item.Task3
            };

                  await _repo.CreateTodoAsync(ToDoModel);

            var cliendto = new CreateToDoDto()
            {
                Id = ToDoModel.Id,
                Date = ToDoModel.Date,
                Task1 = ToDoModel.Task1,
                Task2 = ToDoModel.Task2,
                Task3 = ToDoModel.Task3
            };

            return CreatedAtAction(nameof(GetSingleToDo), new { id = cliendto.Id }, cliendto);
        }


        [HttpPut]
        [Route("{id:Guid}")]
        public async Task<IActionResult> UpdateList([FromRoute] Guid id, [FromBody] UpdateListDto item)
        {
            var updateModel = new TodoListDB()
            {
                Date = item.Date,
                Task1 = item.Task1,
                Task2 = item.Task2,
                Task3 = item.Task3
            };

            var findid =await _repo.UpdateListAsync(id, updateModel);
            if (findid == null)
            {
                return BadRequest();
            }

            var clientdto = new UpdateListDto()
            {
                Id = updateModel.Id,
                Date = updateModel.Date,
                Task1 = updateModel.Task1,
                Task2 = updateModel.Task2,
                Task3 = updateModel.Task3
            };

            return Ok(clientdto);
        }

        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> DeleteToDO([FromRoute] Guid id)
        {
            var Deleteitem = await _repo.DeleteToDoAsync(id);
            if (Deleteitem == null)
            {
                return BadRequest();
            }

            var clientdto = new GetToDoListDTO()
            {
                Id = Deleteitem.Id,
                Date = Deleteitem.Date,
                Task1 = Deleteitem.Task1,
                Task2 = Deleteitem.Task2,
                Task3 = Deleteitem.Task3

            };

            return Ok(clientdto);
        }


    }
}
