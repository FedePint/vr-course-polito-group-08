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

---

## Assignment 4: Responsive Feedback

**Scene to open:** `Assets/Scenes/A4-Feedback.unity`\
**Built on:** A3 scene, adding a complete audio architecture (`MainMixer` with groups and snapshots, spatialized 3D and 2D `AudioSource` components, custom C# audio scripts for grab, impact, hover, tablet power, and coffee machine), visual and audio hover feedback exclusively on the red button of `Coffe_machine` (`InteractableHoverHighlight`: material swap + 1.15x scale increase on hover, paired with `HoverAudio`: `sfx_hover_tick`), an interactive power toggle on the `Tablet` (`TabletPowerToggle`), and the Boss Mii typewriter dialogue system with dynamic low-pass filtering (`BossDialogue`). All other props remain without hover highlights or hover sounds.

### Audio on interactions

| Interaction (object) | Sound | Mixer group |
| --- | --- | --- |
| `Books_1`, `Books_2` | Random book grab (`sfx_book_grab`) via `GrabAudio` on `selectEntered`, and velocity-scaled book impact (`sfx_book_impact`) via `ImpactAudio` on collision. | `SFX` |
| `Mug`, `Mug_2`, `Plate` | Ceramic grab (`sfx_ceramic_grab`) via `GrabAudio` and velocity-scaled ceramic impact (`sfx_ceramic_impact`) via `ImpactAudio`. | `SFX` |
| `Coffe_machine` (Red button — hover) | Subtle hover tick (`sfx_hover_tick`) via `HoverAudio` on `hoverEntered` (`volume = 0.4`, pitch randomization `0.95`–`1.05`), paired with `InteractableHoverHighlight` (material swap + 1.15x scale increase). Only this button has hover highlight/sound. | `SFX` |
| `Coffe_machine` (Red button — press) | Button click (`sfx_button_click`) immediately on `selectEntered`, followed after a `0.2s` delay by the brewing sound (`sfx_coffee_brew`) via `CoffeeMachineAudio`. Pressing again while brewing plays only the click. | `SFX` |
| `N5` (Sticky note) | Paper grab (`sfx_paper_grab`) and paper impact (`sfx_paper_impact`) via `GrabAudio` and `ImpactAudio`. The other wall notes (`N1`–`N4`, `N6`–`N12`) do not have audio attached. | `SFX` |
| `Pc`, `Projector`, `Smartphone`, `Tablet` | Randomized device grab (`sfx_device_grab_01`, `sfx_device_grab_02`) via `GrabAudio` and velocity-scaled device impact (`sfx_device_impact_01`, `sfx_device_impact_02`) via `ImpactAudio` (`Spatial Blend = 1`). | `SFX` |
| `Tablet` (Power toggle) | Power on/off cues (`sfx_tablet_on`, `sfx_tablet_off`) triggered by `TabletPowerAudio` watching the Animator boolean `Turn_on` (toggled by pressing the left controller **Primary Button (X)** while holding the tablet via `TabletPowerToggle`). | `SFX` |

### Physics behavior

* **What it is:** Dynamic, velocity-dependent collision audio on grabbable props (`ImpactAudio.cs`). Impact volume scales linearly between `minSpeed` (`0.3 m/s`) and `loudSpeed` (`4 m/s`) up to `maxVolume` (`1.0`), with pitch randomization (`0.92`–`1.08`), a `0.08s` cooldown, and a `0.5s` `startupMute` window so objects settling on the desk at scene start do not trigger unwanted sounds.
* **Where it lives:** Grabbable desk props (`Books_1`, `Books_2`, `Coffe_machine`, `Mug`, `Mug_2`, `Pc`, `Plate`, `Projector`, `Smartphone`, `Tablet`) and the `N5` sticky note, paired with `XRGrabInteractable` and `Rigidbody`.
* **Linked to an interaction?** Yes — triggered when the player grabs, drops, or throws any of the interactable objects and they collide with the desk, floor, or other props.
* **How to see it:** Enter Play mode, aim the controller ray at a prop (e.g., `Tablet` or `Mug`), grab it, and drop or throw it gently vs. forcefully to hear the volume scale with impact speed.

### Sequenced animation (at least two chained steps)

* **What it is:** The automated wake-up intro sequence orchestrated by `IntroSequenceManager` together with `Boss_Controller` (`Idle` ↔ `Angry`), `WakeUpCue`, `VRFadeScreen`, and `BossDialogue`.
* **Steps, in order:**
  1. Wait `1.0s` (`firstCallDelay`) while the screen is black (`Initial_Fade_Out`), play the Boss's first muffled call (`"Ehi..."`, low-pass cutoff at `450 Hz`), and linearly fade `WakeUpCue` in (`0.35s`), hold (`0.6s`), and out (`0.35s`).
  2. Wait `2.0s` (`secondCallDelay`), play the second muffled call (`"Ehi, sveglia...!"`), and repeat the `WakeUpCue` fade-in/hold/fade-out cycle.
  3. Wait `0.5s` (`delayBeforeWakeUp`), then trigger the `Angry` animation state in `Boss_Controller` by setting `Is_Angry = true` (which automatically resets back to `Idle` after `3.5s`).
  4. Wait `0.25s` (`preWakeAngryLeadTime`), dismiss the black sphere (`VRFadeScreen.WakeUpInstant()`), and start the Boss's main typewriter dialogue (`BossDialogue.StartDialogue()`, opening the low-pass filter to `22000 Hz`).
* **Built with:** C# Coroutine (`IntroSequenceManager.cs`) chained with Animator state machine (`Assets/Office/Boss_Controller.controller`) and `CanvasGroup` alpha fading. *(Note: `Tablet` also uses a small 3-state Animator controller, `Assets/Office/Tablet_Controller.controller`: `default off` → `Turn_on` ↔ `Turn_off`.)*
* **Linked to an interaction?** No, standalone in the environment (starts automatically on Play).
* **How to see it:** Press **Play** and remain still for \~6.5 seconds; you will hear the two muffled wake-up calls while seeing the fading `WakeUpCue` prompts, then the black screen clears to reveal the Boss in his `Angry` state before transitioning back to `Idle` as his main dialogue plays.

### Soundscape

* **Audio Mixer asset:** `Assets/Audio/MainMixer.mixer`
* **Groups:** `Master`, `SFX`, `Music`, `Ambience`
* **Ambience:**
  * `Ambience_Roomtone` (child of `Audio`): `amb_office_roomtone` — 2D (`Spatial Blend = 0`), `Play On Awake = true`, `Loop = true`, `Volume = 0.6`, routed to `Ambience`.
  * `Lamp`: `amb_lamp_hum` — 3D (`Spatial Blend = 1`), `Play On Awake = true`, `Loop = true`, `Volume = 0.25`, routed to `Ambience`.
* **Object sound effects (beyond interactions):**
  * `Boss` (`BossDialogue.cs`): Plays character speech blips (`boss_blip`) every 2 non-whitespace characters at `28 chars/s` with random pitch (`0.9`–`1.15`) in sync with the typewriter dialogue UI, plus an `AudioLowPassFilter` (`450 Hz` muffled cutoff during initial calls, `22000 Hz` normal cutoff during main dialogue).
  * `Music_Intro` (child of `Audio`): `mus_intro` — 2D (`Spatial Blend = 0`), `Play On Awake = false`, `Loop = true`, `Volume = 1`, `Priority = 0`, routed to `Music` (started by `IntroAudio.cs`).
  * `Wake_SFX` (child of `Audio`): `sfx_wakeup` — 2D (`Spatial Blend = 0`), `Play On Awake = false`, `Loop = false`, `Volume = 1`, routed to `SFX` (played once by `IntroAudio.cs` on `VRFadeScreen.onBeforeWakeUp`).
* **Snapshots (optional):** `Intro` (default snapshot at scene start, `Ambience` at `-20 dB`, `Master`/`SFX`/`Music` at `0 dB`) and `Office` (target snapshot transitioned to over `4s` by `IntroAudio.cs` upon wake-up).

### Notes for the reviewer

* Grabbable object audio (`GrabAudio`, `ImpactAudio`) and the lamp hum (`amb_lamp_hum`) are spatialized in 3D (`Spatial Blend = 1`); environment roomtone (`amb_office_roomtone`), intro music (`mus_intro`), and the wake cue (`sfx_wakeup`) are 2D (`Spatial Blend = 0`).
* Only the red button on `Coffe_machine` has visual (`InteractableHoverHighlight`) and audio (`HoverAudio` / `sfx_hover_tick`) hover feedback; all other props intentionally have no hover highlight or hover sound.
* To toggle the `Tablet` on/off (`Turn_on` Animator parameter + `sfx_tablet_on` / `sfx_tablet_off`), first grab the tablet, then press the **Primary Button (X)** on the left Meta Quest 3 controller.
* Tested on Meta Quest 3 (enable XR Device Simulator if testing on desktop without a headset).