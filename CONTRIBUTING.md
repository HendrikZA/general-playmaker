# Contributing

Thanks for helping other PlayMaker developers. Please be kind, respect different experience levels and focus feedback on the work. This is a spare-time project, so replies may take a while.

## Report a bug or suggest an action

Search [GitHub Issues](https://github.com/HendrikZA/general-playmaker/issues) first. For a suggestion, describe what you’re trying to build and the event or value you need. For a bug, copy this list into an issue.

- **Versions** — Unity, PlayMaker, Input System, OpenXR and any relevant SDK
- **Environment** — editor or build, OS, runtime, controller and headset if used
- **Action** — pack, action name, hand, field values, FSM events and transitions
- **Steps** — the smallest sequence that reproduces the problem in a fresh project
- **Result** — what you expected, what happened and how often

A cropped screenshot or short error excerpt can help. Redact usernames, local paths, email addresses, account identifiers, tokens and licence details. Keep paid assets and private projects out of issues and attachments.

## Test your change

Use a fresh project with your licensed PlayMaker version. Import only the matching [PM1 Runtime](playmaker1-xr/Runtime/) or [PM2 Runtime](playmaker2-xr/Runtime/). Keep the other pack, legacy scripts and offline test doubles outside Unity.

Run the relevant offline suite from the repository root using the .NET 10 SDK.

```sh
dotnet run --project playmaker1-xr/Tests/Offline/PlayMaker1XR.CoreTests.csproj --configuration Release
dotnet run --project playmaker2-xr/Tests/Offline/PlayMakerXR.CoreTests.csproj --configuration Release
```

The suites use API doubles. When possible, check compilation, action discovery, saved FSM fields after reopening and Play Mode behavior in the matching editor. Follow the [PM1 checklist](playmaker1-xr/README.md#verification) or [PM2 checklist](playmaker2-xr/README.md#verification). State exactly what you ran and what remains untested. Separate synthetic input, simulated OpenXR and physical headset results.

## Open a pull request

Keep each [pull request](https://github.com/HendrikZA/general-playmaker/pulls) focused on one change. Link the issue, explain how to reproduce the fix, add relevant tests and update examples or field descriptions. Preserve existing licences, copyright notices and saved FSM compatibility. Flag breaking changes clearly.

Submit only code and documentation you have permission to share. Exclude PlayMaker and paid SDK files, plugin binaries, Unity project caches, generated builds, private logs, secrets and personal information.
