# Kitawolf PlayMaker 1 XR Actions

**Unity-tested preview for PlayMaker 1.** Use ten actions to read controller state, pose and motion, react to swings and tracking changes, or request haptics. Tests used synthetic controller input in Unity Play Mode. You can try these actions in [Motion Yard](../Samples/MotionYard/README.md). We've checked a few controller inputs in Meta XR Simulator. We haven't tested physical tracking, vibration or Android builds yet.

## Compatibility targets

| Target | Intended support | Verification status |
| --- | --- | --- |
| PlayMaker 1.9.12f1, Unity 6000.7.1f1 | Windows editor | Compiled, registered, serialized and exercised with synthetic XR input |
| Quest 3 / 3S | Primary target using a supported OpenXR controller profile | Headset tests outstanding |
| Quest 2 / Quest Pro | Compatibility target on a supported SDK/OS combination | Headset tests outstanding |
| Original Quest | Legacy-only; not a supported modern target | No test or support claim |
| Other OpenXR controllers | Possible when tracked controller layouts and capabilities are available | Per-device tests required |
| PlayMaker 2 | Use the [separate Unity-tested preview](../playmaker2-xr/README.md) | Different API; not interchangeable |
| Go, Gear VR | Use the separate original folder | Original implementation preserved |

Quest 1 is no longer a current SDK target. Meta has also announced the end of feature development on Quest 2 and Quest Pro with SDK v213 in March 2027; keep a compatible SDK version for that audience and test the actual devices. See [Meta's Quest 1 SDK guidance](https://developers.meta.com/vr/blog/managing-meta-quest-1-guidance-developers/) and [Quest 2/Pro lifecycle notice](https://developers.meta.com/vr/blog/meta-quest-2-quest-pro-end-of-feature-development-what-to-know/).

## Install for a test project

1. Create a fresh Unity 6.7 LTS project, install your licensed PlayMaker 1 (target 1.9.12f1), and confirm a normal FSM works.
2. Use the Input System bundled with Unity 6.7 and install OpenXR in Package Manager. For Quest, follow [Meta's Unity XR setup](https://developers.meta.com/vr/documentation/unity/unity-xr-plugin/) and enable the proper OpenXR controller interaction profiles on the intended build platform. For mixed reality extensions, use the compatible Unity OpenXR: Meta package if needed.
3. Enable the Input System under Player settings. Restart Unity if prompted. Configure an XR Origin using the Unity XR Interaction Toolkit and its Starter Assets if you need standard poses, interactions or sample controls.
4. Copy **only the `Runtime/` folder** of this preview into `Assets/Kitawolf/PlayMakerXR/`. Do not import the PlayMaker 2 preview, offline test doubles or legacy Go scripts into this new project. Unity will generate asset metadata. Do not copy proprietary SDKs into a public repository.
5. Resolve compilation errors before proceeding. The new actions should appear under **Kitawolf / XR** in the PlayMaker Action Browser. Configure the parameters and assigned FSM variables/events before entering Play Mode.
6. Verify on the actual target headset and controller using the checklist below. Do not advertise device support based only on the offline tests.

## Actions

See the [step-by-step motion examples](../MOTION.md) for racket and club contact, bowling, spell drawing, virtual clapping and rowing. Import all 15 runtime source files together, including `Core/`.

| Action | Use |
| --- | --- |
| [XRGetControllerStatus](Runtime/XRGetControllerStatus.cs) | Choose left/right controller; read connection, independent position/rotation tracking flags, and optional display name. |
| [XRGetControllerPose](Runtime/XRGetControllerPose.cs) | Read 6DoF pose in tracking coordinates. Use the validity flag before applying position/rotation. Invalid data is reset to zero/identity. |
| [XRGetControllerMotion](Runtime/XRGetControllerMotion.cs) | Estimate tracking-space velocity, linear speed and optional angular speed from consecutive valid poses. Outputs reset on invalid tracking, controller changes, clock gaps and large discontinuities. |
| [XROnTrackingChanged](Runtime/XROnTrackingChanged.cs) | Send FSM events only on acquired/lost full pose tracking transitions. Initial observation is a baseline, not an event. |
| [XROnSwing](Runtime/XROnSwing.cs) | Detect a low-to-high linear speed crossing, with separate re-arm threshold and cooldown. No repeated event while held above threshold. |
| [XRSendHapticPulse](Runtime/XRSendHapticPulse.cs) | Request a single short vibration, with explicit controller selection and capability checks. Output indicates the runtime accepted the request, not that physical feedback was felt. |
| [XRToolContact](Runtime/XRToolContact.cs) | Detect a moving ball crossing a rotating spherical sweet spot. Read the estimated contact point and relative velocity. |
| [XRWatchSwingPhases](Runtime/XRWatchSwingPhases.cs) | Detect backswing, forward reversal and follow-through along a chosen axis. |
| [XRMotionPath](Runtime/XRMotionPath.cs) | Record up to eight seconds to an FSM string, replay a point or compare a new stroke. |
| [XRPairedGesture](Runtime/XRPairedGesture.cs) | Detect two directed controller movements inside a timing window, with cooldown and rearming. |

All actions use PlayMaker 1's FsmStateAction interface (Reset / OnEnter / OnUpdate / OnExit) and a distinct Kitawolf.PlayMaker1.XR namespace. Status and pose can run once or continuously; motion, tracking events and swing detection run while the state is active, and haptics execute once on state entry. Motion values represent the last valid observation while a state was active; gate use on the validity flag and don't treat inactive-state outputs as live input. They do not modify the original actions or the SDK.

## Four quick controller examples

Use these PlayMaker 1 recipes with a source of tracked controller input. In the Action Browser, open **Kitawolf / XR**. Create the named FSM variables, select them in the corresponding action fields and watch them in Play Mode. Choose the same `hand` throughout. The examples describe wiring ideas, not a packaged demo.

### Show a controller status light

In a `Watch` state, add `XRGetControllerStatus` with `everyFrame` on. Bind `connected`, `positionTracked` and `rotationTracked` to three Bool variables. Optionally bind `deviceName` to a String. Use the booleans to choose grey for disconnected, amber for connected but missing either tracking flag, and green for both tracked. A connected controller can still lose its pose.

### Move a marker with your hand

Add a small cube under the same tracking-space parent as the tracked controller. In `Follow`, add `XRGetControllerPose` with `everyFrame` on. Bind `poseValid` to a Bool, `position` to a Vector3 and `rotation` to a Quaternion. While valid, copy those values to the cube’s **local** position and rotation each frame. Hide its renderer when invalid. This keeps the marker from jumping to the origin when tracking drops.

### Light a speed indicator

In `Measure`, add `XRGetControllerMotion`. Bind `valid` to a Bool, `velocity` to a Vector3 and `speed` to a Float. Optionally store `angularSpeed` in another Float. Light a trail while valid and above 1 m/s. Turn it off when slow or invalid. The first sample establishes a baseline. Turning in place can raise angular speed in degrees per second without much linear movement.

### Confirm a hit without relying on vibration

In the `Hit` state below, add `XRSendHapticPulse` once on entry. Set `amplitude` to 0.5 and `duration` to 0.1 seconds. Bind `sent` to a Bool. Use a Bool Test after the action to flash the icon if false. Continue the game either way. True means the runtime accepted the request. Only a headset test can confirm what the player felt.

## Two event examples

### Try a tennis swing

The PM1 actions were exercised in Unity with synthetic input. These steps describe a game you can build with them. Field names below match the C# source.

1. Create two FSM states, `Ready` and `Hit`. Add `XROnSwing` to `Ready` and set `hand` to Right, `triggerSpeed` to 2.5 m/s, `resetSpeed` to 0.8 m/s and `cooldown` to 0.3 seconds.
2. Create a `SWING` event, assign it to `swing` and draw the transition `Ready → SWING → Hit`. In `Hit`, flash a racket icon or increment a practice counter.
3. Start still, then make a small swing in a clear space. Watch the active state move to `Hit` once. Return to `Ready` for the next ball. Re-entry resets the detector, so let the hand slow down to arm it again. This detects speed, not ball contact.

### Pause when tracking drops

1. Start with a tracked controller. Add `XROnTrackingChanged` to **both** `Playing` and `Paused`. Set `hand` to Right, `lost` to a new `LOST` event and `acquired` to a new `FOUND` event in each state.
2. Wire `Playing → LOST → Paused` and `Paused → FOUND → Playing`. Run the racket interaction only in `Playing`. Keep the FSM active in `Paused` and show a tracking prompt.
3. Losing position or rotation should pause the interaction. Restoring both should resume it. Each state takes its first sample as a baseline. If tracking can already be absent at startup, check `XRGetControllerStatus` first and choose the initial state using both tracking flags.

### Motion limits

The detector measures controller speed, not a full classification of physical gestures. It requires fresh six-degree-of-freedom tracking. Motion is estimated from Unity's sampled pose, not directly from an IMU. It uses metres and unscaled seconds, rejects samples after a large time gap or abrupt tracking-space jump, and requires a new low-speed sample after invalidity. A recenter can still move coordinates without crossing the jump limit. Reset the motion state when your app recenters or changes tracking origin. Do not use these estimates for safety-critical applications.

### Existing PlayMaker 1 input actions

For ordinary triggers, face buttons, grips, thumbsticks and other input bindings, use PlayMaker 1's PlayerInput actions (for example, PlayerInputGetVector2; see [Hutong's support guidance](https://hutonggames.com/playmakerforum/index.php?topic=26849.0)) rather than duplicating them. Create or import an Input Action Asset, select the correct left/right controller bindings through Unity's Input Actions editor, enable the maps, and use the available PlayMaker 1 input event or value-reading actions. This keeps rebinding, input thresholds and device profiles in Unity's Input System.

If the device-based haptic action reports false on an OpenXR runtime, use the controller's configured haptic action through XR Interaction Toolkit. Capability and duration support differ by runtime. The preview does not manufacture a success result. Bare-hand joints, pinch detection and hand tracking are intentionally separate future work (Unity XR Hands/compatible features).

## Verification

**Windows editor.** Unity 6000.7.1f1 with PlayMaker 1.9.12f1, Input System 6.7.0, XR Management 6.0.0 and OpenXR 1.19.1 compiled all 15 source files. The PlayMaker registry listed ten actions under `Kitawolf/XR`. A saved ten-action FSM reopened with a custom sweet spot, pair window, swing axis and path duration. The original six were also checked with 13 named outputs and three events. The registry and serialized fields were checked programmatically. Visual inspector checks remain open.

**Play Mode.** A local test harness supplied synthetic left and right XR controllers through Unity’s Input System. It checked full and partial tracking, loss and reacquisition, disconnect, invalid inputs, a 4 m/s movement, swing cooldown and rearming. The haptic action returned false with no capable device. The new actions detected rotation-only contact, ordered swing phases and a paired gesture. Recording, replay without tracking, comparison and interrupted capture also ran. No live OpenXR runtime participated. The harness and licensed project are separate from this repository.

**Offline.** The .NET 10 suite passed 82 deterministic assertions with PM1 and Unity API doubles.

Offline suite (no Unity, PlayMaker license, external NuGet packages, or GitHub Actions required):

```sh
dotnet run --project playmaker1-xr/Tests/Offline/PlayMaker1XR.CoreTests.csproj --configuration Release
```

Requires .NET 10 SDK. The offline suite compiles the actual source against small purpose-built **PlayMaker 1 API test doubles** and exercises its math and control flow. It cannot prove the SDK types, editor discovery, serialization, OpenXR runtime or real-device behaviour. Only import Runtime into Unity.

### Unity and hardware acceptance checklist

- [x] In a clean PlayMaker 1 project, Unity compiles all 15 Runtime C# files without errors.
- [ ] All ten actions are discoverable; inspector variable/event fields and defaults behave correctly.
- [x] Save and reload the test FSM and scene; serialized assignments remain intact.
- [ ] Left/right controllers report correctly; disconnect/reconnect, tracking loss and state re-entry do not produce stale data or spurious swing events.
- [ ] Pose is valid only with position **and** rotation tracked. Tester verifies physical handedness and local tracking origin.
- [ ] Motion output zeroes on invalidity, gaps, device changes and app-controlled recenter. Sustained, slow, and repeated swings produce expected events without runaway repetition.
- [ ] Short haptic pulse plays on the intended controller; unsupported devices return false without exception.
- [ ] Run the same scenes on each device/SDK combination before recording it as supported. Use XRI simulation first if available, then actual headset testing.

Reference sources: [PlayMaker 1.9.12f1 release](https://docs.hutonggames.com/blog/2026/10/13/playmaker-1912f1/), [PlayMaker 1 custom action walkthrough](https://hutonggames.com/playmakerforum/index.php?topic=21156.0), [PlayMaker 1 PlayerInput support](https://hutonggames.com/playmakerforum/index.php?topic=26849.0), [Meta controller input](https://developers.meta.com/vr/documentation/unity/unity-ovrinput/), [Unity XR controller API](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.4/api/UnityEngine.InputSystem.XR.XRController.html) and [XR haptic capability](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/XR.InputDevice.SendHapticImpulse.html).

## Licence

The source preview and its offline tests are under the [MIT licence](LICENSE). Third-party packages and PlayMaker itself are not included.
