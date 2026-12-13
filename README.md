# Junior Dev

[Notion](https://app.notion.com/p/GRUPPO-8-Pre-Production-Document-3fca27d9820e808f8964d8a0d99945d4?source=copy_link)

## Synopsis

First-person educational VR application, for headset and desktop, designed for students and beginner developers. The user plays as an intern tasked with fixing broken video games: using their hands and a diagnostic tablet, they directly manipulate game engine parameters across three consecutive lessons — collisions (*Super Mario 64*), game audio (*Minecraft*), and combat systems (*Zelda*).

## Pre-Production

- [A0](https://app.notion.com/p/3fca27d9820e802ab723c95b259985e6)

## External Assets

### Super Mario 64

| Asset | Source |
|---|---|
| Peach Castle 1F (Super Mario 64 DS) | [The Models Resource](https://models.spriters-resource.com/ds_dsi/supermario64ds/asset/305605/) |
| Doors (Super Mario 64) | [The Models Resource](https://models.spriters-resource.com/nintendo_64/supermario64/asset/467375/) |
| Door (Super Mario 64 DS) | [The Models Resource](https://models.spriters-resource.com/ds_dsi/supermario64ds/asset/574091/) |
| Castle Door - Star | [Nostalgia64](https://www.nostalgia64.com/assets/super-mario-64/models/castle-door-star/) |
| Castle Door - 1 Star | [Nostalgia64](https://www.nostalgia64.com/assets/super-mario-64/models/castle-door-1-star/) |
| Castle Door - 3 Star | [Nostalgia64](https://www.nostalgia64.com/assets/super-mario-64/models/castle-door-3-star/) |
| Star Door | [Nostalgia64](https://www.nostalgia64.com/assets/super-mario-64/models/star-door/) |
| Key Door | [Nostalgia64](https://www.nostalgia64.com/assets/super-mario-64/models/key-door/) |
| Wooden Door | [Nostalgia64](https://www.nostalgia64.com/assets/super-mario-64/models/wooden-door/) |
| Brick Pillar | [Nostalgia64](https://www.nostalgia64.com/assets/super-mario-64/models/brick-pillar/) |
| 2D Objects & Effects (Super Mario 64) | [The Models Resource](https://models.spriters-resource.com/nintendo_64/supermario64/asset/543154/) |

This list covers only the assets in the Super Mario 64 scene, which is the sole focus of A2. The other scenes (Office, Minecraft, Zelda) are still a work in progress and may require new models; their external assets will be listed in future deliveries.

## Assignment 3: Interaction

**Scene to open:** `Assets/Scenes/A3-Interaction.unity`

**Setup:** Single scene

**Project type:** VR

### Four decisions
- **Sensor:** **Ray (`XRRayInteractor`)** — The user is seated and locked to the office chair without locomotion, so raycast-based selection from the Meta Quest 3 controllers allows reaching all objects across the desk comfortably without leaning or standing up.
- **Signifier:** **None (intentionally omitted for ambient props)** — All desk items currently serve as environmental props rather than mandatory progression items, so visual highlights or prompts were omitted to keep the scene looking natural and realistic. Visual signifiers (such as outlines or highlights) will be reserved for key task-critical objects in future milestones.
- **Contract:** **Base class (`XRBaseInteractable` / `XRGrabInteractable`)** — No custom C# interaction scripts or interfaces were written for this milestone; interactions rely directly on Unity XR Interaction Toolkit's built-in `XRGrabInteractable` component (which inherits from `XRBaseInteractable`).
- **Feedback:** **The reaction is its own confirmation** — No extra haptic, audio, or UI cues were added. Seeing the object attach to the controller's ray/hand transform (`Velocity Tracking`) and respond to physics and throwing (`Throw On Detach`) provides immediate, self-evident visual confirmation of the interaction.

### XR Interaction Toolkit interactions (VR projects only)
| Object | Interaction used | What happens |
| --- | --- | --- |
| `Books_1`, `Books_2` | Grab (`XRGrabInteractable` via Ray) | Can be aimed at, grabbed from a distance, moved around, and thrown with physics. |
| `Coffe_machine` | Grab (`XRGrabInteractable` via Ray) | Can be aimed at, grabbed from a distance, moved around, and thrown with physics. |
| `Mug`, `Mug_2` | Grab (`XRGrabInteractable` via Ray) | Can be aimed at, grabbed from a distance, moved around, and thrown with physics. |
| `Pc` | Grab (`XRGrabInteractable` via Ray) | Can be aimed at, grabbed from a distance, moved around, and thrown with physics. |
| `Plate` | Grab (`XRGrabInteractable` via Ray) | Can be aimed at, grabbed from a distance, moved around, and thrown with physics. |
| `Projector` | Grab (`XRGrabInteractable` via Ray) | Can be aimed at, grabbed from a distance, moved around, and thrown with physics. |
| `Smartphone` | Grab (`XRGrabInteractable` via Ray) | Can be aimed at, grabbed from a distance, moved around, and thrown with physics. |
| `Tablet` | Grab (`XRGrabInteractable` via Ray) | Can be aimed at, grabbed from a distance, moved around, and thrown with physics. |

### Notes for the reviewer
- The player is intentionally stationary (seated at the desk) and interacts with objects using controller raycasts rather than direct hand reach or locomotion.
- Only the objects placed on the desk are interactable; the sticky notes on the cubicle walls (`N1`–`N12`), the chair, and the desk itself are static environment props.
- Tested on Meta Quest 3. The XR Device Simulator is enabled in Project Settings (assuming local settings synced via Git); if testing without a headset and the simulator does not appear on Play, enable it under **Edit > Project Settings > XR Plug-in Management > XR Interaction Toolkit > Use XR Device Simulator in scenes**.