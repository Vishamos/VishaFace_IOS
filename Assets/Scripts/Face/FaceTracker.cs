using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARKit;
using UnityEngine.XR.ARSubsystems;

// 트래킹 계층 (사양 §3). ARKit 얼굴 추적 결과를 FaceFrame에 채운다. 네트워크는 모른다.
// - 매 프레임 LateUpdate에서 읽는다(AR Foundation이 Update에서 갱신한 뒤).
// - 추적이 끊기면 Tracking = false, 값은 마지막으로 추적한 값을 유지한다 (프로토콜 §5).
// - 머리 자세는 AR 카메라 기준 상대 자세 (프로토콜 §5a). 축·부호는 실기기 확인 필요.
// - 에디터에서는 ARKit 서브시스템이 없어 값이 갱신되지 않는다.
public class FaceTracker : MonoBehaviour
{
    public FaceFrame Frame { get; } = new FaceFrame();
    public event Action<FaceFrame> FrameUpdated;

    // 선택한 화면 방향 (사양 §4.4a). App이 넣어 준다. 세로·가로-왼쪽·가로-오른쪽만 쓴다.
    public ScreenOrientation Orientation { get; set; } = ScreenOrientation.Portrait;

    // 폰 기울기 (사양 §3.7). 단위 °, 선택한 화면 방향 기준. 화면 표시용이고 송신하지 않는다.
    // roll: 좌우 기울기(시계 방향 +), pitch: 앞뒤 기울기(화면 위쪽이 뒤로 젖혀지면 +). 수직으로 세우고 아래 변이 수평이면 0.
    public float TiltRollDeg { get; private set; }
    public float TiltPitchDeg { get; private set; }

    // AR 카메라 Transform이 화면 방향을 이미 반영하는지 (사양 §3.3c).
    // 2026-11-30 실기기 확인: 가로에서 ScreenCorrection(±90°)을 곱하면 x·y 회전이 뒤바뀐다. 즉 AR 카메라가 화면 방향을 이미 반영한다.
    // ScreenCorrection의 ±90° 코드는 비교용으로 남겨 두고 이 플래그로만 끈다.
    private static readonly bool CameraReflectsScreenOrientation = true;

    // 코끝 위치 (사양 §4.2c). 화면 방향 보정을 곱한 "모델 기준" 벡터라서 Frame.HeadRotation을 곱하면 머리 중심 기준 코끝 위치가 된다.
    // 화면 표시용이고 송신하지 않는다.
    public Vector3 NoseTipLocal { get; private set; }

    private int noseIndex = -1; // 정점 배치가 고정이라 처음 찾은 인덱스를 계속 쓴다

    private ARFaceManager faceManager;
    private Transform cameraTransform;

    // 얼굴 메시에서 정점 z 평균에서 가장 먼(튀어나온) 정점을 코끝으로 본다. 부호에 기대지 않으려고 절댓값을 쓴다.
    private void UpdateNose(ARFace face, Quaternion screenRot)
    {
        var verts = face.vertices;
        if (!verts.IsCreated || verts.Length == 0) return;
        if (noseIndex < 0 || noseIndex >= verts.Length)
        {
            float mean = 0f;
            for (int i = 0; i < verts.Length; i++) mean += verts[i].z;
            mean /= verts.Length;
            float best = -1f;
            for (int i = 0; i < verts.Length; i++)
            {
                float d = Mathf.Abs(verts[i].z - mean);
                if (d > best) { best = d; noseIndex = i; }
            }
        }
        NoseTipLocal = screenRot * verts[noseIndex];
    }

    // 기기 축 → 화면 방향 축 보정 회전. 가로-왼쪽은 화면 위쪽이 기기 +x(오른쪽)라서 카메라 z축 기준 +90°.
    private Quaternion ScreenCorrection()
    {
        if (CameraReflectsScreenOrientation) return Quaternion.identity;
        switch (Orientation)
        {
            case ScreenOrientation.LandscapeLeft: return Quaternion.Euler(0f, 0f, 90f);
            case ScreenOrientation.LandscapeRight: return Quaternion.Euler(0f, 0f, -90f);
            default: return Quaternion.identity;
        }
    }

    private void UpdateTilt(Quaternion screenToDevice)
    {
        // 화면 축을 월드 좌표로. 전면 카메라는 사용자 쪽(화면 밖)을 보므로 +z가 화면 밖, 사용자 본인 오른쪽(화면 오른쪽)은 +x.
        // 2026-11-30 실기기 확인: 사용자가 본인 오른쪽으로 이동하면 HeadPosition x가 +(Pos x 결과와 일치).
        Quaternion screenRot = cameraTransform.rotation * screenToDevice;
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
        cameraTransform = cameraManager.transform;
        BuildLocationMap();
    }

    private void LateUpdate()
    {
        ARFace face = null;
        foreach (var f in faceManager.trackables)
        {
            face = f;
            break; // 최대 1개 (MaximumFaceCount = 1)
        }

        // 기기 축 → 화면 방향 축: 위치는 R, 회전은 R q R⁻¹ (사양 §3.3c). R = Rz(θ), 화면 축 = 카메라 * Rz(-θ)
        Quaternion r = ScreenCorrection();
        Quaternion toDevice = Quaternion.Inverse(r);
        UpdateTilt(toDevice);

        bool tracking = face != null && face.trackingState == TrackingState.Tracking;
        if (tracking)
        {
            Frame.HeadRotation = r * (Quaternion.Inverse(cameraTransform.rotation) * face.transform.rotation) * toDevice;
            Frame.HeadPosition = r * cameraTransform.InverseTransformPoint(face.transform.position);
            UpdateNose(face, r);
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
