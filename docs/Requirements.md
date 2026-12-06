# JLAZ Election Utility — Requirements

## Purpose

Offline Windows application for anonymous Justice League Arizona elections.

## Voter ID Generation

Generate unique IDs using cryptographically secure randomness.

| Setting | Default |
|---|---|
| Number of IDs (1–10,000) | 60 |
| ID length (3–64) | 16 |
| Permitted uppercase letters | A–Z |
| Permitted digits | 0–9 |
| Positional requirements (zero, one, or two) | None |

Two positional requirements use inclusive OR and may reference the same position. Reject invalid or impossible configurations before generation.

## Ballot Validation

Process one contest at a time using the official ID and submission files.

Compare voter IDs case-insensitively after trimming surrounding whitespace. Reject duplicate official IDs and identify their source rows. Stop validation if either file is invalid.

Flag every applicable ballot issue:

- Missing or unauthorized voter ID.
- Repeated voter ID (flag every associated submission).
- Missing or whitespace-only election selection.

Trust the multiple-choice submission platform: accept any nonblank selection as submitted. No candidate list is required.

Count valid ballots, exclude flagged ballots, and present all flagging reasons for administrative review. Never resolve disputes automatically.

## Election Results

The administrator supplies the eligible voter count, independently of generated IDs.

Display:

- Eligible voters, authorized IDs, total nonblank submissions, validated and flagged ballots.
- Turnout = validated ballots / eligible voters × 100.
- Votes per selection with validated votes; percentage = selection votes / total validated votes × 100.
- Alphabetically sorted validated IDs and flagged ballot details (source row, voter ID, selection, reasons).

Display percentages to two decimal places; omit calculations with zero or invalid denominators. Mark results provisional while flags remain unresolved. Clear results and disable exports when validation inputs change or validation begins again.

## Usability and Privacy

- Provide a straightforward interface and clear error messages.
- Retain preferences, not election data, between sessions.
- Operate offline without collecting or transmitting telemetry. Do not require voter names or other personally identifying information.

## Election Integrity

One vote per eligible voter per contest; extra generated IDs do not authorize extra voters. The application cannot verify who received or used an ID. Administrators distribute IDs, protect files, resolve disputes and certify results.
