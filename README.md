# ChessBoard — TL;DR (tips & tricks)

Quick summary
- Root cause: field initializers dereferenced nullable `firstSelection`/`secondSelection` (accessing `.Value`) before those values existed, causing `InvalidOperationException`.
- Immediate fixes: remove/avoid field initializers that access nullable state; compute values only after validating presence.
- Design fixes: make selection state instance-level (not `static`) and pass explicit inputs into validation helpers to keep methods DRY and null-safe.

Concrete, minimal guidance
- Replace `static ((int x,int y) pos, ChessPiece? piece)? firstSelection` with an instance field: `private ((int x,int y) pos, ChessPiece? piece)? firstSelection;`
- Never access `.Value` without checking:
  - Prefer pattern matching to check-and-extract in one step:
    - `if (firstSelection is ((int sx, int sy) startPos, ChessPiece startPiece)) { /* use startPos, startPiece */ }`
  - Or use `if (firstSelection.HasValue) { var s = firstSelection.Value; ... }`
- For nullable reference types (e.g., `ChessPiece?`), use `!= null` or pattern matching:
  - `if (startPiece != null) { var name = startPiece.Name; }`

Why avoid `static` for UI/game state
- `static` is shared across all component instances and users:
  - Blazor Server: shared across all circuits/users — unsafe for per-user game state.
  - Blazor WASM: shared across components in the same app instance; still leaks state.
- `static` survives hot reload/navigation and makes bugs intermittent and hard to reproduce.
- Use instance fields or a DI state service (scoped/singleton intentionally) when sharing is deliberate.

Keep methods pure and single-responsibility
- Pass inputs into helpers instead of reading globals. Example:
  - `bool IsValidMove(string pieceName, (int x,int y) start, (int x,int y) end, ChessPiece startPiece, ChessPiece? endPiece)`
- This avoids duplicate extraction logic and prevents accidental null dereferences.

Path & direction checks
- Compute `GetPath` using explicit `start`/`end` and steps for bishops/rooks; iterate and test every square for blockers.
- Use `TryGetValue` or `board.ContainsKey` consistently to avoid double lookups.

Small examples

if (firstSelection.HasValue)
{
    var sel = firstSelection.Value; // safe
    // use sel.pos and sel.piece
}

if (firstSelection != null)
{
    var sel = firstSelection.Value;
}
Both are the same semantically for Nullable<T>. HasValue makes intent clearer.


Pattern-matching guard (safe extract): 
if (firstSelection is ((int sx, int sy) startPos, ChessPiece startPiece)) { // startPos and startPiece are non-null and safe to use }

Null-conditional read (compact, yields nullable)
string? name = firstSelection?.piece?.Name // safe, name can be null
Use when you want a safe nullable result and will handle null later.

When to prefer which
•	Use HasValue or != null when you only need to know presence.
•	Use pattern matching when you want to both assert presence and extract the non-null value in a single, safe step (best for your Move/validation flow).
•	Use null-conditional when you want a compact expression that yields a nullable result.