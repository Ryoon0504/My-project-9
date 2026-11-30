using HangulLearn;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEditor.XR.Management;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
using UnityEngine.XR.Management;

// 메뉴 HangulLearn > Build Tile Scene: 기존 장면은 건드리지 않고 새 장면 Assets/Scenes/HangulLearn.unity를 만든다.
public static class HangulLearnSceneBuilder
{
    const string FontSource = "Assets/HangulLearn/Fonts/NotoSansKR-Regular.ttf";
    const string FontAssetPath = "Assets/HangulLearn/Fonts/NotoSansKR SDF.asset";
    const string XROriginPath = "Assets/Samples/XR Interaction Toolkit/3.5.1/Starter Assets/Prefabs/XR Origin (XR Rig).prefab";
    const string ScenePath = "Assets/Scenes/HangulLearn.unity";

    [MenuItem("HangulLearn/Build Tile Scene")]
    public static void Build()
    {
        TMP_FontAsset font = LoadOrCreateFontAsset();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        GameObject mainCamera = GameObject.Find("Main Camera");
        if (mainCamera != null) Object.DestroyImmediate(mainCamera);

        PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(XROriginPath));
        new GameObject("XR Interaction Manager").AddComponent<XRInteractionManager>();

        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";

        var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
        table.name = "Table";
        table.transform.position = new Vector3(0f, 0.75f, 1.0f); // 윗면 y = 0.8 (TileWordLesson.TableTop)
        table.transform.localScale = new Vector3(1.6f, 0.1f, 0.8f);

        var lessonObject = new GameObject("TileWordLesson");
        var lesson = lessonObject.AddComponent<TileWordLesson>();
        var so = new SerializedObject(lesson);
        so.FindProperty("font").objectReferenceValue = font;
        so.FindProperty("tileModels").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/HangulLearn/Art/JamoTiles/jamo_tiles.fbx");
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log($"HangulLearn 장면 생성: {ScenePath}");
    }

    // 맥 에디터에서 VR 없이 Play 하기 위한 설정. 키보드·마우스로 머리와 컨트롤러를 움직인다.
    // Standalone(에디터·PC)에만 시뮬레이션 로더를 추가하고, Android(Quest) 설정은 건드리지 않는다.
    [MenuItem("HangulLearn/Enable XR Device Simulator (Editor)")]
    public static void EnableDeviceSimulator()
    {
        Scene scene = EditorSceneManager.OpenScene(ScenePath);

        if (GameObject.Find("XR Device Simulator") == null)
        {
            new GameObject("XR Device Simulator").AddComponent<XRDeviceSimulator>();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        var perTarget = AssetDatabase.LoadAssetAtPath<XRGeneralSettingsPerBuildTarget>("Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
        XRManagerSettings manager = perTarget.SettingsForBuildTarget(BuildTargetGroup.Standalone).AssignedSettings;
        var simulationLoader = AssetDatabase.LoadAssetAtPath<XRLoader>("Assets/XR/Loaders/SimulationLoader.asset");
        if (!manager.activeLoaders.Any(l => l == simulationLoader))
        {
            manager.TryAddLoader(simulationLoader);
            EditorUtility.SetDirty(manager);
            AssetDatabase.SaveAssets();
        }
        Debug.Log("XR Device Simulator 설정 완료 (Standalone)");
    }

    static TMP_FontAsset LoadOrCreateFontAsset()
    {
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (existing != null) return existing;

        var source = AssetDatabase.LoadAssetAtPath<Font>(FontSource);
        var asset = TMP_FontAsset.CreateFontAsset(source, 90, 9, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic);
        AssetDatabase.CreateAsset(asset, FontAssetPath);
        AssetDatabase.AddObjectToAsset(asset.material, asset);
        AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
        AssetDatabase.SaveAssets();
        return asset;
    }
}
