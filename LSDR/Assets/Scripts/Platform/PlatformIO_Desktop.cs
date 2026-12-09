using System.IO;
using UnityEngine;

namespace LSDR.Platform
{
    /// <summary>
    /// Desktop/Editor implementation of IPlatformIO.
    /// Uses Unity's Application paths and System.IO directly.
    /// </summary>
#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_LINUX || UNITY_OSX || UNITY_WSA
    public class PlatformIO_Desktop : IPlatformIO
    {
        public string SaveDataRoot => Application.persistentDataPath;
        public string StreamingAssetsRoot => Application.streamingAssetsPath;
        public string PersistentDataRoot => Application.persistentDataPath;

        public bool FileExists(string path) => File.Exists(path);
        public byte[] ReadAllBytes(string path) => File.ReadAllBytes(path);
        public void WriteAllBytes(string path, byte[] data) => File.WriteAllBytes(path, data);
        public string ReadAllText(string path) => File.ReadAllText(path);
        public void WriteAllText(string path, string text) => File.WriteAllText(path, text);
        public void DeleteFile(string path) { if (File.Exists(path)) File.Delete(path); }

        public void CreateDirectory(string path) => Directory.CreateDirectory(path);
        public bool DirectoryExists(string path) => Directory.Exists(path);
        public string[] GetDirectories(string path) => Directory.Exists(path) ? Directory.GetDirectories(path) : new string[0];
        public string[] GetFiles(string path, string pattern = "*") => Directory.Exists(path) ? Directory.GetFiles(path, pattern) : new string[0];
    }
#endif
}