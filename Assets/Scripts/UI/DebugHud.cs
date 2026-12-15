using System.Text;
using UnityEngine;
using UnityEngine.UI;

// 디버그 화면 (사양 §4.2, §4.2a∼c). 카메라 영상은 표시하지 않고 수치와 도형만 그린다.
// 글자는 화면 갱신 부담을 줄이려고 0.1초마다 바꾼다. 화면 글자는 내장 폰트의 한글·특수 기호 표시가 확인되지 않아 영어·ASCII로 쓴다.
//
// 배치 (선택한 화면 방향 기준. 세로 750×1334, 가로 1334×750)
//   왼쪽 위   Set(설정 패널)·Pose(머리 자세 숫자) 버튼
//   위 가운데 수평 표시 (Roll·Pitch, ±1° 안이면 초록)
//   오른쪽 위 FPS·추적 상태
//   머리 위치 머리 중심 점·xyz 축 (화면 가운데 기준으로 이동)
//   아래      그룹 이름 바(< 그룹 >)와 블렌드셰이프 2열 (세로: 바 위 2열, 가로: 좌우 아래)
public class DebugHud : MonoBehaviour
{
    private const float RefreshInterval = 0.1f;
    private const float FpsWindow = 0.5f;

    // 머리 중심 점·축 그림: 1m당 픽셀, 축 길이 5cm, z가 정면에서도 보이도록 하는 비스듬한 정도, 화면 가장자리 여백(px)
    private const float PxPerMeter = 2400f;
    private const float GizmoMargin = 60f;
    private const float AxisLength = 0.05f;
    private const float Oblique = 0.35f;
    private const float AxisThickness = 5f;

    private static readonly string[] GroupNames = { "Eye", "Brow", "Mouth1", "Mouth2", "Etc" };

    // 그룹별 왼쪽·오른쪽 열 (사양 §4.2b 표)
    private static readonly string[][] GroupLeft =
    {
        new[] { "eyeBlinkLeft", "eyeLookDownLeft", "eyeLookInLeft", "eyeLookOutLeft", "eyeLookUpLeft", "eyeSquintLeft", "eyeWideLeft" },
        new[] { "browDownLeft", "browOuterUpLeft", "browInnerUp" },
        new[] { "mouthSmileLeft", "mouthFrownLeft", "mouthDimpleLeft", "mouthStretchLeft", "mouthPressLeft", "mouthLowerDownLeft", "mouthUpperUpLeft", "mouthLeft" },
        new[] { "mouthClose", "mouthFunnel", "mouthPucker", "mouthRollLower" },
        new[] { "jawLeft", "jawOpen", "jawForward", "cheekSquintLeft", "noseSneerLeft" },
    };

    private static readonly string[][] GroupRight =
    {
        new[] { "eyeBlinkRight", "eyeLookDownRight", "eyeLookInRight", "eyeLookOutRight", "eyeLookUpRight", "eyeSquintRight", "eyeWideRight" },
        new[] { "browDownRight", "browOuterUpRight" },
        new[] { "mouthSmileRight", "mouthFrownRight", "mouthDimpleRight", "mouthStretchRight", "mouthPressRight", "mouthLowerDownRight", "mouthUpperUpRight", "mouthRight" },
        new[] { "mouthRollUpper", "mouthShrugLower", "mouthShrugUpper" },
        new[] { "jawRight", "cheekPuff", "cheekSquintRight", "noseSneerRight", "tongueOut" },
    };

    private static readonly Color Green = new Color(0.5f, 1f, 0.5f);

    private FaceTracker tracker;
    private Canvas canvas;
    private ServerSettingsPanel settings;

    private Text statusText;
    private Text levelText;
    private Text headText;
    private Text groupText;
    private Text leftColumn;
    private Text rightColumn;
    private RectTransform groupBar;
    private readonly StringBuilder sb = new StringBuilder(1024);
    private float nextRefresh;

    private int group; // 시작은 Eye (저장하지 않음)

    // 서버 대기 정지 표시 (사양 §4.8c). 자세 숫자의 열림 상태는 정지와 따로 기억해 재개 때 되돌린다.
    private Text pausedText;
    private bool headOpen;
    private bool pausedShown;

    // FPS: FpsWindow 동안 그린 프레임 수로 계산
    private int fpsFrames;
    private float fpsWindowStart;
    private float fps;

    // 머리 중심 점·축 (사양 §4.2c)
    private RectTransform gizmo;
    private RectTransform headPoint;
    private bool gizmoLandscape;
    private readonly RectTransform[] axisLines = new RectTransform[3];

    public static DebugHud Create(FaceTracker tracker)
    {
        var canvas = UiKit.CreateCanvas("HUD");
        var hud = canvas.gameObject.AddComponent<DebugHud>();
        hud.tracker = tracker;
        hud.canvas = canvas;
        hud.Build();
        return hud;
    }

    // 설정 패널을 만든 뒤 App이 연결한다. Set 버튼이 패널을 열고 닫는다.
    public void BindSettings(ServerSettingsPanel panel)
    {
        settings = panel;
    }

    private void OnDestroy()
    {
        ScreenOrientationSetting.Changed -= ApplyOrientation;
    }

    private void Build()
    {
        // 화면 전체 검은 배경 (카메라 영상 대신)
        UiKit.Stretch(UiKit.CreateImage(transform, "Background", Color.black));

        // 왼쪽 위 버튼 (한글·기어 기호 대신 영어 라벨)
        var settingsButton = UiKit.PlaceAnchored(UiKit.CreateButton(transform, "SettingsButton", "Set", 26), new Vector2(0f, 1f), 20, -20, 100, 70);
        settingsButton.onClick.AddListener(() => { if (settings != null) settings.Toggle(); });
        var poseButton = UiKit.PlaceAnchored(UiKit.CreateButton(transform, "PoseButton", "Pose", 26), new Vector2(0f, 1f), 130, -20, 100, 70);
        poseButton.onClick.AddListener(() => { headOpen = !headOpen; headText.gameObject.SetActive(headOpen && !pausedShown); });

        // 위 가운데 수평 표시, 오른쪽 위 FPS
        levelText = UiKit.PlaceAnchored(UiKit.CreateText(transform, "Level", 26, TextAnchor.UpperCenter), new Vector2(0.5f, 1f), 0, -20, 280, 80);
        statusText = UiKit.PlaceAnchored(UiKit.CreateText(transform, "Status", 26, TextAnchor.UpperRight), new Vector2(1f, 1f), -20, -20, 230, 80);

        // 머리 자세 숫자 (기본 닫힘)
        headText = UiKit.Place(UiKit.CreateText(transform, "Head", 22, TextAnchor.UpperLeft), 20, 100, 710, 100);
        headText.gameObject.SetActive(false);

        BuildGizmo();

        // 서버 대기 정지 안내 (사양 §4.8c). 정지 중에만 보인다.
        pausedText = UiKit.PlaceAnchored(UiKit.CreateText(transform, "PausedNotice", 30, TextAnchor.MiddleCenter), new Vector2(0.5f, 0.5f), 0, 0, 700, 100);
        pausedText.text = "WAITING FOR SERVER - CAMERA OFF";
        pausedText.gameObject.SetActive(false);

        // 블렌드셰이프 목록: 열은 바닥 기준(아래 정렬)이라 줄 수만큼 위로 늘고 준다
        leftColumn = UiKit.CreateText(transform, "BlendShapesLeft", 22, TextAnchor.LowerLeft);
        rightColumn = UiKit.CreateText(transform, "BlendShapesRight", 22, TextAnchor.LowerLeft);
        leftColumn.lineSpacing = rightColumn.lineSpacing = 1.2f;

        var barGo = new GameObject("GroupBar", typeof(RectTransform));
        barGo.transform.SetParent(transform, false);
        groupBar = (RectTransform)barGo.transform;
        var prev = UiKit.Place(UiKit.CreateButton(groupBar, "PrevGroup", "<", 30), 0, 0, 80, 70);
        groupText = UiKit.Place(UiKit.CreateText(groupBar, "GroupName", 28, TextAnchor.MiddleCenter), 80, 0, 240, 70);
        var next = UiKit.Place(UiKit.CreateButton(groupBar, "NextGroup", ">", 30), 320, 0, 80, 70);
        prev.onClick.AddListener(() => ChangeGroup(-1));
        next.onClick.AddListener(() => ChangeGroup(1));

        ScreenOrientationSetting.Changed += ApplyOrientation;
        ApplyOrientation(ScreenOrientationSetting.Current);
        RefreshAll();
    }

    private void BuildGizmo()
    {
        var go = new GameObject("NoseGizmo", typeof(RectTransform));
        go.transform.SetParent(transform, false);
        gizmo = (RectTransform)go.transform;
        gizmo.anchorMin = gizmo.anchorMax = new Vector2(0.5f, 0.5f);
        gizmo.sizeDelta = Vector2.zero;

        var colors = new[] { Color.red, Color.green, new Color(0.3f, 0.5f, 1f) }; // x 빨강, y 초록, z 파랑
        for (int i = 0; i < axisLines.Length; i++)
        {
            var line = UiKit.CreateImage(gizmo, "Axis" + "XYZ"[i], colors[i]);
            axisLines[i] = line.rectTransform;
            axisLines[i].anchorMin = axisLines[i].anchorMax = new Vector2(0.5f, 0.5f);
            axisLines[i].pivot = new Vector2(0f, 0.5f);
        }

        var dot = UiKit.CreateImage(gizmo, "HeadCenter", Color.white);
        headPoint = dot.rectTransform;
        headPoint.anchorMin = headPoint.anchorMax = new Vector2(0.5f, 0.5f);
        headPoint.sizeDelta = new Vector2(18f, 18f);
        gizmo.gameObject.SetActive(false);
    }

    // 화면 방향에 따라 캔버스 기준 해상도와 아래 목록 배치를 바꾼다 (사양 §4.2b)
    private void ApplyOrientation(ScreenOrientation orientation)
    {
        bool landscape = orientation == ScreenOrientation.LandscapeLeft || orientation == ScreenOrientation.LandscapeRight;
        UiKit.SetReference(canvas, landscape);
        gizmoLandscape = landscape;

        UiKit.PlaceAnchored(groupBar, new Vector2(0.5f, 0f), 0, 20, 400, 70);
        if (landscape)
        {
            // 왼쪽 열은 왼쪽 아래, 오른쪽 열은 오른쪽 아래
            UiKit.PlaceAnchored(leftColumn, new Vector2(0f, 0f), 20, 20, 360, 330);
            UiKit.PlaceAnchored(rightColumn, new Vector2(1f, 0f), -20, 20, 360, 330);
        }
        else
        {
            // 바 위에 2열
            UiKit.PlaceAnchored(leftColumn, new Vector2(0f, 0f), 20, 110, 350, 330);
            UiKit.PlaceAnchored(rightColumn, new Vector2(0f, 0f), 380, 110, 350, 330);
        }
    }

    private void ChangeGroup(int step)
    {
        group = (group + step + GroupNames.Length) % GroupNames.Length;
        RefreshBlendShapes(tracker.Frame);
    }

    private void RefreshAll()
    {
        RefreshStatus(tracker.Frame);
        if (pausedShown) return; // 정지 중에는 나머지 표시를 숨기고 갱신하지 않는다
        RefreshLevel();
        RefreshHead(tracker.Frame);
        RefreshBlendShapes(tracker.Frame);
    }

    // 정지 중: 수평 표시·자세 숫자·블렌드셰이프 목록·그룹 바를 숨기고 안내를 보인다. 머리 점·축은 추적이 꺼지면 스스로 숨는다.
    private void ApplyPaused(bool paused)
    {
        pausedShown = paused;
        levelText.gameObject.SetActive(!paused);
        headText.gameObject.SetActive(headOpen && !paused);
        leftColumn.gameObject.SetActive(!paused);
        rightColumn.gameObject.SetActive(!paused);
        groupBar.gameObject.SetActive(!paused);
        pausedText.gameObject.SetActive(paused);
        nextRefresh = 0f; // 바뀐 상태를 바로 그린다
    }

    private void Update()
    {
        if (tracker.IsPaused != pausedShown) ApplyPaused(tracker.IsPaused);
        MeasureFps();
        UpdateGizmo(tracker.Frame);

        if (Time.unscaledTime < nextRefresh) return;
        nextRefresh = Time.unscaledTime + RefreshInterval;
        RefreshAll();
    }

    private void MeasureFps()
    {
        fpsFrames++;
        float elapsed = Time.unscaledTime - fpsWindowStart;
        if (elapsed < FpsWindow) return;
        fps = fpsFrames / elapsed;
        fpsFrames = 0;
        fpsWindowStart = Time.unscaledTime;
    }

    private void RefreshStatus(FaceFrame frame)
    {
        sb.Clear();
        sb.Append("FPS ").Append(fps.ToString("F1")).Append('\n')
          .Append(pausedShown ? "Paused" : frame.Tracking ? "Tracking" : "Lost");
        statusText.text = sb.ToString();
        statusText.color = pausedShown ? new Color(1f, 0.8f, 0.3f) : frame.Tracking ? Color.white : new Color(1f, 0.5f, 0.4f);
    }

    // 폰 기울기 (사양 §3.7): 소수 1자리, 둘 다 ±1° 안이면 초록
    private void RefreshLevel()
    {
        float roll = tracker.TiltRollDeg;
        float pitch = tracker.TiltPitchDeg;
        sb.Clear();
        sb.Append("Roll ").Append(roll.ToString("+0.0;-0.0;0.0")).Append('°').Append('\n')
          .Append("Pitch ").Append(pitch.ToString("+0.0;-0.0;0.0")).Append('°');
        levelText.text = sb.ToString();
        levelText.color = Mathf.Abs(roll) <= 1f && Mathf.Abs(pitch) <= 1f ? Green : Color.white;
    }

    private void RefreshHead(FaceFrame frame)
    {
        if (!headText.gameObject.activeSelf) return;

        Quaternion q = frame.HeadRotation;
        Vector3 e = q.eulerAngles;
        Vector3 p = frame.HeadPosition;

        sb.Clear();
        sb.Append("Rot(deg) x ").Append(Signed(e.x).ToString("F1"))
          .Append("  y ").Append(Signed(e.y).ToString("F1"))
          .Append("  z ").Append(Signed(e.z).ToString("F1")).Append('\n');
        sb.Append("Quat ").Append(q.x.ToString("F3")).Append(' ').Append(q.y.ToString("F3")).Append(' ')
          .Append(q.z.ToString("F3")).Append(' ').Append(q.w.ToString("F3")).Append('\n');
        sb.Append("Pos(m) x ").Append(p.x.ToString("F3"))
          .Append("  y ").Append(p.y.ToString("F3"))
          .Append("  z ").Append(p.z.ToString("F3"));
        headText.text = sb.ToString();
    }

    private void RefreshBlendShapes(FaceFrame frame)
    {
        groupText.text = GroupNames[group];
        leftColumn.text = BuildColumn(GroupLeft[group], frame);
        rightColumn.text = BuildColumn(GroupRight[group], frame);
    }

    private string BuildColumn(string[] names, FaceFrame frame)
    {
        sb.Clear();
        for (int i = 0; i < names.Length; i++)
        {
            int index = FaceBlendShapes.IndexOf(names[i]);
            float value = index >= 0 ? frame.BlendShapes[index] : 0f;
            if (i > 0) sb.Append('\n');
            // 줄 색: 0 흰색 → 1 초록 (사양 §4.2b). Lerp가 0∼1로 제한하므로 범위를 벗어난 값도 색만 제한되고 숫자는 그대로다.
            sb.Append("<color=#").Append(ColorUtility.ToHtmlStringRGB(Color.Lerp(Color.white, Color.green, value))).Append('>')
              .Append(names[i]).Append(' ').Append(value.ToString("0.00")).Append("</color>");
        }
        return sb.ToString();
    }

    // 머리 중심 점과 xyz 축 (사양 §4.2c). 점은 머리 위치 x·y를 따라 움직이고(z는 쓰지 않음), 축은 그 점에서 시작해 제자리에서 돈다.
    // 투영: 카메라 +x는 사용자 본인 오른쪽이고, 축 표시는 거울이 아니라 카메라 시점으로 그리므로 화면 x = -x, 화면 y = y. 축 끝의 z는 정면에서도 보이도록 비스듬히 더한다.
    private void UpdateGizmo(FaceFrame frame)
    {
        if (gizmo.gameObject.activeSelf != frame.Tracking) gizmo.gameObject.SetActive(frame.Tracking);
        if (!frame.Tracking) return;

        Quaternion h = frame.HeadRotation;
        Vector3 p = frame.HeadPosition;
        Vector2 origin = new Vector2(-p.x, p.y) * PxPerMeter;

        // 캔버스(현재 화면 방향의 기준 해상도) 밖으로 나가지 않게 제한. 중심이 원점이라 절반 크기에서 여백을 뺀다.
        Vector2 limit = (gizmoLandscape ? new Vector2(1334f, 750f) : new Vector2(750f, 1334f)) * 0.5f - Vector2.one * GizmoMargin;
        origin.x = Mathf.Clamp(origin.x, -limit.x, limit.x);
        origin.y = Mathf.Clamp(origin.y, -limit.y, limit.y);
        headPoint.anchoredPosition = origin;

        Vector3[] axes = { Vector3.right, Vector3.up, Vector3.forward };
        for (int i = 0; i < axisLines.Length; i++)
        {
            Vector2 end = origin + Project(h * axes[i] * AxisLength);
            Vector2 d = end - origin;
            var rt = axisLines[i];
            rt.anchoredPosition = origin;
            rt.sizeDelta = new Vector2(d.magnitude, AxisThickness);
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }
    }

    private static Vector2 Project(Vector3 v)
    {
        float shift = Oblique * v.z * 0.7071f;
        return new Vector2(-v.x + shift, v.y + shift) * PxPerMeter;
    }

    // 0∼360 각도를 -180∼180으로 (부호 확인용)
    private static float Signed(float degrees) => degrees > 180f ? degrees - 360f : degrees;
}
