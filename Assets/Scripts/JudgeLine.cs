using System.Collections.Generic;
using UnityEngine;

public class JudgeLine : MonoBehaviour
{
    private const int PERFECT_POINT = 300; // パーフェクト時の加算点数
    private const int GOOD_POINT    = 100; // グッド時の加算点数

    [SerializeField] private KeyCode inputKey = KeyCode.Space; // 判定ラインに対応するキー
    [SerializeField] private float perfectRange = 0.1f; // パーフェクト判定の範囲
    [SerializeField] private float goodRange  = 0.3f; // グッド判定の範囲
    [SerializeField] private JudgeTextDisplay judgeDisplay; // 判定結果を表示するテキスト
    [SerializeField] private ScoreManager scoreManager; // scoreManagerへの参照

    // 判定ライン付近にいるノーツのリスト
    private readonly List<Transform> notesInRange = new List<Transform>();

    void Update()
    {
        if (Input.GetKeyDown(inputKey))
        {
            Debug.Log($"[{name}] {inputKey} 押下 / 範囲内ノーツ数: {notesInRange.Count}"); // 確認用（あとで消す）
            JudgeNearestNotes();
        }
    }

    private void JudgeNearestNotes()
    {
        // 破棄済み（null）のノーツをリストから取り除く
        notesInRange.RemoveAll(n => n == null);
        if (notesInRange.Count == 0) return;

        // 最も近いノーツを見つける
        Transform bestNote = null;
        float bestDist = float.MaxValue;

        foreach (Transform note in notesInRange)
        {
            float dist = Mathf.Abs(note.position.y - transform.position.y);
            if (dist < bestDist)
            {
                bestDist = dist;
                bestNote = note;
            }
        }

        if (bestNote == null) return;

        // 距離に応じてPerfect、Good、Missを判定する
        if (bestDist <= perfectRange)
        {
            ShowJudge("Perfect!", Color.yellow);
            if (scoreManager) scoreManager.AddScore(PERFECT_POINT);
        }
        else if (bestDist <= goodRange)
        {
            ShowJudge("Good", Color.green);
            if (scoreManager) scoreManager.AddScore(GOOD_POINT);
        }
        else
        {
            ShowJudge("Miss", Color.gray);
        }

        // 判定したノーツをリストから削除し、シーンからも削除する
        notesInRange.Remove(bestNote);
        Destroy(bestNote.gameObject);
    }

    private void ShowJudge(string text, Color color)
    {
        if (judgeDisplay) judgeDisplay.Show(text, color);
    }

    // 判定ラインのTriggerにノーツが入ったとき
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Note")) return;

        if (!notesInRange.Contains(collision.transform))
        {
            notesInRange.Add(collision.transform);
        }
    }

    // 判定ラインのTriggerからノーツが出たとき
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!collision.CompareTag("Note")) return;

        if (notesInRange.Contains(collision.transform))
        {
            ShowJudge("Miss", Color.grey);
            notesInRange.Remove(collision.transform);
        }
    }
}