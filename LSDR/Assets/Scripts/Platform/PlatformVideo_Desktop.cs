using System;
using UnityEngine;
using UnityEngine.Video;

namespace LSDR.Platform
{
    /// <summary>
    /// Desktop/Editor implementation using Unity VideoPlayer.
    /// </summary>
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_LINUX || UNITY_OSX || UNITY_WSA
    public class PlatformVideo_Desktop : IPlatformVideo
    {
        private VideoPlayer _videoPlayer;
        private Action _onComplete;
        private VideoClip[] _introClips;

        public bool IsPlaying => _videoPlayer != null && _videoPlayer.isPlaying;

        public void Initialize(VideoPlayer videoPlayer, VideoClip[] introClips)
        {
            _videoPlayer = videoPlayer;
            _introClips = introClips;
            _videoPlayer.loopPointReached += OnVideoEnd;
        }

        public void PlayIntroVideo(Action onComplete)
        {
            _onComplete = onComplete;

            if (_videoPlayer == null || _introClips == null || _introClips.Length == 0)
            {
                _onComplete?.Invoke();
                return;
            }

            var clip = _introClips[UnityEngine.Random.Range(0, _introClips.Length)];
            _videoPlayer.clip = clip;
            _videoPlayer.Play();
        }

        public void Stop()
        {
            if (_videoPlayer != null && _videoPlayer.isPlaying)
            {
                _videoPlayer.Stop();
            }
            _onComplete = null;
        }

        public void SetVolume(float volume)
        {
            if (_videoPlayer != null)
            {
                _videoPlayer.SetDirectAudioVolume(0, volume);
            }
        }

        private void OnVideoEnd(VideoPlayer vp)
        {
            _onComplete?.Invoke();
            _onComplete = null;
        }
    }
#endif
}