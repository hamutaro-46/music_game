using System.Collections;
using UnityEngine;
using TMPro;

public class JudgeTextDisplay : MonoBehaviour
{
    [SerializeField] private float duration = 0.5f; // フェードアウトにかける時間

    private TextMeshProUGUI text;
    private Coroutine fadeCoroutine;

    void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        text.text = "";
    }

    // 判定の文字を表示する（どのレーンから呼ばれても、ここで1つだけ管理する）
    public void Show(string message, Color color)
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);

        text.text = message;
        text.color = color;
        fadeCoroutine = StartCoroutine(FadeOut(color));
    }

    private IEnumerator FadeOut(Color startColor)
    {
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            text.color = Color.Lerp(startColor, endColor, timer / duration);
            yield return null;
        }

        text.text = "";
    }
}