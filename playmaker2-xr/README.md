# Kitawolf PlayMaker 2 XR Actions

**Unity-tested preview for PlayMaker 2.** All ten actions were tested with synthetic controller input in Unity. You can try these actions in [Motion Yard](../Samples/MotionYard/README.md). We've checked a few controller inputs in Meta XR Simulator. We haven't tested physical tracking, vibration or Android builds yet.

## Compatibility targets

| Target | Intended support | Verification status |
| --- | --- | --- |
| PlayMaker 2.0.4f1, Unity 6000.7.1f1, Input System 6.7.0, OpenXR 1.19.1 | New action APIs and XR controller data | Licensed Windows editor, scene reload and synthetic Play Mode checks passed |
| Quest 3 / 3S | Primary target using a supported OpenXR controller profile | Headset tests outstanding |
| Quest 2 / Quest Pro | Compatibility target on a supported SDK/OS combination | Headset tests outstanding |
| Original Quest | Legacy-only; not a supported modern target | No test or support claim |
| Other OpenXR controllers | Possible when tracked controller layouts and capabilities are available | Per-device tests required |
| PlayMaker 1 | Use the separate PM1 implementation | Different action API |
| Go and Gear VR | Use the original legacy scripts | Original implementation preserved |

Quest 1 is no longer a current SDK target. Meta has also announced the end of feature development on Quest 2 and Quest Pro with SDK v213 in March 2027; keep a compatible SDK version for that audience and test the actual devices. See [Meta's Quest 1 SDK guidance](https://developers.meta.com/vr/blog/managing-meta-quest-1-guidance-developers/) and [Quest 2/Pro lifecycle notice](https://developers.meta.com/vr/blog/meta-quest-2-quest-pro-end-of-feature-development-what-to-know/).

## Install for a test project

1. Create a fresh, isolated Unity project for PlayMaker 2, install your licensed PlayMaker 2, and confirm a normal FSM works.
2. In Package Manager, install compatible Unity Input System and OpenXR packages. For Quest, follow [Meta's Unity XR setup](https://developers.meta.com/vr/documentation/unity/unity-xr-plugin/) and enable the proper OpenXR controller interaction profiles on the intended build platform. For mixed reality extensions, use the compatible Unity OpenXR: Meta package if needed.
3. Enable the Input System under Player settings. Restart Unity if prompted. Configure an XR Origin using the Unity XR Interaction Toolkit and its Starter Assets if you need standard poses, interactions or sample controls.
4. Copy **only the `Runtime/` folder** of this preview into `Assets/Kitawolf/PlayMakerXR/`. Do not import PlayMaker 1, the offline test doubles or the legacy Go scripts into this new project. Unity will generate asset metadata. Do not copy proprietary SDKs into a public repository.
5. Resolve compilation errors before proceeding. Search for the action name in the PlayMaker Action Browser. The PM2 category registry reports **KitawolfXR**. If updating the earlier preview, recheck the hand, direction and path mode on existing actions. Re-add any action whose enum fields are empty and reconnect its variables and events. Configure the parameters and assigned FSM variables/events before entering Play Mode.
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

All actions use PlayMaker 2's BaseAction pattern and a distinct Kitawolf namespace. They do not modify the original actions or the SDK.

### Try a tennis swing

The examples use the C# field names. Synthetic tests covered the actions and their events. Build and test the game interactions in your own scene.

1. Create two FSM states, `Ready` and `Hit`. Add `XROnSwing` to `Ready` and set `_hand` to Right, `_triggerSpeed` to 2.5 m/s, `_resetSpeed` to 0.8 m/s and `_cooldown` to 0.3 seconds.
2. Create a `SWING` event, assign it to `_swing` and draw the transition `Ready → SWING → Hit`. In `Hit`, flash a racket icon or increment a practice counter.
3. Start still, then make a small swing in a clear space. Watch the active state move to `Hit` once. Return to `Ready` for the next ball. Re-entry resets the detector, so let the hand slow down to arm it again. This detects speed, not ball contact.

### Pause when tracking drops

1. Start with a tracked controller. Add `XROnTrackingChanged` to **both** `Playing` and `Paused`. Set `_hand` to Right, `_lost` to a new `LOST` event and `_acquired` to a new `FOUND` event in each state.
2. Wire `Playing → LOST → Paused` and `Paused → FOUND → Playing`. Run the racket interaction only in `Playing`. Keep the FSM active in `Paused` and show a tracking prompt.
3. Losing position or rotation should pause the interaction. Restoring both should resume it. Each state takes its first sample as a baseline. If tracking can already be absent at startup, check `XRGetControllerStatus` first and choose the initial state using both tracking flags.

### Motion limits

The detector measures controller speed, not a full classification of physical gestures. It requires fresh six-degree-of-freedom tracking. Motion is estimated from Unity's sampled pose, not directly from an IMU. It uses metres and unscaled seconds, rejects samples after a large time gap or abrupt tracking-space jump, and requires a new low-speed sample after invalidity. A recenter can still move coordinates without crossing the jump limit. Reset the motion state when your app recenters or changes tracking origin. Do not use these estimates for safety-critical applications.

### Existing PlayMaker Input System add-on

For ordinary triggers, face buttons, grips, thumbsticks and other input bindings, use the existing [PlayMaker InputAction actions](https://docs.hutonggames.com/actions/input-system-actions/input-action-actions/) rather than duplicating them. Create or import an Input Action Asset, select the correct left/right controller bindings through Unity's Input Actions editor, enable the maps, and use PlayMaker's performed/cancelled events or value readers. This keeps rebinding, input thresholds and device profiles in Unity's Input System.

If the device-based haptic action reports false on an OpenXR runtime, use the controller's configured haptic action through XR Interaction Toolkit. Capability and duration support differ by runtime. The preview does not manufacture a success result. Bare-hand joints, pinch detection and hand tracking are intentionally separate future work (Unity XR Hands/compatible features).

## Verification

The .NET 10 offline suite passed 90 assertions, including checks for all 13 typed enum defaults. A separate licensed Unity batch run exercised a stock FSM transition and checked all ten actions through the PlayMaker category registry and action factory. The saved scene reopened with 18 variable bindings and ten event assignments.

Seventeen synthetic Play Mode checks using Input System controllers exercised connection, left and right poses, velocity, tracking loss and reacquisition, swing, backswing, rotation-only tool contact, paired gestures, path recording and replay without tracking. The haptic action returned false with no device. These checks did not exercise the graphical inspector or live XR hardware.

Offline suite (no Unity, PlayMaker license, external NuGet packages, or GitHub Actions required):

```sh
dotnet run --project playmaker2-xr/Tests/Offline/PlayMakerXR.CoreTests.csproj --configuration Release
```

Requires .NET 10 SDK. The offline suite compiles the actual source against small purpose-built **API test doubles** and exercises its math and control flow. It cannot prove the SDK types, editor discovery, serialization, OpenXR runtime or real-device behaviour. Only import Runtime into Unity.

### Unity and hardware acceptance checklist

- [x] In a clean PlayMaker 2 project, Unity compiles all 15 Runtime C# files without errors.
- [x] All ten actions appear in the PlayMaker category registry.
- [ ] Check the graphical Action Browser, inspector fields and collapsed summaries manually.
- [x] Save and reload the scene and verify the FSM assignments.
- [ ] Left/right controllers report correctly; disconnect/reconnect, tracking loss and state re-entry do not produce stale data or spurious swing events.
- [ ] Pose is valid only with position **and** rotation tracked. Tester verifies physical handedness and local tracking origin.
- [ ] Motion output zeroes on invalidity, gaps, device changes and app-controlled recenter. Sustained, slow, and repeated swings produce expected events without runaway repetition.
- [ ] Short haptic pulse plays on the intended controller; unsupported devices return false without exception.
- [ ] Run the same scenes on each device/SDK combination before recording it as supported. Use XRI simulation first if available, then actual headset testing.

Reference sources: [PlayMaker 2 BaseAction](https://docs.hutonggames.com/api/custom-actions/base-action/), [PM2 variable fields](https://docs.hutonggames.com/api/custom-actions/variable-parameters/), [PM2 update modes](https://docs.hutonggames.com/api/custom-actions/update-mode-property/), [PlayMaker 2 action authoring guide](https://docs.hutonggames.com/guides/using-ai-to-create-actions/), [Meta controller input](https://developers.meta.com/vr/documentation/unity/unity-ovrinput/), [Unity XR controller API](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.4/api/UnityEngine.InputSystem.XR.XRController.html) and [XR haptic capability](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/XR.InputDevice.SendHapticImpulse.html).

## Licence

The source preview and its offline tests are under the [MIT licence](LICENSE). Third-party packages and PlayMaker itself are not included.
