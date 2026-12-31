# Four motion examples for PlayMaker XR

Choose [PlayMaker 1](playmaker1-xr/README.md) or [PlayMaker 2](playmaker2-xr/README.md) and install only that pack’s Runtime folder. Search for the action name under **Kitawolf / XR** in PM1 or **KitawolfXR** in PM2. The recipes below use PM1 field names. PM2 uses the same names with a leading underscore in source, for example `_contact`.

Create the events and output variables before pressing Play. Use one tracking space for both hands and the ball, in metres. Right is +X, Up is +Y and Forward is +Z, relative to that space. These axes do not follow the player’s gaze. Choose the player’s actual hand and adjust for your game’s orientation. Use small, comfortable gestures with clear space. Never strike controllers together.

## Tennis or golf contact with XRToolContact

**Goal** — light a practice ball when a racket or club head crosses it, even if the controller barely moves.

1. Make a `Watch ball` state. Add `XRToolContact` and choose `hand`. For a first test use a stationary ball, with its centre entered in `ball` as a Vector3 in tracking space. For a moving ball, update that variable before the action runs each frame. With a scaled or moved rig, convert from world coordinates first.
2. Place an imaginary sphere at the racket’s sweet spot. Try `offset` = (0, 0, 0.35) in controller-local metres, `toolRadius` = 0.05 and `ballRadius` = 0.033. Align the offset with your model. For a club, move the offset to the club head and adjust both radii.
3. Bind `point` and `relativeVelocity` to separate Vector3 variables. Set `contact` to `HIT`. Wire `Watch ball → HIT → Flash` and show a spark at the returned point. Start clear of the ball. Contact fires on entry and rearms after separation. Read outputs on the event, as they retain the last hit.

The action sweeps the offset sphere against one other sphere. It interpolates the controller’s rotation on the shortest arc in steps of at most 5°, then solves each straight segment against the moving ball. It reports an estimated ball-surface point and tool-centre velocity minus ball velocity in m/s. It does not apply forces. Glancing hits, very small targets, curved ball paths or motion outside the sampled interval can be missed. Both radii must be positive and at most 1 m. The offset is limited to 3 m. Changing geometry or moving the ball over 2 m in one frame resets the baseline.

## Bowling or golf rhythm with XRWatchSwingPhases

**Goal** — move a three-step coaching indicator from back to forward to finish.

1. Enter `Coach` at a comfortable neutral position. Set `hand` and choose the intended delivery `direction`. For a forward bowling stroke, start with Forward. For a sideways golf drill try Left or Right.
2. Start with `backDistance` = 0.15, `reversal` = 0.04, `followDistance` = 0.10 metres and `timeout` = 2 seconds. Assign `backswing` to `BACK`, `forwardSwing` to `DRIVE` and `followThrough` to `FINISH`.
3. Keep the watcher active. For a simple first FSM, use only `FINISH` as a transition and watch the other events in the event log. For a three-light display, route notifications to a separate display FSM without leaving the watcher state. Leaving the watcher resets the sequence.

The action measures displacement along the chosen axis. It first looks for travel behind the starting point. Reversal measures forward movement from the furthest back point. A later sample beyond the starting point by the follow distance completes the sequence. A timeout after `BACK` cancels it. The next baseline is taken at the current hand position. Re-enter the state at neutral for another drill. Keep the reversal positive and no larger than the back distance. Use positive distances up to 5 m and a timeout up to 30 s. This is a rhythm cue, not a technique score.

## Draw a spell or replay a stroke with XRMotionPath

**Goal** — draw a rune, replay a glowing trail, then compare a second attempt.

1. Create a String `Rune`, a Vector3 `Tip` and a Float `Difference`. Add `XRMotionPath` in each of three states. Bind `path`, `position` and `errorMetres` to those variables in every state. Choose the same `hand` and set `duration` to 1.5 seconds. Route `failed` to a retry prompt.
2. In `Draw`, set `mode` to Record. Draw a small V. Route `completed` to `Show`. A successful recording replaces `Rune`. An interruption leaves the previous recording intact.
3. In `Show`, use Replay and move a marker to `Tip` in tracking space each frame. Replay uses the stored timing and positions, without a live controller. On completion, wait for a button press before starting `Try again`.
4. In `Try again`, use Compare. Draw the V again. On `completed`, read `Difference`. A smaller value means closer paths. Try a different shape to see the difference. Choose a game threshold only after collecting examples. For two-handed spells, use separate left and right watchers and separate variables, or use the paired action below for a simpler cue.

Record and Compare run for 0.1–8 unscaled seconds. Each operation runs once per entry. Recording samples position at up to about 30 Hz plus the final point, bounded to 256 samples. The reusable string begins with `XR1` followed by semicolon-separated `seconds,x,y,z` rows using invariant decimals. Compare reports root-mean-square distance in metres across 33 evenly spaced fractions of each stroke after subtracting each starting position. It retains differences in orientation, scale and relative timing. It does not classify gestures. The error is −1 until a successful comparison. Treat recordings as motion data and keep them local unless players choose to share them.

## Two-hand spells, claps and rowing with XRPairedGesture

**Goal** — trigger one effect for two coordinated movements.

1. Put `XRPairedGesture` in a listening state. For a virtual clap, set `leftDirection` to Right and `rightDirection` to Left. Start apart and move inward just a little. Leave plenty of space between the controllers. The detector checks direction and timing, not physical contact.
2. Try `speed` = 0.6 m/s, `resetSpeed` = 0.2 m/s, `window` = 0.15 seconds and `cooldown` = 0.4 seconds. Assign `gesture` to `CAST`. Show a flash when both hands reach the requested directional speeds within the window.
3. For a shield spell choose Up for both hands. For rowing choose Back for both and use the event to play a paddle animation. For a spreading spell, choose Left for the left hand and Right for the right hand.

Both hands must first slow below the reset speed. A late second movement, a completed pair or a return to rest clears the pending pair. Re-arm by slowing both hands. A zero window requires the same sample. Use a window of 0–2 s, cooldown of 0–30 s and a positive speed up to 100 m/s above the nonnegative reset speed. Cooldown applies while the action remains active. If you transition out on the event, add a separate wait before re-entry when needed.

## Tracking and test limits

These actions require valid position and rotation for live input. Tracking loss, device or hand changes, gaps over 0.25 seconds, jumps over 0.65 m or rotations over 120° break continuity. Interrupted recordings fail. Other detectors start from a fresh baseline. Restart the listening state after recentering, changing settings or switching tracking spaces.

The PM1 and PM2 synthetic tests exercise the actions and FSM events. The game recipes are examples you build yourself. If you'd like to open a working FSM first, try [Motion Yard](Samples/MotionYard/README.md#verification). We've tried the garden in the Quest 3 simulator. We haven't tested these examples on a headset or in an Android build.

For [ordinary grab and throw](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@2.0/api/UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable.html), start with Unity XR Interaction Toolkit. For [general motion statistics](https://docs.hutonggames.com/actions/transform-actions/tracking-actions/), see PlayMaker’s transform tracking actions. Unity explains [why sweep-based CCD misses rotation](https://docs.unity.cn/6000.3/Documentation/Manual/sweep-based-ccd.html). For broader gesture recognition, see projects such as [VR Infinite Gesture](https://github.com/edwonedwon/VR-Infinite-Gesture). None of these are bundled here.
