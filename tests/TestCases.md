# JLAZ Election Utility — Phase 2.8.8 test cases

**FICTIONAL TEST DATA ONLY.** No actual voter IDs, names, ballots or election results. All candidates and submissions are fictional examples.

## Setup

Run `dotnet build` and `dotnet run --project src/JLAZ.ElectionUtility` from the repository root. Use `tests/fixtures/` for the input files. Unless specified, select `00_test_authorized_ids.csv`, set eligible voters to 10, and assign `Voter ID` and `Selection` manually. Ignore `Timestamp` (synthetic labels, not real timestamps). The application should show the results specified below; exports remain disabled until 2.9.

For tests with no flags, status is "Validation complete — no flagged ballots." For flagged results, status is provisional. Vote totals follow descending count, with ties in first validated appearance order. Percentages are rounded to two decimals, and no zero-vote selections appear.

## Expected summary results

| Submission fixture | Eligible | Authorized | Submissions | Validated | Flagged | Turnout | Status |
|---|---:|---:|---:|---:|---:|---:|---|
| `test_all_valid.csv` | 10 | 10 | 6 | 6 | 0 | 60.00% | No flags |
| `test_mixed_ballots.csv` | 10 | 10 | 13 | 9 | 4 | 90.00% | Provisional |
| `test_all_flagged.csv` | 10 | 10 | 7 | 0 | 7 | 0.00% | Provisional |
| `test_no_submissions.csv` | 10 | 10 | 0 | 0 | 0 | 0.00% | No flags |
| `test_full_turnout.csv` | 10 | 10 | 10 | 10 | 0 | 100.00% | No flags |
| `test_tied_results.csv` | 10 | 10 | 6 | 6 | 0 | 60.00% | No flags |
| `test_uneven_distribution.csv` | 10 | 10 | 7 | 7 | 0 | 70.00% | No flags |
| `test_ballot_stuffing.csv` | 10 | 10 | 60 | 10 | 50 | 100.00% | Provisional |
| `test_complex_fields.csv` | 10 | 10 | 9 | 5 | 4 | 50.00% | Provisional |
| `test_long_fields.csv` | 11 | 11 | 5 | 3 | 2 | 27.27% | Provisional |
| `test_reordered_columns.csv` | 10 | 10 | 10 | 10 | 0 | 100.00% | No flags |

## Detailed expected results

### `test_all_valid.csv`

| Selection (escaped line breaks) | Votes | Percentage |
|---|---:|---:|
| Wonder Woman | 3 | 50.00% |
| Batman | 2 | 33.33% |
| Superman | 1 | 16.67% |

Validated IDs: `ABC123`, `DEF456`, `GHI789`, `JKL012`, `MNO345`, `PQR678`

Flagged Ballots: empty.

### `test_mixed_ballots.csv`

| Selection (escaped line breaks) | Votes | Percentage |
|---|---:|---:|
| Wonder Woman | 5 | 55.56% |
| Batman | 2 | 22.22% |
| Superman | 2 | 22.22% |

Validated IDs: `ABC123`, `DEF456`, `GHI789`, `JKL012`, `MNO345`, `PQR678`, `STU901`, `VWX234`, `YZA567`

Flagged ballots in source order (`␠` denotes a literal space; `\r\n` denotes a line break):

| CSV row | Original voter ID | Original selection | Reasons |
|---:|---|---|---|
| 11 | `BCD890` | `Joker` | Duplicate voter ID |
| 12 | `bcd890` | `Joker` | Duplicate voter ID |
| 13 | `HAHAHA01` | `Joker` | Unauthorized voter ID |
| 14 | `TOTALLYLEGIT` | `Joker` | Unauthorized voter ID |

### `test_all_flagged.csv`

Vote Totals: empty.

Validated IDs: empty.

Flagged ballots in source order (`␠` denotes a literal space; `\r\n` denotes a line break):

| CSV row | Original voter ID | Original selection | Reasons |
|---:|---|---|---|
| 2 | `HAHAHA01` | `Joker` | Unauthorized voter ID; Duplicate voter ID |
| 3 | `␠hahAha01␠` | `Joker` | Unauthorized voter ID; Duplicate voter ID |
| 4 | *(empty)* | `Wonder␠Woman` | Missing voter ID |
| 5 | `ABC123` | *(empty)* | Missing election selection |
| 6 | `NOTTHEJOKER` | `␠` | Unauthorized voter ID; Missing election selection |
| 7 | `DEF456` | `Batman` | Duplicate voter ID |
| 8 | `def456` | `Joker` | Duplicate voter ID |

### `test_no_submissions.csv`

Vote Totals: empty.

Validated IDs: empty.

Flagged Ballots: empty.

### `test_full_turnout.csv`

| Selection (escaped line breaks) | Votes | Percentage |
|---|---:|---:|
| Wonder Woman | 5 | 50.00% |
| Batman | 3 | 30.00% |
| Superman | 2 | 20.00% |

Validated IDs: `ABC123`, `BCD890`, `DEF456`, `GHI789`, `JKL012`, `MNO345`, `PQR678`, `STU901`, `VWX234`, `YZA567`

Flagged Ballots: empty.

### `test_tied_results.csv`

| Selection (escaped line breaks) | Votes | Percentage |
|---|---:|---:|
| Superman | 2 | 33.33% |
| Batman | 2 | 33.33% |
| Wonder Woman | 2 | 33.33% |

Validated IDs: `ABC123`, `DEF456`, `GHI789`, `JKL012`, `MNO345`, `PQR678`

Flagged Ballots: empty.

### `test_uneven_distribution.csv`

| Selection (escaped line breaks) | Votes | Percentage |
|---|---:|---:|
| Wonder Woman | 4 | 57.14% |
| Batman | 2 | 28.57% |
| Superman | 1 | 14.29% |

Validated IDs: `ABC123`, `DEF456`, `GHI789`, `JKL012`, `MNO345`, `PQR678`, `STU901`

Flagged Ballots: empty.

### `test_ballot_stuffing.csv`

| Selection (escaped line breaks) | Votes | Percentage |
|---|---:|---:|
| Wonder Woman | 5 | 50.00% |
| Batman | 3 | 30.00% |
| Superman | 2 | 20.00% |

Validated IDs: `ABC123`, `BCD890`, `DEF456`, `GHI789`, `JKL012`, `MNO345`, `PQR678`, `STU901`, `VWX234`, `YZA567`

Flagged ballots in source order (`␠` denotes a literal space; `\r\n` denotes a line break):

| CSV row | Original voter ID | Original selection | Reasons |
|---:|---|---|---|
| 12 | `HAHAHA01` | `Joker` | Unauthorized voter ID; Duplicate voter ID |
| 13 | `WHYSOSERIOUS` | `Joker` | Unauthorized voter ID |
| 14 | `JOKE4U` | `Joker` | Unauthorized voter ID |
| 15 | `BAT2BAD` | `Joker` | Unauthorized voter ID |
| 16 | `CLOWN123` | `Joker` | Unauthorized voter ID |
| 17 | `GOTHAMLOL` | `Joker` | Unauthorized voter ID |
| 18 | `GRIN2WIN` | `Joker` | Unauthorized voter ID |
| 19 | `PUNCHLINE` | `Joker` | Unauthorized voter ID |
| 20 | `JEST4FUN` | `Joker` | Unauthorized voter ID |
| 21 | `HEHEHE42` | `Joker` | Unauthorized voter ID |
| 22 | `NOJOKING` | `Joker` | Unauthorized voter ID |
| 23 | `HARLEYNO` | `Joker` | Unauthorized voter ID |
| 24 | `BATSALOT` | `Joker` | Unauthorized voter ID |
| 25 | `GIGGLE99` | `Joker` | Unauthorized voter ID |
| 26 | `LAUGH2WIN` | `Joker` | Unauthorized voter ID |
| 27 | `NOTBRUCE` | `Joker` | Unauthorized voter ID |
| 28 | `TOTALLYLEGIT` | `Joker` | Unauthorized voter ID; Duplicate voter ID |
| 29 | `TRUSTME99` | `Joker` | Unauthorized voter ID |
| 30 | `REALVOTER` | `Joker` | Unauthorized voter ID |
| 31 | `NOTTHEJOKER` | `Joker` | Unauthorized voter ID |
| 32 | `ACEOFCHAOS` | `Joker` | Unauthorized voter ID |
| 33 | `SMILE4ME` | `Joker` | Unauthorized voter ID |
| 34 | `JOKESONYOU` | `Joker` | Unauthorized voter ID |
| 35 | `CLOWNCARD` | `Joker` | Unauthorized voter ID |
| 36 | `LAUGHINGSTOCK` | `Joker` | Unauthorized voter ID |
| 37 | `BATSMYFOE` | `Joker` | Unauthorized voter ID |
| 38 | `HAHA2U` | `Joker` | Unauthorized voter ID |
| 39 | `GRINAGAIN` | `Joker` | Unauthorized voter ID |
| 40 | `GAGORDER` | `Joker` | Unauthorized voter ID |
| 41 | `CIRCUSVOTE` | `Joker` | Unauthorized voter ID |
| 42 | `JESTINCASE` | `Joker` | Unauthorized voter ID |
| 43 | `COMICRELIEF` | `Joker` | Unauthorized voter ID |
| 44 | `HAHAHA42` | `Joker` | Unauthorized voter ID |
| 45 | `PUDDIN99` | `Joker` | Unauthorized voter ID |
| 46 | `JOKERWASNTME` | `Joker` | Unauthorized voter ID |
| 47 | `DEFINITELYNOTJOKER` | `Joker` | Unauthorized voter ID |
| 48 | `VOTE4CHAOS` | `Joker` | Unauthorized voter ID |
| 49 | `FUNNYBUSINESS` | `Joker` | Unauthorized voter ID |
| 50 | `WHONEEDSID` | `Joker` | Unauthorized voter ID |
| 51 | `NOBATMAN` | `Joker` | Unauthorized voter ID |
| 52 | `JESTERDAY` | `Joker` | Unauthorized voter ID |
| 53 | `CACKLE2026` | `Joker` | Unauthorized voter ID |
| 54 | `THATSAJOKE` | `Joker` | Unauthorized voter ID |
| 55 | `PRANKBALLOT` | `Joker` | Unauthorized voter ID |
| 56 | `SMILEYFACE` | `Joker` | Unauthorized voter ID |
| 57 | `WHOOPIECUSHION` | `Joker` | Unauthorized voter ID |
| 58 | `HAHAHA01` | `Joker` | Unauthorized voter ID; Duplicate voter ID |
| 59 | `␠hahAha01␠` | `Joker` | Unauthorized voter ID; Duplicate voter ID |
| 60 | `TOTALLYLEGIT` | `Joker` | Unauthorized voter ID; Duplicate voter ID |
| 61 | `totallylegit` | `Joker` | Unauthorized voter ID; Duplicate voter ID |

### `test_complex_fields.csv`

| Selection (escaped line breaks) | Votes | Percentage |
|---|---:|---:|
| Wonder Woman | 3 | 60.00% |
| Batman, "The Dark Knight" | 1 | 20.00% |
| Superman<br>(The Man of Steel) | 1 | 20.00% |

Validated IDs: `ABC123`, `bcd890`, `DEF456`, `ghi789`, `MNO345`

Flagged ballots in source order (`␠` denotes a literal space; `\r\n` denotes a line break):

| CSV row | Original voter ID | Original selection | Reasons |
|---:|---|---|---|
| 10 | `␠␠WHYSoSERIOUS␠␠` | `Joker` | Unauthorized voter ID; Duplicate voter ID |
| 11 | `␠whysoserious␠` | *(empty)* | Unauthorized voter ID; Duplicate voter ID; Missing election selection |
| 12 | *(empty)* | `Wonder␠Woman` | Missing voter ID |
| 13 | `PQR678` | `␠␠␠` | Missing election selection |

### `test_long_fields.csv`

Use `00_test_long_ids.csv` (11 authorized IDs) and 11 eligible voters. The long authorized ID is 64 characters.

| Selection (escaped line breaks) | Votes | Percentage |
|---|---:|---:|
| Wonder Woman | 2 | 66.67% |
| Batman — The Dark Knight of Gotham The Dark Knight of Gotham The Dark Knight of Gotham The Dark Knight of Gotham The Dark Knight of Gotham | 1 | 33.33% |

Validated IDs: `ABC123`, `DEF456`, `TESTABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789ABCDEFGHIJKLMNOPQRSTUVWX`

Flagged ballots in source order (`␠` denotes a literal space; `\r\n` denotes a line break):

| CSV row | Original voter ID | Original selection | Reasons |
|---:|---|---|---|
| 5 | `TOTALLYLEGITTOTALLYLEGITTOTALLYLEGITTOTALLYLEGITTOTALLYLEGIT` | `Joker` | Unauthorized voter ID; Duplicate voter ID |
| 6 | `TOTALLYLEGITTOTALLYLEGITTOTALLYLEGITTOTALLYLEGITTOTALLYLEGIT` | *(empty)* | Unauthorized voter ID; Duplicate voter ID; Missing election selection |

### `test_reordered_columns.csv`

Map columns by name, not by position; results match full turnout.

| Selection (escaped line breaks) | Votes | Percentage |
|---|---:|---:|
| Wonder Woman | 5 | 50.00% |
| Batman | 3 | 30.00% |
| Superman | 2 | 20.00% |

Validated IDs: `ABC123`, `BCD890`, `DEF456`, `GHI789`, `JKL012`, `MNO345`, `PQR678`, `STU901`, `VWX234`, `YZA567`

Flagged Ballots: empty.

## Rejection fixtures

- `00_test_duplicate_ids.csv`: 10 distinct normalized IDs, 12 rows of data; reject during validation. ABC123 occurs on physical lines 2 and 12; DEF456 on lines 3 and 13. Use `test_all_valid.csv` as submissions.
- `test_malformed_submissions.csv`: unterminated quoted field on physical line 3; reject, no election results.
- `test_wrong_field_count.csv`: physical line 3 has two fields instead of three; reject, no election results.

## Manual regression checklist (27 tests)

Mark each item only after checking the actual application. A result differing from the expected result is a failure to investigate, not a reason to change the expectation.

### Round 1 — Calculations

- [x] 1. All valid: `test_all_valid.csv`; compare summary, vote totals, IDs and status.
- [x] 2. Mixed: `test_mixed_ballots.csv`; compare every grid and summary.
- [x] 3. All flagged: `test_all_flagged.csv`; no validated votes or IDs, turnout 0.00%, provisional.
- [x] 4. No submissions: `test_no_submissions.csv`; all grids empty, no flags, 0.00% turnout.
- [x] 5. Full turnout: `test_full_turnout.csv`; 100.00%.
- [x] 6. Over 100%: same full-turnout fixture, eligible count 5; 200.00%, no flags. Restore 10 afterward.
- [x] 7. Ties: `test_tied_results.csv`; Superman, Batman, Wonder Woman in that order, two votes and 33.33% each. No tie is broken.
- [x] 8. Uneven: `test_uneven_distribution.csv`; compare ordering and rounded percentages.

### Round 2 — Data accuracy

- [x] 9. Multiple reasons: `test_all_flagged.csv` and `test_complex_fields.csv`; exact reasons in listed order.
- [x] 10. Blank rows: complex fixture; physical lines 3 and 8 ignored; later source rows must not shift.
- [x] 11. Multiline fields: complex fixture; Superman selection spans physical lines 5–6. Check displayed selection and flagged rows after it.
- [x] 12. Quoted comma and quotes: complex fixture; Batman, "The Dark Knight" preserved.
- [x] 13. Mixed case: complex fixture; `bcd890` and `ghi789` validate and sort ignoring case.
- [x] 14. Whitespace: complex fixture; valid IDs trimmed, original flagged ID and selection whitespace preserved. Use a debugger or inspect model values if spaces cannot be distinguished visually.
- [x] 15. Ballot Stuffing: `test_ballot_stuffing.csv`; 60 submissions, 50 flags, 10 valid, 100.00% turnout, no Joker row in Vote Totals. Check duplicate unauthorized reasons as well.

### Round 3 — Results lifecycle

Start each item with fresh displayed results from `test_mixed_ballots.csv` (10 eligible). Clear means all six summary fields return to dashes, all grids empty, no-election status and both export buttons disabled.

- [x] 16. Change eligible count; results clear. Restore and validate.
- [x] 17. Change voter ID mapping to Timestamp; results clear. Restore and validate.
- [x] 18. Change selection mapping to Timestamp; results clear. Restore and validate.
- [x] 19. Choose another authorized ID file (`00_test_long_ids.csv`); results clear. Restore and validate.
- [x] 20. Choose another submissions file (`test_reordered_columns.csv`); results clear and mappings reset. Map by name and validate; compare full turnout.
- [x] 21. Validate identical inputs twice; no duplicated grid entries or changed values/order.
- [x] 22. Validate after earlier success, then fail: make a disposable copy of `test_mixed_ballots.csv` OUTSIDE the repository, select it and validate successfully. Modify its body to have an unterminated quote without changing its header, then validate again. Results clear; error appears. Also try the rejection fixtures above. Do not modify tracked fixtures.
- [x] 23. Open and cancel each file browser; displayed results and selected paths remain unchanged.

### Round 4 — Interface

- [x] 24. Long reasons: `test_all_flagged.csv` or `test_complex_fields.csv`; every reason readable, including on narrow windows.
- [x] 25. Long IDs and selections: `00_test_long_ids.csv` + `test_long_fields.csv`, 11 eligible. Check all three grids for readable or accessible full values; note any truncation that blocks review.
- [x] 26. Resize with complex or long fixture results visible; scroll to all controls and grid contents.
- [x] 27. Attempt to edit cells in all three grids; no changes accepted.

## Fixture maintenance

Keep all fixtures fictional. Do not commit real election files or reports. The intentionally malformed fixtures must remain malformed. Preserve embedded line breaks and whitespace in the complex fixture. If testing external edits, work on disposable copies outside the repository. This checklist defines expectations; it does not certify that the Windows application has passed.

## Report Export Regression Testing

- [x] Complex CSV fields and original values preserved.
- [x] All flagged ballots handled correctly.
- [x] Elections with no submissions handled correctly.
- [x] Overwrite confirmation, cancellation, and input file protection.
- [x] Export failures handled without crashing.
- [x] Export buttons disabled when validation inputs change.

All six report export tests passed without requiring code changes.