using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

public class XcodeBuild
{
    [PostProcessBuild]
    public static void SetXcodePlist(
        BuildTarget buildTarget,
        string pathToBuiltProject
    )
    {
        if (buildTarget != BuildTarget.iOS) return;

        var plistPath = pathToBuiltProject + "/Info.plist";
        var plist = new PlistDocument();
        plist.ReadFromString(File.ReadAllText(plistPath));

        var rootDict = plist.root;
        
        // add CFBundleLocalizations
        rootDict.SetString("CFBundleLocalizations", "ja");

        // add Development localization
        rootDict.SetString( "CFBundleDevelopmentRegion", "ja_JP" );

        // add key-value list
        rootDict
            .SetString("NSUserTrackingUsageDescription",
            "許可するとあなたに最適化された広告が表示されるようになり、それ以外の目的では使用されません。");
        rootDict.SetBoolean("ITSAppUsesNonExemptEncryption", false);

        File.WriteAllText(plistPath, plist.WriteToString());
    }
}

///////////////////////////////////////////////////////////////////////////////////
/////////// Disabling Bitcode and Always Embed Swift Standard Libraries ///////////
///////////////////////////////////////////////////////////////////////////////////
// 参考にさせて頂いたURL：https://amagamina.jp/blog/cloud-build-ios-bitcode/
// 参考にさせて頂いたURL：https://support.unity.com/hc/en-us/articles/207942813-How-can-I-disable-Bitcode-support-
public static class DisableBitCodeBuildProcessor
{
	[PostProcessBuild]
	private static void OnPostProcessBuild(BuildTarget buildTarget, string path)
	{
		if (buildTarget != BuildTarget.iOS) return;
		
		var projectPath = PBXProject.GetPBXProjectPath(path);
		var content = File.ReadAllText(@projectPath);
		content = content.Replace("ENABLE_BITCODE = YES", "ENABLE_BITCODE = NO");
		File.WriteAllText(projectPath, content);
	}
}

class InfoSettings: IPostprocessBuildWithReport
{
    public int callbackOrder { get { return 0; } }
    public void OnPostprocessBuild(BuildReport report)
    {
        if (report.summary.platform == BuildTarget.iOS)
        {
            string projectPath = report.summary.outputPath + "/Unity-iPhone.xcodeproj/project.pbxproj";

            PBXProject pbxProject = new PBXProject();
            pbxProject.ReadFromFile(projectPath);

            //Main
            string target = pbxProject.GetUnityMainTargetGuid();
            pbxProject.SetBuildProperty(target, "ENABLE_BITCODE", "NO");
            pbxProject.SetBuildProperty(target, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");

            //Unity Tests
            target = pbxProject.TargetGuidByName(PBXProject.GetUnityTestTargetName());
            pbxProject.SetBuildProperty(target, "ENABLE_BITCODE", "NO");
            pbxProject.SetBuildProperty(target, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");

            //Unity Framework
            target = pbxProject.GetUnityFrameworkTargetGuid();
            pbxProject.SetBuildProperty(target, "ENABLE_BITCODE", "NO");
            pbxProject.SetBuildProperty(target, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");

            pbxProject.WriteToFile(projectPath);
        }
    }
}