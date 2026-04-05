using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

public class SceneSetup
{
    [MenuItem("Tools/Setup 2D Mario Scene")]
    public static void SetupScene()
    {
        // --- スプライトをResourcesに生成 ---
        PixelArtSprites.GenerateAllPNGs();

        // --- サウンドをResourcesに生成 ---
        SoundGenerator.GenerateAllSounds();

        // --- 既存オブジェクトをすべて削除（Main Camera以外） ---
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

        // CameraFollowの重複防止
        var existingCamFollow = Camera.main.GetComponent<CameraFollow>();
        if (existingCamFollow != null) Object.DestroyImmediate(existingCamFollow);

        // --- Groundレイヤーを確保 ---
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");
        SerializedProperty layerProp = layers.GetArrayElementAtIndex(6);
        if (string.IsNullOrEmpty(layerProp.stringValue))
        {
            layerProp.stringValue = "Ground";
            tagManager.ApplyModifiedProperties();
        }

        // --- GameInitializerを配置（ランタイムで全オブジェクト生成） ---
        GameObject initializer = new GameObject("GameInitializer");
        initializer.AddComponent<GameInitializer>();

        // シーン保存
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("マリオ1-1風ステージのセットアップが完了しました！");
    }
}
