---
key: ppm.extract.warnings
model: claude-sonnet-4-5
owner: Quality Reviewer
purpose: Warnings, cautions and PPE
---

From the source below, list every warning, caution and item of personal protective equipment (PPE).

<source>
{{ source_document }}
</source>

For each one return: the step it belongs to, the level (DANGER, WARNING, CAUTION, NOTE), and the exact
wording of the source. Do not soften or reword a safety statement.

Map PPE to the customer's icon set when one is given:
{% for icon in ppe_icons %}- {{ icon.item }} → {{ icon.symbol }}
{% endfor %}
