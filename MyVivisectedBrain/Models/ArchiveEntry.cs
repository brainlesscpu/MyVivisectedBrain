using System;

namespace MyVivisectedBrain.Models;

public class ArchiveEntry
{
    public int Id { get; private set; }

    public string Title { get; }

    public string Description { get; set; } = string.Empty;

    public EntryCategory Category { get; }

    public DateTime DateAdded { get; } = DateTime.UtcNow;

    public ArchiveEntry(string title, string description, EntryCategory category)
    {
        Title = title;
        Description = description;
        Category = category;
    }

}