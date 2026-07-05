using UnityEngine;

public static class Difficulty 
{
 static float secondsToMaxDifficulty = 30;
 
    public static float getDifficultyPercent()
    {
        return Mathf.Clamp01(Time.timeSinceLevelLoad / secondsToMaxDifficulty);
    }
}
