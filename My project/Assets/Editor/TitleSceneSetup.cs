using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class TitleSceneSetup
{
    [MenuItem("Tools/Setup Title Scene")]
    public static void SetupTitleScene()
    {
        // タイトルシーンを作成
        var titleScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        titleScene.name = "TitleScene";

        // 既存オブジェクト削除（カメラ以外）
        var toDelete = new List<GameObject>();
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (go == null) continue;
            if (go.GetComponent<Camera>() != null) continue;
            if (go.transform.parent != null) continue;
            toDelete.Add(go);
        }
        foreach (var go in toDelete)
        {
            if (go != null) Object.DestroyImmediate(go);
        }

        // カメラ設定
        Camera.main.backgroundColor = new Color(0.4f, 0.7f, 1f);
        Camera.main.orthographicSize = 5;

        // TitleScreen コンポーネント
        GameObject titleObj = new GameObject("TitleScreen");
        var ts = titleObj.AddComponent<TitleScreen>();
        ts.titleBGM = Resources.Load<AudioClip>("TitleBGM");

        // シーン保存
        string scenePath = "Assets/Scenes/TitleScene.unity";
        EditorSceneManager.SaveScene(titleScene, scenePath);

        // Build Settingsにシーンを登録
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);

        // 既存のエントリを整理
        scenes.RemoveAll(s => s.path.Contains("TitleScene") || s.path.Contains("SampleScene"));

        // タイトル→ゲームの順で追加
        scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
        scenes.Insert(1, new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", true));

        EditorBuildSettings.scenes = scenes.ToArray();

        Debug.Log("タイトルシーンのセットアップが完了しました！Build Settingsにも登録済みです。");
    }
}
