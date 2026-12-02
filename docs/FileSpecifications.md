
# JLAZ Election Utility

A standalone Windows desktop application for administering Justice League Arizona (JLAZ) elections. It generates secure voter IDs, validates ballots, detects duplicate submissions, and produces election results and reports.

Built with C#, .NET 10, and Windows Forms. The application is designed to operate offline.

## Development

From the repository root, build and run the application using the .NET 10 SDK:

```powershell
dotnet build
dotnet run --project src/JLAZ.ElectionUtility
```

## Documentation

- [Software Requirements](docs/Requirements.md)
- [Application Architecture](docs/Architecture.md)
- [File Specifications](docs/FileSpecifications.md)

## Development Roadmap

- [x] Project initialization and repository setup
- [x] Requirements, architecture, and file specifications
- [ ] Windows Forms interface
- [ ] Voter ID generation
- [ ] CSV import and export
- [ ] Ballot validation and column mapping
- [ ] Election results and reporting
- [ ] Application settings
- [ ] Testing
- [ ] Executable packaging and distribution

## Privacy and Security

Never commit actual voter IDs, membership records, ballots, or election results to this repository. Use fictional election data for development and testing.
