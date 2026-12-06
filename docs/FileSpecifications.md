# JLAZ Election Utility
## File Specifications

**Version:** 0.1.0  
**Last Updated:** December 5, 2026

## 1. General File Handling

- CSV files will use UTF-8 encoding and include column headers.
- Quoted values containing commas will be supported.
- Completely blank rows will be ignored.
- Original imported files will remain unchanged.
- Existing files will not be overwritten without confirmation.
- Column headers must be nonblank and unique, regardless of capitalization or surrounding whitespace.
- Nonblank records must contain the same number of fields as the header.
- Malformed CSV files must be rejected.
- Multiline quoted fields will be supported.
- Original source line numbers must be preserved when importing records.

## 2. Official Voter ID File

**Suggested filename:** `voter_ids.csv`

The file contains one authorized voter ID per row.
The file must contain exactly one named column and at least one nonblank voter ID. The column header name is not restricted.

Example:

```csv
code
A7M9KL2P4RST8X6Q
B3M6QR8T2LKP5Z9H
C8D4HJ7L2RST9N5Q
```

Ballot authorization is determined by the contents of this file, independently of the current voter ID generation settings.

## 3. Election Submissions File

The election submissions file is a CSV containing ballot submissions.

Example:

```csv
Timestamp,Voter ID:,To cast
12/2/2026 10:15:00,A7M9KL2P4RST8X6Q,Candidate A
12/2/2026 10:16:00,B3M6QR8T2LKP5Z9H,Candidate B
```

The application will read the column headers and allow the user to identify the columns containing:

- Voter ID.
- Election selection.

Timestamp columns and other unassigned columns are ignored.

The administrator must manually assign both columns before validation can proceed.

Each required field must be assigned to a different column. Additional columns will be ignored.

Validation cannot proceed without the required column assignments.

## 4. Detailed Election Audit

**Suggested filename:** `election_audit.csv`

The audit will contain all nonblank ballot submissions and their validation results.

Columns:

```csv
CSV Row,Voter ID,Selection,Status,Reasons
```

The audit is intended for election administrators and will contain the information necessary to investigate flagged submissions.

## 5. Membership Election Summary

**Suggested filename:** `election_summary.txt`

A human-readable report containing election statistics, candidate totals, percentages, and an alphabetically sorted list of validated voter IDs.

Individual voter IDs will not be associated with election selections.

Percentages will be displayed to two decimal places.