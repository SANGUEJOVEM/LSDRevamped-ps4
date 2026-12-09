using System;

namespace LSDR.Platform
{
    /// <summary>
    /// Platform-agnostic file I/O abstraction.
    /// Implementations: PlatformIO_Desktop (Editor/Standalone), PlatformIO_PS4 (Orbis).
    /// </summary>
    public interface IPlatformIO
    {
        /// <summary>
        /// Root directory for save data (saves, settings, control schemes).
        /// PS4: /data/LSDRevamped/  |  Desktop: Application.persistentDataPath
        /// </summary>
        string SaveDataRoot { get; }

        /// <summary>
        /// Root directory for read-only streaming assets (mods, built-in data).
        /// PS4: /app0/streamingAssets/  |  Desktop: Application.streamingAssetsPath
        /// </summary>
        string StreamingAssetsRoot { get; }

        /// <summary>
        /// Alias for SaveDataRoot (Unity's persistentDataPath equivalent).
        /// </summary>
        string PersistentDataRoot { get; }

        // File operations
        bool FileExists(string path);
        byte[] ReadAllBytes(string path);
        void WriteAllBytes(string path, byte[] data);
        string ReadAllText(string path);
        void WriteAllText(string path, string text);
        void DeleteFile(string path);

        // Directory operations
        void CreateDirectory(string path);
        bool DirectoryExists(string path);
        string[] GetDirectories(string path);
        string[] GetFiles(string path, string pattern = "*");
    }
}