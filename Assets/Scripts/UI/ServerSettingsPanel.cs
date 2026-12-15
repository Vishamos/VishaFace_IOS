using UnityEngine;
using UnityEngine.UI;

// 설정 패널 (명세 01 §4.2a, §4.4a, §4.5). UI는 코드로 만든다.
// - 저장 키는 Socket.HostKey / Socket.PortKey (PlayerPrefs, iOS에서는 UserDefaults).
// - 입력한 주소는 로그로 출력하지 않는다.
// - 기본 닫힘. 저장된 서버 IP가 없으면 연 채 시작한다. HUD의 Set 버튼이 Toggle()로 연다.
//
// 배치 (패널 안, 왼쪽 위 기준 y)
//    10  IP 입력 | 포트 입력 | Connect 버튼
//    80  연결 상태·에러 코드·입력 안내
//   150  화면 방향 버튼 3개
public class ServerSettingsPanel : MonoBehaviour
{
    private static readonly Color ButtonColor = new Color(0.2f, 0.45f, 0.9f, 1f);
    private static readonly Color SelectedColor = new Color(0.2f, 0.7f, 0.3f, 1f);

    private static readonly ScreenOrientation[] Orientations =
    {
        ScreenOrientation.Portrait, ScreenOrientation.LandscapeLeft, ScreenOrientation.LandscapeRight,
    };

    private Socket socket;
    private InputField hostInput;
    private InputField portInput;
    private Button applyButton;
    private Text statusText;
    private readonly Button[] orientationButtons = new Button[3];
    private string notice = ""; // 입력값 오류 안내 (다음 상태 변화나 정상 저장 때 지움)

    public static ServerSettingsPanel Create(Transform parent, Socket socket)
    {
        var go = new GameObject("ServerSettings", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        UiKit.Place(go.transform, 0, 100, UiKit.RefWidth, 230);

        var panel = go.AddComponent<ServerSettingsPanel>();
        panel.socket = socket;
        panel.Build();
        panel.LoadSaved();
        panel.applyButton.onClick.AddListener(panel.Apply);
        socket.StateChanged += panel.OnStateChanged;
        ScreenOrientationSetting.Changed += panel.OnOrientationChanged;
        panel.RefreshStatus();
        panel.RefreshOrientationButtons();
        go.SetActive(panel.hostInput.text.Length == 0); // 저장된 IP가 없으면 연 채 시작
        return panel;
    }

    public void Toggle()
    {
        gameObject.SetActive(!gameObject.activeSelf);
    }

    private void OnDestroy()
    {
        if (socket != null) socket.StateChanged -= OnStateChanged;
        ScreenOrientationSetting.Changed -= OnOrientationChanged;
    }

    private void Build()
    {
        // 뒤의 목록이 비치지 않게 거의 불투명한 배경. 눌러도 뒤로 전달되지 않게 raycast를 받는다.
        var background = UiKit.CreateImage(transform, "Background", new Color(0f, 0f, 0f, 0.92f));
        background.raycastTarget = true;
        UiKit.Stretch(background);

        hostInput = UiKit.Place(UiKit.CreateInputField(transform, "HostInput", "Server IP", 28), 20, 10, 380, 60);
        hostInput.contentType = InputField.ContentType.Standard;
        hostInput.keyboardType = TouchScreenKeyboardType.URL; // 점(.) 입력이 쉬운 키보드
        hostInput.characterLimit = 64;

        portInput = UiKit.Place(UiKit.CreateInputField(transform, "PortInput", "Port", 28), 410, 10, 130, 60);
        portInput.contentType = InputField.ContentType.IntegerNumber; // 숫자 키패드
        portInput.characterLimit = 5;

        applyButton = UiKit.Place(UiKit.CreateButton(transform, "ConnectButton", "Connect", 28), 550, 10, 180, 60);

        statusText = UiKit.Place(UiKit.CreateText(transform, "ServerStatus", 26, TextAnchor.UpperLeft), 20, 80, 710, 55);

        // 화면 방향 (명세 §4.4a). 고르면 ScreenOrientationSetting이 바로 적용하고 저장한다.
        string[] labels = { "Portrait", "Landscape Left", "Landscape Right" };
        for (int i = 0; i < Orientations.Length; i++)
        {
            var orientation = Orientations[i];
            var button = UiKit.Place(UiKit.CreateButton(transform, "Orientation" + i, labels[i], 24), 20 + i * 240, 150, 230, 60);
            button.onClick.AddListener(() => ScreenOrientationSetting.Set(orientation));
            orientationButtons[i] = button;
        }
    }

    private void LoadSaved()
    {
        hostInput.text = PlayerPrefs.GetString(Socket.HostKey, "");
        portInput.text = PlayerPrefs.GetInt(Socket.PortKey, Socket.DefaultPort).ToString();
    }

    private void Apply()
    {
        string host = hostInput.text.Trim();
        if (host.Length == 0)
        {
            ShowNotice("Enter server IP");
            return;
        }
        if (!int.TryParse(portInput.text, out int port) || port < 1 || port > 65535)
        {
            ShowNotice("Port must be 1-65535");
            return;
        }

        PlayerPrefs.SetString(Socket.HostKey, host);
        PlayerPrefs.SetInt(Socket.PortKey, port);
        PlayerPrefs.Save();

        notice = "";
        socket.Reconnect();
        RefreshStatus();
    }

    private void OnStateChanged(Socket.SocketState state)
    {
        notice = "";
        RefreshStatus();
    }

    private void OnOrientationChanged(ScreenOrientation orientation)
    {
        RefreshOrientationButtons();
    }

    private void RefreshOrientationButtons()
    {
        for (int i = 0; i < orientationButtons.Length; i++)
        {
            var image = (Image)orientationButtons[i].targetGraphic;
            image.color = ScreenOrientationSetting.Current == Orientations[i] ? SelectedColor : ButtonColor;
        }
    }

    private void ShowNotice(string message)
    {
        notice = message;
        RefreshStatus();
    }

    private void RefreshStatus()
    {
        string text = "Server: " + socket.State;
        if (socket.StopReason == Socket.StopReasonKind.BadAddress) text += " (bad address)";
        else if (socket.LastErrorCode != 0) text += $" (error {socket.LastErrorCode})";
        if (notice.Length > 0) text += $"\n{notice}";
        statusText.text = text;
        statusText.color = socket.State == Socket.SocketState.Registered ? new Color(0.5f, 1f, 0.5f) : Color.white;
    }
}
