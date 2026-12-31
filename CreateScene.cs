using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
public static class CreateScene {
 [MenuItem("CarShift/Create Demo Scene")]
 public static void Create(){var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);new GameObject("GameBootstrap").AddComponent<GameBootstrap>();System.IO.Directory.CreateDirectory("Assets/Scenes");EditorSceneManager.SaveScene(scene,"Assets/Scenes/Main.unity");EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Main.unity",true)};PlayerSettings.companyName="CarShift";PlayerSettings.productName="CarShift Egypt";PlayerSettings.applicationIdentifier="com.carshift.egyptdrive";PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel17;PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;Debug.Log("Scene created. Open Assets/Scenes/Main.unity and press Play.");}
}
