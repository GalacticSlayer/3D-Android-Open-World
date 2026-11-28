using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Prismatic is the exact Roughtail Stingray model with a different UV atlas.
/// Clone the game's verified Roughtail prefab and its animation controller,
/// avoiding the renamed bones in the supplied Prismatic FBX. This preserves
/// Swimming, HeldStruggle, placement, mouth anchor, and all presentation logic.
/// </summary>
[InitializeOnLoad]
public static class PrismaticRoughtailStingrayInstaller
{
    private const string Source="Assets/_Game/Reef/Source";
    private const string Archive="ArtSources/Oceanix";
    private const string Original="Assets/Resources/Fishing/RoughtailStingray.prefab";
    private const string Destination="Assets/Resources/Fishing/PrismaticRoughtailStingray.prefab";
    private const string Name="PrismaticRoughtailStingray";
    private static bool busy;

    static PrismaticRoughtailStingrayInstaller()
    {
        EditorApplication.delayCall+=AutoInstall;
        EditorApplication.playModeStateChanged+=state=>{
            if(state!=PlayModeStateChange.ExitingEditMode)return;
            try{EnsureInstalled();}
            catch(Exception ex){EditorApplication.isPlaying=false;Debug.LogException(ex);}
        };
    }

    private static string Root=>Path.GetFullPath(Path.Combine(Application.dataPath,".."));
    private static string Absolute(string relative)=>
        Path.Combine(Root,relative.Replace('/',Path.DirectorySeparatorChar));

    private static IEnumerable<string> DownloadFolders()
    {
        var folders=new List<string>();
        string home=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string profile=Environment.GetEnvironmentVariable("USERPROFILE");
        string cloud=Environment.GetEnvironmentVariable("OneDrive");
        if(!string.IsNullOrWhiteSpace(home))
        {
            folders.Add(Path.Combine(home,"Downloads"));
            folders.Add(Path.Combine(home,"OneDrive","Downloads"));
        }
        if(!string.IsNullOrWhiteSpace(profile))folders.Add(Path.Combine(profile,"Downloads"));
        if(!string.IsNullOrWhiteSpace(cloud))folders.Add(Path.Combine(cloud,"Downloads"));
        return folders.Distinct(StringComparer.OrdinalIgnoreCase).Where(Directory.Exists);
    }

    private static bool CopyIfMissing(string filename,string target)
    {
        string dest=Absolute(target);
        if(File.Exists(dest))return false;
        string from=DownloadFolders().Select(folder=>Directory.EnumerateFiles(folder)
            .FirstOrDefault(file=>string.Equals(Path.GetFileName(file),filename,
                StringComparison.OrdinalIgnoreCase))).FirstOrDefault(path=>path!=null);
        if(from==null)return false;
        Directory.CreateDirectory(Path.GetDirectoryName(dest));
        File.Copy(from,dest,false);
        Debug.Log("[PRISMATIC ROUGHTAIL] Copied "+filename+" into "+target);
        return true;
    }

    private static void ImportArt()
    {
        bool refresh=CopyIfMissing("Prismatic Roughtail Stingray Texture.png",
            Source+"/"+Name+"Texture.png");
        // Keep the supplied FBX and Blender project for future editing, but
        // do not replace the original Roughtail's working animation rig.
        CopyIfMissing("Prismatic Roughtail Stingray.fbx",Archive+"/"+Name+".fbx");
        CopyIfMissing("Prismatic Roughtail Stingray.blend",Archive+"/"+Name+".blend");
        if(refresh)AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
    }

    private static bool Ready()
    {
        GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Destination);
        if(prefab==null || prefab.GetComponent<RedSnapperPresentation>()==null)return false;
        Animator animator=prefab.GetComponentInChildren<Animator>(true);
        if(animator==null||animator.runtimeAnimatorController==null)return false;
        var clips=animator.runtimeAnimatorController.animationClips;
        if(!clips.Any(c=>c!=null&&c.name=="Swim") ||
           !clips.Any(c=>c!=null&&c.name==CaughtFishFlop.HeldStruggleStateName))return false;
        if(!prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true)
            .Any(s=>s.sharedMesh!=null&&s.sharedMesh.vertexCount>0&&
                s.sharedMesh.uv.Length==s.sharedMesh.vertexCount))return false;
        var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(Source+"/"+Name+"Atlas.asset");
        return atlas!=null && prefab.GetComponentsInChildren<Renderer>(true)
            .All(renderer=>renderer.sharedMaterials.All(m=>m!=null &&
                m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap")==atlas));
    }

    private static Texture2D CreateAtlas()
    {
        string png=Absolute(Source+"/"+Name+"Texture.png");
        if(!File.Exists(png))
            throw new FileNotFoundException("Prismatic Roughtail texture is missing in Downloads: "+
                "Prismatic Roughtail Stingray Texture.png");
        var decoded=new Texture2D(2,2,TextureFormat.RGBA32,true,false);
        try
        {
            if(!ImageConversion.LoadImage(decoded,File.ReadAllBytes(png),false))
                throw new InvalidOperationException("Could not decode Prismatic Roughtail PNG.");
            decoded.name=Name+" Authored Atlas";
            decoded.wrapMode=TextureWrapMode.Repeat;
            decoded.filterMode=FilterMode.Trilinear;
            decoded.anisoLevel=2;
            decoded.Apply(true,false);
            string path=Source+"/"+Name+"Atlas.asset";
            var saved=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if(saved==null)
            {
                AssetDatabase.CreateAsset(decoded,path);
                saved=decoded;
                decoded=null;
            }
            else EditorUtility.CopySerialized(decoded,saved);
            EditorUtility.SetDirty(saved);
            AssetDatabase.SaveAssets();
            return saved;
        }
        finally{if(decoded!=null)UnityEngine.Object.DestroyImmediate(decoded);}
    }

    public static void EnsureInstalled()
    {
        if(busy)return;
        busy=true;
        try
        {
            ImportArt();
            // The base installer produces the Roughtail swimming and
            // player-held struggling clips, plus the exact UV-skinned mesh.
            RoughtailStingrayInstaller.EnsureInstalled();
            if(!Ready())Build();
        }
        finally{busy=false;}
    }

    private static void Build()
    {
        var basePrefab=AssetDatabase.LoadAssetAtPath<GameObject>(Original);
        if(basePrefab==null)throw new InvalidOperationException("Roughtail Stingray prefab missing.");
        var atlas=CreateAtlas();
        var originalRenderer=basePrefab.GetComponentInChildren<Renderer>(true);
        if(originalRenderer==null || originalRenderer.sharedMaterial==null)
            throw new InvalidOperationException("Roughtail skin material missing.");
        string matPath=Source+"/"+Name+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if(material==null)
        {
            material=new Material(originalRenderer.sharedMaterial);
            AssetDatabase.CreateAsset(material,matPath);
        }
        else material.CopyPropertiesFromMaterial(originalRenderer.sharedMaterial);
        if(!material.HasProperty("_BaseMap"))
            throw new InvalidOperationException("Roughtail shader lacks _BaseMap.");
        material.SetTexture("_BaseMap",atlas);
        EditorUtility.SetDirty(material);

        GameObject clone=(GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
        if(clone==null)throw new InvalidOperationException("Could not duplicate Roughtail prefab.");
        try
        {
            if(PrefabUtility.IsPartOfPrefabInstance(clone))
                PrefabUtility.UnpackPrefabInstance(clone,PrefabUnpackMode.Completely,
                    InteractionMode.AutomatedAction);
            clone.name=Name;
            foreach(Renderer renderer in clone.GetComponentsInChildren<Renderer>(true))
                renderer.sharedMaterials=Enumerable.Repeat(material,
                    Mathf.Max(1,renderer.sharedMaterials.Length)).ToArray();
            var saved=PrefabUtility.SaveAsPrefabAsset(clone,Destination);
            if(saved==null)throw new InvalidOperationException("Could not save Prismatic prefab.");
        }
        finally{UnityEngine.Object.DestroyImmediate(clone);}
        AssetDatabase.SaveAssets();
        if(!Ready())throw new InvalidOperationException(
            "Prismatic Roughtail failed UV, atlas, Swim or HeldStruggle validation.");
        Debug.Log("[PRISMATIC ROUGHTAIL] Original Roughtail rig, Swim/HeldStruggle and new atlas installed.");
    }

    private static void AutoInstall()
    {
        if(EditorApplication.isCompiling||EditorApplication.isUpdating)
        {EditorApplication.delayCall+=AutoInstall;return;}
        if(EditorApplication.isPlayingOrWillChangePlaymode)return;
        try{EnsureInstalled();}
        catch(Exception ex){Debug.LogWarning("[PRISMATIC ROUGHTAIL] "+ex.Message);}
    }

    [MenuItem("Tools/Open World/Import Prismatic Roughtail From Downloads")]
    public static void ImportFromDownloads()=>EnsureInstalled();

    [MenuItem("Tools/Open World/Rebuild Prismatic Roughtail")]
    public static void Rebuild()
    {
        if(busy)return;
        busy=true;
        try
        {
            ImportArt();
            RoughtailStingrayInstaller.EnsureInstalled();
            Build();
        }
        finally{busy=false;}
    }
}

public sealed class PrismaticRoughtailStingrayBuildCheck:IPreprocessBuildWithReport
{
    public int callbackOrder=>5;
    public void OnPreprocessBuild(BuildReport report)=>
        PrismaticRoughtailStingrayInstaller.EnsureInstalled();
}
