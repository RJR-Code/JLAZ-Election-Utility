# JLAZ Election Utility — Architecture

## Technology

C#, .NET 10, Windows Forms, Visual Studio Code, Git/GitHub. Distribute as a standalone Windows executable; no database or web server. Bundle CsvHelper 34.1.0 (NuGet).

## Project Structure

| Component | Responsibility |
|---|---|
| Forms | Controls, events, input and result display. |
| Models | Application data and settings. |
| Services | ID generation, CSV processing, ballot validation, calculations and reports. |

Keep processing independent of the interface; maintain automated tests separately. Use descriptive names and clear responsibilities.

## User Interface

Single window with two tabs. Default client size 1024 × 768; minimum window size 640 × 480. Use clearly labeled, grouped controls and scrollable containers.

### Generate Voter IDs

Settings, Generate button, generated ID preview and CSV export. Show positional selectors only when enabled, with a dynamic plain-English explanation.

### Validate Votes

File selection, eligible voter count, column dropdowns populated from CSV headers, Validate button, summary statistics and status. Results tabs: Vote Totals, Flagged Ballots and Validated IDs. Audit and summary export buttons.

## Processing and Storage

`CsvImporter` parses records and headers. `BallotValidator` processes official IDs, maps submissions, detects duplicates and validates ballots. Hash-based collections give expected linear ballot validation time for bounded ID lengths. Identical validation inputs and settings must produce consistent results.

Process election data in memory. Do not persist application preferences or election data between sessions. Save exports to user-selected locations. Handle malformed, invalid or inaccessible files without unexpected termination.
