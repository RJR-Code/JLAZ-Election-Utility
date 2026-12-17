# JLAZ Election Utility — Architecture

## Technology

C#, .NET 10, Windows Forms, Visual Studio Code, Git/GitHub. Use CsvHelper for CSV processing. Distribute as a self-contained, single-file Windows x64 executable; no database or web server.

## Project Structure

| Component | Responsibility |
|---|---|
| JLAZ.ElectionUtility | Windows Forms interface and user interactions. |
| JLAZ.ElectionUtility.Core | Models, ID generation, CSV processing, ballot validation, calculations and exports. |
| JLAZ.ElectionUtility.Tests | Automated regression testing using MSTest. |
| UI-Smoke | Automated interface testing using FlaUI. |

The Windows Forms project references Core. Testing components are maintained separately and are not production dependencies.

## User Interface

Single window with two tabs. Default client size 1024 × 960; minimum window size 640 × 480. Use font-based scaling, clearly labeled and grouped controls, and scrollable containers.

### Generate Voter IDs

Settings, Generate button, generated ID preview and CSV export. Show positional selectors only when enabled, with a dynamic plain-English explanation.

### Validate Votes

File selection, eligible voter count, column dropdowns populated from CSV headers, Validate button, summary statistics and status. Results tabs: Vote Totals, Flagged Ballots and Validated IDs. Audit and summary export buttons.

## Processing and Storage

`ElectionProcessor` coordinates CSV import, ballot validation and election calculations. Hash-based collections give expected linear ballot validation time for bounded ID lengths. Identical validation inputs and settings must produce consistent results.

Process election data in memory. Do not persist application preferences or election data between sessions. Save exports to user-selected locations. Handle malformed, invalid or inaccessible files without unexpected termination.
