# PlayMaker actions for Unity XR

[![PlayMaker 1 Unity-tested preview](https://img.shields.io/badge/PlayMaker_1-Unity--tested_preview-286746)](playmaker1-xr/README.md#verification)
[![PlayMaker 2 experimental](https://img.shields.io/badge/PlayMaker_2-experimental-9b5300)](playmaker2-xr/README.md#verification)
![Quest hardware unverified](https://img.shields.io/badge/Quest_hardware-unverified-565c65)

Build controller-driven finite state machines in Unity with six custom C# actions for each PlayMaker version. Read controller status, pose and motion, react to tracking changes and swings, or request a haptic pulse. The previews use Unity’s Input System and XR APIs, with OpenXR as the intended runtime for Meta Quest and other controllers.

## Choose your pack

| Project | Copy into your project's Assets folder | Test evidence |
| --- | --- | --- |
| [PlayMaker 1](playmaker1-xr/README.md) | [playmaker1-xr/Runtime](playmaker1-xr/Runtime/) | Unity 6000.7.1f1 with PlayMaker 1.9.12f1. All six actions compiled and registered. Synthetic Play Mode tests and 56 offline assertions passed. |
| [PlayMaker 2](playmaker2-xr/README.md) | [playmaker2-xr/Runtime](playmaker2-xr/Runtime/) | Experimental implementation based on documented APIs. 50 offline assertions passed. No licensed PlayMaker 2 editor test. |
| [Oculus Go and Gear VR](oculus%20go%20and%20gear%20vr/Readme.md) | Select the original scripts using the legacy guide | 11 preserved actions for older projects. |

Start with a fresh project and the matching licensed PlayMaker version. **Copy only one modern Runtime folder.** Leave the offline test doubles, other PlayMaker version and legacy scripts outside the project. The guides cover setup, example FSMs, local test commands and device checks.

Neither preview has been validated with Meta XR Simulator, a live Quest OpenXR runtime, Android builds or physical headsets. A successful haptic request alone cannot verify vibration. Badges summarize the recorded checks and are updated manually.

## Legacy compatibility

**Legacy VR hardware:** these scripts were written for Oculus Go and Gear VR using the Oculus Unity Utilities / Oculus Integration APIs (`OVRInput` and `OVRManager`). They are preserved for existing projects and reference. Compatibility with Unity 6, current PlayMaker releases, Meta XR SDK, OpenXR, or Quest devices has not been verified. This repository is not a complete Unity project and does not include third-party SDKs.

- [Installation, action reference and troubleshooting](oculus%20go%20and%20gear%20vr/Readme.md)
- [Browse the C# actions](oculus%20go%20and%20gear%20vr/)
- [MIT license for the original actions](oculus%20go%20and%20gear%20vr/LICENSE)

The smaller actions cover trigger and back buttons, touchpad presses and swipes, capacitive touch and direction, connected input source, headset mount status, and controller motion. The combined `OculusGoButtonDown.cs` action is retained for existing FSMs.

## Feedback

For a bug report, please include the Unity, PlayMaker and XR package versions, the headset/controller used, expected behaviour, and a minimal reproduction. Historical support was also available on the PlayMaker forums under **HendrikB**.

The original 2020 MIT notice is preserved. Unity, PlayMaker and Oculus SDK dependencies are obtained separately under their respective terms.
