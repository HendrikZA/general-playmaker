# Oculus Go and Gear VR actions

These custom PlayMaker actions were originally developed for Oculus Go and Samsung Gear VR. They use legacy Oculus controller and headset APIs. They are retained to help maintain older Unity projects; they have not been tested against current Unity, PlayMaker or Meta XR/OpenXR releases.

## Requirements

- An existing Unity project configured for the target legacy headset.
- A compatible version of PlayMaker.
- The legacy Oculus Unity Utilities / Oculus Integration package that provides `OVRInput` and `OVRManager`.
- A headset and controller for on-device validation.

Use SDK versions already known to work with your project. Meta [ended Gear VR development support in newer SDK releases](https://developers.meta.com/vr/blog/gear-vr-app-development-no-longer-supported-from-sdk-suite-142-and-future-versions/). Its historical [Gear VR controller documentation](https://developers.meta.com/vr/blog/developing-for-the-gear-vr-controller/) explains the original input API. The current [legacy Integration import guidance](https://developers.meta.com/vr/documentation/unity/unity-import/) is useful for context, but does not guarantee compatibility with these older devices. Do not import the latest SDK into a working legacy project solely for these actions.

## Installation

1. Back up the existing Unity project or make a separate test copy.
2. Import compatible PlayMaker and Oculus SDK versions into that project.
3. Ensure the scene contains an enabled `OVRManager` component. If the project's existing camera rig already has one, use that rather than adding another.
4. Use **Code → Download ZIP** on the [repository](https://github.com/HendrikZA/general-playmaker), extract it, and copy the required `.cs` files into an `Assets/` subfolder in Unity. Alternatively, open an individual script on GitHub and download its raw file.
5. Wait for Unity to compile and check the Console for errors. Open a PlayMaker FSM and look in the **Input** category of the [Action Browser](https://docs.hutonggames.com/actions/action-browser/).
6. Add the desired action, configure its event or variable fields and connect any events to FSM transitions. Test on the intended headset/controller.

## Action reference

| Script | Purpose |
| --- | --- |
| [OculusGoBackButton.cs](OculusGoBackButton.cs) | Back-button press event |
| [OculusGoTriggerButton.cs](OculusGoTriggerButton.cs) | Trigger press and release events |
| [OculusGoDpadButton.cs](OculusGoDpadButton.cs) | Touchpad button press and release |
| [OculusGoDpadDirection.cs](OculusGoDpadDirection.cs) | Directional touchpad presses, including diagonals, with configurable thresholds |
| [OculusGoDpadSwipes.cs](OculusGoDpadSwipes.cs) | Directional swipe events using the Oculus D-pad inputs |
| [OculusGoCapacitiveTouch.cs](OculusGoCapacitiveTouch.cs) | Touchpad axis and directional touch events |
| [OculusGoHMDStatus.cs](OculusGoHMDStatus.cs) | Headset mounted/unmounted events and presence variable |
| [OculusGoInputSource.cs](OculusGoInputSource.cs) | Left/right tracked remote or headset-only input detection |
| [OculusGoPhysics.cs](OculusGoPhysics.cs) | Controller rotation, position, velocity and acceleration values reported by the SDK |
| [OculusGoRotationAndDirection.cs](OculusGoRotationAndDirection.cs) | Rotation and pointing-direction events with configurable thresholds |
| [OculusGoButtonDown.cs](OculusGoButtonDown.cs) | Original combined controller action |

The original combined action remains available for existing projects. Prefer individual actions for new FSMs so that you only configure the events and variables you need. The Oculus Go and Gear VR remotes are three-degrees-of-freedom controllers; SDK position values do not establish full positional tracking.

## Example: react to the trigger

- Add an FSM with a state called **Wait for trigger**.
- Add `OculusGoTriggerButton` from the Input category.
- Create an FSM event such as `TRIGGER_PRESSED` and assign it to the action's trigger-press field.
- Connect that event to a second state, such as **Interact**, and configure the second state's behaviour.
- Run the scene on the target headset and confirm the transition occurs when the trigger is pressed.

## Troubleshooting

- If `OVRInput` or `OVRManager` is missing, check that the compatible Oculus SDK is imported.
- If PlayMaker types such as `FsmStateAction` are missing, check that PlayMaker is installed and compiles.
- If the custom actions do not appear, resolve Unity Console compilation errors first and look under Input.
- If events do not fire, check that the headset/controller is active, the scene has an enabled `OVRManager`, the event fields are assigned, and the FSM is in the expected state.
- For touchpad directions, verify the axis values observed on your specific device before adjusting sensitivity thresholds.

These steps are a documentation aid, not a new hardware compatibility or runtime test.

## Contact and license

Feedback and questions: the PlayMaker forums (HendrikB), or the [repository's issue tracker](https://github.com/HendrikZA/general-playmaker/issues). Include the versions, hardware and steps needed to reproduce the problem.

The original custom actions are distributed under the [MIT license](LICENSE).
