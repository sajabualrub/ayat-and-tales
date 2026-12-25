# Phase 1 — Foundation (status: awaiting approval)

## Project settings
- Unity 6000.3.24f1, URP 2D, platform **Android** (IL2CPP, ARM64). iOS needs a Mac to build.
- Bundle ID `com.ayatandtales.game` (placeholder; change before first store upload if desired).
- Removed unused packages: Visual Effect Graph, ProBuilder, glTFast, Visual Scripting, Multiplayer Center.
- UI Toolkit **Advanced Text Generator enabled** (required for Arabic shaping, diacritics and RTL).

## Architecture
```
Assets/_Project/
  Scripts/Core      AyatTales.Core      ServiceLocator, GameLog
  Scripts/Quran     AyatTales.Quran     VerseRef, QuranDatabase (fail-closed), QuranIntegrity, QuranSkeleton, QuranDataConfig
  Scripts/Content   AyatTales.Content   StoryDefinition, ProphetDefinition, content types, StoryValidator
  Scripts/App       AyatTales.App       GameBootstrap (verifies Quran data, registers services, loads first scene)
  Scripts/DevTools  AyatTales.DevTools  QuranRenderTest (development only)
  Tests/EditMode    AyatTales.Tests.EditMode (19 tests)
  Content/Quran     Source/ (verified Tanzil files), Verification/ (QPC hashes), QuranDataConfig.asset
  Content/Prophets  Nuh, Hud, Salih, Yunus (names only — no visual data by design)
  Content/Stories   Nuh/Story_Nuh.asset
  Fonts/AmiriQuran  Amiri Quran 1.003 (SIL Open Font License) + SDF font asset
  Scenes            Bootstrap.unity (index 0), Dev_QuranRenderTest.unity
Docs/               this file, QuranDataProvenance.md, QuranCrossCheckReport.json
Tools/QuranVerification/  verification script
```
Dependencies flow one way: Core ← Quran ← Content ← App. Gameplay, UI, Companion (SAJA), Network and
Progression assemblies are added in their phases.

## Story content model
A `StoryDefinition` holds title, Prophet, summary, Quranic primary sources, ordered hints, the Prophet
identification question, verse-completion challenges, lessons, and a review record. Every hint and
lesson declares its basis (Quran / Authentic Hadith / Tafsir / Educational explanation) with citations.
It contains **no Quranic text**: verses and every answer option are references into the verified database.
Only `Approved` stories are publishable.

## Prophet Nuh (Noah) — example story
- Facts limited to explicit Quranic statements: 7:59–64, 11:25–48, 23:23–30, 26:105–122, 29:14–15, 54:9–15, 71:1–28.
- 4 progressive hints, 4 Prophet options, 2 verse challenges (11:37 hides «ٱلْفُلْكَ»; 29:14 hides «ٱلطُّوفَانُ»), 3 lessons.
- Distractors are real words from the verified text (e.g. ٱلصَّيْحَةُ 11:67, ٱلرَّجْفَةُ 7:78, ٱلصَّـٰعِقَةُ 51:44 — the punishments of other peoples).
- Status: **Pending scholar review.** It passes every automated check, but it is not "reviewed" until a qualified scholar approves it.

## Rendering test
- Editor: verified passages render correctly (shaping, harakat, small high marks, pause marks, ۞, ۩, ayah-end
  ornaments with Arabic-Indic digits, basmala separated, right-to-left wrapping). Screenshots in `Captures/`.
- Hidden-word technique works (word made transparent; text unchanged).
- **Not yet done: verification on physical Android/iOS devices** — see the APK in `Builds/Android/`.

## Open items for the next phase gate
1. Install the APK on 2–3 real phones and check every passage with a hafiz.
2. Scholar review of `Story_Nuh` and of the 3 word-boundary differences.
3. Decisions still pending: orientation, age range (under 13?), languages, art sourcing.
