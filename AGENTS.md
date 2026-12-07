# Development conventions

Keep each class, struct and enum in its own file. Group related types by folder. Leave a blank line between methods and type declarations. Write simple auto-properties on one line and enum members on separate lines.

During review, check semantic conventions that the tools cannot infer. Name object dependencies after their concrete types. Name numbers, collections and objects of the same type by role. Include units such as elapsedSeconds. Extract repeated calculations into named locals when this improves readability.

Use semantic Rename Symbol when available. Check filenames and documentation separately. Write comments, XML documentation and project documentation in English. Mark deferred work, unsupported cases and open questions with comments starting with `// [todo]`.

Use CSharpier as the sole C# formatter. Record new enforceable rules in formatter or analyzer configuration. After C# changes run ./format.ps1, ./format.ps1 -Check, ./analyze.ps1 -Check and ./build.ps1 in order. Fix findings before committing. Commit each completed logical change separately with a short English message.

LiveSkillsMenu.csproj owns the plugin and assembly version. Change it only when preparing a release, including a prerelease.
