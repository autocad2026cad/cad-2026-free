# autocad-2026

Engineering drafting utilities, **AutoLISP** macros, and **.NET 10** DWG metadata helpers tailored for **AutoCAD 2026** workflows—covering Connected Support Files, Smart Blocks detection, Markup Import traces, and revision-cloud layer automation.

<p align="center">
 <img width="626" height="637" alt="images1" src="https://github.com/user-attachments/assets/c584799b-49a4-4406-ba37-e9930a7acb4f" />
<img width="596" height="335" alt="images2" src="https://github.com/user-attachments/assets/36403cfe-0c6d-4fee-92a0-09e8dc1c28cc" />


## Included Drafting Modules

- **Smart Block Scanner (`src/SmartBlockScanner.cs`)** — audits repeating 2D geometry signatures before batch block conversion.
- **DWG Header Inspector (`src/DwgInspector.cs`)** — verifies AC1032 format tags, layer tables, and external reference paths.
- **Revision Cloud Macro (`lisp/revcloud_layer.lsp`)** — configures `REVCLOUDLAYER` and `REVCLOUDSCALEMODE` relative to `DIMSCALE`.
- **Project Support Notes (`docs/connected_support.md`)** — checklist for shared plot styles, fonts, and hatch directories.

<p align="center">
<img width="552" height="362" alt="images3" src="https://github.com/user-attachments/assets/afbbee9e-5fe3-4390-b919-d42b81d8d7fc" />
<img width="1920" height="1080" alt="images4" src="https://github.com/user-attachments/assets/b3183142-6427-4d4f-89c9-1b80559e4a5e" />


## Quick Start (.NET 10 CLI)

```bash
dotnet build AutoCadTools.csproj -c Release
dotnet run --project AutoCadTools.csproj -- ./samples/floorplan.dwg
```

<p align="center">
<img width="686" height="386" alt="images5" src="https://github.com/user-attachments/assets/68716e4d-4f4e-4ec6-859d-cb26e08034e5" />

<img width="678" height="452" alt="images6" src="https://github.com/user-attachments/assets/c65ecfa8-f998-4419-987a-a9347fabc75b" />
<img width="739" height="415" alt="images7" src="https://github.com/user-attachments/assets/afae602d-a2c3-4f48-9b6b-fed09ada6e49" />
<img width="577" height="532" alt="images8" src="https://github.com/user-attachments/assets/eab9f7a8-50ef-442f-ac4f-a0a0b9f8f391" />
