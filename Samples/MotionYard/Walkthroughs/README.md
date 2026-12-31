# Motion Yard | Learn by playing

Start with **Signal** to learn what an event does. Try **Stroke** to see how moving in a particular direction differs from just moving fast. Finish with **Echo** to share a recorded movement between states. No scripting is needed to inspect the examples.

[Setup](../README.md#first-five-minutes) · [Simulator limits](../README.md#verification)

| Station | Simulated left eye | Saved FSM transitions |
| --- | --- | --- |
| [01 Signal](01.md) | [![Signal PM2](Media/01.jpg)](01.md) | [![Signal graph](Media/01.png)](Media/01.png) |
| [02 Stroke](02.md) | [![Stroke PM1](Media/02.jpg)](02.md) | [![Stroke graph](Media/02.png)](Media/02.png) |
| [03 Paddle](03.md) | [![Paddle PM1](Media/03.jpg)](03.md) | [![Paddle graph](Media/03.png)](Media/03.png) |
| [04 Bowling](04.md) | [![Bowling PM2](Media/04.jpg)](04.md) | [![Bowling graph](Media/04.png)](Media/04.png) |
| [05 Air ink](05.md) | [![Air ink PM1](Media/05.jpg)](05.md) | [![Air ink graph](Media/05.png)](Media/05.png) |
| [06 Clap](06.md) | [![Clap PM2](Media/06.jpg)](06.md) | [![Clap graph](Media/06.png)](Media/06.png) |
| [07 Echo](07.md) | [![Echo PM2](Media/07.jpg)](07.md) | [![Echo graph](Media/07.png)](Media/07.png) |
| [08 Row](08.md) | [![Row PM1](Media/08.jpg)](08.md) | [![Row graph](Media/08.png)](Media/08.png) |

## Open an existing garden

Open **Assets/MotionYardGenerated/Motion Yard.unity**. Start with Live Open XR off on the Motion Yard object. Stop any active XR loader and disconnect XR devices before a desktop session. Press Play, click the Game view and try **Space** at Bowling. For a different station press its number. **Enter** recentres and starts your attempt. Wait about 0.35 s for Practice. **R** resets. Selecting another station clears the previous attempt.

**WASD** walks. Hold the right mouse button and drag to look around. **E** selects the nearest station. For the drawing and sports exercises hold the left button to move the synthetic right controller. T and C are special desktop controls described below.

## Read your first FSM

An FSM is a finite state machine. A **state** is the step you are on. An **action** does work in that step. An **event** is a signal. A **transition** says which step to enter when the signal arrives. A **variable** is a named value you can read again.

Select a station during Play, choose **Tools > Kitawolf > Inspect active station**, then open the PlayMaker editor for the selected object. Watch Ready. Click the Game view and press Enter. The yard starts a fresh copy and sends PRACTICE. Select the active station again after Enter, Space, reset or travel. Click Practice in the graph to inspect its actions. Watch the tablet and Console for rapid transitions.

To keep edits, stop Play and duplicate the prefab outside the generated folder. Open the copy and select its root. Open the PlayMaker editor and inspect the FSM on that object. The yard still uses its original references. For a safe experiment in a separate scene, make Practice the start state in your copy or send PRACTICE from your own start button. Supply tracked input and add your own feedback in Success. The built-in desktop controls, Check decisions, bowling physics, prop animations and resets depend on TrainingYard. A copied prefab alone cannot supply them.

## Build from this repository

1. Use a fresh project for each version. The tested setup is Unity 6000.7.1f1 on Windows. Install your own licensed PlayMaker 1.9.12f1 (tested with the built-in renderer) or 2.0.4f1 (tested with URP). Keep the two editions separate.
2. Use Unity 6.7’s bundled Input System 6.7.0. Enable it in Player settings and choose dynamic input updates. Install OpenXR through Package Manager for live XR. The tested stack uses XR Plug-in Management 6.0.0 and OpenXR 1.19.1. The sample supplies its own rig. XR Interaction Toolkit is optional.
3. Copy the contents of **playmaker1-xr/Runtime** or **playmaker2-xr/Runtime**, including Core, into **Assets/KitawolfXR**. Copy **Samples/MotionYard/Shared** and only the matching **PM1** or **PM2** folder into **Assets/MotionYard**. Keep Editor subfolders and all three shaders. Leave the rest of the repository outside Assets.
4. Wait for compilation. Run **Tools > Kitawolf > Build Motion Yard** once. If the generated folder already exists, open the scene above. Back up edits before rebuilding in a fresh project.
5. For PM1 look under **Kitawolf / XR** in the Action Browser. For PM2 search by action name under **KitawolfXR**. In PM1 choose the named FSM variable on each output. In PM2 assign the corresponding typed reference. Use the same name when two actions share a value. The guides use field identifiers such as followThrough, which the Inspector may display as Follow Through. Preserve the upper-case event names including spaces.

## Follow the shared reader

Select **Controller readings** in the Hierarchy. Its **Read both pose and speed** state samples the right hand every frame. XRGetControllerStatus gives connected, positionTracked and rotationTracked (Bool) and deviceName (String). XRGetControllerPose writes poseValid (Bool), position (Vector3, metres) and rotation (Quaternion). XRGetControllerMotion gives valid (Bool), velocity (Vector3, m/s), speed (Float, m/s) and angularSpeed (Float, degrees/s). Check validity before using a reading. Coordinates are relative to Tracking origin. For a world-space marker, parent it there and use local position and rotation. The reader and a station can each have a speed variable in their own FSM.

## Try the Meta simulator

1. Stop Play. In an XR test project enable OpenXR for Windows Standalone in XR Plug-in Management, initialize XR on startup and enable the Oculus Touch and Meta Quest Touch Plus profiles. The tested configuration also enabled Touch Pro. Resolve project validation issues.
2. Start the official Meta XR Simulator. Use editor-only activation. On Windows the test launched Unity with XR_RUNTIME_JSON pointing to the installed meta_openxr_simulator.json for just that editor process. The global runtime switch can stay off. Pick Meta Quest 3, enable headset and both Controller inputs. Leave Point & Click off initially.
3. Turn on **Live Open XR** on Motion Yard before Play. Confirm floor tracking, a tracked headset and two controllers. Focus Meta’s viewport. WASD moves the simulated headset, arrow keys or right-drag turn it. Check Inputs binding for your current mappings. The tested defaults showed B for the selected hand’s A/X and T for its index trigger. Right primary selects the next station, left primary the previous one. Right trigger starts and left trigger resets. There is no continuous stick movement. Desktop Guide and Try inputs are disabled in this mode.
4. Start near the calibrated centre facing forward. In the simulator choose the appropriate action hand before using its buttons. A mouse cannot reproduce two independent hand trajectories reliably. On hardware, keep clear of obstacles, respect the boundary and never strike controllers together or obstruct tracking. For desktop testing stop Play, close the simulator-enabled editor, return to normal startup with XR loading off and uncheck Live Open XR.

## What was checked

Both installed gardens passed eight Space guides, eight automated Try sequences using keyboard and mouse events, 16 resets per editor and all eight menu selections per editor. The diagrams were extracted from saved prefabs and cross-checked across versions. Each set contains 35 named station states, 31 routes and 13 action placements, excluding entry markers and the shared reader.

Earlier Meta XR Simulator 210.0.0 runs showed both gardens on the Quest 3 profile with a simulated 1.70 m headset and two tracked Touch Plus devices. The simulator trigger entered Practice at PM2 Bowling and Signal and PM1 Row. A diagnostic tour selected all eight pads and started Practice automatically. Empty Air ink and Echo paths were rejected. The tour did not demonstrate eight completed gestures. Free walking, full head turns, face-button travel, real tracking recovery, fast swings, independent two-hand input and successful patterns remain unconfirmed in the simulator. Physical tracking, haptics, comfort and Android device behaviour remain unverified.

## Choose a station

[01  /  Signal](01.md) — Pause when tracking drops.

[02  /  Stroke](02.md) — Recognise a complete tennis stroke.

[03  /  Paddle](03.md) — Detect a moving paddle crossing a ball.

[04  /  Bowling](04.md) — Release a bowling ball and score a pin.

[05  /  Air ink](05.md) — Draw a spell and see it replay.

[06  /  Clap](06.md) — Open a gate with two hands.

[07  /  Echo](07.md) — Match your own pattern twice.

[08  /  Row](08.md) — Pull two oars together.
