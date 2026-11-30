using System;
using UnityEngine;

// 화면 방향 설정 (사양 §4.4a). 세로 / 가로-왼쪽 / 가로-오른쪽 중 하나로 고정하고 PlayerPrefs에 저장한다.
// 자동 회전은 쓰지 않는다(방송 중 폰이 기울어 기준 축이 바뀌지 않게). UI는 Set()만 부르면 된다.
public static class ScreenOrientationSetting
{
    public const string Key = "Face.Orientation";

    public static ScreenOrientation Current { get; private set; } = ScreenOrientation.Portrait;

    // 방향이 바뀐 뒤(적용 후) 불린다. 트래킹 계층에 새 값을 넘기는 데 쓴다.
    public static event Action<ScreenOrientation> Changed;

    // 저장된 값을 읽어 적용한다. 값이 없거나 허용 밖이면 세로.
    public static void LoadAndApply()
    {
        var value = ScreenOrientation.Portrait;
        try
        {
            value = Sanitize((ScreenOrientation)PlayerPrefs.GetInt(Key, (int)ScreenOrientation.Portrait));
        }
        catch (Exception)
        {
            // PlayerPrefs를 못 읽으면 기본(세로)
        }
        Apply(value);
    }

    // 재시작 없이 바로 적용하고 저장한다. 허용 밖의 값은 무시한다.
    public static void Set(ScreenOrientation value)
    {
        if (Sanitize(value) != value) return;
        Apply(value);
        PlayerPrefs.SetInt(Key, (int)value);
        PlayerPrefs.Save();
    }

    private static ScreenOrientation Sanitize(ScreenOrientation value)
    {
        switch (value)
        {
            case ScreenOrientation.Portrait:
            case ScreenOrientation.LandscapeLeft:
            case ScreenOrientation.LandscapeRight:
                return value;
            default:
                return ScreenOrientation.Portrait;
        }
    }

    private static void Apply(ScreenOrientation value)
    {
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = false;
        Screen.autorotateToLandscapeRight = false;
        Screen.orientation = value;
        Current = value;
        Changed?.Invoke(value);
    }
}
