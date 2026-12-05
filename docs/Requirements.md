# JLAZ Election Utility — Requirements

## Purpose

A standalone Windows desktop application to assist Justice League Arizona with anonymous elections by generating voter IDs, validating ballots, calculating results, and exporting reports.

## Voter ID Generation

Generate unique voter IDs using cryptographically secure randomness. The user can configure the following settings:

| Setting | Default |
|---|---|
| Number of IDs | 60 |
| ID length (min 3, max 64) | 16 characters |
| Permitted uppercase letters | A–Z |
| Permitted digits | 0–9 |
| Optional positional requirements (zero, one, or two) | None |

When two positional requirements are enabled, at least one must be satisfied. Both may be satisfied. Both requirements may reference the same character position.

IDs must be unique within the generated set. Reject invalid configurations before generating IDs, including configurations that cannot produce the requested number of unique IDs.

## Ballot Validation

Each validation session processes one election contest using an official voter ID CSV and an election submissions CSV. Column mapping and input formats are described in [File Specifications](FileSpecifications.md).

- Trim leading and trailing whitespace from voter IDs and compare them without regard to capitalization.
- Flag submissions with missing or unauthorized voter IDs. Authorization depends on the official ID list, not the current generation settings.
- Identify missing or invalid election selections.
- Identify and report duplicate IDs in the official ID list.
- Flag every submission associated with a voter ID used in multiple submissions.

Preserve candidate names and selections as submitted. Exclude flagged ballots from validated totals and present them for administrative review without automatically resolving disputes.

Flagged ballot details must include the source CSV row, voter ID, submitted election selection, and all reasons for flagging.

**Open decision:** How to identify invalid, nonblank election selections without an authoritative candidate list.

## Election Results

The administrator supplies the eligible voter count independently of the number of generated IDs. The eligible voter count must be between 1 and 10,000.

Display:

- Eligible voter count and authorized voter ID count.
- Total nonblank submissions, validated ballots, and flagged ballots.
- Validated voter turnout.
- Validated vote totals and percentages for each selection.
- An alphabetically sorted list of validated voter IDs.

Turnout = validated ballots / eligible voters × 100.

Vote percentage = votes for a selection / total validated votes × 100.

Do not calculate percentages when the denominator is zero or invalid. Display percentages to two decimal places. Mark results as provisional while flagged submissions remain unresolved.

## Exports

- Generated voter IDs (CSV).
- Detailed administrative election audit (CSV).
- Membership-facing election summary (TXT).

The membership summary must not associate individual voter IDs with election selections. See [File Specifications](FileSpecifications.md) for report contents and formats.

## Usability and Privacy

- Provide a straightforward interface with clear error messages.
- Retain application preferences between sessions, but do not automatically retain election data.
- Operate entirely offline without collecting or transmitting telemetry.
- Do not require voter names or other personally identifying information.

## Election Integrity

Each eligible voter is entitled to one vote per contest. Generating extra IDs does not authorize extra voters.

The application validates the supplied data but cannot independently verify who received or used a voter ID. Election administrators are responsible for distributing IDs appropriately, protecting election files, reviewing disputed submissions, and certifying results.
