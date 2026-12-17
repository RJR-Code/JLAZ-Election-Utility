# JLAZ Election Utility

A standalone Windows desktop application designed to assist with the administration of Justice League Arizona (JLAZ) elections.

## Download

Download the application from the [latest release](https://github.com/RJR-Code/JLAZ-Election-Utility/releases/latest).

The standalone Windows x64 executable does not require a separate .NET installation.

## Features

- Secure, randomized voter ID generation.
- Configurable voter ID requirements.
- CSV import and export.
- Voter ID validation.
- Duplicate ballot detection.
- Election results tabulation.
- Election audit reporting.
- Offline operation.

## Screenshots

Screenshots use demonstration election data.

### Generate Voter IDs

![Voter ID generation interface](docs/screenshots/generate-voter-ids.png)

### Validate Votes

![Election validation interface](docs/screenshots/validate-votes.png)

## Technologies

- C#
- .NET 10
- Windows Forms
- Git and GitHub
- Visual Studio Code

## Development

To build the application:

```powershell
dotnet build
```

To run the application:

```powershell
dotnet run --project src/JLAZ.ElectionUtility
```

To run the automated regression tests:

```powershell
dotnet test
```

## Privacy and Security

The application is designed to operate locally without requiring an internet connection.

Actual voter IDs, membership records, ballots, and election results must not be committed to this repository.

## Documentation

- [Software Requirements](docs/Requirements.md)
- [Application Architecture](docs/Architecture.md)
- [File Specifications](docs/FileSpecifications.md)
- [QuickStart Guide](docs/QuickStart.txt)
- [Third-Party Notices](docs/ThirdPartyNotices.txt)

## Version 1.0 Development Milestones

- [x] Project initialization and repository setup
- [x] Requirements, architecture, and file specifications
- [x] Windows Forms interface
- [x] Voter ID generation
- [x] CSV import and export
- [x] Ballot validation and column mapping
- [x] Election results and reporting
- [x] Application settings
- [x] Testing and quality assurance
- [x] Executable packaging and distribution