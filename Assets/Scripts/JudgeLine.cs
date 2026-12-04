using UnityEngine;

public class JudgeLine : MonoBehaviour
{
    private const int PERFECT_POINT = 300; // パーフェクト時の加算点数
    private const int GOOD_POINT    = 100; // グッド時の加算点数

    [SerializeField] private KeyCode inputKey = KeyCode.Space; // 判定ラインに対応するキー
    [SerializeField] private float perfectRange = 0.3f; // パーフェクト判定の範囲
    [SerializeField] private float goodRange    = 0.6f; // グッド判定の範囲
    [SerializeField] private float laneHalfWidth = 0.9f; // このレーンの幅の半分（左右どこまでを自分のレーンとするか）
    [SerializeField] private JudgeTextDisplay judgeDisplay; // 判定結果を表示するテキスト
    [SerializeField] private ScoreManager scoreManager; // scoreManagerへの参照

    void Update()
    {
        if (Input.GetKeyDown(inputKey))
        {
            JudgeNearestNote();
        }

        CheckMissedNotes();
    }

    // キーが押されたとき：一番近いノーツを判定する
    private void JudgeNearestNote()
    {
        Transform bestNote = null;
        float bestDist = float.MaxValue;

        foreach (GameObject note in GameObject.FindGameObjectsWithTag("Note"))
        {
            if (!IsInMyLane(note.transform)) continue;

            float dist = Mathf.Abs(note.transform.position.y - transform.position.y);
            if (dist < bestDist)
            {
                bestDist = dist;
                bestNote = note.transform;
            }
        }

        // 判定の範囲内にノーツがなければ何もしない（早押ししても Miss にならない）
        if (bestNote == null || bestDist > goodRange) return;

        if (bestDist <= perfectRange)
        {
            ShowJudge("Perfect!", Color.yellow);
            if (scoreManager) scoreManager.AddScore(PERFECT_POINT);
        }
        else
        {
            ShowJudge("Good", Color.green);
            if (scoreManager) scoreManager.AddScore(GOOD_POINT);
        }

        Destroy(bestNote.gameObject);
    }

    // 判定ラインを通り過ぎたノーツを Miss にして消す
    private void CheckMissedNotes()
    {
        foreach (GameObject note in GameObject.FindGameObjectsWithTag("Note"))
        {
            if (!IsInMyLane(note.transform)) continue;

            if (note.transform.position.y < transform.position.y - goodRange)
            {
                ShowJudge("Miss", Color.gray);
                Destroy(note);
            }
        }
    }

    // ノーツがこの判定ラインのレーンにいるか
    private bool IsInMyLane(Transform note)
    {
        return Mathf.Abs(note.position.x - transform.position.x) <= laneHalfWidth;
    }

    private void ShowJudge(string text, Color color)
    {
        if (judgeDisplay) judgeDisplay.Show(text, color);
    }
}