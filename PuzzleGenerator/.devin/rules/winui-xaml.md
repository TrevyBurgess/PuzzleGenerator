---
description: "WinUI XAML authoring rules: accessibility, bindings, naming"
trigger: glob
globs: "**/*.xaml"
---

- Every interactive element must be accessible:
  - Icon-only buttons get `AutomationProperties.Name` and a `ToolTip`
  - Dynamically updating text gets `AutomationProperties.LiveSetting="Polite"`
  - Use `x:Name` (not `Name`) so elements are identifiable for tests and automation
- Prefer `{x:Bind}` compiled bindings; use `{Binding}` only when the data context is genuinely dynamic
- Use Fluent styles (`TitleTextBlockStyle`, `BodyStrongTextBlockStyle`, etc.) instead of hard-coded font sizes
- Keep layout in `Grid`/`StackPanel`; no absolute positioning
