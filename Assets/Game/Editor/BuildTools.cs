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

        [MenuItem("JumpGame/Build Windows (portrait window)")]
        public static string BuildWindows()
        {
            // スマホと同じ縦長の画面を、PCではウィンドウで再現する（大きさは変えられる）
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 540;
            PlayerSettings.defaultScreenHeight = 960;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.defaultIsNativeResolution = false;
            PlayerSettings.runInBackground = true;
            PlayerSettings.productName = "PUSH & JUMP";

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

        public const string WebPath = "Builds/Web";

        /// <summary>
        /// ブラウザ版（unityroom 用）。unityroom のヘルプにある設定に合わせる：
        /// Development Build はオフ、圧縮は Gzip、Decompression Fallback はオフ。
        /// </summary>
        [MenuItem("JumpGame/Build Web (unityroom)")]
        public static string BuildWeb()
        {
            PlayerSettings.productName = "PUSH & JUMP";
            PlayerSettings.defaultWebScreenWidth = 540;
            PlayerSettings.defaultWebScreenHeight = 960;
            PlayerSettings.runInBackground = true;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = false;

            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Game/Scenes/Prototype.unity" },
                locationPathName = WebPath,
                target = BuildTarget.WebGL,
                options = BuildOptions.None,
            };
            var report = BuildPipeline.BuildPlayer(options);
            var s = report.summary;
            return $"{s.result} size={s.totalSize / (1024 * 1024)}MB errors={s.totalErrors} time={s.totalTime}";
        }
    }
}
