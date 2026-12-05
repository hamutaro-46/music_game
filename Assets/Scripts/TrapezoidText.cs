using UnityEngine;
using TMPro;

// 文字を台形（上がせまく、下が広い）に変形させる
[RequireComponent(typeof(TMP_Text))]
public class TrapezoidText : MonoBehaviour
{
    [SerializeField, Range(0.1f, 1f)]
    private float topScale = 0.8f; // 上の幅の割合（1 で変形なし、小さいほど上がせまくなる）

    private TMP_Text text;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    void LateUpdate()
    {
        text.ForceMeshUpdate();
        TMP_TextInfo info = text.textInfo;
        if (info.characterCount == 0) return; // 文字がないときは何もしない

        // 文字全体の上下と、横の中心
        Bounds bounds = text.textBounds;
        float minY = bounds.min.y;
        float maxY = bounds.max.y;
        float centerX = bounds.center.x;

        for (int c = 0; c < info.characterCount; c++)
        {
            TMP_CharacterInfo ch = info.characterInfo[c];
            if (!ch.isVisible) continue;

            Vector3[] verts = info.meshInfo[ch.materialReferenceIndex].vertices;

            // 1文字は4つの頂点でできている
            for (int i = 0; i < 4; i++)
            {
                int index = ch.vertexIndex + i;
                Vector3 v = verts[index];

                // 上にあるほど、横幅を縮める
                float t = Mathf.InverseLerp(minY, maxY, v.y);
                float scale = Mathf.Lerp(1f, topScale, t);
                v.x = centerX + (v.x - centerX) * scale;

                verts[index] = v;
            }
        }

        text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
    }
}