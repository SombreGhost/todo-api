using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TodoApi.Models;

namespace TodoApi.Services
{
    public class TodoService
    {
        private readonly IMongoCollection<TodoItem> _todos;

        public TodoService(IOptions<MongoDbSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _todos = database.GetCollection<TodoItem>(settings.Value.CollectionName);
        }

        // GET tous les todos
        public async Task<List<TodoItem>> GetAllAsync() =>
            await _todos.Find(_ => true).ToListAsync();

        // GET un todo par ID
        public async Task<TodoItem?> GetByIdAsync(string id) =>
            await _todos.Find(t => t.Id == id).FirstOrDefaultAsync();

        // POST créer un nouveau todo
        public async Task<TodoItem> CreateAsync(TodoItem todo)
        {
            await _todos.InsertOneAsync(todo);
            return todo;
        }

        // PUT modifier un todo existant
        public async Task UpdateAsync(string id, TodoItem updatedTodo) =>
            await _todos.ReplaceOneAsync(t => t.Id == id, updatedTodo);

        // DELETE supprimer un todo
        public async Task DeleteAsync(string id) =>
            await _todos.DeleteOneAsync(t => t.Id == id);
    }
}
