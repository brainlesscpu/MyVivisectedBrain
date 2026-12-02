using System;
using System.Collections.Generic;
using System.Linq;
using VivisectedBrain.Models;

namespace VivisectedBrain.Services;

public class ArchiveCatalog{

    private readonly List<ArchiveEntry> _entries = new ();

    public bool AddEntry(ArchiveEntry entry)
    {
        if (entry == null)
        {
            throw new ArgumentNullException(nameof(entry), "Entry cannot be null.");
        }

        var normalizedNewTitle = NormalizeText(entry.Title);
        var normalizedNewDescription = NormalizeText(entry.Description);

        foreach (var existingEntry in _entries)
        {
            if(NormalizeText(existingEntry.Title).Equals(normalizedNewTitle, StringComparison.OrdinalIgnoreCase) && 
                existingEntry.Category == entry.Category)
            {
                return false; // Entry already exists, do not add it again
            }
        }
        _entries.Add(entry);
        return true; // Entry added successfully
    }

    private static string NormalizeText(string text)
    {
        if (text == null)
        {
            return null;
        }

        // Remove leading and trailing whitespace
        string normalized = text.Trim();

        // Replace multiple internal whitespace characters with a single space
        normalized = System.Text.RegularExpressions.Regex.Replace(normalized, @"\s+", " ");

        return normalized;
    }

    public List<ArchiveEntry> GetAllEntries()
    {
        return _entries;
    }

    public IReadOnlyList<ArchiveEntry> GetEntriesByCategory(EntryCategory category)
    {
        return _entries
            .Where(entry => entry.Category == category)
            .ToList();
    }

}