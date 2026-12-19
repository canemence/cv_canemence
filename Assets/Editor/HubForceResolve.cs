using CvCanemence.EditorTools;
using UnityEditor;
using UnityEditor.PackageManager;

[InitializeOnLoad]
public static class HubForceResolve
{
    private const string k_StateKey = "Hub.ForceResolve.State";

    static HubForceResolve()
    {
        EditorApplication.delayCall += Tick;
    }

    static void Tick()
    {
        // Wait until the Editor is idle so the resolve/self-delete don't fight the import.
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += Tick;
            return;
        }

        if (SessionState.GetString(k_StateKey, "") == "")
        {
            // First idle pass: resolve. May reload, after which Tick runs again.
            SessionState.SetString(k_StateKey, "resolved");
            Client.Resolve();
            EditorApplication.delayCall += Tick;
            return;
        }

        // Resolved and idle again → remove the script.
        Cleanup();
    }

    static void Cleanup()
    {
        AssetDatabase.DeleteAsset(HubCleanupRules.ScriptPath);
        CleanupEmptyEditorFolder();
    }

    static void CleanupEmptyEditorFolder()
    {
        string absolutePath = HubCleanupRules.ToAbsolutePath(HubCleanupRules.EditorFolderPath);

        if (HubCleanupRules.IsEmptyFolder(absolutePath))
        {
            AssetDatabase.DeleteAsset(HubCleanupRules.EditorFolderPath);
        }
    }
}
