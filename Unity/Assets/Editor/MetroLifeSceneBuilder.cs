#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using MetroLife.Prototype;

namespace MetroLife.EditorTools
{
    public static class MetroLifeSceneBuilder
    {
        [MenuItem("METRO LIFE/Build Offline City Prototype Scene")]
        public static void BuildPrototypeScene()
        {
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var root=new GameObject("METRO LIFE Prototype Runtime");
            root.AddComponent<MetroLifePrototypeBootstrap>();
            const string folder="Assets/Scenes";
            if(!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder("Assets","Scenes");
            EditorSceneManager.SaveScene(scene,folder+"/MetroLifePrototype.unity");
            EditorBuildSettings.scenes=new[]{
                new EditorBuildSettingsScene(folder+"/MetroLifePrototype.unity",true)
            };
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("METRO LIFE",
                "Offline prototype scene created. Press Play to explore the generated city block.",
                "OK");
        }
    }
}
#endif