# SAIN 4.5.1 for solo SPT 5.0.0

Solarint created SAIN. This branch follows [Chazut's 4.5.1 base](https://github.com/Chazut/SAIN/tree/2d1d9257dbb3af535e9189e6181311f6355aec27) through [Orthrus88's PR 82](https://github.com/Chazut/SAIN/pull/82). NeoMindStd ported the client and server to IL2CPP in [59ff4da](https://github.com/Orthrus88/SAIN/commit/59ff4da7). Orthrus88 verified dependencies and retained the older build in [0bcd63c](https://github.com/Orthrus88/SAIN/commit/0bcd63c07afeeb7a235807ff92a4b5710cdb6989).

OpenAI Codex implemented the following fixes, prepared this fork and ran the original solo checks. The target was EFT 1.3.5.1.48982 with BigBrain 2.0.0 and the SPT 5 build of Waypoints 1.9.0. See the [build guide](README.md) for installation.

## Changes since PR 82

| Area | Behavior |
|---|---|
| Bot removal | [BotSpawnController](../SAIN/Classes/BotManager/BotSpawnController.cs) removes the bot from the registry once, detaches the leave callback and clears group membership before notifying listeners and disposing the bot. |
| Search and combat | [SearchAction](../SAIN/Layers/Combat/Solo/SearchAction.cs) tracks the original event source through disposal. [DogFightAction](../SAIN/Layers/Combat/Solo/DogFightAction.cs) and [SeekCoverAction](../SAIN/Layers/Combat/Solo/Cover/SeekCoverAction.cs) tolerate teardown. [AimDataPatches](../SAIN/Patches/Shoot/AimDataPatches.cs) skips target loss when the owner or player is gone. |
| Hearing | [HearingSensorPatch](../SAIN/Patches/BotHearing/HearingSensorPatch.cs) gates the sound callback directly on IL2CPP. SAIN bots avoid a second hearing pass and excluded bots retain normal hearing. |
| Vision | [VisionPatches](../SAIN/Patches/VisionPatches.cs) filters registration of the regular look task for SAIN bots and retains the visibility distance calculation. The weather override sets the rain and fog outputs to one. Excluded bots keep their regular tasks. |
| Custom presets | [SAINCallbacks](../SAINServerMod/Callbacks/SAINCallbacks.cs) checks edit rights before deletion. [ServerPresetClient](../SAIN/Preset/Server/ServerPresetClient.cs) checks the server acknowledgment. [PresetSync](../SAIN/Preset/Server/PresetSync.cs) changes its cache only after the operation succeeds. |

## Verification and tool credits

OpenAI Codex adapted [gaogao-gao’s PR 83](https://github.com/Chazut/SAIN/pull/83) to IL2CPP in [ExtractAction](../SAIN/Layers/Extract/ExtractAction.cs). SAIN now reports an item transfer once for exits that require one. This avoids triggering the secret-exit discovery callback for unrelated departures. A controlled fixture covered secret, ordinary, empty, equipment and paid exits and checked that a vehicle still starts its countdown. Human discovery in an actual raid remains unverified. Keep SAIN extraction disabled when ORBIT owns extraction.

OpenAI Codex also integrated [gaogao-gao’s PR 84](https://github.com/Chazut/SAIN/pull/84) in [SAINMoverClass](../SAIN/Classes/Bot/Mover/SAINMoverClass.cs). Recalculating a blocked sprint now requests a new route even when the destination stays the same. An offline fixture exercised the mover and path logic with controlled path results. The original sprint kept its stale route in both cases. The updated sprint took an available detour and stopped when no detour existed. Walking already behaved this way. The fixture cannot establish live recovery on every map.

OpenAI Codex developed the automated testing framework and observer during this work. **Raid Driver** started and ended controlled Factory raids and arranged encounters. **Raid Observer** recorded world lifetimes, bot registration, targeting, hits and removal. The original runs used the development versions with SAIN probes. The framework and observer were published separately as [SPT Raid Tools](https://github.com/nanomoeamezao/SPT-Raid-Tools). Neither plugin is required to play.

Two consecutive software-rendered Factory raids paired a BEAR with a SAIN Scav and a USEC with an excluded Scav. Both encounters recorded target acquisition and bullet hits. All four bots were removed before raid exit. Mixed hearing and vision trials checked excluded Scavs against SAIN bots. Offline checks covered preset permissions and resolved 106 patch classes against 105 target methods. Resolving a hook alone cannot confirm live execution.

In the hearing trial, both groups reacted to the loud cue and ignored the weak cue. The SAIN group recorded 1,824 callbacks without entering the vanilla inner handler. In a separate vision trial, all 150 SAIN PMC samples lacked a regular look task and 290 excluded Scav samples retained it. The result and both weather outputs were one in all 10,632 SAIN weather calls.

The server checks exercised read-only, allowlisted and open access, including deletion and WebSocket updates. The client trial exercised the editor shortcut, repaint and a preset round trip. Bot removal and return to menu exercised teardown without forcing every possible interruption of search, cover or aim.

The original trials still showed a missing magazine animation event and a firearm controller exception under forced conditions. Hardware-rendered runs encountered device loss. Successful extraction, long raids, normal GPU performance, grenade reactions and multiplayer remain unverified. Keep an existing working installation available for rollback.
