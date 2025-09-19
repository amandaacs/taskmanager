using Moq;
using TaskManager.Application.DTOs;
using TaskManager.Application.Interfaces;
using TaskManager.Application.UseCases;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Tests
{
    public class CreateTodoTests
    {
        [Fact]
        public async Task Create_Todo_When_Data_Is_Valid()
        {
            var mockRepo = new Mock<ITodoRepository>();
            var useCase = new CreateTodo(mockRepo.Object);

            var request = new CreateTodoRequest
            {
                Title = "Tarefa teste",
                Description = "Descrição teste",
                ExpirationDate = DateTime.Now.AddDays(1)
            };

            var result = await useCase.ExecuteAsync(request);

            Assert.Equal(request.Title, result.Title);
            Assert.Equal(Status.Pendente, result.Status);
            mockRepo.Verify(t => t.AddTodoAsync(It.IsAny<Todo>()), Times.Once);

        }

        [Fact]
        public async Task Throw_When_ExpirationDate_Has_Passed()
        {
            var mockRepo = new Mock<ITodoRepository>();
            var useCase = new CreateTodo(mockRepo.Object);

            var request = new CreateTodoRequest
            {
                Title = "Tarefa teste inválida",
                ExpirationDate = DateTime.Today.AddDays(-1)
            };

            await Assert.ThrowsAsync<ArgumentException>(() => useCase.ExecuteAsync(request));

            }
    }
}
