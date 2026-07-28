# Agent Tooling and Skill Inventory

## Expected Toolchain

| Tool | Intended use | Session rule |
| --- | --- | --- |
| Unity MCP | Editor state, safe Unity mutations, tests, scene validation, builds | Verify and select the active instance before work |
| Aura for Unity | Canvas/visual inspection and supported generation | Verify the Aura connection and inspect results |
| Ludo AI plugin | Asset discovery/generation inside Unity | Plugin files exist; callable MCP availability must be checked |
| Blender MCP | Authored 3D assets and export preparation | Confirm Blender is open and connected before planning asset work |
| Local shell | Source inspection, static checks, Git status, Player-log scans | Preserve unrelated worktree changes |

Tool availability is not persistent evidence. Re-check it at the start of each
session. Asset-generation prompts and Blender work must follow
`Docs/Design/ArtDirection.md`: stylized low-poly 3D, readable isometric
silhouettes, and no voxel treatment.

## Repo-Local Skills

| Skill | Path | Use |
| --- | --- | --- |
| Geyser Gardens Unity Workflow | `Skills/geyser-gardens-unity-workflow/` | Implement, test, validate, build, and document project changes |
| Geyser Gardens Depth Design | `Skills/geyser-gardens-depth-design/` | Convert broad depth feedback into connected, testable gameplay work |

These skills are versioned with the project. Future agents should read them by
path even when their client does not auto-discover repository-local skills.

## Vendored Downloaded Skills

Exact local snapshots used during prototype work are stored under
`Skills/vendor/`:

| Snapshot | Local source | Recorded provenance |
| --- | --- | --- |
| `blender-superskill` | `C:\Users\aidan\.codex\skills\blender-superskill` | User-specified `powerhouse90/Blender-Superskill`, `skills/blender-superskill` |
| `unity-developer` | `C:\Users\aidan\.codex\skills\unity-developer` | `sickn33/antigravity-awesome-skills`, commit `96945e4a4c2cca600087c4ad74766df89536b944` |
| `unity-mcp-skill` | `C:\Users\aidan\.codex\skills\unity-mcp-skill` | Local Unity MCP synchronized snapshot; marker preserved |

The earlier MCP Market game-design installer did not leave a separately
identifiable skill directory in the current Codex or Claude skill stores. It is
therefore not claimed as vendored. The available Unity Developer snapshot is
preserved, and the new project-specific depth-design skill captures the durable
design process used here.

Vendoring is for reproducibility, not automatic activation. Preserve upstream
metadata and licenses when updating a snapshot. Do not silently merge upstream
changes into the project-specific skills.

The installed Unity MCP snapshot references `references/probuilder-guide.md` and
`references/resources-reference.md`, but neither file exists in the installed
source or current Unity package cache. The archive intentionally preserves that
source state. Use live Unity MCP schemas/resources instead of inventing the
missing reference contents.

## Validation Commands

Fast static gate:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File `
    .\Skills\geyser-gardens-unity-workflow\scripts\check_project.ps1
```

Unity compilation, test execution, scene validation, builds, and Game-view
inspection still run through the connected Unity tooling. Start from
`Docs/Progress/CurrentState.md` for the current baseline and follow its links to
the exact dated validation report for the milestone being changed.
