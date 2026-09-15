#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerBuildValidator : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        foreach (var sceneSetting in EditorBuildSettings.scenes)
        {
            if (!sceneSetting.enabled) continue;

            Scene scene = EditorSceneManager.OpenScene(sceneSetting.path, OpenSceneMode.Additive);
            GameManager[] managers = Object.FindObjectsByType<GameManager>(FindObjectsSortMode.None);

            foreach (var manager in managers)
            {
                if (manager.DebugForceTutorial || manager.DebugSkipLoadingScreen)
                {
                    string message = $"GameManager in scene '{sceneSetting.path}' has a debug override enabled " +
                        $"(Force Tutorial: {manager.DebugForceTutorial}, Skip Loading Screen: {manager.DebugSkipLoadingScreen}). " +
                        "Disable these before building.";

                    EditorSceneManager.CloseScene(scene, true);
                    throw new BuildFailedException(message);
                }
            }

            EditorSceneManager.CloseScene(scene, true);
        }
    }
}
#endif