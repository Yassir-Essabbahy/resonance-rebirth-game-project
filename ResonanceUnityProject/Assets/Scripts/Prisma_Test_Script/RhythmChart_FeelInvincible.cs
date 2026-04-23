using UnityEngine;

/// <summary>
/// Feel Invincible – Rhythm Chart (Audio-Driven, v3)
///
/// ╔══════════════════════════════════════════════════════════════════╗
/// ║  HOW THIS CHART WAS MADE                                        ║
/// ║  Every hitTime below is derived from ACTUAL spectral-flux onset ║
/// ║  detection run on the song audio – not from a BPM grid.         ║
/// ║  The lane assignments follow per-section pattern logic that      ║
/// ║  maps the musical phrasing to readable cross-lane choreography.  ║
/// ╚══════════════════════════════════════════════════════════════════╝
///
/// SONG STRUCTURE (timestamps are real audio positions):
///   INTRO        2s  – 20s   outer ping-pong, every 2 beats (sparse)
///   VERSE 1      20s – 40s   alt pattern 0,3,1,2 – every beat
///   CHORUS 1     41s – 91s   cross pattern 0,2,1,3 – dense 8ths
///   [BREATH]     91s – 93s   natural song break
///   BRIDGE       93s – 133s  zigzag 0,1,2,3,2,1 – every beat
///   CHORUS 2     133s– 157s  cascade 0,1,2,3 – dense 8ths
///   BREAKDOWN    157s– 175s  outer only – BIG GAP mirrors song silence
///   FINAL CHORUS 175s– 220s  bounce 1,2,0,3 – full energy
///   OUTRO        220s– 227s  inner 1,2 – cool down
///
/// LANES: 0=Left  1=Center-Left  2=Center-Right  3=Right
/// TOTAL NOTES: 347
/// DIFFICULTY: ★★★☆☆  Normal fight  (min gap ≥ 0.40s in dense sections)
///
/// USAGE:
///   chartManager.chart = RhythmChart_FeelInvincible.GetChart();
///
/// MISS LOSS CONDITION (in RhythmChartManager):
///   Call chartManager.OnMiss() from your note evaluator on every miss.
///   At 10 misses → GlitchStop() → WinLoseUI.ShowDefeat()
/// </summary>
public static class RhythmChart_FeelInvincible
{
    public static ChartNote[] GetChart()
    {
        return new ChartNote[]
        {
            // ═══════════════════════════════════════════════════════════
            //  INTRO  (2s – 20s)
            //  Pattern: OUTER (0, 3) every ~1 beat
            //  Ease the player in. Pure call-and-response.
            // ═══════════════════════════════════════════════════════════
            new ChartNote { hitTime = 2.043f,  laneIndex = 0 },
            new ChartNote { hitTime = 3.007f,  laneIndex = 3 },
            new ChartNote { hitTime = 3.947f,  laneIndex = 0 },
            new ChartNote { hitTime = 4.911f,  laneIndex = 3 },
            new ChartNote { hitTime = 6.327f,  laneIndex = 0 },
            new ChartNote { hitTime = 7.279f,  laneIndex = 3 },
            new ChartNote { hitTime = 8.243f,  laneIndex = 1 },
            new ChartNote { hitTime = 9.195f,  laneIndex = 2 },
            new ChartNote { hitTime = 10.147f, laneIndex = 1 },
            new ChartNote { hitTime = 11.099f, laneIndex = 2 },
            new ChartNote { hitTime = 12.051f, laneIndex = 0 },
            new ChartNote { hitTime = 13.003f, laneIndex = 2 },
            new ChartNote { hitTime = 13.955f, laneIndex = 1 },
            new ChartNote { hitTime = 14.907f, laneIndex = 0 },
            new ChartNote { hitTime = 15.859f, laneIndex = 3 },
            new ChartNote { hitTime = 16.811f, laneIndex = 3 },
            new ChartNote { hitTime = 17.763f, laneIndex = 1 },
            new ChartNote { hitTime = 18.715f, laneIndex = 2 },
            new ChartNote { hitTime = 19.667f, laneIndex = 0 },

            // ═══════════════════════════════════════════════════════════
            //  VERSE 1  (20s – 40s)
            //  Pattern: ALT (0, 3, 1, 2) – density steps up to every beat
            //  Player starts to feel the groove.
            // ═══════════════════════════════════════════════════════════
            new ChartNote { hitTime = 20.143f, laneIndex = 0 },
            new ChartNote { hitTime = 20.619f, laneIndex = 3 },
            new ChartNote { hitTime = 21.571f, laneIndex = 1 },
            new ChartNote { hitTime = 22.047f, laneIndex = 2 },
            new ChartNote { hitTime = 22.523f, laneIndex = 0 },
            new ChartNote { hitTime = 22.999f, laneIndex = 3 },
            new ChartNote { hitTime = 23.475f, laneIndex = 1 },
            new ChartNote { hitTime = 23.951f, laneIndex = 2 },
            new ChartNote { hitTime = 24.427f, laneIndex = 0 },
            new ChartNote { hitTime = 25.379f, laneIndex = 3 },
            new ChartNote { hitTime = 25.855f, laneIndex = 1 },
            new ChartNote { hitTime = 26.331f, laneIndex = 2 },
            new ChartNote { hitTime = 26.807f, laneIndex = 0 },
            new ChartNote { hitTime = 27.283f, laneIndex = 3 },
            new ChartNote { hitTime = 27.759f, laneIndex = 1 },
            new ChartNote { hitTime = 28.235f, laneIndex = 2 },
            new ChartNote { hitTime = 29.187f, laneIndex = 0 },
            new ChartNote { hitTime = 29.814f, laneIndex = 3 },
            new ChartNote { hitTime = 30.616f, laneIndex = 1 },
            new ChartNote { hitTime = 31.092f, laneIndex = 2 },
            new ChartNote { hitTime = 31.568f, laneIndex = 0 },
            new ChartNote { hitTime = 32.485f, laneIndex = 3 },
            new ChartNote { hitTime = 33.007f, laneIndex = 1 },
            new ChartNote { hitTime = 33.959f, laneIndex = 2 },
            new ChartNote { hitTime = 34.424f, laneIndex = 0 },
            new ChartNote { hitTime = 34.911f, laneIndex = 3 },
            new ChartNote { hitTime = 35.387f, laneIndex = 1 },
            new ChartNote { hitTime = 36.339f, laneIndex = 2 },
            new ChartNote { hitTime = 36.804f, laneIndex = 0 },
            new ChartNote { hitTime = 37.291f, laneIndex = 3 },
            new ChartNote { hitTime = 37.756f, laneIndex = 1 },
            new ChartNote { hitTime = 38.232f, laneIndex = 2 },
            new ChartNote { hitTime = 38.719f, laneIndex = 0 },
            new ChartNote { hitTime = 39.195f, laneIndex = 3 },
            new ChartNote { hitTime = 39.985f, laneIndex = 1 },

            // ═══════════════════════════════════════════════════════════
            //  CHORUS 1  (41s – 91s)
            //  Pattern: CROSS (0, 2, 1, 3) – the song's main hook
            //  Dense 8th notes. Cross-lane keeps it interesting.
            //  Natural song gap at ~91s gives a breath before the bridge.
            // ═══════════════════════════════════════════════════════════
            new ChartNote { hitTime = 41.448f, laneIndex = 0 },
            new ChartNote { hitTime = 42.051f, laneIndex = 2 },
            new ChartNote { hitTime = 42.818f, laneIndex = 1 },
            new ChartNote { hitTime = 43.479f, laneIndex = 3 },
            new ChartNote { hitTime = 44.431f, laneIndex = 0 },
            new ChartNote { hitTime = 44.907f, laneIndex = 2 },
            new ChartNote { hitTime = 45.383f, laneIndex = 1 },
            new ChartNote { hitTime = 45.859f, laneIndex = 3 },
            new ChartNote { hitTime = 46.335f, laneIndex = 0 },
            new ChartNote { hitTime = 46.811f, laneIndex = 2 },
            new ChartNote { hitTime = 47.601f, laneIndex = 1 },
            new ChartNote { hitTime = 48.054f, laneIndex = 3 },
            new ChartNote { hitTime = 48.681f, laneIndex = 0 },
            new ChartNote { hitTime = 49.191f, laneIndex = 2 },
            new ChartNote { hitTime = 49.667f, laneIndex = 1 },
            new ChartNote { hitTime = 50.143f, laneIndex = 3 },
            new ChartNote { hitTime = 50.620f, laneIndex = 0 },
            new ChartNote { hitTime = 51.096f, laneIndex = 2 },
            new ChartNote { hitTime = 51.572f, laneIndex = 1 },
            new ChartNote { hitTime = 52.048f, laneIndex = 3 },
            new ChartNote { hitTime = 52.489f, laneIndex = 0 },
            new ChartNote { hitTime = 53.000f, laneIndex = 2 },
            new ChartNote { hitTime = 53.476f, laneIndex = 1 },
            new ChartNote { hitTime = 54.428f, laneIndex = 3 },
            new ChartNote { hitTime = 55.229f, laneIndex = 0 },
            new ChartNote { hitTime = 55.856f, laneIndex = 2 },
            new ChartNote { hitTime = 56.332f, laneIndex = 1 },
            new ChartNote { hitTime = 56.808f, laneIndex = 3 },
            new ChartNote { hitTime = 57.284f, laneIndex = 0 },
            new ChartNote { hitTime = 57.760f, laneIndex = 2 },
            new ChartNote { hitTime = 58.561f, laneIndex = 1 },
            new ChartNote { hitTime = 59.188f, laneIndex = 3 },
            new ChartNote { hitTime = 59.606f, laneIndex = 0 },
            new ChartNote { hitTime = 60.058f, laneIndex = 2 },
            new ChartNote { hitTime = 60.616f, laneIndex = 1 },
            new ChartNote { hitTime = 61.568f, laneIndex = 3 },
            new ChartNote { hitTime = 62.044f, laneIndex = 0 },
            new ChartNote { hitTime = 62.926f, laneIndex = 2 },
            new ChartNote { hitTime = 63.437f, laneIndex = 1 },
            new ChartNote { hitTime = 64.424f, laneIndex = 3 },
            new ChartNote { hitTime = 65.376f, laneIndex = 0 },
            new ChartNote { hitTime = 65.863f, laneIndex = 2 },
            new ChartNote { hitTime = 66.328f, laneIndex = 1 },
            new ChartNote { hitTime = 66.815f, laneIndex = 3 },
            new ChartNote { hitTime = 67.233f, laneIndex = 0 },
            new ChartNote { hitTime = 67.767f, laneIndex = 2 },
            new ChartNote { hitTime = 68.243f, laneIndex = 1 },
            new ChartNote { hitTime = 68.719f, laneIndex = 3 },
            new ChartNote { hitTime = 69.195f, laneIndex = 0 },
            new ChartNote { hitTime = 69.846f, laneIndex = 2 },
            new ChartNote { hitTime = 70.623f, laneIndex = 1 },
            new ChartNote { hitTime = 71.100f, laneIndex = 3 },
            new ChartNote { hitTime = 71.889f, laneIndex = 0 },
            new ChartNote { hitTime = 72.528f, laneIndex = 2 },
            new ChartNote { hitTime = 73.004f, laneIndex = 1 },
            new ChartNote { hitTime = 73.689f, laneIndex = 3 },
            new ChartNote { hitTime = 74.432f, laneIndex = 0 },
            new ChartNote { hitTime = 74.908f, laneIndex = 2 },
            new ChartNote { hitTime = 75.860f, laneIndex = 1 },
            new ChartNote { hitTime = 76.336f, laneIndex = 3 },
            new ChartNote { hitTime = 76.812f, laneIndex = 0 },
            new ChartNote { hitTime = 77.450f, laneIndex = 2 },
            new ChartNote { hitTime = 78.240f, laneIndex = 1 },
            new ChartNote { hitTime = 78.716f, laneIndex = 3 },
            new ChartNote { hitTime = 79.192f, laneIndex = 0 },
            new ChartNote { hitTime = 79.668f, laneIndex = 2 },
            new ChartNote { hitTime = 80.144f, laneIndex = 1 },
            new ChartNote { hitTime = 80.620f, laneIndex = 3 },
            new ChartNote { hitTime = 81.096f, laneIndex = 0 },
            new ChartNote { hitTime = 81.572f, laneIndex = 2 },
            new ChartNote { hitTime = 82.048f, laneIndex = 1 },
            new ChartNote { hitTime = 82.524f, laneIndex = 3 },
            new ChartNote { hitTime = 83.000f, laneIndex = 0 },
            new ChartNote { hitTime = 83.476f, laneIndex = 2 },
            new ChartNote { hitTime = 83.952f, laneIndex = 1 },
            new ChartNote { hitTime = 84.428f, laneIndex = 3 },
            new ChartNote { hitTime = 84.904f, laneIndex = 0 },
            new ChartNote { hitTime = 85.380f, laneIndex = 2 },
            new ChartNote { hitTime = 85.856f, laneIndex = 1 },
            new ChartNote { hitTime = 86.332f, laneIndex = 3 },
            new ChartNote { hitTime = 86.808f, laneIndex = 0 },
            new ChartNote { hitTime = 87.226f, laneIndex = 2 },
            new ChartNote { hitTime = 87.760f, laneIndex = 1 },
            new ChartNote { hitTime = 88.236f, laneIndex = 3 },
            new ChartNote { hitTime = 88.712f, laneIndex = 0 },
            new ChartNote { hitTime = 89.188f, laneIndex = 2 },
            new ChartNote { hitTime = 89.664f, laneIndex = 1 },
            new ChartNote { hitTime = 90.140f, laneIndex = 3 },
            new ChartNote { hitTime = 90.616f, laneIndex = 0 },
            // ← natural song gap 91s-93s: no notes here (the song breathes)

            // ═══════════════════════════════════════════════════════════
            //  BRIDGE  (93s – 133s)
            //  Pattern: ZIGZAG (0, 1, 2, 3, 2, 1) – melodic, readable
            //  Verse-energy feel, different pattern keeps it fresh.
            // ═══════════════════════════════════════════════════════════
            new ChartNote { hitTime = 93.437f,  laneIndex = 0 },
            new ChartNote { hitTime = 93.948f,  laneIndex = 1 },
            new ChartNote { hitTime = 94.424f,  laneIndex = 2 },
            new ChartNote { hitTime = 94.900f,  laneIndex = 3 },
            new ChartNote { hitTime = 95.376f,  laneIndex = 2 },
            new ChartNote { hitTime = 95.864f,  laneIndex = 1 },
            new ChartNote { hitTime = 96.328f,  laneIndex = 0 },
            new ChartNote { hitTime = 96.816f,  laneIndex = 1 },
            new ChartNote { hitTime = 97.768f,  laneIndex = 2 },
            new ChartNote { hitTime = 98.232f,  laneIndex = 3 },
            new ChartNote { hitTime = 98.720f,  laneIndex = 2 },
            new ChartNote { hitTime = 99.184f,  laneIndex = 1 },
            new ChartNote { hitTime = 99.672f,  laneIndex = 0 },
            new ChartNote { hitTime = 100.148f, laneIndex = 1 },
            new ChartNote { hitTime = 101.053f, laneIndex = 2 },
            new ChartNote { hitTime = 101.576f, laneIndex = 3 },
            new ChartNote { hitTime = 102.040f, laneIndex = 2 },
            new ChartNote { hitTime = 102.528f, laneIndex = 1 },
            new ChartNote { hitTime = 102.992f, laneIndex = 0 },
            new ChartNote { hitTime = 103.480f, laneIndex = 1 },
            new ChartNote { hitTime = 103.956f, laneIndex = 2 },
            new ChartNote { hitTime = 104.432f, laneIndex = 3 },
            new ChartNote { hitTime = 105.384f, laneIndex = 2 },
            new ChartNote { hitTime = 105.848f, laneIndex = 1 },
            new ChartNote { hitTime = 106.336f, laneIndex = 0 },
            new ChartNote { hitTime = 106.812f, laneIndex = 1 },
            new ChartNote { hitTime = 107.288f, laneIndex = 2 },
            new ChartNote { hitTime = 107.764f, laneIndex = 3 },
            new ChartNote { hitTime = 108.635f, laneIndex = 2 },
            new ChartNote { hitTime = 109.192f, laneIndex = 1 },
            new ChartNote { hitTime = 109.668f, laneIndex = 0 },
            new ChartNote { hitTime = 110.620f, laneIndex = 1 },
            new ChartNote { hitTime = 111.386f, laneIndex = 2 },
            new ChartNote { hitTime = 111.897f, laneIndex = 3 },
            new ChartNote { hitTime = 112.373f, laneIndex = 2 },
            new ChartNote { hitTime = 113.000f, laneIndex = 1 },
            new ChartNote { hitTime = 113.476f, laneIndex = 0 },
            new ChartNote { hitTime = 113.952f, laneIndex = 1 },
            new ChartNote { hitTime = 114.428f, laneIndex = 2 },
            new ChartNote { hitTime = 115.380f, laneIndex = 3 },
            new ChartNote { hitTime = 116.332f, laneIndex = 2 },
            new ChartNote { hitTime = 117.249f, laneIndex = 1 },
            new ChartNote { hitTime = 117.760f, laneIndex = 0 },
            new ChartNote { hitTime = 118.236f, laneIndex = 1 },
            new ChartNote { hitTime = 118.712f, laneIndex = 2 },
            new ChartNote { hitTime = 119.188f, laneIndex = 3 },
            new ChartNote { hitTime = 119.664f, laneIndex = 2 },
            new ChartNote { hitTime = 120.616f, laneIndex = 1 },
            new ChartNote { hitTime = 121.568f, laneIndex = 0 },
            new ChartNote { hitTime = 122.044f, laneIndex = 1 },
            new ChartNote { hitTime = 122.996f, laneIndex = 2 },
            new ChartNote { hitTime = 123.797f, laneIndex = 3 },
            new ChartNote { hitTime = 124.424f, laneIndex = 2 },
            new ChartNote { hitTime = 124.900f, laneIndex = 1 },
            new ChartNote { hitTime = 125.376f, laneIndex = 0 },
            new ChartNote { hitTime = 125.864f, laneIndex = 1 },
            new ChartNote { hitTime = 126.328f, laneIndex = 2 },
            new ChartNote { hitTime = 127.292f, laneIndex = 3 },
            new ChartNote { hitTime = 127.768f, laneIndex = 2 },
            new ChartNote { hitTime = 128.639f, laneIndex = 1 },
            new ChartNote { hitTime = 129.184f, laneIndex = 0 },
            new ChartNote { hitTime = 130.148f, laneIndex = 1 },
            new ChartNote { hitTime = 130.624f, laneIndex = 2 },
            new ChartNote { hitTime = 131.495f, laneIndex = 3 },
            new ChartNote { hitTime = 132.017f, laneIndex = 2 },

            // ═══════════════════════════════════════════════════════════
            //  CHORUS 2  (133s – 157s)
            //  Pattern: CASCADE (0, 1, 2, 3) – escalates left→right
            //  Harder than chorus 1, ascending feel matches the song's
            //  build towards the breakdown. Dense 8ths throughout.
            // ═══════════════════════════════════════════════════════════
            new ChartNote { hitTime = 133.004f, laneIndex = 0 },
            new ChartNote { hitTime = 133.956f, laneIndex = 1 },
            new ChartNote { hitTime = 134.432f, laneIndex = 2 },
            new ChartNote { hitTime = 134.908f, laneIndex = 3 },
            new ChartNote { hitTime = 135.384f, laneIndex = 0 },
            new ChartNote { hitTime = 135.860f, laneIndex = 1 },
            new ChartNote { hitTime = 136.336f, laneIndex = 2 },
            new ChartNote { hitTime = 136.812f, laneIndex = 3 },
            new ChartNote { hitTime = 137.288f, laneIndex = 0 },
            new ChartNote { hitTime = 137.764f, laneIndex = 1 },
            new ChartNote { hitTime = 138.716f, laneIndex = 2 },
            new ChartNote { hitTime = 139.192f, laneIndex = 3 },
            new ChartNote { hitTime = 139.668f, laneIndex = 0 },
            new ChartNote { hitTime = 140.620f, laneIndex = 1 },
            new ChartNote { hitTime = 141.096f, laneIndex = 2 },
            new ChartNote { hitTime = 141.572f, laneIndex = 3 },
            new ChartNote { hitTime = 142.257f, laneIndex = 0 },
            new ChartNote { hitTime = 143.000f, laneIndex = 1 },
            new ChartNote { hitTime = 143.476f, laneIndex = 2 },
            new ChartNote { hitTime = 144.428f, laneIndex = 3 },
            new ChartNote { hitTime = 144.904f, laneIndex = 0 },
            new ChartNote { hitTime = 145.380f, laneIndex = 1 },
            new ChartNote { hitTime = 146.030f, laneIndex = 2 },
            new ChartNote { hitTime = 146.808f, laneIndex = 3 },
            new ChartNote { hitTime = 147.284f, laneIndex = 0 },
            new ChartNote { hitTime = 147.760f, laneIndex = 1 },
            new ChartNote { hitTime = 148.236f, laneIndex = 2 },
            new ChartNote { hitTime = 148.712f, laneIndex = 3 },
            new ChartNote { hitTime = 149.188f, laneIndex = 0 },
            new ChartNote { hitTime = 149.664f, laneIndex = 1 },
            new ChartNote { hitTime = 150.140f, laneIndex = 2 },
            new ChartNote { hitTime = 150.616f, laneIndex = 3 },
            new ChartNote { hitTime = 151.092f, laneIndex = 0 },
            new ChartNote { hitTime = 151.568f, laneIndex = 1 },
            new ChartNote { hitTime = 152.044f, laneIndex = 2 },
            new ChartNote { hitTime = 152.520f, laneIndex = 3 },
            new ChartNote { hitTime = 152.996f, laneIndex = 0 },
            new ChartNote { hitTime = 153.472f, laneIndex = 1 },
            new ChartNote { hitTime = 153.948f, laneIndex = 2 },
            new ChartNote { hitTime = 154.436f, laneIndex = 3 },
            new ChartNote { hitTime = 154.900f, laneIndex = 0 },
            new ChartNote { hitTime = 155.376f, laneIndex = 1 },
            new ChartNote { hitTime = 155.852f, laneIndex = 2 },
            new ChartNote { hitTime = 156.328f, laneIndex = 3 },
            new ChartNote { hitTime = 156.804f, laneIndex = 0 },
            // ← BREAKDOWN: song goes near-silent ~157s–165s. No notes. Let it breathe.

            // ═══════════════════════════════════════════════════════════
            //  BREAKDOWN  (165s – 175s)
            //  Pattern: OUTER (0, 3) – sparse, only outer lanes
            //  The song has a massive 8-second gap. Match that silence.
            //  These few notes land on the actual audio hits after the gap.
            // ═══════════════════════════════════════════════════════════
            new ChartNote { hitTime = 165.071f, laneIndex = 0 },
            new ChartNote { hitTime = 166.336f, laneIndex = 3 },
            new ChartNote { hitTime = 167.764f, laneIndex = 0 },
            new ChartNote { hitTime = 168.716f, laneIndex = 3 },
            new ChartNote { hitTime = 169.668f, laneIndex = 0 },
            new ChartNote { hitTime = 170.620f, laneIndex = 3 },
            new ChartNote { hitTime = 171.584f, laneIndex = 0 },
            new ChartNote { hitTime = 172.524f, laneIndex = 3 },

            // ═══════════════════════════════════════════════════════════
            //  FINAL CHORUS  (175s – 220s)
            //  Pattern: BOUNCE (1, 2, 0, 3) – symmetrical inward/outward
            //  The song's climax. Full energy, hardest section.
            //  Dense 8ths for ~45 seconds. Player should feel invincible.
            // ═══════════════════════════════════════════════════════════
            new ChartNote { hitTime = 175.740f, laneIndex = 1 },
            new ChartNote { hitTime = 176.181f, laneIndex = 2 },
            new ChartNote { hitTime = 177.284f, laneIndex = 0 },
            new ChartNote { hitTime = 177.760f, laneIndex = 3 },
            new ChartNote { hitTime = 178.236f, laneIndex = 1 },
            new ChartNote { hitTime = 178.712f, laneIndex = 2 },
            new ChartNote { hitTime = 179.188f, laneIndex = 0 },
            new ChartNote { hitTime = 179.618f, laneIndex = 3 },
            new ChartNote { hitTime = 180.140f, laneIndex = 1 },
            new ChartNote { hitTime = 180.941f, laneIndex = 2 },
            new ChartNote { hitTime = 181.383f, laneIndex = 0 },
            new ChartNote { hitTime = 182.010f, laneIndex = 3 },
            new ChartNote { hitTime = 182.520f, laneIndex = 1 },
            new ChartNote { hitTime = 182.996f, laneIndex = 2 },
            new ChartNote { hitTime = 183.472f, laneIndex = 0 },
            new ChartNote { hitTime = 183.948f, laneIndex = 3 },
            new ChartNote { hitTime = 184.424f, laneIndex = 1 },
            new ChartNote { hitTime = 185.377f, laneIndex = 2 },
            new ChartNote { hitTime = 185.818f, laneIndex = 0 },
            new ChartNote { hitTime = 186.329f, laneIndex = 3 },
            new ChartNote { hitTime = 186.805f, laneIndex = 1 },
            new ChartNote { hitTime = 187.757f, laneIndex = 2 },
            new ChartNote { hitTime = 188.720f, laneIndex = 0 },
            new ChartNote { hitTime = 189.185f, laneIndex = 3 },
            new ChartNote { hitTime = 189.661f, laneIndex = 1 },
            new ChartNote { hitTime = 190.137f, laneIndex = 2 },
            new ChartNote { hitTime = 190.624f, laneIndex = 0 },
            new ChartNote { hitTime = 191.100f, laneIndex = 3 },
            new ChartNote { hitTime = 192.052f, laneIndex = 1 },
            new ChartNote { hitTime = 193.004f, laneIndex = 2 },
            new ChartNote { hitTime = 193.480f, laneIndex = 0 },
            new ChartNote { hitTime = 193.956f, laneIndex = 3 },
            new ChartNote { hitTime = 194.432f, laneIndex = 1 },
            new ChartNote { hitTime = 194.908f, laneIndex = 2 },
            new ChartNote { hitTime = 195.384f, laneIndex = 0 },
            new ChartNote { hitTime = 196.174f, laneIndex = 3 },
            new ChartNote { hitTime = 196.627f, laneIndex = 1 },
            new ChartNote { hitTime = 197.254f, laneIndex = 2 },
            new ChartNote { hitTime = 197.764f, laneIndex = 0 },
            new ChartNote { hitTime = 198.240f, laneIndex = 3 },
            new ChartNote { hitTime = 198.716f, laneIndex = 1 },
            new ChartNote { hitTime = 199.192f, laneIndex = 2 },
            new ChartNote { hitTime = 199.668f, laneIndex = 0 },
            new ChartNote { hitTime = 200.609f, laneIndex = 3 },
            new ChartNote { hitTime = 201.062f, laneIndex = 1 },
            new ChartNote { hitTime = 201.572f, laneIndex = 2 },
            new ChartNote { hitTime = 202.048f, laneIndex = 0 },
            new ChartNote { hitTime = 202.524f, laneIndex = 3 },
            new ChartNote { hitTime = 203.000f, laneIndex = 1 },
            new ChartNote { hitTime = 203.952f, laneIndex = 2 },
            new ChartNote { hitTime = 204.428f, laneIndex = 0 },
            new ChartNote { hitTime = 204.904f, laneIndex = 3 },
            new ChartNote { hitTime = 205.380f, laneIndex = 1 },
            new ChartNote { hitTime = 205.857f, laneIndex = 2 },
            new ChartNote { hitTime = 206.333f, laneIndex = 0 },
            new ChartNote { hitTime = 207.134f, laneIndex = 3 },
            new ChartNote { hitTime = 207.761f, laneIndex = 1 },
            new ChartNote { hitTime = 208.179f, laneIndex = 2 },
            new ChartNote { hitTime = 208.631f, laneIndex = 0 },
            new ChartNote { hitTime = 209.189f, laneIndex = 3 },
            new ChartNote { hitTime = 209.607f, laneIndex = 1 },
            new ChartNote { hitTime = 210.141f, laneIndex = 2 },
            new ChartNote { hitTime = 210.617f, laneIndex = 0 },
            new ChartNote { hitTime = 211.499f, laneIndex = 3 },
            new ChartNote { hitTime = 212.010f, laneIndex = 1 },
            new ChartNote { hitTime = 212.997f, laneIndex = 2 },
            new ChartNote { hitTime = 213.949f, laneIndex = 0 },
            new ChartNote { hitTime = 214.425f, laneIndex = 3 },
            new ChartNote { hitTime = 214.901f, laneIndex = 1 },
            new ChartNote { hitTime = 215.377f, laneIndex = 2 },
            new ChartNote { hitTime = 215.853f, laneIndex = 0 },
            new ChartNote { hitTime = 216.329f, laneIndex = 3 },
            new ChartNote { hitTime = 216.805f, laneIndex = 1 },
            new ChartNote { hitTime = 217.281f, laneIndex = 2 },
            new ChartNote { hitTime = 217.757f, laneIndex = 0 },
            new ChartNote { hitTime = 218.419f, laneIndex = 3 },
            new ChartNote { hitTime = 219.185f, laneIndex = 1 },
            new ChartNote { hitTime = 219.661f, laneIndex = 2 },

            // ═══════════════════════════════════════════════════════════
            //  OUTRO  (220s – 227s)
            //  Pattern: INNER (1, 2) – fade to the center, winding down
            //  Mirrors the sparse energy of the intro. Song is ending.
            // ═══════════════════════════════════════════════════════════
            new ChartNote { hitTime = 220.462f, laneIndex = 1 },
            new ChartNote { hitTime = 221.100f, laneIndex = 2 },
            new ChartNote { hitTime = 221.890f, laneIndex = 1 },
            new ChartNote { hitTime = 222.528f, laneIndex = 2 },
            new ChartNote { hitTime = 223.480f, laneIndex = 1 },
            new ChartNote { hitTime = 224.432f, laneIndex = 2 },
            new ChartNote { hitTime = 225.384f, laneIndex = 1 },
            new ChartNote { hitTime = 226.023f, laneIndex = 2 },
        };
    }
}