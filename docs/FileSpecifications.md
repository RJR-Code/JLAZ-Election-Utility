# JLAZ Election Utility — File Specifications

## General File Handling

- UTF-8 CSV with nonblank, unique headers (ignore case and surrounding whitespace).
- Support quoted commas and multiline fields; reject malformed CSV and inconsistent field counts in nonblank records.
- Ignore completely blank records; preserve source line numbers and original mapped ballot values.
- Leave imported files unchanged; confirm before overwriting exports.

## Official Voter ID File

Suggested filename: `voter_ids.csv` (also the generated ID export format).

Exactly one named column, any header name, at least one nonblank ID. One authorized ID per row. Authorization is independent of current generation settings.

```csv
code
A7M9KL2P4RST8X6Q
B3M6QR8T2LKP5Z9H
C8D4HJ7L2RST9N5Q
```

## Election Submissions File

```csv
Timestamp,Voter ID:,To cast
12/2/2026 10:15:00,A7M9KL2P4RST8X6Q,Candidate A
12/2/2026 10:16:00,B3M6QR8T2LKP5Z9H,Candidate B
```

Manually assign two distinct columns: voter ID and election selection. Ignore all other columns, including timestamps. Require both assignments before validation. Recheck headers at validation; if changed, require reloading and reassignment.

## Detailed Election Audit

Suggested filename: `election_audit.csv`.

Administrative report of every nonblank submission and its validation result.

```csv
CSV Row,Voter ID,Selection,Status,Reasons
```

## Membership Election Summary

Suggested filename: `election_summary.txt`.

Human-readable election statistics, selection totals, percentages and alphabetically sorted validated IDs. Never associate individual voter IDs with election selections in this report.
