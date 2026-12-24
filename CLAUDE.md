@AGENTS.md

## Claude-specific instructions

**Always include the Claude co-author attribution** on commits where Claude has contributed:

```
Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>
```

(Adjust the model name if using a different Claude variant, e.g., `Claude Sonnet 5.5`, `Claude Haiku 5.5`, `Claude Fable 5.2`)

This applies to:
- Commits implementing features, fixes, or refactoring done by Claude
- Commits adding tests, documentation, or CI changes Claude wrote
- Any commit where Claude generated or significantly modified the code

Add this line at the end of the commit message (not in the subject line).

- If Claude was involved in making a change, it should attribute itself in the commit message (e.g. `Co-Authored-By: Claude Code <noreply@anthropic.com>`).