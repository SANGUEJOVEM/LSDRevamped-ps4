using System;

namespace LSDR.Platform
{
    /// <summary>
    /// Platform-agnostic video playback abstraction.
    /// PS4: Native SceVideo / texture streaming  |  Desktop: Unity VideoPlayer
    /// </summary>
    public interface IPlatformVideo
    {
        /// <summary>
        /// Play the intro video. Calls onComplete when finished or skipped.
        /// </summary>
        void PlayIntroVideo(Action onComplete);

        /// <summary>
        /// Stop playback immediately.
        /// </summary>
        void Stop();

        /// <summary>
        /// Whether video is currently playing.
        /// </summary>
        bool IsPlaying { get; }

        /// <summary>
        /// Set volume (0..1).
        /// </summary>
        void SetVolume(float volume);
    }
}