# ppmai-prompts-sim

**Simulated data.** These prompts are invented for a demo of
[lite-prompt](https://github.com/ArthurGao/lite-prompt), a read-only viewer for the prompts kept in a git
repository. They imitate what a product like Desertfire's PPMai might keep (turning existing documentation into
Process Picture Map drafts for regulated industries), based only on public information. They are **not**
Desertfire's prompts and contain nothing from Desertfire's systems. Authors are roles, not people.

The history (Sep-Dec 2026) is scripted to show what lite-prompt does: versions per change on `main`, a merged
pull request as one version, a rename, release tags, a variable renamed, a whitespace-only change, Chinese edits,
a model upgrade and a rollback.

Prompt files live in `src/PPMai.Service/Prompts/`; `.lite-prompt.toml` tells lite-prompt where to look. Some
prompts are still written as strings in code — `src/PPMai.Service/Services/*.cs` (a raw-string constant, a
`StringBuilder`, a verbatim string, a `const` and a raw interpolated string in `Prompts/PromptTemplates.cs`, a
Semantic Kernel `ChatHistory`, a `string.Format` template) and the Word add-in's `src/ppm-addin/` (a template literal) — next to strings
that are not prompts (SQL, an HTML e-mail, log messages), so lite-prompt's code scan has something to find.
