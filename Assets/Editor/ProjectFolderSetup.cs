// Assets/Editor/ProjectFolderSetup.cs
using UnityEditor;
using UnityEngine;
using System.IO;

public class ProjectFolderSetup
{
    [MenuItem("Tools/Create Default Folders")]
    static void CreateFolders()
    {
        string[] folders = {
            "Assets/Scripts/Weapons",
            "Assets/Scripts/Enemies",
            "Assets/Scripts/UI",
            "Assets/Prefabs/Weapons",
            "Assets/Prefabs/Enemies",
            "Assets/Prefabs/UI",
            "Assets/Art/Sprites",
            "Assets/Art/Materials",
            "Assets/Audio/SFX",
            "Assets/Audio/BGM",
            "Assets/Scenes"
        };

        foreach (var path in folders)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
                Debug.Log($"Created: {path}");
            }
        }

        AssetDatabase.Refresh();
        Debug.Log("✅ Default project folders created!");
    }
}
