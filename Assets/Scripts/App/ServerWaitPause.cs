using UnityEngine;

// 서버 대기 자동 정지 (명세 01 §4.8a∼4.8c). Socket과 FaceTracker를 잇는다.
// - 서버를 기다린 시간이 1분이면 AR 세션을 정지하고 화면 갱신을 10 FPS로 낮춘다. 접속 시도는 Socket이 계속한다.
// - 재개는 등록(Registered)으로만 한다. IP가 비었거나 Stopped면 정지를 유지한다.
// - 시간은 앱 시작부터 잰다. 서버를 기다리는 중이 아니면(등록됨, IP 없음, Stopped) 0으로 되돌린다.
//   앱이 백그라운드에 있던 시간은 세지 않는다: 복귀하면 0부터 다시 잰다.
public class ServerWaitPause : MonoBehaviour
{
    private const float PauseAfterSec = 60f; // 1분. 컨트롤러로 바꾸는 것은 명세 §4.7과 함께 정한다
    private const int PausedFrameRate = 10;

    private FaceTracker tracker;
    private Socket socket;
    private float waitStart;

    public static ServerWaitPause Create(GameObject host, FaceTracker tracker, Socket socket)
    {
        var pause = host.AddComponent<ServerWaitPause>();
        pause.tracker = tracker;
        pause.socket = socket;
        pause.waitStart = Time.unscaledTime;
        return pause;
    }

    private void OnApplicationPause(bool paused)
    {
        if (!paused) waitStart = Time.unscaledTime;
    }

    private void Update()
    {
        if (!socket.IsWaitingForServer)
        {
            waitStart = Time.unscaledTime;
            if (tracker.IsPaused && socket.State == Socket.SocketState.Registered) Resume();
            return;
        }

        if (!tracker.IsPaused && Time.unscaledTime - waitStart >= PauseAfterSec) Pause();
    }

    private void Pause()
    {
        tracker.Pause();
        // ARSession이 꺼지며 targetFrameRate를 옛 값으로 되돌리므로 그 뒤에 낮춘다
        Application.targetFrameRate = PausedFrameRate;
        Debug.Log("[ServerWaitPause] 서버 대기 1분: 정지");
    }

    private void Resume()
    {
        tracker.Resume();
        Application.targetFrameRate = AppBootstrap.ActiveFrameRate;
        Debug.Log("[ServerWaitPause] 등록됨: 재개");
    }
}
