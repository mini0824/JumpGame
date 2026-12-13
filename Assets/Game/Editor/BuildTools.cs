using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace JumpGame.EditorTools
{
    /// <summary>
    /// 遊べる版の書き出し。設定と出力先をコードで固定して、誰がいつ実行しても同じ物ができるようにする。
    /// </summary>
    public static class BuildTools
    {
        public const string WindowsPath = "Builds/Windows/JumpGame.exe";

        [MenuItem("JumpGame/Build Windows")]
        public static string BuildWindows()
        {
            // PC向けの横長ウィンドウ（大きさは変えられる）。スマホの縦長はあとで対応する
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.defaultIsNativeResolution = false;
            PlayerSettings.runInBackground = true;
            PlayerSettings.productName = "JumpGame";

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Game/Scenes/Prototype.unity" },
                locationPathName = WindowsPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            var s = report.summary;
            return $"{s.result} size={s.totalSize / (1024 * 1024)}MB errors={s.totalErrors} time={s.totalTime}";
        }
    }
}
