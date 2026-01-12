---
description: Build release versions of AutoAlphaChannel (C# and Python)
---
# Release Build Workflow

// turbo-all

1. Run the release build script:
```
.\release.bat
```

2. To bump version before building:
```
.\release.bat --bump patch   # 1.1.0 → 1.1.1
.\release.bat --bump minor   # 1.1.0 → 1.2.0
.\release.bat --bump major   # 1.1.0 → 2.0.0
```

3. Check the output in `release/` folder
