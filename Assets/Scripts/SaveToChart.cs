using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public static class ChartSaver
{
    public static void SaveToChart(
        MusicChart chart,
        List<float> times_A,
        List<float> times_S,
        List<float> times_K,
        List<float> times_L)
    {
        int totalSteps = chart.TotalSteps;
        float secPerStep = chart.SecPerStep;

        if (chart.pattern == null || chart.pattern.Length != totalSteps)
        {
            chart.pattern = new string[totalSteps];
        }

        for (int i = 0; i < totalSteps; i++)
        {
            chart.pattern[i] = "0,0,0,0";
        }

        void Apply(List<float> times, int laneIndex)
        {
            foreach (float t in times)
            {
                float adjustedTime = t - chart.offset;
                int stepIndex = Mathf.RoundToInt(adjustedTime / secPerStep);
                if (stepIndex < 0 || stepIndex >= totalSteps) continue;

                string[] lanes = chart.pattern[stepIndex].Split(',');
                if (lanes.Length != 4) lanes = new[] { "0", "0", "0", "0" };

                lanes[laneIndex] = "1";
                chart.pattern[stepIndex] = string.Join(",", lanes);
            }
        }

        Debug.Log($"[SaveToChart] totalSteps={totalSteps}, secPerStep={secPerStep}, offset={chart.offset}, " +
          $"A={times_A?.Count}, S={times_S?.Count}, K={times_K?.Count}, L={times_L?.Count}");

        Apply(times_A, 0);
        Apply(times_S, 1);
        Apply(times_K, 2);
        Apply(times_L, 3);

#if UNITY_EDITOR
        EditorUtility.SetDirty(chart);
        AssetDatabase.SaveAssets();
#endif
    }
}