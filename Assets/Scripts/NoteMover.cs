using UnityEngine;

public class NoteMover : MonoBehaviour
{
    [SerializeField] float speed = 5f;        // 落下速度
    [SerializeField] float destroyY = -7f;    // ノーツが消えるY座標
    [SerializeField] float judgeY = -4f;      // 判定ラインのY座標（自分の値に合わせる）
    [SerializeField] float centerX = 0f;      // レーン全体の中心X
    [SerializeField] float farScale = 0.3f;   // 奥にいるときの大きさ

    float spawnY;     // 出現したY座標
    float laneX;      // 本来のレーンのX座標
    float straightY;  // 遠近感なしの場合のY座標（今までどおりの動き）
    Vector3 baseScale;

    void Start()
    {
        spawnY = transform.position.y;
        laneX = transform.position.x;
        straightY = spawnY;
        baseScale = transform.localScale;
    }

    void Update()
    {
        // 今までと同じ速さで「まっすぐの位置」を進める
        straightY -= speed * Time.deltaTime;

        // 0 = 出現位置, 1 = 判定ライン（それ以降は 1 を超える）
        float t = (spawnY - straightY) / (spawnY - judgeY);

        // 奥ではゆっくり、手前で速く見せる（t=1 で必ず判定ラインに着く）
        float curved = t * t;
        float y = Mathf.LerpUnclamped(spawnY, judgeY, curved);

        // 奥ほど小さく、中央に寄せる
        float s = Mathf.LerpUnclamped(farScale, 1f, curved);
        float x = centerX + (laneX - centerX) * s;

        transform.position = new Vector3(x, y, transform.position.z);
        transform.localScale = baseScale * s;

        if (y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}