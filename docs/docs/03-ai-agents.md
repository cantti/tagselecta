# AI agents

Ask an AI agent to inspect and update your audio metadata in plain language. The optional TagSelecta skill works with Agent Skills-compatible assistants such as OpenCode, Claude Code, and Codex, using the CLI rather than controlling the TUI.

First [install TagSelecta](02-install.md), using a version with `inspect --json` and `--dry-run` support. Then install the skill:

```sh
npx skills add cantti/tagselecta --skill tagselecta -g
```

The skill installer requires Node.js and lets you choose your agents. TagSelecta must be available on PATH.

## Try it

Ask your agent:

> Clean up the artist and title tags in /music/reggae. Use Discogs to check uncertain credits. Leave other tags and artwork unchanged, and show me the proposed changes before saving.

The skill guides the agent to **inspect, preview, ask for approval, save, and verify**. It uses JSON output to read tags and compare the proposed before/after values.

Skill instructions ask for approval, but CLI actions save immediately unless `--dry-run` is used. Start with a copied album and review the proposed changes carefully.

See [Inspect metadata](05-cli/04-inspect.md) and [Preview changes](05-cli/05-dry-run.md) for the underlying commands, or read the [skill itself](https://github.com/cantti/tagselecta/blob/main/skills/tagselecta/SKILL.md).
