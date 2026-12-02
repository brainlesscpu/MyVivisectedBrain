using Xunit;
using VivisectedBrain.Models;
using VivisectedBrain.Services;

namespace VivisectedBrain.Tests;


public class ArchiveCatalogTests
{
    [Fact]
    public void AddEntry_ShouldStoreEntry()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry = new ArchiveEntry("Title", "Description",   EntryCategory.Cryptid);

        testCatalog.AddEntry(testEntry);

        Assert.Equal(EntryCategory.Cryptid, testCatalog.GetAllEntries()[0].Category);
        Assert.Same(testEntry, testCatalog.GetAllEntries()[0]);
    }

    [Fact]
    public void GetAllEntries_ShouldReturnAllEntries()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry1 = new ArchiveEntry("Title1", "Description1", EntryCategory.Cryptid);
        ArchiveEntry testEntry2 = new ArchiveEntry("Title2", "Description2", EntryCategory.VideoGame);

        testCatalog.AddEntry(testEntry1);
        testCatalog.AddEntry(testEntry2);

        var allEntries = testCatalog.GetAllEntries();

        Assert.Equal(2, allEntries.Count);
        Assert.Contains(testEntry1, allEntries);
        Assert.Contains(testEntry2, allEntries);
    }

    [Fact]
    public void GetEntriesByCategory_ShouldReturnCorrectEntries()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry1 = new ArchiveEntry("Title1", "Description1", EntryCategory.Cryptid);
        ArchiveEntry testEntry2 = new ArchiveEntry("Title2", "Description2", EntryCategory.VideoGame);
        ArchiveEntry testEntry3 = new ArchiveEntry("Title3", "Description3", EntryCategory.Cryptid);

        testCatalog.AddEntry(testEntry1);
        testCatalog.AddEntry(testEntry2);
        testCatalog.AddEntry(testEntry3);

        var cryptidEntries = testCatalog.GetEntriesByCategory(EntryCategory.Cryptid);

        Assert.Equal(2, cryptidEntries.Count);
        Assert.Contains(testEntry1, cryptidEntries);
        Assert.Contains(testEntry3, cryptidEntries);
        Assert.DoesNotContain(testEntry2, cryptidEntries);
    }

    [Fact]
    public void EmptyCatalog_ShouldReturnEmptyList()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        var allEntries = testCatalog.GetAllEntries();
        var cryptidEntries = testCatalog.GetEntriesByCategory(EntryCategory.Cryptid);
        
        Assert.Empty(allEntries);
        Assert.Empty(cryptidEntries);
    }

    [Fact]
    public void AddEntry_ShouldRejectExactDuplicates()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry1 = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid);
        ArchiveEntry testEntry2 = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid); // Duplicate

        bool firstAddResult = testCatalog.AddEntry(testEntry1);
        bool secondAddResult = testCatalog.AddEntry(testEntry2);

        var allEntries = testCatalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }

    [Fact]
    public void AddEntry_ShouldIgnoreTitleCapitalization()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry1 = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid);
        ArchiveEntry testEntry2 = new ArchiveEntry("title", "Description", EntryCategory.Cryptid); // Same title with different capitalization

        bool firstAddResult = testCatalog.AddEntry(testEntry1);
        bool secondAddResult = testCatalog.AddEntry(testEntry2);

        var allEntries = testCatalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }

    [Fact]
    public void AddEntry_ShouldIgnoreLeadingAndTrailingWhitespaceInTitle()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry1 = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid);
        ArchiveEntry testEntry2 = new ArchiveEntry(" Title ", "Description", EntryCategory.Cryptid); // Same title with whitespace

        bool firstAddResult = testCatalog.AddEntry(testEntry1);
        bool secondAddResult = testCatalog.AddEntry(testEntry2);

        var allEntries = testCatalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }

    [Fact]
    public void AddEntry_ShouldIgnoreInternalWhitespaceInTitle()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry1 = new ArchiveEntry("Title Name", "Description", EntryCategory.Cryptid);
        ArchiveEntry testEntry2 = new ArchiveEntry("Title   Name", "Description", EntryCategory.Cryptid); // Same title with internal whitespace

        bool firstAddResult = testCatalog.AddEntry(testEntry1);
        bool secondAddResult = testCatalog.AddEntry(testEntry2);

        var allEntries = testCatalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }    

    [Fact]
    public void AddEntry_ShouldRejectNullEntry()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        Assert.Throws<ArgumentNullException>(() => testCatalog.AddEntry(null!));
    }

    [Fact]
    public void AddEntry_ShouldRejectDuplicateTitleWithinSameCategory()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry1 = new ArchiveEntry("Title", "Description1", EntryCategory.Cryptid);
        ArchiveEntry testEntry2 = new ArchiveEntry("Title", "Description2", EntryCategory.Cryptid); // Same title and category but different description

        bool firstAddResult = testCatalog.AddEntry(testEntry1);
        bool secondAddResult = testCatalog.AddEntry(testEntry2);

        var allEntries = testCatalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }

    [Fact]
    public void AddEntry_ShouldAllowSameTitleWithDifferentCategory()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry1 = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid);
        ArchiveEntry testEntry2 = new ArchiveEntry("Title", "Description", EntryCategory.VideoGame); // Same title but different category

        bool firstAddResult = testCatalog.AddEntry(testEntry1);
        bool secondAddResult = testCatalog.AddEntry(testEntry2);

        var allEntries = testCatalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.True(secondAddResult);
        Assert.Equal(2, allEntries.Count);
    }

    [Fact]
    public void AddEntry_ShouldAllowSameCategoryWithDifferentTitle()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry1 = new ArchiveEntry("Title1", "Description", EntryCategory.Cryptid);
        ArchiveEntry testEntry2 = new ArchiveEntry("Title2", "Description", EntryCategory.Cryptid); // Different title but same category

        bool firstAddResult = testCatalog.AddEntry(testEntry1);
        bool secondAddResult = testCatalog.AddEntry(testEntry2);

        var allEntries = testCatalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.True(secondAddResult);
        Assert.Equal(2, allEntries.Count);
    }

    [Fact]
    public void AddEntry_ShouldRejectEmptyTitle()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry = new ArchiveEntry("", "Description", EntryCategory.Cryptid); // Empty title

        Assert.Throws<ArgumentException>(() => testCatalog.AddEntry(testEntry));
    }

    [Fact]
    public void AddEntry_ShouldRejectWhitespaceOnlyTitle()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry = new ArchiveEntry("   ", "Description", EntryCategory.Cryptid); // Whitespace-only title

        Assert.Throws<ArgumentException>(() => testCatalog.AddEntry(testEntry));
    }

    [Fact]
    public void AddEntry_ShouldIgnoreWhitespaceAndCapitalizationTogether()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry1 = new ArchiveEntry("Title Name", "Description", EntryCategory.Cryptid);
        ArchiveEntry testEntry2 = new ArchiveEntry(" title   name ", "Description", EntryCategory.Cryptid); // Same title with whitespace and different capitalization

        bool firstAddResult = testCatalog.AddEntry(testEntry1);
        bool secondAddResult = testCatalog.AddEntry(testEntry2);

        var allEntries = testCatalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }

    [Fact]
    public void GetAllEntries_ShouldNotAllowCollectionModification()
    {
        ArchiveCatalog testCatalog = new ArchiveCatalog();

        ArchiveEntry testEntry = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid);
        testCatalog.AddEntry(testEntry);

        var allEntries = testCatalog.GetAllEntries();

        var collection = Assert.IsAssignableFrom<IList<ArchiveEntry>>(allEntries);
        Assert.True(collection.IsReadOnly);
    }
}