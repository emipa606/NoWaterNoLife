# GitHub Copilot Instructions for No Water, No Life (Continued)

## Mod Overview and Purpose

No Water, No Life (Continued) is a RimWorld mod that adds a "Need Water" requirement for pawns. This mod should not be applied to existing saved games, as it is best to start with a new game. The mod provides various means to get and transport water, such as wells, pumps, water pipes, faucets, water cleaners, and more.

## Key Features and Systems

- **Need Water Requirement**: Pawns now have a "Need Water" requirement that must be met for them to remain healthy.
- **Water Sources**: Pawns can obtain water from various sources, including wells, pumps, water pipes, faucets, water cleaners, and more.
- **Water Transport**: Players can transport water using caravans and other means.
- **Alerts**: The mod includes alerts for dehydration of colonists and animals.

## Coding Patterns and Conventions

- **C# Files**: The mod's C# files are located in the `Source` folder. Each file contains a class that defines a specific aspect of the mod, such as a building or an alert.
- **XML Files**: The mod's XML files are located in the `Defs` folder. Each file contains definitions for various aspects of the mod, such as concepts, need definitions, and damage definitions.
- **Harmony Patching**: The mod uses the Harmony library to patch existing RimWorld code. This allows the mod to modify the behavior of existing classes and methods without altering the original RimWorld code.

## XML Integration

The mod uses XML files to define various aspects of the mod, such as concepts, need definitions, and damage definitions. These XML files are located in the `Defs` folder. Each file contains a set of XML elements that define a specific aspect of the mod.

## Harmony Patching

The mod uses the Harmony library to patch existing RimWorld code. This allows the mod to modify the behavior of existing classes and methods without altering the original RimWorld code. The mod includes several Harmony patches, such as patches for the `Building_GroundWaterPump` class and the `Alert_DehydrationColonists` class.

## Suggestions for Copilot

- **C# Files**: Copilot can suggest code for new classes and methods that define specific aspects of the mod, such as a new building or an alert.
- **XML Files**: Copilot can suggest XML elements for new aspects of the mod, such as new need definitions or damage definitions.
- **Harmony Patching**: Copilot can suggest code for new Harmony patches that modify the behavior of existing classes and methods.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

