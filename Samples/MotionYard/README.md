# Motion Yard | The Hesperides

**v0.1.0 · Simulator-tested preview for PlayMaker 1 and 2**

[Explore eight stations](Walkthroughs/README.md) for modern Quest and OpenXR games. Start with [Signal](Walkthroughs/01.md) to see how a controller event changes a state. Each guide pairs an actual Unity left-eye capture from the Quest 3 simulator profile with a transition diagram extracted from the saved PlayMaker prefabs.

Explore a seaside courtyard built from eight editable PlayMaker prefabs. The exercises share the ten-action XR pack you can use in your own game. Start on desktop, watch a guide and try the move yourself. Live OpenXR mode is experimental and has not been tested on a headset.

## First five minutes

1. Start a fresh Unity project with your licensed [PlayMaker 1](../../playmaker1-xr/README.md) or [PlayMaker 2](../../playmaker2-xr/README.md). Follow the matching setup instructions. Enable the Input System with dynamic updates. No XR Interaction Toolkit is required.
2. Copy only the matching pack's **Runtime** into Assets. Keep tests, legacy scripts and the other version out of the project.
3. Create `Assets/MotionYard` and copy [Shared](Shared/) and exactly one adapter, [PM1](PM1/) or [PM2](PM2/). Include the Editor folders and all three shaders.
4. Choose **Tools > Kitawolf > Build Motion Yard** after compilation. The generator makes and opens `Assets/MotionYardGenerated/Motion Yard.unity`. It creates local materials, meshes, signs and eight editable prefabs. Back up and move any earlier generated folder and scene outside Assets first. The generator refuses to overwrite it.
5. Leave **Live Open XR** off on Motion Yard, disconnect XR devices and stop any active XR loader for desktop testing. Press Play and focus Game. Bowling opens first. Press **Space** and watch the pins. Press **Enter**, hold the left mouse button near screen centre, drag down, then push up past centre in one sweep. Try an angled release.

## Getting around

- **WASD** walks across the inner court. Hold the right mouse button and drag to look around. **E** faces the nearest exercise. **1–8** or a tab visits a specific one.
- **Space** demonstrates. **Enter** recentres and starts Try. Wait for Practice. Hold the left mouse button for drags. **R** replaces the active station with a clean instance. Visiting another station also clears the previous attempt.
- During Play choose **Tools > Kitawolf > Inspect active station** and open the PlayMaker editor. Repeat after changing stations or resetting because the selected instance changes. To keep an edit, open its prefab outside Play Mode.
- Desktop uses synthetic Input System devices. The point represents the controller. The camera stands at 1.65 m and steps back to frame the props. The play area ends at an 8.45 m radius. The sea, islands, seats and perimeter are scenery.

## Follow the events

| Station | Try it | Inside the graph |
| --- | --- | --- |
| 1 Signal | Press T twice with a pause. | XROnTrackingChanged sends LOST to Paused, then FOUND to Success. |
| 2 Stroke | Pull left and swing back to the right. | XRWatchSwingPhases stays in Practice through the reversal. FOLLOW THROUGH finishes it. XROnSwing supplies a speed reading. |
| 3 Paddle | Drag horizontally through the ball at screen centre. | XRToolContact sends HIT. Relative velocity shapes the arc. XRSendHapticPulse has zero amplitude for the unavailable path. |
| 4 Bowling | Swing down and up. Try a sideways swipe and a gutter ball too. | XRWatchSwingPhases sends RELEASE. Rolling uses measured forward speed, direction and spin. A tipped pin sends HIT. A drop or timeout sends MISS. |
| 5 Air ink | Draw for 1.5 seconds. Finish near your starting point to hit the disc. | XRMotionPath records and replays. Check rejects tiny traces. Cast aims a fantasy ember from the loop's closing error. An open trace can miss. |
| 6 Clap | Hold C. | XRPairedGesture watches two inward motions and sends CLAP to lift the gate. |
| 7 Echo | Draw one loop and immediately repeat it at the same pace. Try reversing the second loop. | XRMotionPath compares the second trace with the first. Check accepts a first path longer than 32 cm and an RMS error below 16.5 cm. This compares two performances of your own pattern. |
| 8 Row | Hold C to draw both oars back. | XRPairedGesture watches two backward motions. PULL moves the model boat one stroke. Reset to try again. |

**Try editing Echo.** Open Echo.prefab. Follow PRACTICE into Practice, then DRAWN into Repeat. Both actions share the same path string. Set both durations to 2 seconds and save. Try a slower drawing in manual mode. The guide and progress display assume the original 1.5 seconds.

The separate Controller readings FSM provides XRGetControllerStatus, XRGetControllerPose and XRGetControllerMotion. [Plan.cs](Shared/Editor/Plan.cs) defines the graphs. [Studio.cs](Shared/Editor/Studio.cs) models the court and props. [TrainingYard.cs](Shared/TrainingYard.cs) supplies input, camera, visual feedback and the rules for Check, Cast and Rolling. These helper rules send events into PlayMaker. Bowling uses a 12 m run, a 22 cm ball with a rigidbody and ten colliding pins. The minimum launch speed assists slow swings. The paddle arc, spell, gate and skiff use illustrative animation.

## Make the courtyard your own

The garden is generated locally. [Garden.cs](Shared/Editor/Garden.cs) plants the eight beds from a fixed seed. Change the seed for a new arrangement or adjust the colours in `Plant`. Rebuild after moving a column or tree in the generator. The paving receives a soft 512 × 512 shadow mask from the fixed scenery, so moving those meshes by hand in the scene leaves the old shadow in place. Moving props use separate contact shadows.

The stone, wood, cloud and water shaders share a small generated texture. The leaves sway in the vertex shader. Disable the **Pollen** parent if you prefer a still foreground, or reduce the wave amplitude in [YardFinish.shader](Shared/YardFinish.shader) to reduce sway. Keep the eight beds separate for view culling. The sky, sunlight and water are stylised and do not require a lighting bake, a volume or a particle package.

## Experimental live OpenXR

In a separate XR-enabled project, configure XR Plug-in Management for the active platform, enable OpenXR on startup and add the interaction profile for your two controllers. Resolve Unity's OpenXR project validation items. With Play stopped, enable **Live Open XR** on Motion Yard. The XR loader must be running with a tracked HMD, floor origin and two tracked controllers. Live mode creates no synthetic controllers. Desktop mode refuses detected XR devices. Switch modes outside Play.

The tracking origin maps the HMD's centre eye and tracked hands into the court. Start facing tracking-space forward near your calibrated centre. Use the right or left primary face button to teleport to the next or previous station. Right trigger starts an attempt, left trigger resets. Buttons require the corresponding primaryButton and triggerPressed controls. There is no continuous stick movement. Face the marked direction after each instantaneous teleport. Read the station tablet and move gently. For Paddle the contact centre sits at 1.23 m high and 54 cm forward in tracking space. For Row pull both hands back, for Clap bring them inward without hitting the controllers together. Signal responds to real tracking changes. Do not intentionally obscure tracking or step outside a guardian boundary.

Use a clear physical play space and the platform's boundary system. Virtual geometry cannot protect against real obstacles. The sample does not enforce physical room boundaries or provide a comfort certification. Stop if uncomfortable.

## Verification

We tested on Windows in Unity 6000.7.1f1 with PlayMaker 1.9.12f1 (built-in renderer) and PlayMaker 2.0.4f1 (URP), Input System 6.7.0, XR Plug-in Management 6.0.0 and OpenXR 1.19.1.

- **Desktop synthetic input.** In each editor all eight guided exercises and eight automated keyboard/mouse attempts reached Success. All 16 resets returned to Ready with an empty trace. The inspection menu selected the right object at all eight stations. Walking, free-look and nearest-station selection worked. The offline suites passed 82 PM1 and 90 PM2 assertions using API doubles.
- **Meta XR Simulator v210.0.0.** Unity used the simulator as its OpenXR runtime with a simulated Quest 3 headset and two tracked Touch Plus controllers. All eight stations rendered and entered Practice in both editions during a diagnostic tour that selected stations and started attempts automatically. The runtime supplied the tracked poses. Empty paths were rejected at Air ink and Echo. Separate simulator trigger input started Practice at Bowling and Signal in PM2 and Row in PM1.
- **Limits.** The tour checked state entry. It did not prove all gestures or controller-driven travel. Fast swings, contact, successful drawings, coordinated two-hand gestures, tracking recovery, walking, full turns and face-button teleport remain unconfirmed in the simulator. Physical Quest tracking, comfort, haptics, Android builds and on-device performance have not been verified.

[Try the simulator](Walkthroughs/README.md#try-the-meta-simulator) or [report your headset results](https://github.com/HendrikZA/general-playmaker/issues). Please include your device, runtime, Unity and PlayMaker versions, the station and what happened.

The original sample code, guides and media use the [XR packs' MIT terms](../../playmaker2-xr/LICENSE). Unity and PlayMaker are separate products and are not distributed here.
