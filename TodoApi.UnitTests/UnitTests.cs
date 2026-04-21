using System.Net;
using System.Net.Http.Json;
using TodoApi.Models;

namespace TodoApi.UnitTests
{
    public class UnitTests
    {
        [Fact]
        public async Task GetTodos()
        {
            await using var application = new TodoApplication();

            var client = application.CreateClient();
            client.DefaultRequestHeaders.Add("CanAccess", "true");
            var todos = await client.GetFromJsonAsync<List<TodoItem>>("api/todoitems");

            Assert.Empty(todos);
        }

        [Fact]
        public async Task PostTodos()
        {
            await using var application = new TodoApplication();

            var client = application.CreateClient();
            client.DefaultRequestHeaders.Add("CanAccess", "true");
            var response = await client.PostAsJsonAsync("api/todoitems", new TodoItem { Name = "I want to do this thing tomorrow" });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var todos = await client.GetFromJsonAsync<List<TodoItem>>("api/todoitems");

            Assert.Single(todos);
            Assert.Equal("I want to do this thing tomorrow", todos[0].Name);
            Assert.False(todos[0].IsComplete);
        }
    }
}