# PlayMaker actions for Unity XR

[![PlayMaker 1 Unity-tested preview](https://img.shields.io/badge/PlayMaker_1-Unity--tested_preview-286746)](playmaker1-xr/README.md#verification)
[![PlayMaker 2 Unity-tested preview](https://img.shields.io/badge/PlayMaker_2-Unity--tested_preview-286746)](playmaker2-xr/README.md#verification)
![10 actions per pack](https://img.shields.io/badge/actions_per_pack-10-3569a8)
![Quest hardware unverified](https://img.shields.io/badge/Quest_hardware-unverified-565c65)

PlayMaker helped me get started making games and learning to code. Years ago, I shared my Oculus Go actions and heard from developers who used them in their own games. That meant a lot to me. I wanted to give something back to the PlayMaker community with these new Unity XR packs for PlayMaker 1 and 2. I hope they help you bring your own ideas to life.

I maintain this project in my spare time as a hobby. I don’t expect in-game credit or personal acknowledgement. Please keep the MIT licence and copyright notice when redistributing the source or substantial portions of it.

## What’s included

Build controller-driven finite state machines in Unity with ten free, MIT-licensed C# actions for each PlayMaker version. Read controller status, pose and motion, react to tracking changes and swings, or request a haptic pulse. The previews use Unity’s Input System and XR APIs, with OpenXR as the intended runtime for Meta Quest and other controllers.

## Choose your pack

| Project | Copy into your project's Assets folder | Test evidence |
| --- | --- | --- |
| [PlayMaker 1](playmaker1-xr/README.md) | [playmaker1-xr/Runtime](playmaker1-xr/Runtime/) | Unity 6000.7.1f1 with PlayMaker 1.9.12f1. All ten actions compiled and registered. Synthetic Play Mode tests and 82 offline assertions passed. |
| [PlayMaker 2](playmaker2-xr/README.md) | [playmaker2-xr/Runtime](playmaker2-xr/Runtime/) | Unity 6000.7.1f1 with PlayMaker 2.0.4f1. All ten actions compiled and registered. Synthetic Play Mode tests and 90 offline assertions passed. |
| [Oculus Go and Gear VR](oculus%20go%20and%20gear%20vr/Readme.md) | Select the original scripts using the legacy guide | 11 preserved actions for older projects. |

Start with a fresh project and the matching licensed PlayMaker version. **Copy only one modern Runtime folder.** Leave the offline test doubles, other PlayMaker version and legacy scripts outside the project. The guides cover setup, example FSMs, local test commands and device checks.

## Motion Yard | Hands-on preview

[Build the courtyard](Samples/MotionYard/README.md) · [Eight illustrated walkthroughs](Samples/MotionYard/Walkthroughs/README.md) · [Test results](Samples/MotionYard/README.md#verification)

I find it easier to see how an action works when I can open the FSM and have a look around. So I've put together eight little examples you can try with a mouse and keyboard. If you're new to PlayMaker, start with Bowling. Finish the swing and hang on to the ball. Watch the board on your right, then try letting go at the prompt.

[<img src="Samples/MotionYard/Walkthroughs/Media/04.jpg" alt="Bowling on desktop with synthetic controller input" width="420">](Samples/MotionYard/Walkthroughs/04.md)

All eight examples passed our desktop tests with simulated input in both PlayMaker versions. We checked the PM1 views and tracked poses in Meta XR Simulator v210 with a simulated Quest 3 and two Touch Plus controllers. Full XR gestures still need testing. **We haven't tested on a physical Quest yet.** If you give it a go, I'd love to hear [how you got on](https://github.com/HendrikZA/general-playmaker/issues). Please include your headset, Unity and PlayMaker versions, which example you tried and what happened.

## Motion projects

[Build a tennis contact sensor, bowling coach, replayable spell or paired rowing gesture](MOTION.md). The four new actions are `XRToolContact`, `XRWatchSwingPhases`, `XRMotionPath` and `XRPairedGesture`. They use the same dependencies as the original six. You still need the matching PlayMaker licence.

## First FSMs

Try the [four controller examples](playmaker1-xr/README.md#four-quick-controller-examples) for a status light, moving marker, speed indicator and haptic fallback. Then wire a tennis swing or pause on tracking loss using the [PM1 walkthroughs](playmaker1-xr/README.md#two-event-examples) or the [PM2 walkthroughs](playmaker2-xr/README.md#try-a-tennis-swing).

## Legacy compatibility

**Legacy VR hardware:** these scripts were written for Oculus Go and Gear VR using the Oculus Unity Utilities / Oculus Integration APIs (`OVRInput` and `OVRManager`). They are preserved for existing projects and reference. Compatibility with Unity 6, current PlayMaker releases, Meta XR SDK, OpenXR, or Quest devices has not been verified. This repository is not a complete Unity project and does not include third-party SDKs.

- [Installation, action reference and troubleshooting](oculus%20go%20and%20gear%20vr/Readme.md)
- [Browse the C# actions](oculus%20go%20and%20gear%20vr/)
- [MIT license for the original actions](oculus%20go%20and%20gear%20vr/LICENSE)

The smaller actions cover trigger and back buttons, touchpad presses and swipes, capacitive touch and direction, connected input source, headset mount status, and controller motion. The combined `OculusGoButtonDown.cs` action is retained for existing FSMs.

## Feedback and contributions

If something goes wrong, [open an issue](https://github.com/HendrikZA/general-playmaker/issues) with your Unity and PlayMaker versions, the action you used and steps to reproduce it. A screenshot or error log can help. Please remove private details first. I’ll do my best to help when I can.

Suggestions and [pull requests](https://github.com/HendrikZA/general-playmaker/pulls) are welcome. Please read the [contribution guide](CONTRIBUTING.md) and be kind and respectful to each other.

Unity, PlayMaker and other third-party dependencies are obtained separately under their respective terms.
