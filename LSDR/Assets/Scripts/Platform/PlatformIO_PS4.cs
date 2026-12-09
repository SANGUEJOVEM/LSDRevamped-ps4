using System.IO;
using UnityEngine;

namespace LSDR.Platform
{
    /// <summary>
    /// PS4 (Orbis) implementation of IPlatformIO.
    /// Paths are remapped to PS4 sandbox:
    ///   - Saves/Settings/InputSchemes → /data/LSDRevamped/
    ///   - StreamingAssets/Mods → /app0/streamingAssets/
    /// </summary>
#if UNITY_PS4 || ORBIS
    public class PlatformIO_PS4 : IPlatformIO
    {
        // PS4 sandbox paths
        public const string PS4_SAVE_ROOT = "/data/LSDRevamped/";
        public const string PS4_STREAMING_ASSETS_ROOT = "/app0/streamingAssets/";

        public string SaveDataRoot => PS4_SAVE_ROOT;
        public string StreamingAssetsRoot => PS4_STREAMING_ASSETS_ROOT;
        public string PersistentDataRoot => PS4_SAVE_ROOT;

        // Remap Unity-style paths to PS4 sandbox paths
        private string Remap(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;

            // Normalize separators
            path = path.Replace('\\', '/');

            // Redirect persistentDataPath usage (saves, settings, control schemes, screenshots, logs)
            if (path.Contains(Application.persistentDataPath) ||
                path.Contains("/saves/") ||
                path.Contains("/settings.json") ||
                path.Contains("/new-input-schemes/") ||
                path.Contains("/input-schemes/") ||
                path.Contains("/screenshots/") ||
                path.Contains(".cmd_history"))
            {
                return path.Replace(Application.persistentDataPath, PS4_SAVE_ROOT);
            }

            // Redirect streamingAssetsPath usage (mods, LBD levels, built-in data)
            if (path.Contains(Application.streamingAssetsPath) ||
                path.Contains("/mods/") ||
                path.Contains("/streamingAssets/"))
            {
                return path.Replace(Application.streamingAssetsPath, PS4_STREAMING_ASSETS_ROOT);
            }

            // Already absolute PS4 path?
            if (path.StartsWith("/data/") || path.StartsWith("/app0/"))
                return path;

            // Fallback: assume relative to save root
            return PS4_SAVE_ROOT + path.TrimStart('/');
        }

        public bool FileExists(string path) => File.Exists(Remap(path));
        public byte[] ReadAllBytes(string path) => File.ReadAllBytes(Remap(path));
        public void WriteAllBytes(string path, byte[] data)
        {
            string fullPath = Remap(path);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            File.WriteAllBytes(fullPath, data);
        }
        public string ReadAllText(string path) => File.ReadAllText(Remap(path));
        public void WriteAllText(string path, string text)
        {
            string fullPath = Remap(path);
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            File.WriteAllText(fullPath, text);
        }
        public void DeleteFile(string path) { string fp = Remap(path); if (File.Exists(fp)) File.Delete(fp); }

        public void CreateDirectory(string path) => Directory.CreateDirectory(Remap(path));
        public bool DirectoryExists(string path) => Directory.Exists(Remap(path));
        public string[] GetDirectories(string path) => Directory.Exists(Remap(path)) ? Directory.GetDirectories(Remap(path)) : new string[0];
        public string[] GetFiles(string path, string pattern = "*") => Directory.Exists(Remap(path)) ? Directory.GetFiles(Remap(path), pattern) : new string[0];
    }
#endif
}