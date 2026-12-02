using UnityEngine;

[CreateAssetMenu(fileName = "Chart", menuName = "Scriptable Object/MusicChart")]
public class MusicChart : ScriptableObject
{
    public const int LaneCount = 4;              // レーン数（A, S, K, L）
    public const string EmptyStep = "0,0,0,0";   // ノーツなしのステップ

    [Min(1f)] public float bpm = 170f;           // 曲のBPM
    public float offset = 2f;                    // 曲のオフセット（秒）
    [Min(1)] public int beatsPerBar = 4;         // 小節あたりの拍数
    [Min(1)] public int beats = 804;             // 総拍数
    [Min(1)] public int subdivision = 2;         // 1拍あたりの分割数

    public string[] pattern;                     // ノーツパターンの配列（「1,0,0,0」のようにカンマ区切り）

    /// <summary>譜面全体のステップ数</summary>
    public int TotalSteps => beats * subdivision;

    /// <summary>1ステップあたりの秒数</summary>
    public float SecPerStep => (60f / bpm) / subdivision;

    private void OnValidate()
    {
        if (pattern == null) return;

        // 配列の値が空欄だった場合に "0,0,0,0" で埋める
        for (int i = 0; i < pattern.Length; i++)
        {
            if (string.IsNullOrEmpty(pattern[i]))
            {
                pattern[i] = EmptyStep;
            }
        }
    }
}