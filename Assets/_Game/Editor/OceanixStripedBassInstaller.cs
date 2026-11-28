using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Imports the authored Oceanix Synthetic and Neon Circuit Striped Bass models.
/// Synthetic's supplied source is a Blender file (no synthetic FBX was uploaded).
/// When Blender is installed, Unity's ModelImporter handles the .blend directly.
/// No source files, prefabs, or existing fishing species are overwritten.
/// </summary>
[InitializeOnLoad]
public static class OceanixStripedBassInstaller
{
    private const string Source="Assets/_Game/Reef/Source";
    private const string Archived="ArtSources/Oceanix";
    private const string Prefabs="Assets/Resources/Fishing";
    private static bool importing;

    static OceanixStripedBassInstaller()
    {
        EditorApplication.delayCall+=AutoInstall;
        EditorApplication.playModeStateChanged+=state=>
        {
            if(state!=PlayModeStateChange.ExitingEditMode)return;
            try { EnsureInstalled(); }
            catch(Exception ex){ EditorApplication.isPlaying=false;Debug.LogException(ex); }
        };
    }

    private static string Root=>Path.GetFullPath(Path.Combine(Application.dataPath,".."));
    private static string Abs(string relative)=>
        Path.Combine(Root,relative.Replace('/',Path.DirectorySeparatorChar));

    private static IEnumerable<string> Downloads()
    {
        string home=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string profile=Environment.GetEnvironmentVariable("USERPROFILE");
        string cloud=Environment.GetEnvironmentVariable("OneDrive");
        string documents=Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var candidates=new List<string>();
        if(!string.IsNullOrWhiteSpace(home))
        {
            candidates.Add(Path.Combine(home,"Downloads"));
            candidates.Add(Path.Combine(home,"OneDrive","Downloads"));
        }
        if(!string.IsNullOrWhiteSpace(profile))
            candidates.Add(Path.Combine(profile,"Downloads"));
        if(!string.IsNullOrWhiteSpace(cloud))
            candidates.Add(Path.Combine(cloud,"Downloads"));
        if(!string.IsNullOrWhiteSpace(documents))
        {
            string parent=Path.GetDirectoryName(documents);
            if(!string.IsNullOrWhiteSpace(parent))
                candidates.Add(Path.Combine(parent,"Downloads"));
        }
        return candidates.Distinct(StringComparer.OrdinalIgnoreCase).Where(Directory.Exists);
    }

    private static string FindSource(string name)
    {
        foreach(string folder in Downloads())
        {
            string item=Directory.EnumerateFiles(folder)
                .FirstOrDefault(path=>string.Equals(Path.GetFileName(path),name,
                    StringComparison.OrdinalIgnoreCase));
            if(item!=null)return item;
        }
        return null;
    }

    // Exact original filenames, case-insensitive for macOS/Windows parity.
    private static bool CopyMissing(string target,params string[] sourceNames)
    {
        string targetPath=Abs(target);
        if(File.Exists(targetPath))return false;
        foreach(string name in sourceNames)
        {
            string source=FindSource(name);
            if(source==null)continue;
            Directory.CreateDirectory(Path.GetDirectoryName(targetPath));
            File.Copy(source,targetPath,false);
            Debug.Log("[OCEANIX STRIPED BASS] Copied "+name+" to "+target);
            return true;
        }
        return false;
    }

    private static void CopySources()
    {
        bool changed=false;
        // An optional Synthetic Striped Bass FBX can be used if independently
        // exported in Blender. The provided .blend is the reliable fallback.
        changed|=CopyMissing(Source+"/SyntheticStripedBass.fbx",
            "Synthetic Striped Bass.fbx");
        changed|=CopyMissing(Source+"/SyntheticStripedBass.blend",
            "Synthetic Striped Bass.blend");
        changed|=CopyMissing(Source+"/SyntheticStripedBassTexture.png",
            "Synthetic Striped Bass.png");

        // Prefer the latest (1) FBX supplied, then the original export.
        changed|=CopyMissing(Source+"/NeonCircuitStripedBass.fbx",
            "Neon Circuit Striped Bass(1).fbx",
            "Neon Circuit Striped Bass.fbx");
        changed|=CopyMissing(Source+"/NeonCircuitStripedBassTexture.png",
            "Neon Circuit Stripped Bass Texture.png");
        CopyMissing(Archived+"/NeonCircuitStripedBass.blend",
            "Neon Circuit Striped Bass.blend");

        if(changed)AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
    }

    private static bool Ready(string name)
    {
        GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"/"+name+".prefab");
        if(prefab==null || prefab.GetComponent<RedSnapperPresentation>()==null)return false;
        Animator animator=prefab.GetComponentInChildren<Animator>(true);
        if(animator==null || animator.runtimeAnimatorController==null ||
            !animator.runtimeAnimatorController.animationClips.Any(c=>c!=null&&c.name=="Swim"))return false;
        if(!prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true)
            .Any(x=>x.sharedMesh!=null && x.sharedMesh.vertexCount>0 &&
                x.sharedMesh.uv.Length==x.sharedMesh.vertexCount))return false;
        foreach(Renderer renderer in prefab.GetComponentsInChildren<Renderer>(true))
            foreach(Material mat in renderer.sharedMaterials)
                if(mat==null || !mat.HasProperty("_BaseMap") ||
                   mat.GetTexture("_BaseMap")==null)return false;
        return prefab.GetComponentsInChildren<Transform>(true)
            .Any(x=>x.name=="AuthoredMouthAnchor");
    }

    private static void Install(string name)
    {
        bool isSynthetic=name=="SyntheticStripedBass";
        string ext=isSynthetic && !File.Exists(Abs(Source+"/"+name+".fbx"))?".blend":".fbx";
        string model=Source+"/"+name+ext;
        string texture=Source+"/"+name+"Texture.png";
        if(!File.Exists(Abs(model))||!File.Exists(Abs(texture)))
            throw new FileNotFoundException("Missing source model or texture for "+name+
                ". Put the supplied Striped Bass files into Downloads, then import again.");
        SeaBassImporter.InstallModel(name,Prefabs+"/"+name+".prefab",Source,
            swimTakeContains:"ArmatureAction",discardEmptyRenderers:true,
            modelFileExtension:ext);
        if(!Ready(name))throw new InvalidOperationException(
            "Invalid Striped Bass prefab: missing UVs, rig, swim, atlas or mouth anchor: "+name);
    }

    public static void EnsureInstalled()
    {
        if(importing)return;
        importing=true;
        try
        {
            CopySources();
            foreach(string name in new[]{"SyntheticStripedBass","NeonCircuitStripedBass"})
                if(!Ready(name))Install(name);
        }
        finally{importing=false;}
    }

    private static void AutoInstall()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)
        {EditorApplication.delayCall+=AutoInstall;return;}
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        try{EnsureInstalled();}
        catch(Exception error){Debug.LogWarning("[OCEANIX STRIPED BASS] "+error.Message);}
    }

    [MenuItem("Tools/Open World/Import Oceanix Striped Bass From Downloads")]
    public static void ImportFromDownloads()=>EnsureInstalled();

    [MenuItem("Tools/Open World/Rebuild Oceanix Striped Bass")]
    public static void Rebuild()
    {
        if(importing)return;
        importing=true;
        try
        {
            CopySources();
            Install("SyntheticStripedBass");
            Install("NeonCircuitStripedBass");
            Debug.Log("[OCEANIX STRIPED BASS] Animated models and supplied textures imported.");
        }
        finally{importing=false;}
    }
}
public sealed class OceanixStripedBassBuildCheck:IPreprocessBuildWithReport
{
    public int callbackOrder=>4;
    public void OnPreprocessBuild(BuildReport report)=>OceanixStripedBassInstaller.EnsureInstalled();
}
