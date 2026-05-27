using UnityEditor;
using System.IO;


public static class BundleBuilder
{
    [MenuItem("Tools/我的第一次打包")]
    public static void BuildAllAssetBundles()
    {
        string dir = "Assets/StreamingAssets";
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        BuildPipeline.BuildAssetBundles(dir, BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows64);
        AssetDatabase.Refresh();
    }
}
