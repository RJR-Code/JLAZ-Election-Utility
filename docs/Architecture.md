# JLAZ Election Utility — Architecture

## Technology

C#, .NET 10, and Windows Forms. Development uses Visual Studio Code and Git/GitHub. The application will be distributable as a standalone Windows executable, with no database or web server required.

CsvHelper (version 34.1.0) is used for CSV processing. The dependency is managed through NuGet and will be bundled with the distributed application.

## Project Structure

| Component | Responsibility                                                                                                       |
| --------- | -------------------------------------------------------------------------------------------------------------------- |
| Forms     | Windows Forms controls, event handlers, user input, and result display.                                              |
| Models    | Voter IDs, ballot submissions, validation results, election results, and settings.                                   |
| Services  | ID generation, CSV processing, ballot validation, election calculations, report generation, and settings management. |

Keep election processing independent of the interface so it can be tested separately. Maintain automated tests separately from application source code. Use descriptive class and method names with clear responsibilities. Identical validation inputs and settings must produce consistent results.

## User Interface

A single main window contains two tabs. Group controls logically and label them clearly. The default client size is 1024 × 768, with a minimum window size of 640 × 480. Scrollable containers maintain access to controls when the window is resized.

### Generate Voter IDs

- Number of IDs, ID length, permitted letters, and permitted digits.
- Optional positional requirements dropdown (None, One, or Two).
  - Display position and character selectors only as needed.
  - Display a dynamic plain-English explanation beneath the selectors.
- Generate button and generated ID preview.
- CSV export button.

Generation defaults and positional logic are defined in [Requirements](Requirements.md).

### Validate Votes

- Official voter ID file selection.
- Election submissions file selection.
- Column assignment dropdowns populated from the election submissions CSV headers.
- Require two distinct column assignments before enabling validation.
- Eligible voter count.
- Validate button.
- Election summary statistics and validation status.
- Three election results tabs:
  - Vote Totals: election selections, vote counts, and percentages.
  - Flagged Ballots: source CSV row, voter ID, submitted selection, and reasons for flagging.
  - Validated IDs: alphabetically sorted validated voter IDs.
- Administrative audit CSV and membership summary TXT export buttons.

## Data Management

Process election data in memory. Store preferences locally and save exports to user-selected locations. Handle malformed, invalid, or inaccessible files without unexpected termination.

See [File Specifications](FileSpecifications.md) for file formats and handling rules.
