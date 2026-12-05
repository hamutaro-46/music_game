using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    private const int PERFECT_POINT = 300; // パーフェクト時の加算点数
    private const int GOOD_POINT    = 100; // グッド時の加算点数

    [SerializeField] private TextMeshProUGUI scoreText; // スコアを表示するテキスト
    [SerializeField] private TMP_Text comboText; // コンボを表示するテキスト

    // ほかのスクリプト（リザルト画面など）から読めるようにしておく
    public int Score        { get; private set; } // 現在のスコア
    public int Combo        { get; private set; } // 現在のコンボ
    public int MaxCombo     { get; private set; } // 最大コンボ
    public int PerfectCount { get; private set; } // Perfect の回数
    public int GoodCount    { get; private set; } // Good の回数
    public int MissCount    { get; private set; } // Miss の回数

    void Start()
    {
        UpdateTexts();
    }

    // Perfect のとき
    public void AddPerfect()
    {
        PerfectCount++;
        Score += PERFECT_POINT;
        AddCombo();
    }

    // Good のとき
    public void AddGood()
    {
        GoodCount++;
        Score += GOOD_POINT;
        AddCombo();
    }

    // Miss のとき
    public void AddMiss()
    {
        MissCount++;
        Combo = 0; // コンボをリセット
        UpdateTexts();
    }

    private void AddCombo()
    {
        Combo++;
        if (Combo > MaxCombo) MaxCombo = Combo; // 最大コンボを更新
        UpdateTexts();
    }

    private void UpdateTexts()
    {
        if (scoreText)
        {
            scoreText.text = "Score: " + Score;
        }

        if (comboText)
        {
            // コンボが 0 のときは表示しない。数字は大きく、COMBO は小さく
            comboText.text = Combo > 0
                ? $"<size=250%>{Combo}</size><size=60%>COMBO</size>"
                : "";
        }
    }
}