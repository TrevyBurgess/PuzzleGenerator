---
description: "WinUI XAML authoring rules: accessibility, bindings, naming"
trigger: glob
globs: "**/*.xaml"
---

# General

- Use WinUI 3 for desktop applications
- Use XAML for UI design
- Use C# for business logic
- Use MVVM pattern
- Always create a ViewModel class for each View.
- Always create a Model class for each View.
- Every interactive element must be accessible:
  - Icon-only buttons get `AutomationProperties.Name` and a `ToolTip`
  - Dynamically updating text gets `AutomationProperties.LiveSetting="Polite"`
  - Use `x:Name` (not `Name`) so elements are identifiable for tests and automation
- Prefer `{x:Bind}` compiled bindings; use `{Binding}` only when the data context is genuinely dynamic
- Use Fluent styles (`TitleTextBlockStyle`, `BodyStrongTextBlockStyle`, etc.) instead of hard-coded font sizes
- Keep layout in `Grid`/`StackPanel`; no absolute positioning

# Project Design

- Use Lists for collections
- Use ObservableCollection for dynamic collections
- Follow Microsoft's official documentation for best practices
- Follow Microsoft code quality guidelines
- Address all messages, warnings and errors

# Project Structure

- Place all controls in the Controls folder
- Place all views in the Views folder
- Place all view models in the ViewModels folder
- Place all models in the Models folder
- Place all services in the Services folder
- Place all utilities in the Utilities folder