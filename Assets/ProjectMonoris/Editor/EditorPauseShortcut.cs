#if UNITY_EDITOR
using UnityEditor;
public static class EditorPauseShortcut
{
    // メニュー項目にショートカット "\_SPACE"（Spaceキー）を割り当てます
    [MenuItem("Edit/Toggle Pause _SPACE")]
    private static void TogglePause()
    {
        // プレイモード（実行中）の時だけ一時停止をトグル切り替え
        if (EditorApplication.isPlaying)
        {
            EditorApplication.isPaused = !EditorApplication.isPaused;
        }
    }
}
#endif