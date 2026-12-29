# General PlayMaker Actions

A small collection of custom C# actions for [PlayMaker](https://docs.hutonggames.com/actions/) in Unity. The original actions target Oculus Go and Samsung Gear VR input, allowing controller and headset events to be used directly in PlayMaker finite state machines (FSMs).

## Modern XR previews

- [PlayMaker 1 / OpenXR source preview](playmaker1-xr/README.md): six modern controller actions; offline checks pass, Unity and headset validation remains outstanding.
- [PlayMaker 2 / OpenXR source preview (separate PR)](https://github.com/HendrikZA/general-playmaker/pull/3): retained as experimental; the maintainer does not currently have a PM2 licence for native editor testing. Offline checks pass but Unity/headset compatibility is not verified.

Both packs are version-specific and must be imported separately. They do not change the original Go/Gear VR actions.

## Legacy compatibility

**Legacy VR hardware:** these scripts were written for Oculus Go and Gear VR using the Oculus Unity Utilities / Oculus Integration APIs (`OVRInput` and `OVRManager`). They are preserved for existing projects and reference. Compatibility with Unity 6, current PlayMaker releases, Meta XR SDK, OpenXR, or Quest devices has not been verified. This repository is not a complete Unity project and does not include third-party SDKs.

- [Installation, action reference and troubleshooting](oculus%20go%20and%20gear%20vr/Readme.md)
- [Browse the C# actions](oculus%20go%20and%20gear%20vr/)
- [MIT license for the original actions](oculus%20go%20and%20gear%20vr/LICENSE)

The smaller actions cover trigger and back buttons, touchpad presses and swipes, capacitive touch and direction, connected input source, headset mount status, and controller motion. The combined `OculusGoButtonDown.cs` action is retained for existing FSMs.

## Feedback

For a bug report, please include the Unity, PlayMaker and Oculus SDK versions, the headset/controller used, expected behaviour, and a minimal reproduction. Historical support was also available on the PlayMaker forums under **HendrikB**.

The original 2020 MIT notice is preserved. Unity, PlayMaker and Oculus SDK dependencies are obtained separately under their respective terms.
