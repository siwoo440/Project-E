using UnityEditor; // 빌드와 프로젝트 설정 도구를 참조한다.
using UnityEditor.Build.Reporting; // 빌드 성공 여부를 확인한다.
using UnityEditor.SceneManagement; // 전투 장면을 생성한다.
using UnityEngine; // 카메라와 색상 자료형을 가져온다.

public static class WindowsBuild // 에디터와 명령줄에서 동일한 빌드 절차를 실행한다.
{
    [MenuItem("Project E/Build Windows")] // 개발자가 메뉴에서 윈도우 빌드를 생성할 수 있게 한다.
    public static void Build() // 필요한 장면을 준비하고 64비트 실행 파일을 만든다.
    {
        const string scenePath = "Assets/Battle.unity"; // 첫 장면의 고정 경로를 지정한다.
        if (!System.IO.File.Exists(scenePath)) // 기존에 만든 전투 장면을 보존한다.
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); // 빈 전투 장면을 만든다.
            var camera = new GameObject("Main Camera").AddComponent<Camera>(); // 화면을 초기화할 카메라를 추가한다.
            camera.tag = "MainCamera"; // 기본 카메라로 등록한다.
            camera.clearFlags = CameraClearFlags.SolidColor; // 단색 배경으로 지정한다.
            camera.backgroundColor = new Color32(18, 33, 69, 255); // 아카데미의 남색을 지정한다.
            EditorSceneManager.SaveScene(scene, scenePath); // 배포할 장면을 저장한다.
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) }; // 첫 장면을 등록한다.
        PlayerSettings.bundleVersion = "0.1.0"; // 타이틀 화면과 동일한 버전으로 배포한다.
        PlayerSettings.productName = "Project E"; // 실행 프로그램의 이름을 지정한다.
        PlayerSettings.companyName = "Project E"; // 저장 파일의 기준 경로를 고정한다.
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed; // 창 모드에서 실행한다.
        PlayerSettings.defaultScreenWidth = 1280; // 최소 지원 화면의 너비를 지정한다.
        PlayerSettings.defaultScreenHeight = 720; // 최소 지원 화면의 높이를 지정한다.
        AssetDatabase.SaveAssets(); // 에디터 설정을 디스크에 기록한다.
        var report = BuildPipeline.BuildPlayer(new[] { scenePath }, "Builds/Windows/ProjectE.exe", BuildTarget.StandaloneWindows64, BuildOptions.None); // 배포용 실행 파일을 생성한다.
        if (report.summary.result != BuildResult.Succeeded) throw new System.Exception(report.summary.result.ToString()); // 실패한 빌드를 성공으로 처리하지 않는다.
    }
}
