# AGENTS.md

## Project overview

FastClipboardNew — a Windows 10 clipboard manager with a resizable, vertically-oriented GUI. Built with **C# .NET WPF** (no web frontend).

## Language and communication

- **All communication with the user MUST be in Chinese.**
- Code identifiers, comments, and git messages may use English.

## Tech stack

- **Runtime**: .NET (Windows 10+)
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Language**: C#
- **ID style**: XAML for layout, C# code-behind for logic

## Development workflow

This project uses the **OpenSpec spec-driven workflow** (schema: `spec-driven`). All development flows through the `/opsx-*` commands:

| Command | Purpose |
|---------|---------|
| `/opsx-new <change-name>` | Scaffold a new change (kebab-case name) |
| `/opsx-propose <change-name>` | Create change + generate proposal.md, design.md, tasks.md in one step |
| `/opsx-apply [change-name]` | Implement tasks from an existing change |
| `/opsx-verify [change-name]` | Verify implementation matches artifacts before archiving |
| `/opsx-archive [change-name]` | Archive a completed change into `openspec/changes/archive/` |
| `/opsx-explore [topic]` | Explore mode — think and investigate, never implement |
| `/opsx-sync [change-name]` | Sync delta specs from a change to main specs |

## Directory layout

- `openspec/changes/<name>/` — active change artifacts (proposal.md, design.md, tasks.md, specs/)
- `openspec/changes/archive/` — archived completed changes
- `openspec/specs/<capability>/spec.md` — main (canonical) specs
- `openspec/config.yaml` — schema selection and optional project context
- `.opencode/commands/` — OpenCode command definitions for the OPSX workflow
