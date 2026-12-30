---
name: devlog
description: Draft or update a Repaired work-session entry in Docs/DevLog.md. Use after planning, implementation, review or workflow tooling work to document AI contributions, student decisions and verification evidence.
---

# Draft a Repaired Dev Log entry

Through HA04 apply the temporary workflow in AGENTS.md first. Each stream supplies its own session notes. Only the coordinator edits Docs/DevLog.md.

Follow `AGENTS.md` and `CLAUDE.md`.

1. **Identify the session.** Read `Docs/DevLog.md` and check its existing dates, session numbers and drafts. Reuse the current session number when continuing its draft. For a new session, use the next unused number and the session's date. Ask the student if the session is ambiguous.
2. **Gather the evidence.** Review the current session's prompts, decisions, relevant Git changes, results and verification. Record significant AI contributions, including changes to skills, hooks and project guidance. Separate completed work from proposals, rejected changes, failed attempts and blockers. Record student acceptance only when supported by the conversation. Mark missing details as unknown or ask the student.
3. **Draft the entry.** Follow the existing heading format with date, session number and title. Keep these fields in order: **Goal**, **Model**, **Key prompts**, **What the AI produced**, **Accepted**, **Changed (and why)**, **Rejected (and why)**, **How I verified it**, and **Time spent**. Summarize actual prompts or quote them accurately. If only the exact model label is unknown, record the known product and mark the label as unknown.
4. **Attribute verification.** Use **Agent verification and limitations** immediately before the personal fields when there is verification evidence or a limitation to record. Distinguish current agent checks, historical evidence and student-reported results. Leave **How I verified it** and **Time spent** as `[Student to complete.]`. Preserve any text the student already entered in those fields.
5. **Show or save the draft.** Show the complete proposed entry and wait for approval before writing it unless the student explicitly authorized drafting directly in `Docs/DevLog.md`. When authorized, append a new entry or update the existing draft for that session. Recheck the diff for duplicate session entries and changes outside the intended entry.

## Don't

- Invent prompts, decisions, model names, test results or time spent.
- Claim the student accepted something without evidence.
- Write personal verification on the student's behalf.
- Overwrite completed entries without student approval or duplicate a session entry.
- Modify unrelated files, commit or push.
