using UnityEngine;

// 앱 시작 설정과 구성 요소 생성. 씬을 고치지 않고 코드에서 붙인다.
public static class AppBootstrap
{
    public const int ActiveFrameRate = 60; // 사양 §3.4. 서버 대기 정지 중에는 ServerWaitPause가 낮춘다(§4.8c)

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        // 방송 중 화면이 꺼지지 않게 한다. iOS에서는 isIdleTimerDisabled = YES와 같다 (사양 §4.3).
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        // 목표 60fps (Unity iOS 기본 30). 발열로 유지되지 않으면 30으로 낮춘다 (사양 §3.4).
        Application.targetFrameRate = ActiveFrameRate;

        var app = new GameObject("App");
        var tracker = app.AddComponent<FaceTracker>();

        // 화면 방향 고정·복원(사양 §4.4a). 트래킹 계층은 방향을 모른다(§3.3c).
        ScreenOrientationSetting.LoadAndApply();
        var socket = app.AddComponent<Socket>();
        FacePacketSender.Create(app, tracker, socket);
        ServerWaitPause.Create(app, tracker, socket);

        var hud = DebugHud.Create(tracker);
        var settings = ServerSettingsPanel.Create(hud.transform, socket);
        hud.BindSettings(settings);
    }
}
