using UnityEngine;

public static class DisableIME
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        Input.imeCompositionMode = IMECompositionMode.Off;
    }
}
