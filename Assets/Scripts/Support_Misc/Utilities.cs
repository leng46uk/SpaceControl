using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public static class CoroutineUtils
{
    /// <summary>
    /// Waits for a specific number of frames.
    /// </summary>
    public static IEnumerator WaitFrames(int frameCount)
    {
        if (frameCount <= 0) yield break;
        
        int targetFrame = Time.frameCount + frameCount;
        
        while (Time.frameCount < targetFrame)
        {
            yield return null;
        }
    }
    //
    public static IEnumerator WaitFrames_endOf(int count = 1)
    {
        for (int i = 0; i < count; i++)
            yield return new WaitForEndOfFrame();
    }



}