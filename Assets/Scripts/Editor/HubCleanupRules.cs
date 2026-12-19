using System;
using System.IO;

namespace CvCanemence.EditorTools
{
    /// <summary>
    /// Path and folder rules used by the one-shot HubForceResolve editor script.
    /// </summary>
    public static class HubCleanupRules
    {
        // Unity asset paths must use forward slashes on Windows, macOS and Linux.
        public const string ScriptPath = "Assets/Editor/HubForceResolve.cs";
        public const string EditorFolderPath = "Assets/Editor";

        public static string ToAbsolutePath(string projectRelativePath)
        {
            return Path.GetFullPath(projectRelativePath);
        }

        public static bool IsEmptyFolder(string absolutePath)
        {
            if (!Directory.Exists(absolutePath))
            {
                return false;
            }

            if (Directory.GetDirectories(absolutePath).Length > 0)
            {
                return false;
            }

            foreach (string file in Directory.GetFiles(absolutePath))
            {
                if (!string.Equals(Path.GetFileName(file), ".DS_Store", StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
