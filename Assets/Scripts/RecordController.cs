using UnityEngine;

public class RecordController : MonoBehaviour
{
    [SerializeField] private NoteRecordManager noteRecordManager;
    [SerializeField] private MusicChart musicChart;

    public void OnStartButton()
    {
        noteRecordManager.StartRecording();
    }

    public void OnStopButton()
    {
        noteRecordManager.StopRecording();
        ChartSaver.SaveToChart(
            musicChart,
            noteRecordManager.times_A,
            noteRecordManager.times_S,
            noteRecordManager.times_K,
            noteRecordManager.times_L
        );
    }
}