using System;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class Todo
{

    public Todo() { }

    public Todo(string title, DateTime expirationDate, string? description = null) {
        if (string.IsNullOrEmpty(title))
            throw new ArgumentException("o título não pode estar nulo ou vazio", nameof(title));

        if (expirationDate < DateTime.Now)
            throw new ArgumentException("a data de expiração não pode estar no passado", nameof(expirationDate));

        Title = title;
        ExpirationDate = expirationDate;
        Description = description;
        Status = Status.Pendente;
    }

    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime ExpirationDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public Status Status { get; set; }


}
