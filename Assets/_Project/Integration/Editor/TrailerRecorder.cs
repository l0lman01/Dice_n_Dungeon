using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEngine;

/// <summary>
/// TEMPORARY (delete after the jam trailer): when EditorPrefs "DnD.TrailerAutopilot" is on, records the Game view to
/// Builds/Trailer/DiceNDungeon_Trailer.mp4 from Play Mode start until TrailerAutopilot finishes, then exits Play Mode.
/// </summary>
[InitializeOnLoad]
public static class TrailerRecorder
{
    public const string OutputFile = "Builds/Trailer/DiceNDungeon_Trailer";

    private static RecorderController controller;

    static TrailerRecorder()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        TrailerAutopilot.Finished += Finish;
    }

    private static void OnPlayModeChanged(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.EnteredPlayMode && EditorPrefs.GetBool(TrailerAutopilot.PrefKey)) StartRecording();
        if (change == PlayModeStateChange.ExitingPlayMode) StopRecording();
    }

    private static void StartRecording()
    {
        var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
        movie.name = "Trailer";
        movie.Enabled = true;
        movie.EncoderSettings = new CoreEncoderSettings
        {
            Codec = CoreEncoderSettings.OutputCodec.MP4,
            EncodingQuality = CoreEncoderSettings.VideoEncodingQuality.High,
        };
        movie.CaptureAudio = true;
        movie.ImageInputSettings = new GameViewInputSettings { OutputWidth = 1280, OutputHeight = 720 };
        movie.OutputFile = OutputFile;

        var settings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
        settings.AddRecorderSettings(movie);
        settings.SetRecordModeToManual();
        settings.FrameRate = 30f;
        settings.CapFrameRate = true;

        controller = new RecorderController(settings);
        controller.PrepareRecording();
        bool started = controller.StartRecording();
        Debug.Log($"[Trailer] recording started={started} -> {OutputFile}.mp4");
    }

    private static void StopRecording()
    {
        if (controller == null) return;
        controller.StopRecording();
        controller = null;
        Debug.Log("[Trailer] recording stopped");
    }

    private static void Finish()
    {
        StopRecording();
        EditorPrefs.SetBool(TrailerAutopilot.PrefKey, false);
        EditorApplication.ExitPlaymode();
    }
}
