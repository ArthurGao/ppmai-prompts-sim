---
key: ppm.image.hints
model: claude-sonnet-4-5
owner: AI Developer
purpose: What each step's picture should show
---

For each step below, describe the photo or diagram an author should place next to it so an operator can
follow the step without reading the text twice.

{% for step in steps %}{{ step.n }}. {{ step.text }}
{% endfor %}
Describe what is in frame, from which angle, and what to circle or point at. One sentence per step. Say "no picture" for steps where a photo would not help (for example, "Wait 5
minutes").
