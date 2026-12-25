# Quran verification tools

`build_verification_data.py` compares the shipped Tanzil text with the independent QPC Hafs text and writes:

- `Assets/_Project/Content/Quran/Verification/qpc-skeleton-sha256.txt` — per-verse SHA-256 of the QPC letter skeleton, used by `QuranCrossCheckTests`
- `crosscheck-report.json` — copy to `Docs/QuranCrossCheckReport.json`

```bash
curl -sSL -o qpc_hafs.json "https://api.quran.com/api/v4/quran/verses/qpc_hafs"
python -I -X utf8 build_verification_data.py ../../Assets/_Project/Content/Quran/Source/quran-uthmani.txt qpc_hafs.json ../../Assets/_Project/Content/Quran/Verification
```

The skeleton normalisation must stay identical to `QuranSkeleton.cs`.
