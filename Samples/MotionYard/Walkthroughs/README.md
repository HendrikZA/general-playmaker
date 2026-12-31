# Motion Yard | Open up the examples

Pick a picture to try that exercise. Click the diagram beside it for a closer look at the FSM. These pictures show Unity running the desktop guides with synthetic input. The diagrams show how the states connect. Use the left board for the next step and the right one to see what changed.

I'd start with [Signal](01.md) to see an event change a state. Then try [Bowling](04.md) to see why finishing the swing is only half the job.

[Set up Motion Yard](../README.md#first-five-minutes) · [What we've tested](../README.md#verification)

| Station | Desktop guide | Saved FSM transitions |
| --- | --- | --- |
| [01 Signal](01.md) | [![Signal PM1](Media/01.jpg)](01.md) | [![Signal graph](Media/01.png)](Media/01.png) |
| [02 Stroke](02.md) | [![Stroke PM1](Media/02.jpg)](02.md) | [![Stroke graph](Media/02.png)](Media/02.png) |
| [03 Paddle](03.md) | [![Paddle PM1](Media/03.jpg)](03.md) | [![Paddle graph](Media/03.png)](Media/03.png) |
| [04 Bowling](04.md) | [![Bowling PM1](Media/04.jpg)](04.md) | [See the release states](04.md) |
| [05 Air ink](05.md) | [![Air ink PM1](Media/05.jpg)](05.md) | [![Air ink graph](Media/05.png)](Media/05.png) |
| [06 Clap](06.md) | [![Clap PM1](Media/06.jpg)](06.md) | [See the hand check](06.md) |
| [07 Echo](07.md) | [![Echo PM1](Media/07.jpg)](07.md) | [![Echo graph](Media/07.png)](Media/07.png) |
| [08 Row](08.md) | [![Row PM1](Media/08.jpg)](08.md) | [![Row graph](Media/08.png)](Media/08.png) |

## Back for another go?

Open `Assets/MotionYardGenerated/Motion Yard.unity`. To play on desktop, leave **Live Open XR** off on Motion Yard, stop any active XR loader and disconnect XR devices. Press Play and click the Game view. Press **Space** to watch Bowling or **1–8** to choose a station.

**Enter** centres you and starts your turn. Wait about 0.35 seconds for **Practice**. Hold the left mouse button and drag to move the simulated right controller. Use **T** at Signal and hold **C** at Clap or Row. **R** resets the station. Moving to another one clears your last attempt.

To have a wander, use **WASD**. Hold the right mouse button and drag to look around. Press **E** to face the nearest station.

## Read your first FSM

1. Press **1** for Signal. Choose **Tools > Kitawolf > Inspect active station** and open the PlayMaker editor. You'll see **Ready**. That's the current *state*, or step, in the finite state machine (FSM).
2. Click the Game view and press **Enter**. The garden sends an *event* called `PRACTICE`. Follow the arrow from **Ready** to **Practice**. That arrow is a *transition*. Use the inspection menu again because Enter, Space, resets and station changes each give you a new copy of the prefab.
3. Click **Practice**. Find `XROnTrackingChanged`. This *action* watches for tracking changes. Click back in the Game view and tap **T**. Watch `LOST` take you to **Paused**. Tap **T** again and `FOUND` takes you to **Success**. Check the station tablet or Console if you miss a quick change.
4. Want to keep a reading for later? Give it a name and store it in a *variable*. Have a look at [Controller readings](#follow-the-shared-reader) to see how that's done.

To experiment without losing your work, stop Play and duplicate the prefab outside the generated folder. Open the copy, select its root object and open the PlayMaker editor. The garden still uses the original. In a separate scene you could start your copy in **Practice**, or have a button send `PRACTICE`. Give it tracked input and decide what happens in **Success**.

The prefab gives you the FSM. The desktop controls, Check decisions, bowling physics, prop animations and resets live in `TrainingYard`. You'll need to supply those parts yourself if you take the prefab into your own game.

## Which files do I need?

Follow the [build steps](../README.md#first-five-minutes) in a fresh project for each version. We used Unity 6000.7.1f1 on Windows with licensed copies of PlayMaker 1.9.12f1 (built-in renderer) and 2.0.4f1 (URP). Unity 6.7 includes Input System 6.7.0. Enable it in Player settings and use dynamic updates. For live XR, install OpenXR through Package Manager. We used XR Plug-in Management 6.0.0 and OpenXR 1.19.1. Motion Yard has its own rig so XR Interaction Toolkit is optional.

| Your version | Copy into `Assets/KitawolfXR` | Copy into `Assets/MotionYard` | Find an action |
| --- | --- | --- | --- |
| PM1 | Contents of `playmaker1-xr/Runtime` | Shared and PM1 | Look under **Kitawolf / XR** in the Action Browser. |
| PM2 | Contents of `playmaker2-xr/Runtime` | Shared and PM2 | Search by name under **KitawolfXR**. |

Take the sample folders from `Samples/MotionYard`. Keep Core, the Editor folders and all three shaders. Leave everything else outside Assets.

For each output in PM1, pick the named FSM variable. In PM2, assign the matching typed reference. If two actions need the same value, point them at the same variable. You might see `followThrough` as **Follow Through** in the Inspector. Copy event names exactly, including capital letters and spaces.

## Follow the shared reader

Select **Controller readings** in the Hierarchy. Open **Read both pose and speed**. It reads the right hand every frame. For a quick experiment, watch `speed` while you swing. A station can have its own variable called `speed`, so check which FSM you're looking at.

| Action | What you can read |
| --- | --- |
| `XRGetControllerStatus` | `connected`, `positionTracked` and `rotationTracked` (Bool), plus `deviceName` (String). |
| `XRGetControllerPose` | Check `poseValid` (Bool) before using `position` (Vector3 in metres) or `rotation` (Quaternion). |
| `XRGetControllerMotion` | Check `valid` (Bool) before using `velocity` (Vector3 in m/s), `speed` (Float in m/s) or `angularSpeed` (Float in degrees per second). |

To make a marker follow your hand, put it under **Tracking origin**. Apply the position and rotation locally because the readings are relative to that object.

## Try the Meta simulator

1. Stop Play in your XR test project. In XR Plug-in Management, enable OpenXR for Windows Standalone and initialise XR at startup. Add the Oculus Touch and Meta Quest Touch Plus profiles. We also had Touch Pro enabled. Resolve Unity's project validation issues.
2. Start Meta XR Simulator. We launched Unity with `XR_RUNTIME_JSON` pointing to the installed `meta_openxr_simulator.json` for that editor process only. You can leave the global runtime switch off. Choose Meta Quest 3, turn on the headset and both Controller inputs and leave Point & Click off for now.
3. Tick **Live Open XR** on Motion Yard before pressing Play. Check for floor tracking, a tracked headset and two tracked controllers. Start near the calibrated centre facing forward. Click the simulator viewport. Try **WASD** to move the headset and the arrow keys or a right drag to turn. Check **Inputs binding** for your mappings.
4. Pick the hand you want to control. Look up the grip binding (ours was **U**) and choose the right controller. Hold its grip for Practice. The left trigger resets. The right primary button goes to the next station and the left goes back. There's no continuous stick movement. Desktop Guide and Try are off in this mode.
5. To go back to desktop, stop Play and close the simulator-enabled editor. Start Unity normally with XR loading off and untick **Live Open XR**.

One mouse makes it tricky to move both hands independently. If you try a headset, clear your play space, stay inside your boundary and keep the controllers apart. Don't block tracking to test Signal.

[See what we've tested](../README.md#verification)
