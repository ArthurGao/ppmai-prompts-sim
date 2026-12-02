---
key: ppm.draft.steps
model: claude-sonnet-5-5
owner: Method Owner
purpose: First draft of the steps of a PPM
---

Convert the procedure below into numbered steps for a Process Picture Map.

<source>
{{ source_document }}
</source>

Write one action per step, as short as the action allows, and start every step with an imperative verb ("Remove", "Check", "Record").
Keep the order of the source. Do not merge two actions into one step.
If a step names a tool, a setting or a reading, keep it exactly as written in the source.
Mark any step that needs a warning with [WARNING] and leave the warning text to the warnings pass.

Return JSON: {"title": string, "steps": [{"n": number, "text": string, "warning": boolean,
"picture": string}]}.

For every step, add "picture": a short hint of what the photo for this step should show (see
ppm.image.hints). Leave it empty when no picture would help.
