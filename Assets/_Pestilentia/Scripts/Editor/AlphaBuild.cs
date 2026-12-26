using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Pestilentia.Editor
{
    public static class AlphaBuild
    {
        public const string Version="0.2.0-alpha";

        [MenuItem("Pestilentia/Alpha/Windows player")]
        public static void Player()=>Build(false);

        [MenuItem("Pestilentia/Alpha/Windows development")]
        public static void Development()=>Build(true);

        public static void Both(){Player();Development();}

        private static void Build(bool development)
        {
            CampaignSetup.Validate();
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64))
                throw new NotSupportedException("Install Windows Build Support");
            var scenes=development?EditorBuildSettings.scenes.Where(x=>x.enabled).Select(x=>x.path).ToArray():
                new[]{"Bootstrap","MainMenu","Procedural_World"}.Select(Foundation.PathFor).ToArray();
            if(scenes[0]!=Foundation.PathFor("Bootstrap"))throw new InvalidOperationException("Bootstrap must be first");
            string company=PlayerSettings.companyName,product=PlayerSettings.productName,version=PlayerSettings.bundleVersion;
            try
            {
                PlayerSettings.companyName="Pestilentia Project";
                PlayerSettings.productName="PESTILENTIA";
                PlayerSettings.bundleVersion=Version;
                string folder=Path.Combine("Builds","Phase14",development?"Development":"Player");
                Directory.CreateDirectory(folder);
                var report=BuildPipeline.BuildPlayer(scenes,Path.Combine(folder,"PESTILENTIA.exe"),
                    BuildTarget.StandaloneWindows64,development?BuildOptions.Development:BuildOptions.None);
                if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Alpha build failed");
                Debug.Log($"ALPHA {folder} {Version} scenes {scenes.Length} bytes {report.summary.totalSize} warnings {report.summary.totalWarnings} errors {report.summary.totalErrors}");
            }
            finally
            {
                PlayerSettings.companyName=company;PlayerSettings.productName=product;PlayerSettings.bundleVersion=version;
            }
        }
    }
}
