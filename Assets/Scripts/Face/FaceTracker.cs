using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARKit;
using UnityEngine.XR.ARSubsystems;

// 트래킹 계층 (사양 §3). ARKit 얼굴 추적 결과를 FaceFrame에 채운다. 네트워크는 모른다.
// - 매 프레임 LateUpdate에서 읽는다(AR Foundation이 Update에서 갱신한 뒤).
// - 추적이 끊기면 Tracking = false, 값은 마지막으로 추적한 값을 유지한다 (프로토콜 §5).
// - 머리 자세는 AR 카메라 기준 상대 자세 (프로토콜 §5a). 축·부호는 실기기 확인됨.
// - AR 카메라 Transform이 화면 방향을 이미 반영하므로 앱은 방향 보정을 하지 않는다 (사양 §3.3c).
// - 에디터에서는 ARKit 서브시스템이 없어 값이 갱신되지 않는다.
public class FaceTracker : MonoBehaviour
{
    public FaceFrame Frame { get; } = new FaceFrame();
    public event Action<FaceFrame> FrameUpdated;

    // 폰 기울기 (사양 §3.7). 단위 °, 선택한 화면 방향 기준. 화면 표시용이고 송신하지 않는다.
    // roll: 좌우 기울기(시계 방향 +), pitch: 앞뒤 기울기(화면 위쪽이 뒤로 젖혀지면 +). 수직으로 세우고 아래 변이 수평이면 0.
    public float TiltRollDeg { get; private set; }
    public float TiltPitchDeg { get; private set; }

    // 정지 중이면 AR 세션(카메라·얼굴 추적)이 꺼져 있다 (명세 §4.8a∼4.8c). 마지막 값은 Frame에 남는다.
    public bool IsPaused { get; private set; }

    private ARFaceManager faceManager;
    private ARSession session;
    private Transform cameraTransform;

    // AR 세션을 끈다. ARSession.OnDisable이 ARKit 세션을 pause하고, matchFrameRate로 바꾼 Application.targetFrameRate를
    // OnEnable 때 저장한 값으로 되돌린다. 프레임 속도는 호출한 쪽이 정한다.
    public void Pause()
    {
        if (IsPaused) return;
        IsPaused = true;
        Frame.Tracking = false;
        if (session != null) session.enabled = false;
        Debug.Log("[FaceTracker] AR 세션 정지");
    }

    // AR 세션을 켠 뒤 초기화해 이전 추적 상태를 버린다. 얼굴을 찾기 전까지 Frame.Tracking은 false다.
    public void Resume()
    {
        if (!IsPaused) return;
        IsPaused = false;
        if (session != null)
        {
            session.enabled = true;
            session.Reset();
        }
        Debug.Log("[FaceTracker] AR 세션 재개");
    }

    private void UpdateTilt()
    {
        // 화면 축을 월드 좌표로. 전면 카메라는 사용자 쪽(화면 밖)을 보므로 +z가 화면 밖, 사용자 본인 오른쪽(화면 오른쪽)은 +x.
        // 2026-11-30 실기기 확인: 사용자가 본인 오른쪽으로 이동하면 HeadPosition x가 +(Pos x 결과와 일치).
        Quaternion screenRot = cameraTransform.rotation;
        Vector3 right = screenRot * Vector3.right;
        Vector3 up = screenRot * Vector3.up;
        Vector3 outward = screenRot * Vector3.forward;

        // 중력 반대(월드 위)를 화면 축에 투영
        float gx = Vector3.Dot(Vector3.up, right);
        float gy = Vector3.Dot(Vector3.up, up);
        float gz = Vector3.Dot(Vector3.up, outward);
        TiltRollDeg = Mathf.Atan2(-gx, gy) * Mathf.Rad2Deg;
        TiltPitchDeg = Mathf.Asin(Mathf.Clamp(gz, -1f, 1f)) * Mathf.Rad2Deg;
    }

    // ARKitBlendShapeLocation 값 → 프로토콜 인덱스. 이름으로 매핑해 enum 순서에 기대지 않는다.
    private static int[] locationToIndex;

    private void Start()
    {
        faceManager = FindAnyObjectByType<ARFaceManager>();
        var cameraManager = FindAnyObjectByType<ARCameraManager>();
        if (faceManager == null || cameraManager == null)
        {
            Debug.LogWarning("[FaceTracker] 씬에 ARFaceManager 또는 ARCameraManager가 없음");
            enabled = false;
            return;
        }
        session = FindAnyObjectByType<ARSession>();
        cameraTransform = cameraManager.transform;
        BuildLocationMap();
    }

    private void LateUpdate()
    {
        if (IsPaused) return; // 정지 중에는 카메라가 멈춰 있어 값을 읽지 않는다

        ARFace face = null;
        foreach (var f in faceManager.trackables)
        {
            face = f;
            break; // 최대 1개 (MaximumFaceCount = 1)
        }

        UpdateTilt();

        bool tracking = face != null && face.trackingState == TrackingState.Tracking;
        if (tracking)
        {
            Frame.HeadRotation = Quaternion.Inverse(cameraTransform.rotation) * face.transform.rotation;
            Frame.HeadPosition = cameraTransform.InverseTransformPoint(face.transform.position);
            ReadBlendShapes(face.trackableId);
        }
        Frame.Tracking = tracking;

        FrameUpdated?.Invoke(Frame);
    }

    private void ReadBlendShapes(TrackableId faceId)
    {
        if (faceManager.subsystem is not ARKitFaceSubsystem arkit) return;

        using var coefficients = arkit.GetBlendShapeCoefficients(faceId, Allocator.Temp);
        foreach (var c in coefficients)
        {
            int location = (int)c.blendShapeLocation;
            if (location < 0 || location >= locationToIndex.Length) continue;
            int index = locationToIndex[location];
            if (index >= 0) Frame.BlendShapes[index] = c.coefficient;
        }
    }

    private static void BuildLocationMap()
    {
        if (locationToIndex != null) return;

        var locations = (ARKitBlendShapeLocation[])Enum.GetValues(typeof(ARKitBlendShapeLocation));
        int max = 0;
        foreach (var l in locations) max = Math.Max(max, (int)l);

        locationToIndex = new int[max + 1];
        Array.Fill(locationToIndex, -1);
        int mapped = 0;
        foreach (var l in locations)
        {
            int index = FaceBlendShapes.IndexOf(l.ToString());
            locationToIndex[(int)l] = index;
            if (index >= 0) mapped++;
        }
        if (mapped != FaceBlendShapes.Count)
            Debug.LogWarning($"[FaceTracker] 블렌드셰이프 매핑 {mapped}/{FaceBlendShapes.Count}");
    }
}
