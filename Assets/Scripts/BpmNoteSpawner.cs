using System.Collections.Generic;
using UnityEngine;

public class BpmNoteSpawner : MonoBehaviour
{
    [Header("ノーツ関連")]
    [SerializeField] private GameObject notePrefab; // ノーツのプレハブ
    [SerializeField] private Transform noteSpawnPoint; // ノーツの出現位置
    [SerializeField] private Transform judgeLine; // 判定ラインの位置
    [SerializeField] private float noteSpeed = 5f; // ノーツの落下速度(NoteMoverと同じ値にする)

    [Header("楽曲・チャート")]
    [SerializeField] private MusicChart musicChart; // ノーツのBPMチャート情報
    [SerializeField] private MusicPlayer musicPlayer; // 楽曲情報

    private readonly List<float> hitTimes = new List<float>(); // ノーツのヒットタイムリスト
    private float fallTime; // 落下時間(秒)
    private int index = 0; // 現在のノーツ生成インデックス

    public enum KeyType
    {
        A,
        S,
        K,
        L,
    }

    public KeyType keyType; // 担当するキー

    void Start()
    {
        // 設定値のチェック
        if (!notePrefab || !noteSpawnPoint || !judgeLine || !musicChart || !musicPlayer)
        {
            Debug.LogWarning("ノーツのプレハブ、出現位置、判定ライン、MusicChart、MusicPlayer のいずれかが設定されていません。");
            return;
        }
        if (musicChart.pattern == null || musicChart.pattern.Length == 0)
        {
            Debug.LogWarning("MusicChart の pattern が空です。");
            return;
        }

        // 落下時間を計算
        float distance = Mathf.Abs(noteSpawnPoint.position.y - judgeLine.position.y);
        fallTime = distance / noteSpeed;

        // 1ステップの秒数（保存側の ChartSaver と同じ計算）
        float secPerStep = musicChart.SecPerStep;

        // pattern の実際の長さだけ読む（範囲外エラーを防ぐ）
        int totalSteps = musicChart.pattern.Length;
        int lane = (int)keyType;
        hitTimes.Clear();

        for (int step = 0; step < totalSteps; step++)
        {
            string[] lanes = musicChart.pattern[step].Split(',');
            if (lanes.Length <= lane) continue;                  // 形式がおかしい行は飛ばす
            if (lanes[lane].Trim() != "1") continue;             // このレーンにノーツがなければ飛ばす

            // 曲開始からのPerfect 中心タイミング（秒）
            float hitTime = musicChart.offset + step * secPerStep;
            hitTimes.Add(hitTime);
        }

        Debug.Log($"[{keyType}] ノーツ数: {hitTimes.Count}");

        // 曲の再生
        musicPlayer.MusicPlay();
    }

    void Update()
    {
        if (!notePrefab) return;

        // 現在の「曲時間」
        float currentTime = musicPlayer.CurrentTime;

        // 1フレームに複数ノーツの出現タイミングが来ても取りこぼさない
        while (index < hitTimes.Count && currentTime >= hitTimes[index] - fallTime)
        {
            SpawnNote();
            index++;
        }
    }

    private void SpawnNote()
    {
        Instantiate(notePrefab, noteSpawnPoint.position, Quaternion.identity);
    }
}