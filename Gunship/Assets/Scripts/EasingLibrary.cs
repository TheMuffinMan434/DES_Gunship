using UnityEngine;

public class EasingLibrary
{
    public static float EaseInCube(float percent)
    {
        return Mathf.Pow(percent, 3);
    }

    public static float EaseOutCube(float percent)
    {
        return 1 - Mathf.Pow(1 - percent, 3);
    }

    public static float EaseInEaseOutCube(float percent)
    {
        return percent < 0.5 ? 4 * Mathf.Pow(percent, 3) : 1 - Mathf.Pow(-1 * percent + 2, 3) / 2;
    }

    public static float EaseInSqr(float percent)
    {
        return Mathf.Pow(percent, 2);
    }

    public static float EaseOutSqr(float percent)
    {
        return 1 - Mathf.Pow(1 - percent, 2);
    }

    public static float EaseInEaseOutSqr(float percent)
    {
        return percent < 0.5 ? 2 * Mathf.Pow(percent, 2) : 1 - Mathf.Pow(-2 * percent + 2, 2) / 2;
    }
}
