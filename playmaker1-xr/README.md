# Kitawolf PlayMaker 1 XR Actions

**Experimental source preview.** New actions for PlayMaker **1** using Unity's Input System XR controller layout and Unity XR's device haptic API, with OpenXR as the intended runtime. This folder is separate from the original [Oculus Go / Gear VR actions](../oculus%20go%20and%20gear%20vr/Readme.md). It is not a replacement for those projects, a complete Unity project, or a Unity Asset Store release. PlayMaker 1 and 2 custom actions have different interfaces: import only the folder for your licensed major version.

## Compatibility targets

| Target | Intended support | Verification status |
| --- | --- | --- |
| PlayMaker 1.9.12f1, Unity 6.3 LTS, compatible Input System and OpenXR packages | New action APIs and XR controller data | Documented API shapes and deterministic tests against test doubles only; actual editor compile/import outstanding |
| Quest 3 / 3S | Primary target using a supported OpenXR controller profile | Headset tests outstanding |
| Quest 2 / Quest Pro | Compatibility target on a supported SDK/OS combination | Headset tests outstanding |
| Original Quest | Legacy-only; not a supported modern target | No test or support claim |
| Other OpenXR controllers | Possible when tracked controller layouts and capabilities are available | Per-device tests required |
| PlayMaker 2 | Use the separate PM2 preview PR | Different API; not interchangeable |
| Go, Gear VR | Use the separate original folder | Original implementation preserved |

Quest 1 is no longer a current SDK target. Meta has also announced the end of feature development on Quest 2 and Quest Pro with SDK v213 in March 2027; keep a compatible SDK version for that audience and test the actual devices. See [Meta's Quest 1 SDK guidance](https://developers.meta.com/vr/blog/managing-meta-quest-1-guidance-developers/) and [Quest 2/Pro lifecycle notice](https://developers.meta.com/vr/blog/meta-quest-2-quest-pro-end-of-feature-development-what-to-know/).

## Install for a test project

1. Create a separate Unity 6.3 LTS project (or a copy of an existing project), install your licensed PlayMaker 1 (target 1.9.12f1), and confirm a normal FSM works.
2. In Package Manager, install compatible Unity Input System and OpenXR packages. For Quest, follow [Meta's Unity XR setup](https://developers.meta.com/vr/documentation/unity/unity-xr-plugin/) and enable the proper OpenXR controller interaction profiles on the intended build platform. For mixed reality extensions, use the compatible Unity OpenXR: Meta package if needed.
3. Enable the Input System under Player settings. Restart Unity if prompted. Configure an XR Origin using the Unity XR Interaction Toolkit and its Starter Assets if you need standard poses, interactions or sample controls.
4. Copy **only the `Runtime/` folder** of this preview into `Assets/Kitawolf/PlayMakerXR/`. Do not import the PlayMaker 2 preview, offline test doubles or legacy Go scripts into this new project. Unity will generate asset metadata. Do not copy proprietary SDKs into a public repository.
5. Resolve compilation errors before proceeding. The new actions should appear under **Kitawolf / XR** in the PlayMaker Action Browser. Configure the parameters and assigned FSM variables/events before entering Play Mode.
6. Verify on the actual target headset and controller using the checklist below. Do not advertise device support based only on the offline tests.

## Actions

| Action | Use |
| --- | --- |
| [XRGetControllerStatus](Runtime/XRGetControllerStatus.cs) | Choose left/right controller; read connection, independent position/rotation tracking flags, and optional display name. |
| [XRGetControllerPose](Runtime/XRGetControllerPose.cs) | Read 6DoF pose in tracking coordinates. Use the validity flag before applying position/rotation. Invalid data is reset to zero/identity. |
| [XRGetControllerMotion](Runtime/XRGetControllerMotion.cs) | Estimate tracking-space velocity, linear speed and optional angular speed from consecutive valid poses. Outputs reset on invalid tracking, controller changes, clock gaps and large discontinuities. |
| [XROnTrackingChanged](Runtime/XROnTrackingChanged.cs) | Send FSM events only on acquired/lost full pose tracking transitions. Initial observation is a baseline, not an event. |
| [XROnSwing](Runtime/XROnSwing.cs) | Detect a low-to-high linear speed crossing, with separate re-arm threshold and cooldown. No repeated event while held above threshold. |
| [XRSendHapticPulse](Runtime/XRSendHapticPulse.cs) | Request a single short vibration, with explicit controller selection and capability checks. Output indicates the runtime accepted the request, not that physical feedback was felt. |

All actions use PlayMaker 1's FsmStateAction interface (Reset / OnEnter / OnUpdate / OnExit) and a distinct Kitawolf.PlayMaker1.XR namespace. Status and pose can run once or continuously; motion, tracking events and swing detection run while the state is active, and haptics execute once on state entry. Motion values represent the last valid observation while a state was active; gate use on the validity flag and don't treat inactive-state outputs as live input. They do not modify the original actions or the SDK.

### Example: a motion-triggered interaction

Create an FSM state `Wait for swing`. Add `XROnSwing` and select Right (or Left). Assign `SWING` to the event field, with a transition into `React`. Start with threshold 2.5 m/s, re-arm 0.8 m/s, cooldown 0.3 s, and adjust for your game's comfortable gestures. Have the React state perform an effect; optionally add a single `XRSendHapticPulse` (0.5 amplitude, 0.1 s). Transition back to the waiting state only when ready. Test using small, comfortable gestures with a clear play area.

The detector measures controller speed, not a full classification of physical gestures. It requires fresh six-degree-of-freedom tracking. Motion is estimated from Unity's sampled pose, not directly from an IMU. It uses metres and unscaled seconds, rejects samples after a large time gap or abrupt tracking-space jump, and requires a new low-speed sample after invalidity. A recenter can still move coordinates without crossing the jump limit. Reset the motion state when your app recenters or changes tracking origin. Do not use these estimates for safety-critical applications.

### Existing PlayMaker 1 input actions

For ordinary triggers, face buttons, grips, thumbsticks and other input bindings, use PlayMaker 1's PlayerInput actions (for example, PlayerInputGetVector2; see [Hutong's support guidance](https://hutonggames.com/playmakerforum/index.php?topic=26849.0)) rather than duplicating them. Create or import an Input Action Asset, select the correct left/right controller bindings through Unity's Input Actions editor, enable the maps, and use the available PlayMaker 1 input event or value-reading actions. This keeps rebinding, input thresholds and device profiles in Unity's Input System.

If the device-based haptic action reports false on an OpenXR runtime, use the controller's configured haptic action through XR Interaction Toolkit. Capability and duration support differ by runtime. The preview does not manufacture a success result. Bare-hand joints, pinch detection and hand tracking are intentionally separate future work (Unity XR Hands/compatible features).

## Verification

The initial 56 deterministic checks passed on .NET 10.0.405 using PM1 and Unity API doubles. Native PlayMaker 1 editor and real headsets have not yet been tested.

Offline suite (no Unity, PlayMaker license, external NuGet packages, or GitHub Actions required):

```sh
dotnet run --project playmaker1-xr/Tests/Offline/PlayMaker1XR.CoreTests.csproj --configuration Release
```

Requires .NET 10 SDK. The offline suite compiles the actual source against small purpose-built **PlayMaker 1 API test doubles** and exercises its math and control flow. It cannot prove the SDK types, editor discovery, serialization, OpenXR runtime or real-device behaviour. Only import Runtime into Unity.

### Unity and hardware acceptance checklist

- [ ] In a clean PlayMaker 1 project, Unity compiles all nine Runtime C# files without errors.
- [ ] All six actions are discoverable; inspector variable/event fields and defaults behave correctly.
- [ ] Save and reload the FSM/scene; serialized assignments remain intact.
- [ ] Left/right controllers report correctly; disconnect/reconnect, tracking loss and state re-entry do not produce stale data or spurious swing events.
- [ ] Pose is valid only with position **and** rotation tracked. Tester verifies physical handedness and local tracking origin.
- [ ] Motion output zeroes on invalidity, gaps, device changes and app-controlled recenter. Sustained, slow, and repeated swings produce expected events without runaway repetition.
- [ ] Short haptic pulse plays on the intended controller; unsupported devices return false without exception.
- [ ] Run the same scenes on each device/SDK combination before recording it as supported. Use XRI simulation first if available, then actual headset testing.

Reference sources: [PlayMaker 1.9.12f1 release](https://docs.hutonggames.com/blog/2026/10/13/playmaker-1912f1/), [PlayMaker 1 custom action walkthrough](https://hutonggames.com/playmakerforum/index.php?topic=21156.0), [PlayMaker 1 PlayerInput support](https://hutonggames.com/playmakerforum/index.php?topic=26849.0), [Meta controller input](https://developers.meta.com/vr/documentation/unity/unity-ovrinput/), [Unity XR controller API](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.4/api/UnityEngine.InputSystem.XR.XRController.html) and [XR haptic capability](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/XR.InputDevice.SendHapticImpulse.html).

## Licence

The source preview and its offline tests are under the [MIT licence](LICENSE). Third-party packages and PlayMaker itself are not included.
