# Secret scan - release candidate 1.0.0-rc1

Scope: `Assets/`, `Packages/`, `ProjectSettings/` and `README.md` in the tagged source. Build output,
`Library/`, `Temp/` and `Logs/` are not versioned and were not scanned.

Patterns: `api_key`, `apikey`, `client_secret`, `access_token`, `password`, private key blocks,
`aws_access`, `firebase`, `mongodb+srv`, `sk-...` style keys, `ghp_...` style tokens.

## Result: two matches, both prose

| File | Line | Match | Verdict |
|---|---|---|---|
| `ProjectSettings/ProjectSettings.asset` | 865 | `metroCertificatePassword:` | an empty Windows Store stub field; no value |
| `Assets/Editor/Week13Checks.cs` | 344 | the list of patterns the save checks scan for | the scan's own pattern list |

## Other checks

- No keystore, `.jks`, `.p12` or `.pem` file is versioned; the Android build signs with Unity's debug
  keystore, which is not in the repository.
- No `.apk` or `.aab` is versioned; `Builds/` is ignored.
- The game makes no network call: the save suite's L14 check reports `networkingOrServiceReferences=0`
  over the game scripts, and the Android manifest requests no internet permission.
- The only credential-shaped thing on the machine is Unity's own licence token in the editor log,
  which is outside the project and was never copied into it.
