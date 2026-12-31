# Motion Yard | The Hesperides

**Hands-on garden · Preview for PlayMaker 1 and 2**

What happens if you finish a bowling swing but hang on to the ball? Give it a go with your mouse, then open the [Bowling FSM](Walkthroughs/04.md) and watch for `RELEASE`.

I've put together [eight little games and exercises](Walkthroughs/README.md) in a seaside courtyard. Each one has its own PlayMaker prefab you can open and change. For a quick look at events, try [Signal](Walkthroughs/01.md) first. You can see the game pause and carry on again with just two taps of a key.

You can try the whole garden on your desktop. [Here's what we've tried](#verification). We haven't tried it on a physical headset yet.

## First five minutes

1. Start a fresh Unity project with your own copy of [PlayMaker 1](../../playmaker1-xr/README.md) or [PlayMaker 2](../../playmaker2-xr/README.md). Follow the setup for your version. Enable the Input System and choose dynamic updates. You won't need XR Interaction Toolkit.
2. Copy the contents of the matching pack's **Runtime** folder, including **Core**, into `Assets/KitawolfXR`. Leave the tests, older scripts and other pack outside Assets. If you're updating an older garden, update **Runtime** and **Shared** together and rebuild in step 4. The new drawing prefabs use `tipOffset`.
3. Create `Assets/MotionYard`. Copy [Shared](Shared/) into it, then add either [PM1](PM1/) or [PM2](PM2/) to match your pack. Keep the Editor folders, all three shaders and `Shared/Audio`. If you've already built the garden, rebuild it in step 4 to get the replay dot, rowlocks and sound.
4. Once Unity finishes compiling, choose **Tools > Kitawolf > Build Motion Yard**. Unity creates the materials, meshes, signs and eight prefabs and opens `Assets/MotionYardGenerated/Motion Yard.unity`. Already built it? Just open that scene. To rebuild, back up the generated folder and move it outside Assets first. The tool won't overwrite it.
5. For desktop play, leave **Live Open XR** off on the Motion Yard object. Stop any active XR loader and disconnect XR devices. Press Play and click the Game view. You'll start at Bowling. Press **Space** to watch a roll.
6. Press **Enter** and wait for **Practice**. Hold the left mouse button near the middle of the screen. Pull down and sweep back up past the middle. Release when the board says **Let go**. How many pins did you knock over?

## Getting around

- Walk with **WASD** and hold the right mouse button to look around as you drag. **E** faces the nearest exercise. Press **1–8** or click a tab to go straight to a station.
- Press **Space** to watch, **Enter** to face the station and try it yourself, or **R** to start afresh. Changing stations clears your last attempt too.
- To see the FSM at work, choose **Tools > Kitawolf > Inspect active station** during Play and open the PlayMaker editor. Select it again after starting a new attempt, resetting or moving to another station. Each time you get a fresh copy. To keep a change, edit the prefab with Play stopped.

Each glove follows its own controller. Look right for the readings and left for the state and your next move. On desktop the Input System supplies the virtual devices. Your eyes are 1.65 m above the court, or 1.28 m when you sit in the boat. You can walk up to 8.45 m from the centre. The seats, sea and islands are scenery.

## What would you like to make?

| Try this | What to look for in PlayMaker |
| --- | --- |
| [1 Signal](Walkthroughs/01.md) · Pause a game when tracking drops | `XROnTrackingChanged` sends `LOST` to enter Paused and `FOUND` to reach Success. |
| [2 Stroke](Walkthroughs/02.md) · Light up five markers | `XRWatchSwingPhases` waits for the change of direction and the finish. `FOLLOW THROUGH` ends the stroke. `XROnSwing` gives you the speed. |
| [3 Paddle](Walkthroughs/03.md) · Hit a ball | `XRToolContact` sends `HIT`. Relative velocity changes the arc. I set `XRSendHapticPulse` to zero amplitude so you can see what happens when a pulse isn't available. |
| [4 Bowling](Walkthroughs/04.md) · Knock over a pin | `FOLLOW THROUGH` lets you open your grip to send `RELEASE`. Rolling uses forward speed, direction and spin. Tip a pin for `HIT`. Drop the ball or run out of time and you'll get `MISS`. |
| [5 Air ink](Walkthroughs/05.md) · Draw a spell | Draw once. `XRMotionPath` records the tip, then a white dot follows the saved path. Check uses the outline you drew. Finish all three to complete the set. |
| [6 Clap](Walkthroughs/06.md) · Lift a gate | `XRPairedGesture` looks for both hands moving inwards and sends `CLAP`. Bring the virtual drums close for `TOUCH`. |
| [7 Echo](Walkthroughs/07.md) · Copy your own drawing | `XRMotionPath` compares your two attempts. Check needs a first path longer than 32 cm and a root mean square error below 16.5 cm. |
| [8 Row](Walkthroughs/08.md) · Pull both oars together | `XRPairedGesture` watches for both hands moving back. Watch for `PULL` on the board. The blades swing forward as you pull. Both boats stay put. |

**Fancy a small change?** Stop Play and open `Echo.prefab`. Follow `PRACTICE` into Practice, then `DRAWN` into Repeat. Both actions use the same path string. Set both durations to 2 seconds and save. Try drawing more slowly in manual mode. The guide and progress display still assume 1.5 seconds, so put both values back when you're done.

## Where the rest of the game lives

The [Controller readings FSM](Walkthroughs/README.md#follow-the-shared-reader) runs alongside the stations. [Plan.cs](Shared/Editor/Plan.cs) builds the graphs and [Studio.cs](Shared/Editor/Studio.cs) makes the court and props. [TrainingYard.cs](Shared/TrainingYard.cs) handles input, the camera and what you see when you play. It also sends events back to PlayMaker from Check, Cast and Rolling.

Bowling has a 12 m run, a 22 cm ball with a Rigidbody and ten pins that can knock each other over. A minimum launch speed helps with slow swings. [Hands.cs](Shared/Hands.cs) attaches the props, drives the ball feeder and calculates an assisted return from the contact velocity. The spell and gate use simple animations.

## Sound in the garden

Select **Motion Yard** in the Hierarchy. In **Yard Audio**, drag **Music**, **Ambience** or **Effects** to zero to mute that part. Try it in Play Mode, then set the levels with Play stopped if you want to keep them. If you hear nothing, check **Mute Audio** in the Game view and make sure the Gallery camera has the scene's only Audio Listener.

Try Bowling with just **Effects** turned up. Release the ball and listen for the landing. The rumble follows its speed while it's on the lane. [LaneSound](Shared/LaneSound.cs) listens for collisions. A hard hit on the first pin plays the crash. Lighter knocks have a short pause between them so a pile of pins can't drown everything out.

For an example of sound from a PlayMaker event, open Row. When `PULL` takes you into **Success**, [YardAudio](Shared/YardAudio.cs) plays the splash once. The same idea gives you the tambourines at Clap and the racket hit at Paddle. The brush sound follows the moving tip. The standalone XR action packs don't play sounds or need these clips.

I used OpenAI Sound to make the original guitar and piano loop and the ball, pin, tambourine and oar sounds. The water, rolling, brush and other short cues use synthesised tones and noise. The [clips](Shared/Audio/) are included under the same MIT terms as the garden. No extra audio package is needed.

The right board reads the current PlayMaker state and the right hand's speed in m/s and angular speed in degrees per second from **Controller readings**. If motion isn't valid it says so. The signed speeds come from the velocity vector. Peak speed, the size of the relative velocity, hand separation and shape fit are game calculations. Echo shows the actual RMS error from the action. You can see the variables in PlayMaker while you play.

## Make the courtyard your own

Try changing the seed in [Garden.cs](Shared/Editor/Garden.cs) to rearrange the eight beds, or pick different colours in `Plant`. Keep the beds separate so Unity can skip the ones out of view. If you move a column or tree, change it in the generator and rebuild. Moving it by hand leaves its shadow behind on the paving. The garden stores those shadows in a 512 × 512 mask. Moving props have their own contact shadows.

For a quieter garden, switch off the **Pollen** parent or turn down the wave amplitude in [YardFinish.shader](Shared/YardFinish.shader) to reduce the movement of the leaves. The stone, wood, clouds and water share a small generated texture. You don't need to bake the lighting, set up a volume or install a particle package.

## Experimental live OpenXR

Use a separate XR project. In XR Plug-in Management, enable OpenXR for your platform, initialise XR at startup and add the interaction profile for your controllers. Work through Unity's OpenXR validation list. Stop Play and tick **Live Open XR** on Motion Yard. You'll need a running XR loader, floor tracking, a tracked headset and two tracked controllers. Live mode won't add desktop controllers. Desktop mode stops if it detects XR devices.

Start near your calibrated centre facing forward. The tracking origin places your headset's centre eye and both hands in the courtyard. On Touch controllers, press **A** on the right to go forward one station or **X** on the left to go back. On other controllers, try the primary button on the same side. Face the marked direction when you arrive. There's no continuous stick movement. Use the left trigger to reset. Squeeze the right grip to bring a prop into your hand. Keep your elbows relaxed. The prop comes to you, so you can leave your feet on the spot. Hold both grips at Clap and Row. Wait for Practice, then move. Release after the result for a new turn. At Bowling, let go as soon as the sign asks. If the drums don't meet, keep holding both grips as you bring your hands closer. Don't knock your controllers together.

### Where do I stand?

You arrive on the round mat, or in the boat at Row. On the open mats, a small arrow points forwards. Face the gap between the two boards. The next tool waits about 46 cm ahead of you, or 48 cm for the ball. Its height adjusts while you're getting ready. At Row, take a handle in each hand. The oars follow your gloves and the board tells you when you've pulled together.

Want to see what the fingers do? Try a light squeeze of one grip. [YardGlove.cs](Shared/YardGlove.cs) bends the fingers a little at a time. A trigger can curl the index finger on its own. Remember that the left trigger also resets the game. These are animated controller poses. You don't need hand tracking. [TrainingYard.cs](Shared/TrainingYard.cs) uses the grip axis where available and also listens for the grip button. The desktop exercises take care of the fingers for you.

Sit on a real chair for Row. Never lean on the virtual seat. At Signal, let tracking return naturally if you lose it. You can try a deliberate pause safely with T on desktop.

Clear your play space and use your headset's boundary system. The courtyard can't stop you walking into something in your room. Stop if you feel uncomfortable.

## Verification

We tested on Windows in Unity 6000.7.1f1 with PlayMaker 1.9.12f1 (built-in renderer) and PlayMaker 2.0.4f1 (URP), Input System 6.7.0, XR Plug-in Management 6.0.0 and OpenXR 1.19.1.

We built and reopened both gardens, picked the eight active FSMs from the Tools menu and ran the desktop Space guides with synthetic input. All eight reached Success in both editors, including the square, circle and triangle in order. We tried Enter with scripted mouse and keyboard inputs as well. Both versions rejected an early bowling release, waiting too long to release, a missed return, a circle instead of a square and an empty Echo. Neither paired exercise scored with still hands. All 15 resets per editor returned to Ready.

Unity also logged an editor search index exception on startup. It didn't stop those tests.

In Meta XR Simulator v210, the PM1 garden rendered all eight stations on the Quest 3 profile. Unity tracked both simulated Touch Plus controllers. An automatic tour selected the stations. The single-pass stereo render had two different 1680 × 1760 eye views, 60 mm apart. With a 1.70 m simulated eye height, the tool handles were about 49 cm from a reference shoulder and the ball about 51 cm. We measured from 18 cm below the eyes and 18 cm to the side. That's a layout check. Please use the grip shortcut instead of stretching for anything.

In a separate test, we kept those simulator poses and supplied button and grip values through Unity's Input System. We stepped through all eight stations, went back one, picked up each prop and released it. The simulator keyboard shortcuts alone didn't give us a sustained grip or a station change. We still need someone to try those controls, full swings and two-handed gestures on a headset.

We also tried Signal, all three Air ink shapes, Echo and two rowing strokes in the PM1 simulator session with scripted hand movements and grips. We turned the brush as we drew and checked that the line met the tip. The seat and both boats stayed still as we pulled the oars.

The controllers on a physical Quest, tracking recovery, comfort, vibration and Android performance still need testing. If you [try the simulator](Walkthroughs/README.md#try-the-meta-simulator) or a headset, I'd love to hear [how you got on](https://github.com/HendrikZA/general-playmaker/issues). Please include the station, device, runtime and your Unity and PlayMaker versions.

The original sample code, guides and media use the [XR packs' MIT terms](../../playmaker2-xr/LICENSE). Unity and PlayMaker are separate products and are not distributed here.
