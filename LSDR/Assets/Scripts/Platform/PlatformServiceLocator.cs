using UnityEngine;

namespace LSDR.Platform
{
    /// <summary>
    /// Runtime service locator for platform-specific implementations.
    /// Automatically selects the correct implementation based on build target.
    /// </summary>
    public static class PlatformServiceLocator
    {
        private static IPlatformIO _io;
        private static IPlatformInput _input;
        private static IPlatformVideo _video;

        static PlatformServiceLocator()
        {
            Initialize();
        }

        private static void Initialize()
        {
#if UNITY_PS4 || ORBIS
            _io = new PlatformIO_PS4();
            _input = new PlatformInput_PS4();
            _video = new PlatformVideo_PS4();
            Debug.Log("[PlatformServiceLocator] Initialized PS4/Orbis implementations");
#else
            _io = new PlatformIO_Desktop();
            _input = new PlatformInput_Desktop();
            _video = new PlatformVideo_Desktop();
            Debug.Log("[PlatformServiceLocator] Initialized Desktop/Editor implementations");
#endif
        }

        public static IPlatformIO IO => _io ??= InitializeAndGetIO();
        public static IPlatformInput Input => _input ??= InitializeAndGetInput();
        public static IPlatformVideo Video => _video ??= InitializeAndGetVideo();

        private static IPlatformIO InitializeAndGetIO()
        {
            Initialize();
            return _io;
        }

        private static IPlatformInput InitializeAndGetInput()
        {
            Initialize();
            return _input;
        }

        private static IPlatformVideo InitializeAndGetVideo()
        {
            Initialize();
            return _video;
        }

        /// <summary>
        /// Call once per frame to update input state (required for PS4).
        /// </summary>
        public static void Update()
        {
            if (_input is PlatformInput_Desktop desktopInput)
            {
                desktopInput.Update();
            }
            else if (_input is PlatformInput_PS4 ps4Input)
            {
                ps4Input.Update();
            }
        }

        /// <summary>
        /// Override implementations for testing.
        /// </summary>
        public static void SetIO(IPlatformIO implementation) => _io = implementation;
        public static void SetInput(IPlatformInput implementation) => _input = implementation;
        public static void SetVideo(IPlatformVideo implementation) => _video = implementation;
    }
}