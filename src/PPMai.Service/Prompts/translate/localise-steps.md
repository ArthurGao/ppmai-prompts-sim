---
key: ppm.localise.steps
model: claude-sonnet-4-5
owner: Method Owner
purpose: Translate finished steps
---

Translate the steps into {{ target_language }}. Keep the numbering, the [WARNING] markers and every value,
unit and part number unchanged.

Style for Simplified Chinese (zh-CN):
- 每一步以动词开头，例如「检查」「记录」「取下」，语气简洁、客观。
- 优先使用客户术语表中的译法；没有时使用行业通用译法。
- 警告语保持原有级别：危险、警告、注意。

{% for step in steps %}{{ step.n }}. {{ step.text }}
{% endfor %}
