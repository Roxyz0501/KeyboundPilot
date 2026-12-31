## 2027-01-01 — Keybound Pilot 1.0.17.11 command reference and bilingual listing

- [Release](https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.11) and [ZIP](https://github.com/Roxyz0501/KeyboundPilot/releases/download/v1.0.17.11/KeyboundPilot-1.0.17.11.zip). [Source](https://github.com/Roxyz0501/KeyboundPilot/commit/cdadfa88ccc480f18c8028d08c78eada0724aa0b) and [index](https://github.com/Roxyz0501/DalamudPluginRepo/commit/071e4dcd805f39550d34bc7c8e716637296645f2). Only the KeyboundPilot entry changed. Existing prerelease channel retained.
- The Commands tab follows Settings and precedes Information, Language settings and Support. It lists `/keyboundpilot` and `/keyboundpilot stop`. All three shared sources match the templates byte for byte. The vnavmesh feature dependency and existing settings remain intact.
- Clean Release build and 748 offline checks passed. Native ImGui verified seven languages, a stable command tab ID, one subcommand column, two localized rows and 14 isolated clipboard clicks. All 1,198 glyphs were present on four faces. No live gameplay or installer-window test.
- Verified the public repository, icon, ZIP, DLL and download links. The source, packaged manifest and published index agree on the version, Punchline and Description. ZIP 263737 bytes, SHA-256 `cb0821b725aa867682df6056ef68a07dc7f4f3c7f3972fd17cef6e24d21034e1`.

## 2026-12-12 — Keybound Pilot 1.0.17.10 performance update

- [Public prerelease](https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.10) and [ZIP](https://github.com/Roxyz0501/KeyboundPilot/releases/download/v1.0.17.10/KeyboundPilot-1.0.17.10.zip). Source and tag `5d6ed5648c0ddece84ec2998e7254bd0db6c6142`. Distribution index `f1fe07b6defef25b546d9fadbaa63723476ac867`. Confirmed only the KeyboundPilot entry changed after refreshing the conflicting blob.
- Reduced idle polling, target decoding and per-frame allocations. Preserved pause and submission deadlines, live pre-send checks, storage and shared UI. Unchanged template and shared file hashes. No new runtime network or storage activity.
- .NET 10.0.12 Release, seven-run medians. Same-character polling 32 → 0 B per call, cast checks 192 → 0 B per call. Eight synthetic slots, 6,000 frames at 60 Hz, 100 ms keys and 200 ms between submissions. Direct typing replay 21,431.86 → 592.20 B per frame for the measured components with the same trace. Offline measurements only.
- Clean Release build, 748 regression checks, 14,400 target comparisons and native seven-language fixtures passed. Live gameplay not tested. Verified repository, PNG, tag, README, ZIP, DLL, manifest and all three URLs in main via GitHub API and pinned index. ZIP 260332 bytes, SHA-256 `ad8b555dcb76a50afb35ea8e91b0f27420b0ed742492b816b7f0977bb8eba0ac`.

## 2026-11-23 - Keybound Pilot 1.0.17.9 shared Information tab

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.9
- Source 2f69675bef2a4e335fb41d0f749a6975021f85fd; index 00c03a5eeeab921e520096db2c5a9353eeeccb13.
- Canonical Information and trailing-tab sources copied unchanged; optional vnavmesh dependency for NPC navigation. Settings, Information, Language, Support order. Initial/explicit refresh only; installer actions click-only. Shared strings included in dynamic glyph coverage.
- Clean Release, 720 checks pass. No live UI click test. No new persistence/network activity. Public repository/icon/ZIP/main and pinned index verified. ZIP 258766 bytes, SHA256 22006f5c941fbbac37fc527da0f9fdb60a9758d2866d65ce3d6b4a5f1669ea48.
- Connector ref writes failed; index updated via contents API with fresh blob SHA, preserving other entries.

## 2026-11-01 - Keybound Pilot 1.0.17.8 equipment ownership scope

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.8
- Source/tag dd889f801cc55ae33a6e437f7adec956ded039ce; distribution index 27942a107c558b4cb4934fea292f7cefe83b94ea.
- Equipment display counts only bags and armoury; excludes equipped gear, dresser and armoire, independent of storage readiness. Eligibility and acknowledgment observation use matching equipped=false/armoury=true flags for weapon/armour/accessory categories. Existing inventory invalidation remains, including equip/unequip changes.
- Seven localized help texts and English/Japanese README updated. README review candidates retained where they describe requested behavior, quoted UI labels and ordinary instructions. yomiyasu-check: executed via=verify run=20261101T093700Z-e6b21650 attempt=1 final=sha256:5df231478c04 mode=rewrite checks=lint,diff meaning_risk=1 replay=skipped
- Clean Release, 720 checks and native UI/font checks pass (1173 characters/four faces). Live inventory interaction not exercised. No additional scans, IO, external calls or persistence writes.
- Public repository/icon/ZIP/source README/main and pinned index verified at 1.0.17.8. ZIP 251603 bytes; SHA-256 004932f8826ba4ba0cb57001fed0dee7725280ed4be4dac5aa10147561515ca6. Release notes contain update contents only.

## 2026-11-01 - Keybound Pilot 1.0.17.7 equipment counts

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.7
- Source/tag 0e6f4144170c96b2f081d51578e53aa0314cae51; distribution index 023b99ba484ec779e8be42249dbd9bec04b2226e.
- Fix unknown dresser/armoire suppressing known equipped, bag and armoury counts. Always show confirmed counts plus known storage, mark incomplete totals with +, preserve unavailable carried counts as unknown. Exactness is separate from count; exchange eligibility and receipt logic unchanged. Update seven localized help texts and event refresh description.
- Clean Release and 720 checks pass, including seven partial-count regressions; native UI and four-font 1171-character checks pass. Live inventory behavior not exercised. No additional scans, IO, network or persistence writes.
- Public repository/icon/ZIP/source README verified; pinned index and main Contents API report 1.0.17.7 (raw main CDN briefly returned 1.0.17.6). ZIP 251665 bytes; SHA-256 12df9a22ea394b7b306dbf8fc4fb07c42143717d180f2f26946bb3b90e07a419. Release notes contain update contents only.

## 2026-11-01 - Keybound Pilot 1.0.17.6 ownership column

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.6
- Source/tag 76f7e92f14d894005d8edea938c07e31c5c8df2b; distribution index c33694373137481c79807c2d8c91149d23ec3763.
- Rename the exchange column to 習得・所持状況 in Japanese and equivalent labels in all seven languages. Fit column width to the label. Native rendered Japanese table inspected; native fixtures and four-font 1176-glyph checks pass. 713 checks and clean Release build pass. No exchange logic, IO or persistence changes.
- Anonymous public repository/icon/ZIP/source README/main and pinned indices verified at 1.0.17.6. ZIP 250582 bytes; SHA-256 59487439a8e8bba304be4533888c39ba8b7beb7834bfed6ea10abd00912b195a. Release notes contain update contents only.

## 2026-11-01 - Keybound Pilot 1.0.17.5 inventory-driven owned counts

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.5
- Source/tag e1c650c477cbf4c715e08a6fe6f797591a76d26b; distribution index a83a179fc55258667b97d841422535fa33ff7f84.
- Subscribe to raw inventory changes for catalog items in player bags, equipped items and armoury; check replacement old/new IDs, ignore repair/spiritbond-only changes, coalesce bursts within 250ms. Refresh works with automatic exchange disabled and UI hidden. Pending changes survive loading and reset per character. Unsubscribe on disposal.
- Refresh totals on confirmed purchase acknowledgment. Initial and loop boundary snapshots remain; notification-driven refresh reuses current-login storage caches and preserves unknown storage. Storage close refreshes cached storage and invalidates totals.
- 713 offline checks pass; clean Release zero warnings/errors. No UI/localization/README changes. Live inventory-event behavior remains unverified. No new runtime network or persistent writes; unchanged frames perform no extra inventory scan, event refresh bounded to catalog size with no storage rescan.
- Anonymous public repository/icon/ZIP/source README/main and pinned indices verified at 1.0.17.5. ZIP 250326 bytes; SHA-256 6cffbcaf9ddb433f3df1a4c98dd3949946fc6eaa4e22884cb2aacfa296328ec8. Release notes describe update contents only.

## 2026-11-01 - Keybound Pilot 1.0.17.4 exchange Yes/No confirmation

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.4
- Source/tag 281f3123d0df84d8e5f41624a137c168eab92a61; distribution index 63c71459277a289fca3fb1dac03bdf4f5a9f1c38.
- Read-only live capture identified item-bearing SelectYesno with 22 values. Add exact item ID/icon/name, currency and total-price validation before the Yes button event; reserved quantity is validated through positive unit cost and total price. Wait for dialog readiness within the existing deadline; never repeat a dispatched confirmation. Unknown prior purchases remain available for manual reconciliation.
- 688 offline checks and native confirmation/category/input/HP/score/activity/capacity/UI fixtures pass; clean Release zero warnings/errors. 191 keys/seven languages and four-font 1175-glyph coverage pass. Live updated purchase has not been executed; capture was read-only.
- No additional runtime network calls or persistence writes. Dialog reads are bounded and occur only during confirmation. README unchanged.
- Anonymous public repository/icon/ZIP/source README/main and pinned indices verified at 1.0.17.4. ZIP 248547 bytes; SHA-256 7664ff79d82b348d07ae3ce18b10fe1df450c2372dd58e48b36d9aabe3f685b1. Release notes contain update contents only.

## 2026-11-01 - Keybound Pilot 1.0.17.3 category selection and automatic unsent recovery

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.3
- Source/tag a6a4def9297ae74fcedc5619745b077c923caa0b; distribution index 86248130a44b70f2109d334203bb3a67a86b0a37.
- Read-only live shop capture disproved prior mapping assumption: item/cost arrays are visible-row indexed, callback IDs independent. Current armour category has 9 rows; add category radio selection derived from equip-slot data and wait for target row before reservation. Native fixture replays captured IDs/costs/callbacks. No live game operations were sent during inspection; updated purchase not yet live-verified.
- Persist explicit unsubmitted marker, then durable dispatch-start marker before selection. Automatically clear only known-unsubmitted records on reload/stop. Pre-callback rejection/category timeout defers the visit and resumes loop without same-round retry. Unknown legacy/sent records remain for reconciliation. One additional durable marker write per purchase; unchanged polling has zero writes/network calls.
- Add loop Pause/Stop icons and Resume on paused loop Play; native click/drag/rendering checks pass. 685 checks, native category/input/HP/score/activity/capacity fixtures, 191 localization keys/seven languages and four-font 1175-glyph coverage pass. Clean Release zero warnings/errors.
- README English/Japanese verified. yomiyasu-check: executed via=verify run=20261101T055016Z-1393e892 attempt=2 final=sha256:62e89df91d07 mode=rewrite checks=lint,diff meaning_risk=1 replay=skipped
- Anonymous public repository/icon/ZIP/source README/main and pinned indices verified at 1.0.17.3. ZIP 247069 bytes; SHA-256 a2b69d5fb990121721015ed9b5893fc68e23ad6972561e5ec73b65ef79c31f7a. Release notes contain update contents only.

## 2026-11-01 - Keybound Pilot 1.0.17.2 startup holdings and mapped exchange selection

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.2
- Source/tag 9c422d9dc96f75ab6209cb02674046c488b31163; distribution index 95a4ee0c7f7cbc4dcf440f16f106ecc8461aa4ba.
- Initial owned snapshot runs once after plugin load/login when player and bags are ready, even if exchange is disabled. Removed owned-above-target checkbox and exclusion policy; legacy field ignored. Existing display and loop/exchange snapshots remain.
- Live warning captured Select failure with 9 visible rows, original first index 9 and 3325 addon values. Resolve displayed row mapping before reading original item/cost and selecting original index. Native regression covers this offset, hidden first product and invalid mappings. Pre-callback rejection releases unsubmitted reservations; existing uncertain records remain for explicit reconciliation. Updated live exchange not yet verified.
- Clean Release zero warnings/errors; 675 checks pass. Native shop/input/HP/score/activity/capacity/drag fixtures pass. 190 keys/seven locales and four-font coverage of 1174 glyphs pass. No new persistent writes or runtime external calls.
- README English/Japanese checked. yomiyasu-check: executed via=verify run=20261101T053024Z-f994b3eb attempt=2 final=sha256:ca1afe067c9e mode=rewrite checks=lint,diff meaning_risk=1 replay=skipped
- Anonymous repository/icon/source README/ZIP and both main and pinned distribution indices verified at 1.0.17.2. ZIP 244006 bytes; SHA-256 a0cd6a5d8e1a8d8abe2fe20fd76002dfbd5780a8201d926df94e637c377dbe45. Release notes contain update contents only.

## 2026-11-01 - Keybound Pilot 1.0.17.1 exchange list and holdings

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.1
- Source/tag 539e5658b6039732076ce3d699e9c7eaec4b3fb2; distribution index 738a80b17280155504fdc2101fcc5c77f8b23705.
- Taller exchange list with shared item icons, native drag/drop priority, checkbox filters and owned snapshot column. Totals refresh at loop start, exchange start and loop end, including available dresser/armoire contents cached only for the current login. Unknown required storage remains unknown and is skipped with owned filtering enabled. Purchase acknowledgment continues to use live carried counts separately.
- Shop validation now allows empty rows and filtered subsets while retaining item, currency, cost and index checks. Failure warnings include the stopped stage and bounded numeric shop data. The reported live stop has not been reproduced; root cause remains unconfirmed without a captured stage. No blind retry was added.
- Clean Release zero warnings/errors; 681 checks, native drag/drop/shop/capacity/HP/score/input/activity fixtures pass; 191 localization keys, seven languages, four font faces cover 1177 characters. Live exchange/storage capture remain unverified.
- README English then Japanese verified with yomiyasu; update-only Release notes. yomiyasu-check: executed via=verify run=20261101T052059Z-1c11f48b attempt=1 final=sha256:4ea44f255506 mode=rewrite checks=lint,diff meaning_risk=1 replay=skipped
- Anonymous repository/icon/ZIP/pinned index and source README verified. ZIP 244080 bytes, SHA-256 4306f00fa9f096a916fb670ef51854aa67464b8c5e3f2e7c236ea8cab2b1c738. Anonymous refs/heads/main and pinned index both confirm 1.0.17.1; the canonical /main URL still returns 1.0.17.0 from its CDN cache as of verification. Source branch and assets are updated; updater propagation may lag.

## 2026-11-01 - Keybound Pilot 1.0.17.0 automatic item exchange

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.17.0
- Source/tag 366c4b2f73950e679684787a28631224bffcf4b6; distribution index 3474d1e003a49ff57e2b8cbbeae408bb94d63855.
- Added opt-in MGC exchange below Loop controls on Auto typing: threshold, shared quantities, custom priority arrows, search and persistent zero-quantity hiding. Default priority is unlockable items, equipment, coffer. Learned quantities remain editable (0/1) but are excluded per character; unused owned copies are also skipped. Progress is stored separately for each character.
- Same-item exchanges batch the remaining target within currency, inventory and stack limits. Exact batch quantity is checked at confirmation and counted after matching currency and inventory updates. Durable reservation/receipt/checkpoint prevents automatic retries after uncertain outcomes; explicit reconciliation is available.
- Exchange visits integrate with registration and final-round return, optional navigation, pause/stop and scheduled stop. No new runtime network calls; cached catalog/UI filtering and bounded memory reads. Changed-only config saves, backups and lifecycle cleanup remain intact.
- Clean Release: zero warnings/errors; 664 offline checks, native shop/capacity/HP/score/callback/activity/fixed-row/numeric fixtures pass. 188 localization keys in seven languages and four-font coverage of 1150 characters pass. Native panel reviewed. Live NPC, exchange quantity/confirmation, travel and server acknowledgment remain unverified.
- README English then Japanese checked with yomiyasu. yomiyasu-check: executed via=verify run=20261101T045645Z-9468b235 attempt=2 final=sha256:f9c294742506 mode=rewrite checks=lint,diff meaning_risk=5 replay=skipped
- Anonymous public repository/icon/ZIP/source README/main and pinned index verified; both indices 1.0.17.0. ZIP 236249 bytes; SHA-256 4c8464094b4dcec04a44dfba2b782e2c063255cc22de1890b13c7487b1082dae. Release notes contain update features only.

## 2026-10-30 — Keybound Pilot 1.0.16.16 score history controls

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.16
- Source/tag 7bddca438dbbf06fbfd52ead0e80a0acb01d768b; distribution index b2436f8d2263368421c7747759d778d32bbf3f4d.
- Flatten score history into time/character/score rows without expandable details or a self suffix. Preserve date/page caching and old files.
- Add Record scores in Settings, default on including legacy settings. Off skips new score reads/session creation and score-recording exit waits while retaining configured exit delay and saved history. Discard uncommitted observations but preserve game identity/recorded flag through toggles to prevent duplicate results; lifecycle final capture respects the setting. Existing durable pending records still flush. Changed-only persistence and backups remain intact.
- Clean Release zero warnings/errors; 572 offline checks including 17 new recording-toggle cases, native fixtures, 152 localization keys/seven languages and four-font 1083-character coverage pass. Flat history and settings UI reviewed. README lint/diff/hash verification recorded in VALIDATION.md. Live game toggle behavior not newly verified.
- Anonymous repository/icon/ZIP/source README/main and pinned index verified; both indices 1.0.16.16. ZIP 205098 bytes; SHA-256 4d4b4ec3536b9fe70cc9e21df1ef2a8a1e2085e971ab2fe544a965133de298ce.

## 2026-10-30 — Keybound Pilot 1.0.16.15 compact settings help

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.15
- Source/tag 603885a939aaab501eb0a3c2b9d45819f2b346c7; distribution index 26671055998d827398ac6a8081591a354cedddaf.
- Unify both condition-profile switches as Use custom settings / 固有の設定を使用する in seven languages. Scale help icon radius to font size and use standard frame height in settings, reducing vertical gaps. Preserve explicit 30 px alignment beside playback buttons, tooltip behavior and fixed auto-typing rows.
- Clean Release zero warnings/errors; 555 offline checks, native HP/callback/activity/fixed-row/numeric fixtures, 147 localization keys and four-font 1073-character coverage pass. Native Japanese/English normal and condition tabs reviewed. No runtime input changes or new live gameplay verification.
- Anonymous repository/icon/ZIP/source README/main and pinned index verified; both indices 1.0.16.15. ZIP 203175 bytes; SHA-256 42f0d62e1a33ddab1067f4cdb884ddca0d44a7a2e3692d1129afee98b384ddd3.

## 2026-10-30 — Keybound Pilot 1.0.16.14 conditional input modes

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.14
- Source/tag b7dcb18813d93ec90a82888cfc3c062f18ef7658; distribution index 5cc28db995718d0873275645ee2f177f9c9435bd.
- New configurations default to background input; preserve saved choices. Input adjustment has Normal/Visual obstruction/Low HP tabs, full interval/wait/typo profiles and persisted priority. Automatically select enabled profiles; low HP uses allied content gauge below the chosen threshold (1–100%, default 50%), releases on recovery, and falls back on missing data. Tab selection only edits settings. Default priority favors obstruction.
- Show current mode below Status and keep state/target/loop/debug rows at fixed heights, with clipped full-text hover, so controls remain stationary. Preserve changed-only autosave/backups; old enabled obstruction profiles retain old intervals and freeze normal extras at migration. No new external calls/tasks; optional HP read reuses the existing content scan at at most 20 Hz.
- Clean Release zero warnings/errors; 555 offline checks, native HP/row-position/callback/activity fixtures, 147 localization keys/seven languages, four-font 1071-character coverage and native numeric edits pass. Japanese/English normal and enabled/disabled condition tabs reviewed. README lint/diff/hash verification recorded in VALIDATION.md. Actual live HP detection and automatic mode transitions remain unverified.
- Anonymous repository/icon/ZIP/source README/main and pinned index verified; both indices 1.0.16.14. ZIP 202789 bytes; SHA-256 c945fc467cd5818760462ecc3b6d97a77ef2d72d54de0fa47fcfb5574c5e756d.

## 2026-10-30 — Keybound Pilot 1.0.16.13 documentation cleanup

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.13
- Source/tag 091aad55f1e128c44e6233b69abe06d268274b89; distribution index 641d67b1f252444412300b4cede5fa7276cf1883.
- Simplify README and NOTICE; preserve usage and optional-navigation requirements. No runtime or settings changes.
- Clean Release zero warnings/errors; 493 regression checks and package metadata, canonical tabs, icon and 136 localization keys/seven languages pass. Live gameplay not newly verified.
- Public repository/icon/ZIP/source README and pinned index verified. GitHub main index is 1.0.16.13; anonymous raw main still returned cached 1.0.16.12 at verification. ZIP 193805 bytes; SHA-256 af67a3a8d229fabeb600d10b5848842889c98f76a71980270c7c23e82b21b0e3.

## 2026-10-30 — Keybound Pilot 1.0.16.12 rematching acceptance

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.12
- Source/tag 1413a79e6ef628f6ca48e5d43c64bdbb230e12c5; distribution index b62b2a6589f5775248389c103f7d5fea8f7a8514.
- Reset acceptance after the owned queue returns to Pending/Queued without a ready confirmation in the lobby, including observation during pause/input blocking. Preserve duplicate-response, loading, unrelated-duty, manual-stop and total-timeout guards. Repeated withdrawals do not advance round counters.
- Clean Release zero warnings/errors; 493 offline checks including 22 rematch regressions pass. Package metadata, canonical tabs, icon and 136 localization keys in seven languages pass. No added polling, network or persistence. Actual live withdrawal/rematch remains unverified.
- Public repository/icon/ZIP and main/pinned index verified; both indices 1.0.16.12. ZIP 196043 bytes; SHA-256 0bb53d2422b5a29cf5c98a37125b6810b2cd719100f4fed48d163b3c99557a0d.

## 2026-10-29 — Keybound Pilot 1.0.16.11 exit countdown and personal score history

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.11
- Source/tag 821a0a523b654651f6005ab560a9083f15678b25; distribution index f003df4b04eb61372a52f518db8e8525ed066c60.
- Show remaining rounded-up seconds in loop status using the selected exit delay. Rendering never redraws or changes the wait. At expiry distinguish score-recording wait from other exit blocking; hide countdown after dispatch, readiness loss or stop. Pause behavior remains unchanged.
- Remove all score display from Auto typing and stop live HUD reads. Read a numeric result only after its name matches the local character, filter self again at final capture, and display only personal history. Older mixed files are retained unchanged but their other-player rows/names are excluded from history UI and font discovery.
- Clean Release zero warnings/errors; 471 offline checks, including 12 countdown cases and revised self-only capture assertions. Native result identity/visibility/bounds, callback/activity fixtures, 136 localization keys/seven languages, four-font 1030-character coverage and UI/numeric checks pass. README lint/diff/hash verification completed. Live gameplay countdown and score extraction remain unverified.
- Public repository/icon/ZIP/source README/main and pinned index verified, both indices 1.0.16.11. ZIP 195515 bytes; SHA-256 3520f4578463c8b25dd7b74f693cce909371c2a3e538235f72ac9f0a0c2148d1.

## 2026-10-29 — Keybound Pilot 1.0.16.10 randomized exit wait

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.10
- Source/tag f585b26d3d123a3f28f11936ffb6f08f0b16df93; distribution index 96b4feb3d1e0a790a42344b30582f4aeaf9201f5.
- Exit wait uses independent minimum/maximum fields, 0–60000 ms. Existing fixed value remains both endpoints through nullable fallback. Draw inclusive delay once on readiness, retain it across polling/score wait/pause, redraw on range edit or readiness reacquisition; equal endpoints are fixed. Preserve score-wait overlap, stop and single-exit guards.
- Both fields participate in changed-only autosave, validation, retry restoration and lifecycle flush. No additional network, polling, tasks or history writes.
- Clean Release zero warnings/errors; 459 offline checks including 19 added range/RNG/migration/persistence cases. Native fixtures, 133 localization keys/seven languages, four-font 1030-character coverage, numeric interactions and Japanese/English settings render pass. README lint/diff/hash verification completed. Actual live game timing remains unverified.
- Public repository/icon/ZIP/source README/main and pinned index verified, both indices 1.0.16.10. ZIP 194647 bytes; SHA-256 c2365dcebb3d0964cf63e219fc36a6cccf8055fd4523319f1083b01fa61affca.

## 2026-10-29 — Keybound Pilot 1.0.16.9 configurable exit wait

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.9
- Source/tag e6e126a012303f64b2d3a5daeb9959ca96d63dfb; distribution index 478d354faf5faa7d351e0dad197f086aa3d9378a.
- Add Settings → Loop → Wait before exit, 0–60000 ms, default 0, drag/double-click control and information tooltip. Measure from the actual enabled exit button after results, alongside the bounded score-recording wait rather than after it. Pause prevents exit, Stop clears pending exit, loss of readiness/loading restarts the timestamp, runtime edits use the original readiness time. Existing single exit/confirmation and finish-current-run behavior retained.
- Configuration includes the field in snapshots, validation, retry restoration and old-config default; existing changed-only autosave and lifecycle flush preserved. No extra network, timers, tasks or history I/O.
- Clean Release zero warnings/errors; 440 offline checks including 25 new state/configuration cases. Native score/callback/timer fixtures, seven languages (133 keys), four-font 1028-character coverage, numeric editing and Japanese/English settings rendering pass. README lint/diff/hash verification completed. Live gameplay exit timing remains unverified.
- Public repository/icon/ZIP/source README/pinned index verified. GitHub main index also confirmed at 1.0.16.9 through connector; anonymous raw main initially cached 1.0.16.8. ZIP 193067 bytes; SHA-256 4db8959cb6157ad18be11f8e6770380d5c6147ef357754ef123d99541250cd39.

## 2026-10-29 — Keybound Pilot 1.0.16.8 cancellable stop and score history

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.8
- Source/tag 4ddb88140283459c6ae17f088d39ccef913a93d0; distribution index 503e63c135230fb4506a995b08de97f6f4301ceb.
- The finish-current-run button toggles to Cancel scheduled stop and can resume the planned loop without interrupting the current game or changing pause/count state.
- Add personal live score display and date-selectable local result history. Read installed KTG HUD/result nodes at 4 Hz, retain only visible name/score pairs, preserve unavailable values as null, wait briefly for result rows before loop exit. Game text 17865 limits displayed scores to first-place and self; live ally scores have no verified data source and are not implemented. Abbreviated names are not guessed as self.
- Date-partitioned immutable result files, bounded background writer, durable session/result journal for reload recovery, three attempts then explicit retry, logout/normal shutdown flush. One cached 50-result history page, no unchanged redraw I/O and no network. No diagnostic logging was re-enabled.
- Clean Release zero warnings/errors; 415 offline checks. Native score-node fixture, callback/timer fixtures, seven-language completeness (130 keys), four-font 1020-character coverage, native UI rendering and numeric interactions pass. README English/Japanese lint/diff/final-hash verification completed. Live game score extraction and animation timing remain unverified.
- Anonymous public repository/icon/ZIP/source README/main and pinned index verified, both indices 1.0.16.8. ZIP 191089 bytes; SHA-256 cdeac0337fd92799d8b435effbcdf95eb2dab2df8c31d017adf752a9f88191a8.

## 2026-10-29 — Keybound Pilot 1.0.16.7 finish-current-run control

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.7
- Source/tag b09ac4d558589aa5cf2fae090a88ee6c86babd83; distribution index 29c95ef80f4261461ef0796f85eda183ab3eb313.
- Add “この周回で停止” / “Stop after this run” to the right of Loop, with pending indication and disabled repeat request. Keep current typing/results/exit flow, then complete on lobby return without another queue. Pre-dispatch requests suppress new queue; already requested entry finishes one run. Preserve configured count; pause/resume retains request, new loop/manual stop clears it. Transient state, no additional persistence/network/polling.
- Clean Release zero warnings/errors, 365 offline checks including 16 new loop-state cases. Native callback/timer fixtures, seven-language/four-font 975-character coverage, numeric interactions and Japanese normal/pending button layout pass. README lint/diff/verify completed. Live gameplay transitions remain unverified.
- Public repository/icon/ZIP/source README/main and pinned index verified; both indices 1.0.16.7. ZIP 173094 bytes; SHA-256 156809016e8983e196d9f96f0ddb81ccaf32b8a8f728cd0350027a3add13c633.

## 2026-10-29 — Keybound Pilot 1.0.16.6 dedicated inactivity fix

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.6
- Source/tag 5d851d1c3608d01f710dce6cffd0784b2ff9b558; distribution index d909bf197f2681bfc1bffdb858f748741d2fb66c.
- User confirmed forced inactivity exit after about 1–2 minutes with 1.0.16.5 loaded. Saucy comparison (PunishXIV/Saucy ec18e30459c1ad3b1a42fec53fc2e1e99471043d, BSD-3-Clause) exposed dedicated input-agent counters separate from InputTimerModule. Independently inspected installed client: agent 398, HUD owner at +0x28, two floats at +0x50/+0x54, 60-second withdrawal branch and repeated-key restoration between counters.
- Reset both dedicated counters on existing 3-second schedule and successful answer submission in both modes. Validate agent/HUD identity, shared UI owner and finite nonnegative values. Retain general/device timers; remove redundant OS/window mouse pulses and their success dependency. Debug shows dedicated idle/key-history counters and reset status. Preserve territory/loading/pause/stop/result guards. README/NOTICE credit Saucy and contain its full BSD notice.
- Clean Release zero warnings/errors; 349 offline checks; native callback, generic timers and dedicated-counter fixtures pass. Dedicated fixture reproduces the old 60-second failure and survives a three-minute periodic/submission/repeated-key replay after the change; invalid owners/values/nulls and stopped lifecycle do not write. Seven languages, four font faces, 964 characters; numeric interactions pass. Removed eight obsolete pulse scheduling checks. README lint/diff/final hash verify completed.
- Anonymous public repo/icon/ZIP/source README/main and pinned index verified. Both indices 1.0.16.6. ZIP 171521 bytes; SHA-256 770c4b3b47ffeccd3dc26fed410e798ab457b1a3cce304c0584d2de54e589a28.
- Live play after this fix remains unverified. Static/native inspection establishes the missing dedicated timer and threshold; offline replay is not a live gameplay result.

## 2026-10-29 — Keybound Pilot 1.0.16.5 visual obstruction and background activity

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.5
- Source/tag 0637d487c5e95d8ce4eb7b9864f79bc71e47aea0; distribution index 15d862083d492bcc33f0839ca4392f316bf1aa8a.
- Add Visual obstruction section under Input adjustment: default-on unseen-prompt exclusion preserves prior observations; separate interval defaults off, 150–250 ms, adjustable 20–5000 ms, applied for Status 5348/5472 including visible portions. Shared by normal and background input. Persist through changed-only 60-second saves and lifecycle flush.
- Compare AutoKeyboundBrawler 429937e6d8ced7d26a9df57a98aa5590618fc4fe. Add independently implemented process-validated game mouse notifications, zero-distance OS input and controller/mouse timer resets. Periodic attempts every 3 s; window/OS routes rate-limited 3/5 s. Answer submission retains immediate timer reset. Debug separates timer values from notification acceptance. Attribution updated; no code copied.
- Clean Release zero warnings/errors, 357 offline checks, native callback/device-timer fixtures, seven-language/four-font 962-character coverage and numeric interaction checks pass. Reviewed Japanese/English settings render. README lint/diff/verify completed; detected new values match implemented bounds and submission behavior.
- Anonymous public repository/icon/ZIP/source README/main and pinned index verified: both indices 1.0.16.5. ZIP 168385 bytes; SHA-256 d23d8973af03c4e9dab56ea472f062cb540f2f5c1b71d65bcec6d3f4691ad798.
- Live visual-effect duration, background game notification consumption, zero-motion OS behavior and server inactivity removal remain unverified. The user-reported forced exit is not claimed resolved solely from timer reset or API acceptance.

## 2026-10-29 — Keybound Pilot 1.0.16.4 follow-up audit

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.4
- Source/tag ea2e4fae95b30db9ad9a80dfee1e09e39824b67a; index 09eb43946d5ffe6ff3dc539f552590d9c87a827f.
- Typo submissions require input focus before cleanup; normal submissions retain acknowledgment observation without forced focus. Block auto-start/readiness/final dispatch for both zone-loading conditions. Reviewed settings changes, resume and target identity; no speculative behavior changes elsewhere.
- Clean Release zero warnings/errors and 328 offline checks pass. Three added regression checks distinguish normal vs typo post-submit focus needs. Live wrong-answer focus/zone transitions remain unverified. Previous background inactivity-removal report is still not confirmed resolved.
- Public repo/icon/ZIP/source README/pinned index verified. ZIP 161339 bytes; SHA-256 c3243c5450cb0ab8c44e033dd7d28cef9cf5f343b50d0ca49f5e9d896d60b96f. Main raw index initially cached 1.0.16.3.

## 2026-10-29 — Keybound Pilot 1.0.16.3 activity reset and diagnostics

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.3
- Source/tag a8ed2deea42de5373fabbb3dc297cf9a1355a8b6; index 2e94711bd720596f897e07db0e1ef7a1db9733f7.
- Reset activity on each successful answer dispatch in both modes, excluding IME confirmation. Read back fields to verify reset; successful submission restores failed periodic protection and coalesces next periodic write. Cached debug timers/limit/reset result/count/age/territory/status at most 4 Hz only while open with debug enabled. No new disk/network activity.
- Clean Release, 325 offline checks, native callback ABI and seven-language/four-font 919-character coverage pass. Continued background inactivity removal reported; root cause and live effectiveness remain unconfirmed. Client timer resets are not proof of server activity.
- Public repo/icon/ZIP/source README and pinned index verified. ZIP 160888 bytes, SHA-256 4ec08ed0b7d88e131489b8f58c2e44f211eb58f89c9aae4c252b82befd2ec1e3. Main raw index initially cached 1.0.16.1.

## 2026-10-29 — Keybound Pilot 1.0.16.2 audit

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.2
- Source/tag 985dd325b1da39604ae684c531c3dbf76ac31eed; index 52152034f7d0113effa13795b862e2f5ef04b20c.
- Fixed premature NoProgress stop after a consumed answer when target survives: observe empty input, preserve post-submit delay and continue. Unconfirmed answers are not automatically retried. Reviewed typing/loop/activity/persistence flows. 315 offline checks and native checks passed, clean Release; live game not verified.
- Public ZIP 157787 bytes, SHA-256 a42999a1ed28b72fc8e8d2fbb1ed2cd78e4afa3dd7cf1882a2d1107ec8ff0082 verified with public source/icon and pinned index. Superseded by 1.0.16.3 in the same task.

## 2026-10-29 — Keybound Pilot 1.0.16.1 background submit and activity

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.1
- Source/tag: f5411ba93864f97f931c71cc50d041787e51277a. Shared index: 82904d4740eacda178e680dcfbf8f6dce6035434.
- Replace background keyboard Enter with validated dedicated input Enter callback, preserving raw/evaluated text, event kind and ClearText result. No OS fallback. Retain activity session on input errors; manual pause/stop/Escape, results, exit and lifecycle end it. Stop stays enabled and retained activity is displayed. Keep ten-second updates and three-failure bound.
- Clean Release zero warnings/errors; 310 offline checks plus fabricated native callback ABI/ownership/argument/cleanup tests pass. Seven-language/four-font coverage (906 characters) and numeric UI checks pass. Live inactive/minimized submission and prevention of inactivity removal remain unverified; suspected previous NoProgress-to-activity-stop chain is not a confirmed live trace.
- Public repository/icon/ZIP/source README and pinned index verified. ZIP 157352 bytes; SHA-256 a997caaf8d87cc48dd0927ef50380a890842eaffd8a2adaa2a2c8fcad4abad69. Main raw index initially cached 1.0.16.0.

## 2026-10-29 — Keybound Pilot 1.0.16.0 settings and ranges

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.16.0
- Source/tag: aea933e7f9f3bc1163f4c9ababe2bc8ef9139ead. Shared index: 2dceff2126523f30994771d57105f297fe719d9c.
- Background/auto-start/debug controls above Input adjustment, scoped information-icon tooltips, separate min/max rows. Post-submit waits and typo counts sampled inclusively; endpoint edits do not change the other endpoint. Legacy fixed delay and N±5 typo ranges retained via fallback, including persistence/retry.
- Clean Release with zero warnings/errors, 306 offline checks, four-font 897-character coverage, seven-language native rendering and numeric interactions pass. Settings preview uses the production SettingsPanel. Live game behavior not tested in this update.
- Public repository/icon/ZIP/source README and both main/pinned index verified at 1.0.16.0. ZIP 155687 bytes; SHA-256: 7b27b91897352d43f9d5f806ffd24f4a564a2214fca6c74076c1de66bbe84853.

## 2026-10-29 — Keybound Pilot 1.0.15.0 background mode

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.15.0
- Source/tag: 72d3b5d3d6f47cdce967f2e32f0b476842429dd8. Shared index: 557369811924eebebe31b9b3154cf3217657a5bc.
- Optional Background mode (default off): internal converted Unicode text delivery, exact Red XIII, simulated romaji intervals/confirmation waits, final game-local Enter without OS fallback. Preserve target/visibility/prohibition/pause/clear/typo/delay guards. Mode changes stop playback; foreground-only Escape. Loop can progress in background.
- Clean Release, 284 offline checks and seven-language/four-font (887 glyphs) native rendering/numeric interactions pass. Live non-active/minimized gameplay, game acceptance and loop behavior remain unverified. No actual game input performed.
- Public repository/icon/ZIP, source README and commit-pinned index retrieved and verified. Main raw index initially cached 1.0.14.0. ZIP 151667 bytes; SHA-256: 37ea2f4f6e73aaea5d1a1ddd0aa7ffc615f4939843c44a6fd49950d358ac5c9a.

## 2026-10-29 — Keybound Pilot 1.0.14.0 input adjustment

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.14.0
- Source/tag: 5fdc756e354214d0951350471f8317bff35a1163. Shared index: cdc8df09d4783edc092f0669101aaabf8be4f438.
- Input adjustment groups key intervals, post-submit delay and optional typo submission (default off, interval 20). Intervals draw N±5, minimum 1; count answer submissions only. Preserve target identity, IME verification, pause/focus/prohibition gates, settings persistence and cleanup after wrong answers.
- Red XIII uses katakana prefix confirmation followed by IME-off exact uppercase XIII. Verify prefix and final spelling; never send prefix Enter without active composition. Preserve seen-prompt gating.
- Clean Release (zero warnings/errors), 252 offline checks, seven-language/four-font glyph coverage and native numeric interactions pass. Live game typo penalties, IME behavior and new settings UI remain unverified; no real keyboard events sent.
- Public repository/icon/ZIP, main and pinned index retrieved; hash/CRC/manifest and bilingual README verified. ZIP 147555 bytes; SHA-256: b6761fb27a7d9bd8112d57e3aa84bbffcf9609d277f13c625904e29e9ca092c3.

## 2026-10-29 — Keybound Pilot 1.0.13.2 interval endpoint fix

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.13.2
- Source/tag: d1f6d7c03921aceba5dea273631c20c66143e643. Shared index: 884797250c90c23b9dced97ef341a56cc4452b30.
- Editing maximum no longer lowers minimum; editing minimum no longer raises maximum. Clamp only the edited endpoint against the existing other endpoint. Preserve changed-only delayed persistence.
- Clean Release (zero warnings/errors), 214 offline checks pass including six endpoint regressions. No live game keyboard events sent. Public repository/icon/ZIP and pinned index retrieved; hash/CRC/manifest/README verified. Main raw index temporarily cached 1.0.13.1 during initial verification.
- ZIP 142886 bytes; SHA-256: 3d413f509833735fd1e6b678b8dcece55decf6ce8f4c0e48c9c976af91056cd3.

## 2026-10-29 — Keybound Pilot 1.0.13.1 UI and bilingual README

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.13.1
- Source/tag: 7b57095bd9169edcf16e7780b97679c6637ccd42. Shared index: bb44862a47cb4bfe2a196992b389307f33176987.
- Separate normal transport and loop controls; hide run-count label, place labeled Loop below numeric field, hover help next to Stop, optional persisted debug display, native drag/double-click numeric editing. Diagnostic UI/commands and runtime capture disabled; backend retained.
- English-first/Japanese-second user README; remove obsolete history and developer-only explanations, retain required attribution in README/NOTICE.
- Clean Release, 208 offline checks, seven-language/four-face offscreen font coverage and numeric input interaction pass. No live game input performed. Public repository/icon/ZIP and commit-pinned index retrieved; ZIP hash/CRC/manifest and source README text verified. Main raw index briefly cached 1.0.13.0 during CDN propagation.
- ZIP 142763 bytes; SHA-256: 1d92b71ff8421a4864786945779a8020b9e1dcde2dc82f0e814954a51eca7120.
- Supersedes 1.0.13.0 published earlier this session (source 9077d2589ddadecaeaf7bd119bc532793d302d15, index a59d872eefeb840c4806d07e5dcd4468b5afcc37), with reader-focused bilingual documentation. Runtime unchanged from 1.0.13.0.

## 2026-10-29 — Keybound Pilot 1.0.12.0 keyboard entry confirmation

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.12.0
- Source/tag: 95bfead55a4272047589581d43da84649e7e94f8. Shared index: fef607e07dbc91af4d46abe415fee43603a9192a.
- Match localized Addon 17826 keyboard warning in SelectYesno and click ready Yes once per round, only during active loop entry wait in the Square. Respect pause/loading/foreground/unrelated queue gates; no arbitrary dialog confirmation.
- Clean Release, 205 offline checks pass; native live confirmation unverified. Public repository/icon/ZIP and pinned index retrieved; ZIP hash/CRC/manifest verified. SHA-256: b2d79375c70b46dd9a09a027602886d4c2d3bd85311167893f470da7fe27b537.

## 2026-10-29 — Keybound Pilot 1.0.11.0 reception NPC loop

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.11.0
- Source/tag: bcc289b77cc7d57ff3365be1b035f86d16058753. Shared index: e029515b071d7b038ae2dd4462c100c8bc6d4729.
- Identify reception NPC 1058751 in the Square, approach and interact once, then use dedicated KTGEnterDialogue entry button. Remove regular Duty Finder selection. No direct queue fallback.
- vnavmesh is OPTIONAL: within three-unit range, interact without IPC; farther away, loaded vnavmesh supplies walking, otherwise stop with loop error. No required dependency in packaged manifest or index. Cancellable pathfinding, owned movement, pause/stop/logout/unload cleanup and bounded preparation retained.
- Clean Release, 198 offline checks and four-font/821-glyph coverage pass. 79 keys in seven languages. Live walking, interaction and registration remain unverified; public prerelease.
- Public repository/icon/ZIP and pinned index retrieved; ZIP hash/CRC/manifest verified. SHA-256: 2ffe74890eda01fc840585f3854fabade1f71643bc3b0f80b9f7f86d5cb4bc11.

## 2026-10-28 — Keybound Pilot 1.0.10.0 UI queue preparation

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.10.0
- Source/tag: f4c0b592742c763b8c9ebf6da21e59163bc25739. Shared index: a4ee37c1d1009a41d91e2d4ee10ed3df8a6ae60a.
- Remove direct QueueDuties request after reported immediate 90002. Use an independently implemented UI preparation/selection/join sequence conceptually referenced from ffxivcode/AutoDuty; attribution and no-code-copy scope in README. No root license found in inspected reference repository.
- Verify target ID, single selected duty and displayed name before joining. Latch selection/join attempts; pause/loading/foreground/stop gates and timeout remain. No direct-request fallback. Special-duty UI support and successful elimination of 90002 remain unverified.
- Clean Release, 194 offline checks pass. Public repository/icon/ZIP and pinned index retrieved; ZIP hash/CRC/manifest verified. SHA-256: 0d7722c3c842635ab127a59b870eb42d4ec6c113e26dc49a93481fdcda6ecdfb.

## 2026-10-28 — Keybound Pilot 1.0.9.0 cursed gaze

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.9.0
- Source/tag: aa545eb2f5584935eeac58c928ca3f1a7532a7e3. Shared index: 2a260898fce0501eb7ed538b1f9004bd5cd25835.
- Add four-second pause after inferred late completion of cursed gaze. Track cast identity as well as progress; early interruptions/despawn do not trigger, overlapping casts extend the deadline. Disabled input continues to block typing after four seconds.
- Clean Release; 191 offline checks pass. Four seconds is provisional, not a measured effect duration. Live avoidance remains unverified; public prerelease.
- Public repository/icon/ZIP and pinned index retrieved; ZIP hash/CRC/manifest verified. SHA-256: c7b55d9c5765da3d7332c67da52a35bcc2fdd2e0e369c618d8c2868b3850aefc.

## 2026-10-28 — Keybound Pilot 1.0.8.0 IME recovery

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.8.0
- Source/tag: dca7ab0be40e2be34b4da0b6da6b01a5e9da6ebd. Shared index: 8ec2ba1513af233b7f30e00f33643223d88807ad.
- IME failures clear input with physical Backspace, confirm empty composition/input, then prepare a fresh answer. Existing focus, prohibition, manual pause and bounded deletion remain.
- Clean Release, 184 offline checks pass. Live recovery unverified; public prerelease.
- Public repository/icon/ZIP and pinned index retrieved; ZIP hash/CRC/manifest verified. SHA-256: cc5c72b160593c08e0fe95e9c35ab2b21ad4f08f47580a24091f4c488f7ddc19.

## 2026-10-28 — Keybound Pilot 1.0.7.0 counted loops, optional logs and usage help

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.7.0
- ZIP: https://github.com/Roxyz0501/KeyboundPilot/releases/download/v1.0.7.0/KeyboundPilot-1.0.7.0.zip
- Source/tag `abd6b6d67e045dc2362d37949ea8ea98b9b6e2e7`; ZIP 132308 bytes; SHA-256 `d52e7d88084d36af744568c2e0bec8b3146dbad54550be035c15b40d0b79af1c`.
- Add a separately started, counted queue/play/leave loop with progress, pause/resume and stop controls. Requests and confirmation clicks are bounded and are not replayed on uncertain outcomes. Unrelated queues are not taken over; stopping does not cancel an existing queue.
- Diagnostic logging is configurable and defaults off, including old-config migration. Disabled diagnostics skip capture and create no files. Active automatic typing refreshes target-content client activity timers at most once per ten seconds, without sending movement or extra keys. Manual pause/stop/departure disables this refresh.
- Installer description and README now explain purpose and simple normal/loop usage. Remove the gameplay-log development banner from UI; retain operational guidance and separate validation documentation.
- Clean Release: zero warnings/errors; 181 offline checks pass. Native background rendering verifies 810 glyphs on four CJK faces, all seven languages and production controls. 78 localization keys and byte-identical canonical tabs verified. Actual repeated games, native result/entry actions and idle-ejection prevention remain unverified; public prerelease, draft=false.
- Public repository and icon HTTP 200 (image/png); downloaded ZIP SHA/CRC/eight files/manifest/version/URLs verified. Shared index commit `292825760b326fc647a0fe1548a09c7e92831fdd`; anonymous main and pinned index both serve 1.0.7.0. All 14 unrelated entries preserved (15 total).
- Source/index/state via GitHub connector; unsupported Release/assets via authenticated standard Roxyz0501 CLI. Installed DLL/configuration and modified local shared repo.json preserved. No captured logs, input strings, game binaries, native inspection artifacts or personal paths published.

## 2026-10-28 — Keybound Pilot 1.0.6.0 nearest moving target and post-submit delay

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.6.0
- ZIP: https://github.com/Roxyz0501/KeyboundPilot/releases/download/v1.0.6.0/KeyboundPilot-1.0.6.0.zip
- Source/tag `615dae42166dfe91c06bdde3dfaeee3e6016eee1`; ZIP 123,122 bytes; SHA-256 `a5c1a4145cc77a57d906b9da763a5c07b960fc4e66ec106cedec98fe0815e3c9`.
- Select observed support/barrier prompts first, casting enemies second, then the closest moving eligible target, then other slots. Motion uses accumulated two-pixel coordinate changes with a two-second window. Closest is the screen-front (larger projected Y) approximation, not world-space distance. In-flight typing is retained.
- Add BetweenWordsMs, default 0, range 0–60000 ms, to seven-language settings and changed-only persistence. Start its deadline at game answer submission; IME Enter, per-key interval and unchanged-answer timeout remain separate. Diagnostics add configured delay and current entity ID only.
- Clean Release zero warnings/errors; 139 offline checks pass, including priority, movement, timing boundaries, old-config migration and new-setting persistence. Native background rendering verifies 776 glyphs across four fonts and seven-language labels/controls. 64 localization keys and canonical shared tabs verified. Updated live game behavior remains unverified.
- Anonymous public repository/icon/ZIP HTTP 200; image/png icon; downloaded ZIP SHA/CRC/eight files/manifest/version/URLs verified. Release prerelease=true, draft=false.
- Shared index `2f1beaa8333506c5a248b66ec1c94f80464d4859`: pinned public index and connected main both 1.0.6.0, full contents verified; all 14 unrelated entries preserved (15 total). The unqualified raw main URL still served 1.0.5.0 from cache at the first verification.
- Source/index/records via GitHub connector; unsupported Release/assets via authenticated standard Roxyz0501 CLI. Installed DLL/configuration and modified local shared repo.json preserved. Captured logs, input strings, native inspection artifacts, host libraries and personal paths excluded from publication.

## 2026-10-28 — Keybound Pilot 1.0.5.0 observed-prompt filtering

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.5.0
- ZIP: https://github.com/Roxyz0501/KeyboundPilot/releases/download/v1.0.5.0/KeyboundPilot-1.0.5.0.zip
- Source/tag `968b743b42a5fb604ff9f1eb1938c67ac87fb6c2`; ZIP 119,672 bytes; SHA-256 `96095ff094520380a6dbede52d291ef2e814423daea3d0ef757e7ade6070d359`.
- Require actual text-node display before admitting a candidate. Remember entity/reading pairs while temporarily concealed; invalidate on replacement/despawn/content reset. Distinguish temporary text hiding from target disappearance. Visibility history is bounded to current slots; diagnostic additions are entity/visibility booleans only.
- Historical recordings lacked child text visibility, so no retrospective first-visible time is asserted. Read-only native display mapping is locally inspected and fails closed on unmatched root/entity/reading; live mapping remains unverified.
- Clean Release zero warnings/errors; 126 offline checks pass. Existing 1.0.4.0 phase/control/priority/IME/font corrections retained. 61 UI keys x 7 languages and canonical tabs verified.
- Anonymous repository/icon/ZIP HTTP 200; image/png icon; ZIP hash/CRC/eight-file manifest verified. Release draft=false, prerelease=true. Public raw main and pinned index `cd628d15f5c2c3d820e7e7d77dff55bdb977950b` both 1.0.5.0; 15 entries and 14 unrelated entries preserved.
- Source/index/records via GitHub connector; Release/assets via standard Roxyz0501 CLI. Captured recordings, input strings, native inspection output, host libraries and personal paths excluded. Installed configuration/DLL and modified local repo.json preserved.

## 2026-10-28 — Keybound Pilot 1.0.4.0 phase continuity and input corrections

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.4.0
- ZIP: https://github.com/Roxyz0501/KeyboundPilot/releases/download/v1.0.4.0/KeyboundPilot-1.0.4.0.zip
- Source/tag `8943197248e0cbaf6d7cac152ec88e9de7093b72`; ZIP 116,336 bytes; SHA-256 `89dc57713caaa0ff75250754d31829780c0a627c6c63069c19ea253672e64b12`.
- Preserve automation across phase/focus transitions; rate-limit focus reacquisition and stop at results/exit. Immediate Start/Resume, geometric Play/Pause/Stop controls and window retention. Support-kind prompts precede casting enemies. Disappearing targets trigger physical Backspace cleanup before the next answer.
- For hiragana vu, request physical F6 once before IME commit and compare vu script/Unicode variants without accepting unrelated readings. Record answer-check categories only. Dynamic glyph coverage, batched four-face font replacement and loading/error handling added.
- Clean Release zero warnings/errors; 114 offline checks plus 3 local replay checks pass. Native background ImGui rendering: 764 characters on four fonts, seven languages, production symbol controls. 61 localization keys x 7 languages; canonical trailing tabs retained. Updated live gameplay and exact reported glyph appearance remain unverified; the specific IME text difference was not captured.
- Anonymous public repository/icon/ZIP HTTP 200; image/png icon; downloaded ZIP SHA/CRC/eight files/manifest/version/URLs verified. Release prerelease=true, draft=false.
- Shared index `89cf20b8bf88f6d20c2c6a24917249d3e879cffa`: public raw main and pinned index version/URLs verified, 15 entries; all 14 unrelated entries preserved.
- Source/index/records via GitHub connector; Release/assets via authenticated standard Roxyz0501 CLI. Installed DLL/configuration and modified local shared repo.json preserved. Captured logs, input strings and detailed per-game records are excluded from publication.

## 2026-10-28 — Keybound Pilot 1.0.3.0 startup focus and resume

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.3.0
- ZIP: https://github.com/Roxyz0501/KeyboundPilot/releases/download/v1.0.3.0/KeyboundPilot-1.0.3.0.zip
- Source/tag `8481e4cbe36f245e45a5eb1fa97c424aca17dc95`; ZIP 111,804 bytes; SHA-256 `a8b48bb665613863bc16d17ef5a75f70d1e8082c42ec38ae4553ed8734e5e16c`.
- Correct startup focus gating: honor arming before UI-capture checks, wait for disabled input, protect another active text editor, activate the dedicated addon and focus its edit node, and observe the last focus attempt before failure.
- User-requested AutoStart defaults true and is configurable/persisted. One automatic start per content entry when input and words are ready. Manual/error stops do not auto-restart; the Resume button re-arms and reacquires focus. Existing hiragana IME mode is preserved.
- Existing wave support, cast priority, user-selected four-second jammer wait and expanded diagnostics remain. Added control-gate/focus-request diagnostics without saving input text. Revised native input/IME/focus success remains unverified in live gameplay.
- Clean Release zero warnings/errors; 89 offline checks and 3 local replay checks passed. 55 UI keys x 7 languages; canonical trailing tabs retained.
- Public repo/icon/ZIP HTTP 200; icon image/png; downloaded ZIP SHA/CRC/manifest/version/URLs verified. Release prerelease=true, draft=false.
- Shared index `6c787c7680b4a2381b2707357305d6449df102ae`: public main/pinned both 1.0.3.0, 15 entries; all 14 unrelated entries preserved.
- Source/index/records via GitHub connector; Release/assets via authenticated standard Roxyz0501 CLI. Installed DLL/configuration and modified local shared repo.json not replaced. Captured logs and detailed per-game statistics are excluded from new publication records.

## 2026-10-28 — Keybound Pilot 1.0.2.0

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.2.0
- ZIP: https://github.com/Roxyz0501/KeyboundPilot/releases/download/v1.0.2.0/KeyboundPilot-1.0.2.0.zip
- Source/tag `25deb02b2bbb69743b62d0b38af7a841b15a96b7`; ZIP 108,267 bytes; SHA-256 `0f53bc9bc10ea98d72c11248e755b3a97bea06f367974357e03ab05e8d6b75f3`.
- Japanese IME input, automatic dedicated-field focus, tilde support, next-word cast priority and user-requested four-second jammer wait implemented. Revised native keyboard/IME behavior remains unverified in live gameplay.
- Diagnostic limits expanded to 64 MiB/session, 256 MiB total and 120 minutes; UI delta encoding added. Captured logs are excluded from distribution.
- Release build: zero warnings/errors; 69 offline checks passed. 53 UI keys across seven languages; canonical trailing tabs retained.
- Public repository/icon/ZIP returned HTTP 200; icon image/png. Downloaded ZIP hash/CRC/manifest verified. Release is public, prerelease=true, draft=false.
- Shared index `ac3f2044be9580e59c3a0dd3b995f5ffae70f35b`: public main and pinned versions both 1.0.2.0; 15 entries with all 14 unrelated entries preserved.
- Source/index/state via GitHub connector; Release/assets via standard Roxyz0501 CLI. Installed plugin/configuration and modified local shared repo.json were not replaced.

## 2026-10-28 — Keybound Pilot 1.0.1.0 gameplay diagnostics

- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.1.0
- ZIP: https://github.com/Roxyz0501/KeyboundPilot/releases/download/v1.0.1.0/KeyboundPilot-1.0.1.0.zip
- Source/tag `e564cc6a77a71512e372d814bdd6f6fa011dfbfb`; ZIP 96,968 bytes, SHA-256 `b2775a937d2e3aa0ed146c03ce79c86f92a9db693f3ac008d3d1e9a294cf1504`.
- User reports no actual typing. This remains open. Added automatic content-only diagnostics independent of auto typing for manual gameplay: dedicated KTG arrays/UI, 100ms sampling, changed-only JSONL deltas, JST daily files, up to 64KiB buffered / 2s flush, 30m / 8MiB per session / 32MiB total / 1000-file cap. Logout/unload flush. No uncertain append replay, no deletion or external upload. No chat, player names, input text or raw key records.
- Static native inspection found the duplicated UI structure and required Enter submission; changed the reader to dedicated KTG arrays and added one physical Enter after each completed word. No live success claimed. Cast priority and typing-prohibition rules await actual gameplay logs; unknown fields stay unnamed.
- Clean Release 0 warnings/errors; 41 offline checks, 49 keys x 7 languages, canonical trailing tabs byte-identical, original icon retained. Public repository/icon/ZIP HTTP200 (icon image/png); anonymous ZIP digest/CRC/manifest verified.
- Shared index `1542050bc9945469cba124f8f2658b694962cb16`: main/pinned 1.0.1.0, 15 entries, all 14 unrelated entries preserved. Release prerelease=true, draft=false.
- Published under explicit user request and standing authorization. Connector for supported source/index/state operations; standard Roxyz0501 CLI for unsupported Release/assets. No installed DLL/configuration overwritten. Real gameplay logs have not yet been collected by this agent; the user must update and play once.

# Published plugin state

## 2026-10-28 — Keybound Pilot 1.0.0.0 initial public preview

- Repository: https://github.com/Roxyz0501/KeyboundPilot
- Release: https://github.com/Roxyz0501/KeyboundPilot/releases/tag/v1.0.0.0
- ZIP: https://github.com/Roxyz0501/KeyboundPilot/releases/download/v1.0.0.0/KeyboundPilot-1.0.0.0.zip
- Source/tag: `e954d15197b0560979bf16bd9188ae639ad7d380`. ZIP 81,820 bytes, 8 files; SHA-256 `6e0091da5250e36520c6b2f14771a12404245cf7d659e751041f39dae46e3e28`; public download and GitHub asset digest match. Release draft=false, prerelease=true.
- Sends Windows scan-code keyboard down/up events (no paste, WM_CHAR, text-field writes or direct game callbacks). Config bounds 20–5000 ms, default 80–150 ms, inclusive random delays; equal bounds fixed. Explicit start, three-second arming, Esc/focus/foreground stop. Current-word presence rechecked before send. No entry/requeue/reward automation.
- Clean nonincremental Release: 0 warnings/errors. 29 offline scheduler/persistence checks pass; tests send no real keys. 37 keys × 7 languages checked; canonical trailing-tab code byte-identical. Original 512×512 keyboard/clock icon visually checked; source JSON/project/packaged manifest retain RepoUrl and IconUrl; Apache-2.0 and notices packaged.
- Live KTG word capture, input focus, physical key recognition and seven-language in-game rendering are unverified. The README, manifest, Release notes and index explicitly identify this experimental limitation. Publication was explicitly requested by the user; no installed DLL or production config changed.
- Repo/icon/ZIP anonymous HTTP 200, icon image/png. Shared index commit `296146236770bf77dc09f9477b701f7421ba01eb`: main and pinned URLs show KeyboundPilot 1.0.0.0, 15 total entries; all 14 prior entries preserved.
- Connector used for supported source/index/state operations. CLI used only for unsupported repository creation and Release/assets; standard authenticated account Roxyz0501 verified. Existing modified local shared-index files were preserved; the published index snapshot is stored in this task's artifacts.

