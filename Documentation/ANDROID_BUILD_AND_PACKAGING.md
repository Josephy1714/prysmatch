# Android build and packaging

## Local Unity build

1. Open this repository in Unity **6000.0.58f1** with Android Build Support installed.
2. Let Unity finish importing packages and generating its Library cache.
3. Open **PRYSMATCH/Build/Build Android APK** from the Unity menu.
4. The output is `Build/PRYSMATCH.apk`.

The project setup editor script creates the initial runtime match scene and registers it in Build Settings.

## GitHub Actions build

The workflow `.github/workflows/android-apk.yml` can build the APK in GitHub Actions. It requires a valid Unity licence configured as repository Actions secrets:

- `UNITY_LICENSE` — Unity licence activation file content for the CI runner.
- `UNITY_EMAIL` and `UNITY_PASSWORD` — only if using the corresponding Unity licence activation method.

A workflow run that lacks a valid licence cannot produce an APK. Do not add licence files or passwords to the repository.

After a successful run, download the artifact named **PRYSMATCH-Android-APK** from the workflow run's Artifacts section.

## Important

- A successful C# source upload is not a successful Unity build.
- A successful Unity build is not the same as a tested game.
- Before calling an APK playable, test installation and a complete match on a physical Android device.
- The current runtime scene is an early prototype and still needs substantial gameplay, visual, audio, performance and device QA.
