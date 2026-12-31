# Motion Yard | The Hesperides

**v0.1.0 · Simulator-tested preview for PlayMaker 1 and 2**

Ever wondered how you'd get a bowling ball to leave your hand at the right point in a swing? Give it a go with your mouse, then open the [Bowling FSM](Walkthroughs/04.md) and watch for `RELEASE`.

I've put together [eight little games and exercises](Walkthroughs/README.md) in a seaside courtyard. Each one has its own PlayMaker prefab you can open and change. For a quick look at events, try [Signal](Walkthroughs/01.md) first. You can see the game pause and carry on again with just two taps of a key.

You can try the whole garden on your desktop. We've also tried it in Meta XR Simulator. [Here's how far we got](#verification). We haven't tried it on a physical headset yet.

## First five minutes

1. Start a fresh Unity project with your own copy of [PlayMaker 1](../../playmaker1-xr/README.md) or [PlayMaker 2](../../playmaker2-xr/README.md). Follow the setup for your version. Enable the Input System and choose dynamic updates. You won't need XR Interaction Toolkit.
2. Copy the contents of the matching pack's **Runtime** folder, including **Core**, into `Assets/KitawolfXR`. Leave the tests, older scripts and other pack outside Assets.
3. Create `Assets/MotionYard`. Copy [Shared](Shared/) into it, then add either [PM1](PM1/) or [PM2](PM2/) to match your pack. Keep the Editor folders and all three shaders.
4. Once Unity finishes compiling, choose **Tools > Kitawolf > Build Motion Yard**. Unity creates the materials, meshes, signs and eight prefabs and opens `Assets/MotionYardGenerated/Motion Yard.unity`. Already built it? Just open that scene. To rebuild, back up the generated folder and move it outside Assets first. The tool won't overwrite it.
5. For desktop play, leave **Live Open XR** off on the Motion Yard object. Stop any active XR loader and disconnect XR devices. Press Play and click the Game view. You'll start at Bowling. Press **Space** to watch a roll.
6. Press **Enter** and wait for **Practice**. Hold the left mouse button near the middle of the screen. Pull down and sweep back up past the middle. How many pins did you knock over?

## Getting around

- Walk with **WASD** and hold the right mouse button to look around as you drag. **E** faces the nearest exercise. Press **1–8** or click a tab to go straight to a station.
- Press **Space** to watch, **Enter** to face the station and try it yourself, or **R** to start afresh. Changing stations clears your last attempt too.
- To see the FSM at work, choose **Tools > Kitawolf > Inspect active station** during Play and open the PlayMaker editor. Select it again after starting a new attempt, resetting or moving to another station. Each time you get a fresh copy. To keep a change, edit the prefab with Play stopped.

The dot on screen shows where your simulated controller is. On desktop the Input System supplies the virtual devices. Your view is 1.65 m high and the camera steps back so you can see the props. You can walk up to 8.45 m from the centre. The seats, sea and islands are scenery.

## What would you like to make?

| Try this | What to look for in PlayMaker |
| --- | --- |
| [1 Signal](Walkthroughs/01.md) · Pause a game when tracking drops | `XROnTrackingChanged` sends `LOST` to enter Paused and `FOUND` to reach Success. |
| [2 Stroke](Walkthroughs/02.md) · Recognise a tennis swing | `XRWatchSwingPhases` waits for the change of direction and the finish. `FOLLOW THROUGH` ends the stroke. `XROnSwing` gives you the speed. |
| [3 Paddle](Walkthroughs/03.md) · Hit a ball | `XRToolContact` sends `HIT`. Relative velocity changes the arc. I set `XRSendHapticPulse` to zero amplitude so you can see what happens when a pulse isn't available. |
| [4 Bowling](Walkthroughs/04.md) · Knock over a pin | `XRWatchSwingPhases` sends `RELEASE`. Rolling uses forward speed, direction and spin. Tip a pin for `HIT`. Drop the ball or run out of time and you'll get `MISS`. |
| [5 Air ink](Walkthroughs/05.md) · Draw a spell | `XRMotionPath` records and replays your drawing. Check rejects tiny marks. Cast aims the ember using the gap between the ends of your loop. |
| [6 Clap](Walkthroughs/06.md) · Lift a gate | `XRPairedGesture` looks for both hands moving inwards and sends `CLAP`. |
| [7 Echo](Walkthroughs/07.md) · Copy your own drawing | `XRMotionPath` compares your two attempts. Check needs a first path longer than 32 cm and a root mean square error below 16.5 cm. |
| [8 Row](Walkthroughs/08.md) · Move a boat | `XRPairedGesture` watches for both hands moving back. `PULL` moves the boat one stroke. Reset to row again. |

**Fancy a small change?** Stop Play and open `Echo.prefab`. Follow `PRACTICE` into Practice, then `DRAWN` into Repeat. Both actions use the same path string. Set both durations to 2 seconds and save. Try drawing more slowly in manual mode. The guide and progress display still assume 1.5 seconds, so put both values back when you're done.

## Where the rest of the game lives

The [Controller readings FSM](Walkthroughs/README.md#follow-the-shared-reader) runs alongside the stations. [Plan.cs](Shared/Editor/Plan.cs) builds the graphs and [Studio.cs](Shared/Editor/Studio.cs) makes the court and props. [TrainingYard.cs](Shared/TrainingYard.cs) handles input, the camera and what you see when you play. It also sends events back to PlayMaker from Check, Cast and Rolling.

Bowling has a 12 m run, a 22 cm ball with a Rigidbody and ten pins that can knock each other over. A minimum launch speed helps with slow swings. The paddle shot, spell, gate and boat use simple animations.

## Make the courtyard your own

Try changing the seed in [Garden.cs](Shared/Editor/Garden.cs) to rearrange the eight beds, or pick different colours in `Plant`. Keep the beds separate so Unity can skip the ones out of view. If you move a column or tree, change it in the generator and rebuild. Moving it by hand leaves its shadow behind on the paving. The garden stores those shadows in a 512 × 512 mask. Moving props have their own contact shadows.

For a quieter garden, switch off the **Pollen** parent or turn down the wave amplitude in [YardFinish.shader](Shared/YardFinish.shader) to reduce the movement of the leaves. The stone, wood, clouds and water share a small generated texture. You don't need to bake the lighting, set up a volume or install a particle package.

## Experimental live OpenXR

Use a separate XR project. In XR Plug-in Management, enable OpenXR for your platform, initialise XR at startup and add the interaction profile for your controllers. Work through Unity's OpenXR validation list. Stop Play and tick **Live Open XR** on Motion Yard. You'll need a running XR loader, floor tracking, a tracked headset and two tracked controllers. Live mode won't add desktop controllers. Desktop mode stops if it detects XR devices.

Start near your calibrated centre facing forward. The tracking origin places your headset's centre eye and both hands in the courtyard. Press the right primary face button to jump to the next station or the left one to go back. Face the marked direction when you arrive. There's no continuous stick movement. The right trigger starts an attempt and the left resets it. Your controllers need `primaryButton` and `triggerPressed`.

Read the tablet and take it slowly. At Paddle, aim 1.23 m above the floor and 54 cm forward in tracking space. Pull both hands back to row. For Clap, bring your hands towards each other and stop well before the controllers touch. Signal responds to tracking changes. Don't cover your controllers or leave your boundary to force a tracking loss.

Clear your play space and use your headset's boundary system. The courtyard can't stop you walking into something in your room. Stop if you feel uncomfortable.

## Verification

We tested on Windows in Unity 6000.7.1f1 with PlayMaker 1.9.12f1 (built-in renderer) and PlayMaker 2.0.4f1 (URP), Input System 6.7.0, XR Plug-in Management 6.0.0 and OpenXR 1.19.1.

- **Desktop synthetic input.** In both editors, all eight guides and all eight automated keyboard and mouse attempts reached Success. All 16 resets returned to Ready with an empty trace. The inspection menu selected the right object at all eight stations. Walking, free-look and nearest-station selection worked. The offline suites passed 82 PM1 and 90 PM2 assertions using API doubles.
- **Meta XR Simulator v210.0.0.** Unity used the simulator as its OpenXR runtime with a simulated Quest 3 headset and two tracked Touch Plus controllers. All eight stations rendered and entered Practice in both editions during a diagnostic tour that selected stations and started attempts automatically. The runtime supplied the tracked poses. Empty paths were rejected at Air ink and Echo. Separate simulator trigger input started Practice at Bowling and Signal in PM2 and Row in PM1.
- **Limits.** The tour got as far as Practice at each station. Fast swings, contact, successful drawings, coordinated two-hand gestures, tracking recovery, walking, full turns and face-button teleport remain unconfirmed in the simulator. Physical Quest tracking, comfort, haptics, Android builds and on-device performance have not been verified.

[Try the simulator](Walkthroughs/README.md#try-the-meta-simulator) or [report your headset results](https://github.com/HendrikZA/general-playmaker/issues). If you give it a go, I'd love to hear how you got on. Please tell me which station you tried, what happened and which device, runtime, Unity and PlayMaker versions you used.

The original sample code, guides and media use the [XR packs' MIT terms](../../playmaker2-xr/LICENSE). Unity and PlayMaker are separate products and are not distributed here.
