---
key: ppm.title.scope
model: claude-sonnet-4-5
owner: Method Owner
purpose: Title, scope and roles block
---

Read the source and write the header block of a PPM:

- Title: what the procedure achieves, at most 8 words.
- Scope: the equipment or area it applies to, in one sentence.
- Roles: who performs it and who signs it off.

<source>
{{ source_document }}
</source>

Use the customer's document number format: {{ doc_number_format }}.
