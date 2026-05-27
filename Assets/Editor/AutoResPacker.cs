using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class AutoResPacker : MonoBehaviour
{
    [MenuItem("Tools/ResKit/一键全自动打包")]
    public static void BuildAssetBundles()
    {
        string gameResPth = "Assets/GameRes";
        if (!Directory.Exists(gameResPth))
        {
            Debug.LogError("未找到核心资源文件夹，请先创建");
            return;
        }
        Debug.Log("开始全自动扫描文件夹并标记AssetBundle...");
        SetFolderBundleLabel(Path.Combine(gameResPth,"Heros"),"hero_");
        SetFolderBundleLabel(Path.Combine(gameResPth,"Textures"),"textures_");
        string outputDir = Application.streamingAssetsPath;
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }
        Debug.Log("正在编译二进制 AssetBundle...");
        BuildPipeline.BuildAssetBundles(outputDir, BuildAssetBundleOptions.None, BuildTarget.StandaloneWindows64);
        AssetDatabase.Refresh();
        Debug.Log("🎉 全自动打包完成！请查看 StreamingAssets 文件夹。");
    }

    /// <summary>
    /// 遍历子文件夹，将其内部所有文件绑入该文件夹同名的AB包中
    /// </summary>
    /// <param name="rootPath"></param>
    /// <param name="prefix"></param>
    private static void SetFolderBundleLabel(string rootPath, string prefix)
    {
        if(!Directory.Exists(rootPath))
            return;
        string[] subDirs = Directory.GetDirectories(rootPath);
        foreach (var dir in subDirs)
        {
            string folderName = Path.GetFileName(dir).ToLower();
            //命名方式  prefix+文件夹名字.bundle
            string bundleName = $"{prefix}{folderName}.bundle";
            //获取到该目录下的所有文件夹
            string[] allFires = Directory.GetFiles(dir,"*.*",SearchOption.AllDirectories);
            foreach (var file in allFires)
            {
                if(file.EndsWith(".meta"))
                    continue;
                AssetImporter importer = AssetImporter.GetAtPath(file);
                if (importer != null)
                {
                    importer.assetBundleName = bundleName;
                }
            }
        }
    }
}
