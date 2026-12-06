MY VIVISECTED BRAIN - TESTING STRATEGY

# 1. Overview
This project uses automated unit testing to verify application logic and ensure that individual components behave as expected.

# 2. Testing Framework
Framework: xUnit
Language: C#
Test Project: MyVivisectedBrain.Tests

# 3. Testing Approach
Tests follow the Arrange-Act-Assert (AAA) pattern.

## Arrange
Create the necessary objects and establish the initial conditions.

## Act
Execute the method or operation being tested.

## Assert
Verify that the result matches the expected behavior.

# 4. ArchiveCatalog Tests
Current test coverage includes:

* Entry Management
## AddEntry_ShouldStoreEntry - Verifies that an entry is successfully stored.

## GetAllEntries_ShouldReturnAllEntries - Verifies that all stored entries are returned.

## GetEntriesByCategory_ShouldReturnCorrectEntries - Verifies that only entries matching the requested category are returned.

## EmptyCatalog_ShouldReturnEmptyList - Verifies that an empty catalog returns empty collections.

* Duplicate Prevention
## AddEntry_ShouldRejectExactDuplicates - Verifies that duplicate entries are rejected.

## AddEntry_ShouldIgnoreTitleCapitalization - Verifies case-insensitive title comparison.

## AddEntry_ShouldIgnoreLeadingAndTrailingWhitespaceInTitle - Verifies that surrounding whitespace is ignored.

## AddEntry_ShouldIgnoreInternalWhitespaceInTitle - Verifies that repeated internal whitespace is normalized.

## AddEntry_ShouldRejectDuplicateTitleWithinSameCategory - Verifies that matching titles and categories are considered duplicates regardless of description.

## AddEntry_ShouldAllowSameTitleWithDifferentCategory - Verifies that identical titles are permitted across different categories.

## AddEntry_ShouldAllowSameCategoryWithDifferentTitle - Verifies that different titles are permitted within the same category.

## AddEntry_ShouldIgnoreWhitespaceAndCapitalizationTogether - Verifies combined whitespace and capitalization normalization.

* Input Validation
## AddEntry_ShouldRejectNullEntry - Verifies that null entries are rejected.

## AddEntry_ShouldRejectEmptyTitle - Verifies that empty titles are rejected.

## AddEntry_ShouldRejectWhitespaceOnlyTitle - Verifies that whitespace-only titles are rejected.

* Collection Encapsulation
## GetAllEntries_ShouldNotAllowCollectionModification - Verifies that callers cannot modify the returned collection.

# 5. Planned Tests
* Verify that category-filtered collections cannot be modified.
* Verify that entry identity properties cannot be changed in ways that invalidate duplicate prevention.
* Add model tests for constructor initialization and validation.
* Add tests for future catalog operations as they are implemented.

# 6. Running Tests
Execute the complete test suite using:

dotnet test MyVivisectedBrain.Tests

# 7. Testing Philosophy
Application logic should be tested independently of the user interface.

Tests should follow the Arrange-Act-Assert pattern and verify both expected behavior and relevant edge cases.

Test names and descriptions should clearly communicate the behavior being verified.