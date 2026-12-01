using System.Collections.Generic;
using UnityEngine;

public class NoteRecordManager : MonoBehaviour
{
    [SerializeField] private MusicPlayer musicPlayer;

    // 記録データ（左のレーンから順に A・S・K・L）
    public List<float> times_A = new List<float>();
    public List<float> times_S = new List<float>();
    public List<float> times_K = new List<float>();
    public List<float> times_L = new List<float>();

    public bool Recording { get; private set; }

    void Update()
    {
        if (!Recording) return;

        // 現在の音楽の再生時間を取得
        float t = musicPlayer.CurrentTime;

        if (Input.GetKeyDown(KeyCode.A))
        {
            times_A.Add(t);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            times_S.Add(t);
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            times_K.Add(t);
        }

        if (Input.GetKeyDown(KeyCode.L))
        {
            times_L.Add(t);
        }
    }

    public void StartRecording()
    {
        Recording = true;
        times_A.Clear();
        times_S.Clear();
        times_K.Clear();
        times_L.Clear();
        musicPlayer.MusicPlay();
    }

    public void StopRecording()
    {
        Recording = false;
        musicPlayer.MusicStop();
    }
}