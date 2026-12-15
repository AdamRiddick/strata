# Data model — User authentication

## Identity user

The Identity module owns one PostgreSQL row for each established Strata user and their external identity association.

| Field | Representation | Invariant |
| --- | --- | --- |
| `user_id` | PostgreSQL `uuid` | Primary key, generated once by Strata and immutable |
| `issuer` | Non-null text with deterministic case-sensitive comparison | Exact verified API token issuer |
| `subject` | Non-null text with deterministic case-sensitive comparison | Exact verified subject scoped to the issuer, validated against the selected profile |

The ordered pair `(issuer, subject)` is unique. Compare exact strings without case folding, URL normalisation or trimming. Validate usable identifiers before persistence. Email, passwords, token bodies, provider sessions and organisation grants are outside this row.

## Resolution and recovery

1. After credential and API permission checks, look up the verified pair on the writer. An existing row resolves its GUID as an existing association.
2. For an absent pair, attempt an insert at READ COMMITTED using a parameterised statement scoped to the pair's unique constraint. Return the GUID as a newly created association after durability is established.
3. On a pair conflict, perform a separate read on the writer at READ COMMITTED and return the winning GUID as an existing association. A separate statement sees the committed winner. Other failures propagate without executing the protected operation.
4. A failure before commit leaves no partial row. A valid retry after recovery inserts the row if absent or resolves the committed winner. Concurrent eligible calls resolve the same GUID. No provisioning success is reported until resolution is durable.

The first migration adds the table and its constraints. Rolling a binary back retains the table and rows. Provider or resource identity remapping and user deletion are outside this design.
