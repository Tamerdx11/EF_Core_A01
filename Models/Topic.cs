namespace EF_Core_A01.Models;

internal class Topic
{
    public int Id { get; set; } // Primary Key, not null,  identity(1, 1)
    public string? Name { get; set; } // Not null
}
