# Motion Yard

A Kitawolf Studios training lab with six desktop exercises for learning the ten Kitawolf XR actions in PlayMaker. Press Space to watch a guided run, then Enter to try it yourself. Both modes feed synthetic controllers through Unity's Input System. Keep physical XR controllers disconnected.

## Build your copy

1. In a fresh Unity project install your licensed PlayMaker and enable the Input System with dynamic updates. Follow the [PM1](../../playmaker1-xr/README.md) or [PM2](../../playmaker2-xr/README.md) setup guide. You don't need a headset, a running XR loader or XR Interaction Toolkit for this sample.
2. Copy the matching **Runtime** folder into Assets. Leave the other pack, Tests and legacy scripts outside Unity.
3. Create `Assets/MotionYard`. Copy [Shared](Shared/) and exactly one of [PM1](PM1/) or [PM2](PM2/) into it together. Keep the Editor subfolders and all three .shader files intact. Don't import this entire repository into Assets.
4. After compilation, choose **Tools → Kitawolf → Build Motion Yard**. Save any open scene if prompted. The generator creates and opens `Assets/MotionYardGenerated/Motion Yard.unity`. It also creates six ordinary prefab assets, a shared bowling pin mesh and 21 materials. Back up and move that folder before regenerating. The generator refuses to overwrite it.
5. Press Play and focus the Game view. Use **1–6** or the tabs to switch stations. **Space** demonstrates the current move. **Enter** starts manual practice after a short settling interval. **R** restores a fresh instance of the selected prefab. Switching stations also resets the attempt.

## Try these moves

| Station | Manual controls after Enter | What to watch in PlayMaker |
| --- | --- | --- |
| 1 · Signal | Tap T, wait a moment, then tap T again. | XROnTrackingChanged sends LOST into Paused. A second listener sends FOUND on recovery. |
| 2 · Stroke | Drag left from centre, then reverse past centre to the right. | XRWatchSwingPhases stays in Practice through the backswing and reversal. Only the final FOLLOW THROUGH advances the graph. |
| 3 · Paddle | Drag horizontally through screen centre. | XRToolContact sends HIT. Relative velocity changes the ball's arc. XRSendHapticPulse has zero amplitude to demonstrate the false result safely. |
| 4 · Bowling | Hold still briefly, then swipe quickly across the board. | XROnSwing sends ROLL above 1.2 m/s. The stored speed controls a straight roll and an animated pin response. Any direction works. |
| 5 · Air ink | Start dragging a loop as Practice begins. Try T mid-drawing to interrupt. | XRMotionPath records 1.5 seconds, sends DRAWN, then reads the same path variable in Replay. CAST completes the spell. INTERRUPTED catches failed capture or replay. This records any shape. |
| 6 · Clap | Hold C once Practice begins. | XRPairedGesture watches the two opposing hand directions together. CLAP lifts the gate. |

## Edit an example

Open **Air ink.prefab** outside Play Mode and inspect its FSM in PlayMaker. Follow PRACTICE from Ready, then select Practice and find the Record action. Change Duration to 2, leave the path string bound to the same variable as Replay, save, and try a slower drawing. Edit the prefab to keep changes across resets. In Play Mode select the active object named **Air ink / inspect my FSM** to watch the transitions.

In PM1, the initial path string reads **Awaiting recording** so PlayMaker can validate the required field. DRAWN only fires after the recorder replaces this text with a valid path.

The separate **Controller readings** FSM runs XRGetControllerStatus, XRGetControllerPose and XRGetControllerMotion. Its variables drive the status panel and mint hand. The ivory hand visual follows the synthetic left input. TrainingYard supplies input, chooses prefabs, sends PRACTICE and animates the results. The PlayMaker graphs decide when a move succeeds. Keep the state and variable names if reusing the display code. The sports props are scripted illustrations with no rigid-body simulation.

## Customize the studio

Try a landscape Game view. The controller panel shows tracking and live speed, and the lower strip names the active FSM state. Each station also has a number and title so you can follow the examples without relying on color.

To change a single light strip, select its material in the generated folder. For matching tab and court colors across builds, edit the six hex values in `TrainingYard.Palette` before generating. The lab uses three small shaders for enamel and light strips, soft contact shadows and the sunset outside the windows. They use a fixed lighting model so you can inspect the same scene in the built-in renderer and URP without configuring a volume or changing project settings. The shadows are visual guides, not a physics simulation.

The reusable props and layout are in `Shared/Editor/Studio.cs`. To change the exercises instead, edit the generated PlayMaker graphs or [Plan.cs](Shared/Editor/Plan.cs). Back up any edited prefabs before rebuilding.

## Verification

Tested in separate Windows Unity 6000.7.1f1 projects with PlayMaker 1.9.12f1 (built-in renderer) and 2.0.4f1 (URP), Input System 6.7.0 and OpenXR package 1.19.1. Each editor generated and reopened the scene and six prefabs. Guided Play Mode runs checked tracking recovery, follow-through, contact, pin movement, recording and replay, and the gate. Synthetic keyboard events also exercised station switching, Enter, tracking loss and recovery, reset, clap, interrupted capture and a guided retry. For a smoke test, run each guide and check for Success, reset, and watch the corresponding prefab instance in PlayMaker. The standalone action suites passed 82 PM1 and 90 PM2 assertions.

The PM1 batch log also showed an initialization exception in Unity Search previously reproduced in an empty project. It did not stop the station checks.

The demo is intended for the editor. No live OpenXR runtime, Meta XR Simulator, Android build, physical headset or vibration validation. The scripts use the [same MIT terms](../../playmaker2-xr/LICENSE) as the XR packs. Unity and PlayMaker are separate products and are not included.
