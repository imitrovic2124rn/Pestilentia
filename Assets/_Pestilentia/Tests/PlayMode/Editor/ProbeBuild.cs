using UnityEditor;
using UnityEngine;
using System.Linq;
using Pestilentia.Editor;

namespace Pestilentia.Tests
{
    public static class ProbeBuild
    {
        public static void Run()
        {
            if(!Application.isBatchMode)throw new System.InvalidOperationException("Batch only");
            string company=PlayerSettings.companyName,product=PlayerSettings.productName,version=PlayerSettings.bundleVersion;
            try
            {
                PlayerSettings.companyName="Pestilentia QA";
                PlayerSettings.productName="PESTILENTIA";
                PlayerSettings.bundleVersion=AlphaBuild.Version;
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                    scenes=new[]{"Bootstrap","MainMenu","Procedural_World"}.Select(Foundation.PathFor).ToArray(),
                    target=BuildTarget.StandaloneWindows64,options=BuildOptions.None,
                    extraScriptingDefines=new[]{"PESTILENTIA_PLAYER_TEST"},
                    locationPathName="Builds/Probe/PESTILENTIA.exe"});
                if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)
                    throw new System.Exception("Standalone QA build failed");
            }
            finally
            {
                PlayerSettings.companyName=company;PlayerSettings.productName=product;PlayerSettings.bundleVersion=version;
            }
        }
    }
}
