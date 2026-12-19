# Development Log — Raven Simulator Dissertation

## AI Usage Tagging Convention
* `[AI: Scaffolding]` — session planning, Unity hierarchy/workflow outlines
* `[AI: Architecture]` — high-level system design trade-offs
* `[AI: Documentation]` — formatting Vision Canvas, Feature List, README, or dev log entries
* `[AI: Scoped Code Assist]` — targeted, method-level code generation reviewed and integrated by the researcher (exact scope specified in footnote)
* `[Code: 100% Human]` — zero source code AI-generated

---

## Session 1 — December 19, 2026: 250-Bird Boid Flock Prototype (WebGL)
**Tags:** `[AI: Scaffolding]` `[AI: Documentation]` `[AI: Scoped Code Assist: FlockManager.Update()]`  
**Engine:** Unity 6.7 LTS (`6000.7.1f1`) · **Target:** WebGL (Gzip + Decompression Fallback, ASTC)

### Prototype Question
*Can a player clearly read flock cohesion and individual state/stress at a 250-bird scale from a 3rd-person angled camera in WebGL?*

### What Was Built
* **Pipeline & Deployment:** Upgraded repository to Unity 6.7 LTS, configured WebGL Build Profile with Gzip + Decompression Fallback, and verified live browser playback on itch.io.
* **Scene Architecture (`FlockPrototype.unity`):** Built a modular hierarchy (`Environment` + `TerritoryBounds`, centralized `FlockManager`, `+Z`-facing `RavenPlaceholder` prefab with no `Rigidbody`, and angled 3rd-person `CameraRig`) designed to mirror the eventual Godot 4 production architecture.
* **Core Boid Simulation (`F01.1`):** Implemented a centralized CPU C# boid loop (`RavenAgent.cs` + `FlockManager.cs`) using `sqrMagnitude` neighbor checks and a soft spherical territory boundary.

### Baseline Tuning Parameters (`FlockManager`)
| Parameter | Value |
| :--- | :--- |
| `flockSize` | `250` |
| `spawnRadius` | `12` |
| `baseSpeed` / `speedVariation` | `6` / `0.2` |
| `rotationSpeed` | `4` |
| `neighborRadius` | `4` |
| `separationWeight` / `alignmentWeight` / `cohesionWeight` | `1.5` / `1.0` / `1.0` |
| `territoryRadius` / `boundaryWeight` | `25` / `2.0` |

### Benchmarks & Observations
* **Performance:** `[Insert Editor FPS / WebGL FPS]` at 250 active agents.
* **Debugging Notes:** Resolved an initial 990-unit vertical spawn offset caused by `Territory Center` being parented under a scaled `Ground Plane`, and fixed a local-variable shadowing bug on the `agents` array in `Start()`.
* **Next Step (Feb 2027 Polish Sprint):** Add per-bird `stress` visual feedback and Gather/Scatter flock calls via C# events prior to transitioning full production to Godot 4 (`EventBus`, `EcologicalDirector`, `MultiMeshInstance3D`).

### Code References & Academic Disclosures
* **Reference Architecture:** Adapted from Keijiro Takahashi’s [`keijiro/Boids`](https://github.com/keijiro/Boids) (MIT License) for pure-CPU WebGL compatibility.
* **AI Usage Disclosure:** ¹ *Gemini (`gemini-4-neon`) was used during this session for development workflow scaffolding, documentation formatting, and generating the `Update()` boid loop method in `FlockManager.cs` under a sprint time constraint, which was reviewed, debugged, and integrated by Robert Sieczkowski. All other code (`RavenAgent.cs`, `FlockManager.cs` fields, `Start()` spawning/initialization), Unity scene setup, and parameter tuning were authored independently by the researcher.*