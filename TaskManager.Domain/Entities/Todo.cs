using System;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Entities;

public class Todo
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime ExpirationDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public Status Status { get; set; }


}
