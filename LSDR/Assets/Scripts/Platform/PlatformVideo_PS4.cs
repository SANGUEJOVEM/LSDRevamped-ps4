using System;
using UnityEngine;

namespace LSDR.Platform
{
    /// <summary>
    /// PS4 (Orbis) implementation.
    /// Unity VideoPlayer is NOT supported on PS4.
    /// This stub immediately invokes the callback (skips intro).
    /// TODO: Replace with native SceVideo / texture streaming implementation.
    /// </summary>
#if UNITY_PS4 || ORBIS
    public class PlatformVideo_PS4 : IPlatformVideo
    {
        public bool IsPlaying => false;

        public void PlayIntroVideo(Action onComplete)
        {
            Debug.Log("[PlatformVideo_PS4] Intro video skipped (VideoPlayer not supported on PS4).");
            onComplete?.Invoke();
        }

        public void Stop() { }

        public void SetVolume(float volume) { }
    }
#endif
}