# CarShift Egypt (prototype)
Unity 2018.4.36f1, Android 4.2 API 17 target. This is a prototype with simplified car meshes, not realistic licensed 3D models.

## GitHub upload
Extract this ZIP. Upload the top-level `.github` folder and `CarShift_Unity2018_Android42` folder to the root of your repository (preserve directories). GitHub browser uploader may not preserve hidden folder easily; git CLI is recommended.

## Scene
Open the Unity project, choose `CarShift > Create Demo Scene`, save/commit the generated Assets/Scenes/Main.unity, then build.

## Important
The GitHub workflow is a starter template and is NOT verified. It requires a suitable Unity license and GameCI support for the old Unity version. Android SDK/JDK may require manual configuration. It may fail until a valid scene is committed and build tooling is configured.
Java source is a reference only, not compiled into Unity's APK. Actual touch controls use C#.
