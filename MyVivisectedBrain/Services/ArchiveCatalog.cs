using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MyVivisectedBrain.Models;

namespace MyVivisectedBrain.Services;

public class ArchiveCatalog
{
    private readonly List<ArchiveEntry> _entries = new();

    public bool AddEntry(ArchiveEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        // Reject titles that are null, empty, or whitespace-only.
        if (string.IsNullOrWhiteSpace(entry.Title))
        {
            throw new ArgumentException("Entry title cannot be empty or whitespace.", nameof(entry.Title));
        }

        string normalizedTitle = NormalizeText(entry.Title);

        // Check whether an entry with the same title and category exists.
        bool alreadyExists = _entries.Any(existingEntry => 
            NormalizeText(existingEntry.Title).Equals(normalizedTitle, StringComparison.OrdinalIgnoreCase) 
                && existingEntry.Category == entry.Category);

        if (alreadyExists)
        {
            return false;
        }

        _entries.Add(entry);
        return true;
    }

    public IReadOnlyList<ArchiveEntry> GetEntriesByCategory(EntryCategory category)
    {
        return _entries
            .Where(entry => entry.Category == category)
            .ToList().AsReadOnly();
    }

    public IReadOnlyList<ArchiveEntry> GetAllEntries()
    {
        return _entries.AsReadOnly();
    }


    // Normalizes text before comparison by trimming surrounding 
    // whitespace and collapsing repeated spaces.
    private static string NormalizeText(string text)
    {
        return Regex.Replace(text.Trim(), @"\s+", " ");
    }

}