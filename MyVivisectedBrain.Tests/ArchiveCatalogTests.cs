using Xunit;
using MyVivisectedBrain.Models;
using MyVivisectedBrain.Services;

namespace MyVivisectedBrain.Tests;

public class ArchiveCatalogTests
{
    [Fact]
    public void AddEntry_ShouldStoreEntry()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry testEntry = new ArchiveEntry("Title", "Description",   EntryCategory.Cryptid);

        catalog.AddEntry(testEntry);

        Assert.Equal(EntryCategory.Cryptid, catalog.GetAllEntries()[0].Category);
        Assert.Same(testEntry, catalog.GetAllEntries()[0]);
    }

    [Fact]
    public void GetAllEntries_ShouldReturnAllEntries()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry firstEntry = new ArchiveEntry("Title1", "Description1", EntryCategory.Cryptid);
        ArchiveEntry secondEntry = new ArchiveEntry("Title2", "Description2", EntryCategory.VideoGame);

        catalog.AddEntry(firstEntry);
        catalog.AddEntry(secondEntry);

        var allEntries = catalog.GetAllEntries();

        Assert.Equal(2, allEntries.Count);
        Assert.Contains(firstEntry, allEntries);
        Assert.Contains(secondEntry, allEntries);
    }

    [Fact]
    public void GetEntriesByCategory_ShouldReturnCorrectEntries()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry firstEntry = new ArchiveEntry("Title1", "Description1", EntryCategory.Cryptid);
        ArchiveEntry secondEntry = new ArchiveEntry("Title2", "Description2", EntryCategory.VideoGame);
        ArchiveEntry thirdEntry = new ArchiveEntry("Title3", "Description3", EntryCategory.Cryptid);

        catalog.AddEntry(firstEntry);
        catalog.AddEntry(secondEntry);
        catalog.AddEntry(thirdEntry);

        var cryptidEntries = catalog.GetEntriesByCategory(EntryCategory.Cryptid);

        Assert.Equal(2, cryptidEntries.Count);
        Assert.Contains(firstEntry, cryptidEntries);
        Assert.Contains(thirdEntry, cryptidEntries);
        Assert.DoesNotContain(secondEntry, cryptidEntries);
    }

    [Fact]
    public void EmptyCatalog_ShouldReturnEmptyList()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        var allEntries = catalog.GetAllEntries();
        var cryptidEntries = catalog.GetEntriesByCategory(EntryCategory.Cryptid);
        
        Assert.Empty(allEntries);
        Assert.Empty(cryptidEntries);
    }

    [Fact]
    public void AddEntry_ShouldRejectExactDuplicates()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry firstEntry = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid);
        ArchiveEntry secondEntry = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid);

        bool firstAddResult = catalog.AddEntry(firstEntry);
        bool secondAddResult = catalog.AddEntry(secondEntry);

        var allEntries = catalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }

    [Fact]
    public void AddEntry_ShouldIgnoreTitleCapitalization()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry firstEntry = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid);
        ArchiveEntry secondEntry = new ArchiveEntry("title", "Description", EntryCategory.Cryptid); 

        bool firstAddResult = catalog.AddEntry(firstEntry);
        bool secondAddResult = catalog.AddEntry(secondEntry);

        var allEntries = catalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }

    [Fact]
    public void AddEntry_ShouldIgnoreLeadingAndTrailingWhitespaceInTitle()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry firstEntry = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid);
        ArchiveEntry secondEntry = new ArchiveEntry(" Title ", "Description", EntryCategory.Cryptid);

        bool firstAddResult = catalog.AddEntry(firstEntry);
        bool secondAddResult = catalog.AddEntry(secondEntry);

        var allEntries = catalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }

    [Fact]
    public void AddEntry_ShouldIgnoreInternalWhitespaceInTitle()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry firstEntry = new ArchiveEntry("Title Name", "Description", EntryCategory.Cryptid);
        ArchiveEntry secondEntry = new ArchiveEntry("Title   Name", "Description", EntryCategory.Cryptid);

        bool firstAddResult = catalog.AddEntry(firstEntry);
        bool secondAddResult = catalog.AddEntry(secondEntry);

        var allEntries = catalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }    

    [Fact]
    public void AddEntry_ShouldRejectNullEntry()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        Assert.Throws<ArgumentNullException>(() => catalog.AddEntry(null!));
    }

    [Fact]
    public void AddEntry_ShouldRejectDuplicateTitleWithinSameCategory()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry firstEntry = new ArchiveEntry("Title", "Description1", EntryCategory.Cryptid);
        ArchiveEntry secondEntry = new ArchiveEntry("Title", "Description2", EntryCategory.Cryptid); 

        bool firstAddResult = catalog.AddEntry(firstEntry);
        bool secondAddResult = catalog.AddEntry(secondEntry);

        var allEntries = catalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }

    [Fact]
    public void AddEntry_ShouldAllowSameTitleWithDifferentCategory()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry firstEntry = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid);
        ArchiveEntry secondEntry = new ArchiveEntry("Title", "Description", EntryCategory.VideoGame);

        bool firstAddResult = catalog.AddEntry(firstEntry);
        bool secondAddResult = catalog.AddEntry(secondEntry);

        var allEntries = catalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.True(secondAddResult);
        Assert.Equal(2, allEntries.Count);
    }

    [Fact]
    public void AddEntry_ShouldAllowSameCategoryWithDifferentTitle()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry firstEntry = new ArchiveEntry("Title1", "Description", EntryCategory.Cryptid);
        ArchiveEntry secondEntry = new ArchiveEntry("Title2", "Description", EntryCategory.Cryptid); 

        bool firstAddResult = catalog.AddEntry(firstEntry);
        bool secondAddResult = catalog.AddEntry(secondEntry);

        var allEntries = catalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.True(secondAddResult);
        Assert.Equal(2, allEntries.Count);
    }

    [Fact]
    public void AddEntry_ShouldRejectEmptyTitle()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry testEntry = new ArchiveEntry("", "Description", EntryCategory.Cryptid);

        Assert.Throws<ArgumentException>(() => catalog.AddEntry(testEntry));
    }

    [Fact]
    public void AddEntry_ShouldRejectWhitespaceOnlyTitle()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry testEntry = new ArchiveEntry("   ", "Description", EntryCategory.Cryptid);

        Assert.Throws<ArgumentException>(() => catalog.AddEntry(testEntry));
    }

    [Fact]
    public void AddEntry_ShouldIgnoreWhitespaceAndCapitalizationTogether()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry firstEntry = new ArchiveEntry("Title Name", "Description", EntryCategory.Cryptid);
        ArchiveEntry secondEntry = new ArchiveEntry(" title   name ", "Description", EntryCategory.Cryptid);

        bool firstAddResult = catalog.AddEntry(firstEntry);
        bool secondAddResult = catalog.AddEntry(secondEntry);

        var allEntries = catalog.GetAllEntries();

        Assert.True(firstAddResult);
        Assert.False(secondAddResult);
        Assert.Single(allEntries);
    }

    [Fact]
    public void GetAllEntries_ShouldNotAllowCollectionModification()
    {
        ArchiveCatalog catalog = new ArchiveCatalog();

        ArchiveEntry testEntry = new ArchiveEntry("Title", "Description", EntryCategory.Cryptid);
        catalog.AddEntry(testEntry);

        var allEntries = catalog.GetAllEntries();

        var collection = Assert.IsAssignableFrom<IList<ArchiveEntry>>(allEntries);
        Assert.True(collection.IsReadOnly);
    }
}