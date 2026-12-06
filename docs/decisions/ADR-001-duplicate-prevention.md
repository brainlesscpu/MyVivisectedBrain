ADR-001: DUPLICATE ARCHIVE ENTRY PREVENTION

# Status
Accepted

# Context
This project allows users to add entries to a centralized archive catalog.

Without duplicate prevention, users could accidentally add identical entries multiple times.

This could create inconsistencies when filtering, searching, or recommending related entries.

# Decision
An archive entry is considered a duplicate when an existing entry has the same normalized Title and Category, regardless of Description.

Duplicate validation will be handled by ArchiveCatalog rather than the user interface.

* Case sensitivity, leading/trailing whitespace is ignored.
* Internal whitespace is collapsed into a single space.

# Consequences
## Positive:
* Reduces accidental duplicate records.
* Centralizes validation logic.
* Keeps duplicate prevention consistent across the application.

## Considerations:
* The behavior of rejected entries must be established.

# Testing Requirements
Unit tests should verify:
* A unique entry can be added.
* An identical entry is rejected.
* Differences in category are handled correctly.
* Capitalization and whitespace follow the defined comparison rules.