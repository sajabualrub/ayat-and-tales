# Quran Data — Provenance and Verification

> Quranic accuracy is the project's highest priority. No Quranic text is ever generated, typed by hand,
> paraphrased, or modified. This document records where the text comes from and how it is verified.

## 1. Primary source (shipped in the game)

| | |
|---|---|
| Text | Tanzil Quran Text — Uthmani, **version 1.1** |
| File | `Assets/_Project/Content/Quran/Source/quran-uthmani.txt` (format `surah|ayah|text`, with pause marks, sajdah and rub' el-hizb signs) |
| Metadata | Tanzil `quran-data.xml` v1.0 (surah names, verse counts) — `Assets/_Project/Content/Quran/Source/quran-data.xml` |
| Downloaded | 2026-11-03 from `https://tanzil.net/pub/download/` and `https://tanzil.net/res/text/metadata/quran-data.xml` |
| SHA-256 (text) | `7f30c647331a61100ebf24a80507dc0fcdd9f2df97f1312b5b2dfcb982a7f326` |
| SHA-256 (metadata) | `8867c1d88191472adec9db694b3cd9f135b1a2ef580574d32cf888dcb22c5c7a` |
| License | Creative Commons Attribution 3.0, with Tanzil's terms: verbatim copies only (**changing the text is not allowed**), the source (Tanzil Project) must be clearly indicated with a link to tanzil.net, and the copyright notice must be kept. The file is shipped unmodified with its notice. **Release task:** add the Tanzil credit and link to the in-game About/Credits screen and the store listing. |

The checksum only proves the file has not changed since download. **It does not prove the text is correct.**
Correctness rests on the independent checks below and on human review.

## 2. Independent verification (done 2026-11-03)

| Check | Independent source | Result |
|---|---|---|
| Letters of every verse, in order (consonantal skeleton, hamza/alef forms folded) | King Fahd Glorious Quran Printing Complex (QPC) Hafs text, via `api.quran.com/api/v4/quran/verses/qpc_hafs` | **6236 / 6236 verses match. 0 letter mismatches.** |
| Word boundaries | Same QPC text | 3 verses differ only in how words are spaced (letters identical): 15:7 لَوْ مَا / لَوْمَا, 27:20 and 36:22 مَا لِىَ / مَالِيَ. Known orthographic convention difference between the two editions. Listed for scholar review. |
| Verse count per surah | Hard-coded Kufan/Hafs count in `QuranIntegrity.VersesPerSurah` + Tanzil metadata + Quran.com chapters API | All three agree for all 114 surahs; total 6236. |
| Surah Arabic names | Tanzil metadata vs Quran.com chapters API | All 114 identical. |
| Basmala | Tanzil prefixes the basmala to verse 1 of surahs 2–114 except 9 | Detected exactly in 112 surahs; separated without changing any character. |

Diacritics and Quranic marks are encoded differently between Tanzil and QPC, so they cannot be compared
automatically character-by-character. They rely on Tanzil's own verification and on **human review by a
qualified reviewer (hafiz/scholar) of every verse used in the game, on device.**

Full report: `Docs/QuranCrossCheckReport.json`. Regenerate with
`Tools/QuranVerification/build_verification_data.py`.

## 3. Runtime safeguards (fail-closed)

Implemented in `QuranDatabase` (`Assets/_Project/Scripts/Quran/`):

1. SHA-256 of both files must match the verified values → otherwise **the whole database is rejected and no verse is shown**.
2. Text must be valid UTF-8, every line well-formed, verses in exact order, counts matching the reference table, exactly 6236 verses → otherwise rejected.
3. Per verse: non-empty, only the 70 code points used by the verified text, no stray spacing, basmala prefix where expected → otherwise **that verse is withheld**.
4. Reviewer blocklist (`QuranDataConfig.blockedVerses`) → any verse can be withheld manually, with a reason.
5. Displayed text is always an exact substring of the source line. Verse completion hides a word **visually** (transparent) — the text itself is never altered or reconstructed.
6. Game content stores only references (`surah:ayah`, `surah:ayah#word`). Answer options are resolved from the database, never typed.

## 4. Automated tests (`Assets/_Project/Tests/EditMode`)

19 tests, all passing on 2026-11-03: checksums, verified status, 114 surahs and counts, names, every verse
present and unaltered, token re-join, basmala handling, pause/sajdah marks, QPC cross-check of all 6236
verses, fail-closed on a single changed byte / changed metadata / missing files, reviewer blocklist,
verse reference bounds, story validation, no pasted Quranic text in authored fields.

## 5. Updating the text

Never edit the source file. To adopt a new Tanzil version: download, re-run the verification script,
update both checksums in `QuranIntegrity.cs`, run all tests, and repeat human review for verses in use.
