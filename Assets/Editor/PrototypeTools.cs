using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GoneFishing.Editor
{
    public static class PrototypeTools
    {
        const string ScenePath="Assets/Scenes/Prototype.unity";
        const string ConfigPath="Assets/GameConfig.asset";

        [MenuItem("Gone Fishing/Open Prototype")]
        public static void OpenPrototype()
        {
            if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("Gone Fishing/Create Editable Game Config")]
        public static void CreateConfig()
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameConfig>(ConfigPath);
            if(!asset)
            {
                asset=GameConfig.CreateDefaults();
                AssetDatabase.CreateAsset(asset,ConfigPath);
            }
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var bootstrap=UnityEngine.Object.FindAnyObjectByType<GameBootstrap>();
            if(!bootstrap) throw new InvalidOperationException("Bootstrap is missing from scene.");
            var serialized=new SerializedObject(bootstrap);
            serialized.FindProperty("config").objectReferenceValue=asset;
            serialized.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Selection.activeObject=asset;
            Debug.Log("Editable GameConfig assigned. Add art/audio and tune the fish catalog in the Inspector.");
        }

        [MenuItem("Gone Fishing/Run Design Smoke Checks")]
        public static void RunDesignSmokeChecks()
        {
            var config=GameConfig.CreateDefaults();
            var random=UnityEngine.Random.state;
            try
            {
                for(int i=0;i<100;i++)
                {
                    Require(!config.Roll(0,0).isBoss,"Initial catch must be ordinary");
                    Require(!config.Roll(1,0).isBoss,"Second catch must be ordinary");
                    Require(config.Roll(2,0).isBoss,"Third successful encounter must be boss");
                }
                Require(WorldBuilder.Walkable(new Vector3(0,0,6)),"Player spawn must be on platform");
                Require(!WorldBuilder.Walkable(new Vector3(10,0,6)),"Lake outside dock cannot be walked on");
                Require(WorldBuilder.CanFish(new Vector3(0,0,6)),"Player starts at a fishing location");
                var progress=new ProgressData();
                progress.Record("Pocket Perch"); progress.Record("Pocket Perch");
                Require(progress.journal.Length==1,"Journal must deduplicate species");
                var damage=progress.Damage; progress.blasterLevel++;
                Require(progress.Damage>damage,"Upgrade must increase damage");
                Require(File.Exists(ScenePath),"Prototype scene is missing");
                Debug.Log("PASS: fish gates, dock boundaries, journal deduplication, progression and scene presence.");
            }
            finally { UnityEngine.Random.state=random; UnityEngine.Object.DestroyImmediate(config); }
        }

        static void Require(bool condition,string message)
        {
            if(!condition) throw new InvalidOperationException(message);
        }

        [MenuItem("Gone Fishing/Build Current Desktop Target")]
        public static void BuildDesktop()
        {
            var target=EditorUserBuildSettings.activeBuildTarget;
            if(target!=BuildTarget.StandaloneWindows64&&target!=BuildTarget.StandaloneOSX&&target!=BuildTarget.StandaloneLinux64)
            {
                EditorUtility.DisplayDialog("Select a PC build target","Switch to Windows, macOS or Linux in Build Profiles first.","OK");
                return;
            }
            var folder=EditorUtility.OpenFolderPanel("Select build output folder","","");
            if(string.IsNullOrEmpty(folder)) return;
            string name=target==BuildTarget.StandaloneWindows64?"GoneFishing.exe":
                target==BuildTarget.StandaloneOSX?"GoneFishing.app":"GoneFishing.x86_64";
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes=new[]{ScenePath},target=target,locationPathName=Path.Combine(folder,name),
                options=BuildOptions.None
            });
            Debug.Log("Desktop build result: "+report.summary.result);
            if(report.summary.result!=BuildResult.Succeeded)
                EditorUtility.DisplayDialog("Build failed","Review the Console for Unity build diagnostics.","OK");
        }
    }
}
