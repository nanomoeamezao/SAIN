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

## Combat and hearing on build 48982

OpenAI Codex reproduced two movement problems in solo Factory raids. EFT could issue movement input during SAIN steering and could move a bot back toward the same corner. [The movement guards](../SAIN/Patches/MovementPatches.cs) now check the registered bot, owner, moving path and selected BigBrain layer before suppressing EFT movement or navmesh correction. Excluded bots and bots without a moving SAIN path keep EFT movement.

[Aiming](../SAIN/Classes/Bot/WeaponFunction/AimClass.cs) now applies one scaled offset after setting the target. [Breach and aiming sounds](../SAIN/Patches/BotHearing/BotHearingPatches.cs) follow the playback events on this build. [Ordinary footsteps](../SAIN/Classes/Player/PlayerSoundController.cs) use the footstep animation signal. [Grenade bounces](../SAIN/Patches/HearingPatches.cs) set the 0.35 second collision timer on the grenade callback. The older build keeps its original bindings.

The ordered build, audit, preset, sprint and transfer checks passed. The SPT 5 audit resolved 107 patch classes across 105 target methods. [SPT Raid Tools](https://github.com/nanomoeamezao/SPT-Raid-Tools/tree/8db58237dfb1d92d74933a3614991f87cb64dfbf) verified disposal and menu return in 12 pairs of Factory raids on an isolated installation with software rendering. Some behavior checks had incomplete evidence.

| Trial | Result |
|---|---|
| Combat | Both staged pairs acquired targets and scored hits. The controlled actors took eight bends. The full roster recorded 22,865 steering events, zero concurrent commands and zero position corrections on moving SAIN paths. Five excluded bots moved. Two other bots returned to EFT movement. The staged actors did not demonstrate a full patrol handoff. |
| Aim | All 914 eligible firing samples matched a single offset across solo (337), ORBIT (293) and ORBIT with Personality Mixer (284). Both integrations covered `CheckDistAndRecalc` and direct `RecalcTarget`, target loss and reacquisition, and an excluded shooter. |
| ORBIT | Both staged encounters recorded hits. A controlled bot returned to EFT movement. No duplicate command or active-path correction was recorded. All nine observed personality queries matched SAIN across 13 PMCs. The four remaining PMCs had no observed query. |
| ORBIT with Personality Mixer | All 13 PMCs kept their assigned personality and preset settings. Seven non-PMC controls passed. All ten observed ORBIT queries matched. Three PMCs had no observed query. Both staged encounters recorded hits and two bots resumed ORBIT movement. |
| Playback | Two aiming sounds, eight footsteps and two breaches each produced one SAIN notification and at least one listener reaction. Both silent controls stayed quiet. Three bounces from a released grenade each produced one 35 m notification and a 0.35 second timer. |
| Mixed roles | Excluded Scavs retained the regular look task in 33 of 33 samples. SAIN PMCs had none in 121 samples. SAIN bots recorded 1,724 sound callbacks with zero vanilla inner calls. Both groups reacted to the loud cue and ignored the weak cue. The first pair of mixed encounters had no confirmed hits. Both repeats verified acquisition, hits and removal. |

Six 90-second Factory runs with the lightweight observer completed disposal and returned to the menu. With software WARP rendering every 60th update, active frame p95 ranged from 17.4 to 19.2 ms and p99 from 69.3 to 138.7 ms. The observer covered 17 confirmed bot deaths. One ORBIT raid had no deaths, which left that comparison incomplete. Menu private memory grew by 918 to 1,138 MiB after the second raid in each pair. The samples are too short to establish a leak or predict normal GPU performance.

Weapon-switch and medical-item controller exceptions remain unresolved. These trials did not establish sprint sound cadence or enforcement with grenades disabled. The original damage trial lacked matched head and body hits. The controlled trials below followed up on that gap.

## Controlled shooting on build 48982

OpenAI Codex reproduced a damage refusal with registered assault Scavs in solo Factory. EFT called `BotEnemiesMissController.ShouldApplyDamage` for all 73 verified hits and never called the old `BotOwner.ShouldApplyDamage` hook for them. The original build left head health at 35 on all eight registered head hits, twice at each distance.

[The SPT 5 fix](https://github.com/nanomoeamezao/SAIN/commit/8f2adec088f1d21230883ee37f1065492b02cf07) lets the miss controller run first. It changes a denial only for a positive bullet hit to the local player's head with no block, deflection or armor damage. The shooter must be alive and active, own the controller and match the current SAIN registration. This check is independent of movement. Excluded and unknown shooters retain EFT's decision.

[SPT Raid Tools](https://github.com/nanomoeamezao/SPT-Raid-Tools/tree/5d24bbd9ec89535601e537557e0bc1ff5e251126#controlled-shooting) commanded single shots from a stationary assault Scav at an unarmored disposable PMC. The isolated test server supplied the same ADAR and M855 ammunition and disabled random player Scav identities. Both builds used the Default preset, BigBrain `FF917A03FC7E`, Waypoints `344AAEE2C0A0`, Pathing Fixes `1335F82BFAF3` and software rendering. Each pair tested a registered shooter first and an excluded shooter second. SAIN combat layers were inactive at the verified decisions.

Each cell gives the number of verified hits and measured actor separation in metres. The client DLL SHA-256 prefixes were `32F78B21FD5E` before and `A949DF411B56` after the fix.

| Build | Requested | Registered head | Registered chest | Excluded head | Excluded chest |
|---|---:|---|---|---|---|
| Before | 5 m | 2 at 4.90–4.97 | 2 at 4.80–4.90 | 2 at 5.00 | 2 at 5.00 |
| Before | 10 m | 2 at 10.00–10.02 | 2 at 10.02 | 2 at 9.94–9.96 | 2 at 9.94–9.96 |
| Before | 25 m | 2 at 25.00 | 2 at 25.00 | 2 at 25.00–25.04 | 2 at 25.00 |
| Before | 50 m | 2 at 50.00–50.21 | 2 at 50.00 | 3 at 50.00 | 2 at 50.00 |
| After | 5 m | 2 at 4.85–5.00 | 2 at 4.85 | 2 at 4.86–4.96 | 2 at 4.86 |
| After | 10 m | 3 at 9.80–10.01 | 4 at 9.80–10.01 | 2 at 9.99–10.00 | 3 at 9.99–10.02 |
| After | 25 m | 3 at 25.00 | 2 at 25.00 | 2 at 25.10–25.11 | 2 at 24.88 |
| After | 50 m | 2 at 50.00 | 4 at 50.00 | 2 at 50.00 | 3 at 49.96–50.00 |

After the fix all ten registered head hits changed from denied to allowed and reduced head health from 35 to zero. All eight excluded head hits retained the original denial and left health at 35. All 22 chest hits retained the original allowance and reduced health from 85 to between 31.10 and 32.90.

The nine original pairs produced 38 projectiles from 41 commands. Four unstable attempts and one wrong body part left 33 verified hits. The eleven patched pairs produced 52 projectiles from 52 commands. Seven misses, one wrong body part, three decisions without a matched impact and one unstable attempt left 40 verified hits. Two excluded shooters were lost before finishing their trials. Fresh pairs filled the gaps. All 40 raids returned to the menu with empty SAIN bot, active and group collections. The build, 107 patch bindings, preset, sprint and transfer checks passed.

A separate unfiltered run reached all four chest distances with the registered shooter before a lethal 5 m head hit. The excluded shooter was lost during the 25 m chest test. An unforced damage pair supplied body hits only. Neither that pair nor the two traversal pairs issued shooting commands. The first stair passage lacked six floor samples. The repeat passed all twelve stair and ramp checkpoints.

EFT logged a shot prewarm warning on both builds and one patched pair logged an SKS utility event error. The controlled loadout used an ADAR. These trials test damage processing. They do not measure voluntary aim, armored hits or multiplayer behavior.

## Factory stair and ramp checks

OpenAI Codex tested the [4.5.1 movement guards](https://github.com/nanomoeamezao/SAIN/commit/2c2c3a1177387e48ac891008d3966e976a184ece) with [Raid Tools](https://github.com/nanomoeamezao/SPT-Raid-Tools/tree/6371aaa4a310f8d819be04886029475f9726bab4) on EFT 48982. The original northeast falls followed native position corrections during SAIN steering. On the southwest ramp, both bots were already below the walking surface before the final drop. The older ramp trace sampled too slowly to identify the responsible call.

Run `-Factory -CombatTrial -Traversal` with the combat probe and Default preset. A temporary SAIN layer requests a sprint from the basement, around the bend and up the metal stairs in raid one. The second PMC climbs the southwest ramp to the upper landing in raid two. The observer checks actual grounding, floor colliders, ordered positions and movement calls. A rescue teleport fails passage.

| Navigation DLLs, SHA-256 prefixes | Solo | With ORBIT | Subsequent paired hits |
|---|---|---|---|
| Waypoints `AB7917F6A60F`, Pathing Fixes `C4E9396B7731` | 12/12 checkpoints | 12/12 checkpoints | 3/4 |
| Waypoints `344AAEE2C0A0`, Pathing Fixes `1335F82BFAF3` | 12/12 checkpoints | 12/12 checkpoints | 4/4 |

All eight isolated raids used SAIN `32F78B21FD5E`, BigBrain `FF917A03FC7E` and Factory bundle `07BC184F68AD`. Both integrations used ORBIT `58267CD82682`. Every PMC crossed the hazard and reached the upper floor. All eight worlds disposed cleanly and returned to the menu. Across 78,750 steering events the observer found no simultaneous movement commands or native corrections on moving SAIN paths. Two native corrections occurred without a moving path outside the measured passages. Excluded bots retained movement.

After the ramp, the solo PMC on the newer plugins moved 5.09 m under EFT patrol control. The PMC on the same route with ORBIT moved 4.43 m under ORBIT control. The separate combat verifier lacked a complete patrol return after the later firefights. One solo encounter also lacked paired acquisition. The tests used fixed goals and software rendering. They cover these two approaches and do not establish the cause of every fall. The existing guards passed without further gameplay changes.

## Original verification and tool credits

OpenAI Codex adapted [gaogao-gao’s PR 83](https://github.com/Chazut/SAIN/pull/83) to IL2CPP in [ExtractAction](../SAIN/Layers/Extract/ExtractAction.cs). SAIN now reports an item transfer once for exits that require one. This avoids triggering the secret-exit discovery callback for unrelated departures. A controlled fixture covered secret, ordinary, empty, equipment and paid exits and checked that a vehicle still starts its countdown. Human discovery in an actual raid remains unverified. Keep SAIN extraction disabled when ORBIT owns extraction.

OpenAI Codex also integrated [gaogao-gao’s PR 84](https://github.com/Chazut/SAIN/pull/84) in [SAINMoverClass](../SAIN/Classes/Bot/Mover/SAINMoverClass.cs). Recalculating a blocked sprint now requests a new route even when the destination stays the same. An offline fixture exercised the mover and path logic with controlled path results. The original sprint kept its stale route in both cases. The updated sprint took an available detour and stopped when no detour existed. Walking already behaved this way. The fixture cannot establish live recovery on every map.

OpenAI Codex developed the automated testing framework and observer during this work. **Raid Driver** started and ended controlled Factory raids and arranged encounters. **Raid Observer** recorded world lifetimes, bot registration, targeting, hits and removal. The original runs used the development versions with SAIN probes. The framework and observer were published separately as [SPT Raid Tools](https://github.com/nanomoeamezao/SPT-Raid-Tools). Neither plugin is required to play.

Two consecutive software-rendered Factory raids paired a BEAR with a SAIN Scav and a USEC with an excluded Scav. Both encounters recorded target acquisition and bullet hits. All four bots were removed before raid exit. Mixed hearing and vision trials checked excluded Scavs against SAIN bots. Offline checks covered preset permissions and resolved 106 patch classes against 105 target methods. Resolving a hook alone cannot confirm live execution.

In the hearing trial, both groups reacted to the loud cue and ignored the weak cue. The SAIN group recorded 1,824 callbacks without entering the vanilla inner handler. In a separate vision trial, all 150 SAIN PMC samples lacked a regular look task and 290 excluded Scav samples retained it. The result and both weather outputs were one in all 10,632 SAIN weather calls.

The server checks exercised read-only, allowlisted and open access, including deletion and WebSocket updates. The client trial exercised the editor shortcut, repaint and a preset round trip. Bot removal and return to menu exercised teardown without forcing every possible interruption of search, cover or aim.

The original trials still showed a missing magazine animation event and a firearm controller exception under forced conditions. Hardware-rendered runs encountered device loss. Successful extraction, long raids, normal GPU performance, grenade reactions and multiplayer remain unverified. Keep an existing working installation available for rollback.
