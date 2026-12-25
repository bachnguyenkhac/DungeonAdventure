using System;
using System.IO;
using DungeonAdventure.Core;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DungeonAdventure.EditorTools
{
    /// <summary>
    /// Dựng lại toàn bộ nội dung game từ hình, âm thanh và bản đồ.
    /// Lưu ý: dữ liệu, Prefab và Scene do công cụ tạo sẽ được ghi lại theo giá trị trong code.
    /// </summary>
    internal static class ContentBuilder
    {
        private static string report;

        [MenuItem("Dungeon Adventure/Rebuild all content")]
        private static void RebuildAll()
        {
            Run("build-content", () =>
            {
                Step("Layers", GameLayers.Configure);
                Step("Font", FontBuilder.Build);
                Step("Animations", AnimationBuilder.BuildAll);
                Step("Data", DataBuilder.BuildAll);
                Step("Prefabs", PrefabBuilder.BuildAll);
                Step("UI", UiBuilder.BuildGameUi);
                Step("Scenes", SceneBuilder.BuildAll);
                Step("Player settings", ConfigurePlayer);
            });
        }

        /// <summary>Dựng lại phần thường chỉnh nhất, không đụng tới các màn hầm ngục và prefab quái.</summary>
        [MenuItem("Dungeon Adventure/Rebuild player, HUD and main menu")]
        private static void RebuildPlayerAndUi()
        {
            Run("build-player", () =>
            {
                Step("Layers", GameLayers.Configure);
                Step("Data", DataBuilder.BuildAll);
                Step("Player", PrefabBuilder.BuildPlayerParts);
                Step("UI", UiBuilder.BuildGameUi);
                Step("Main menu", SceneBuilder.BuildMainMenuScene);
            });
        }

        /// <summary>Dựng lại Boss và cả ba tầng sau khi chỉnh độ khó hoặc đồ trong rương.</summary>
        [MenuItem("Dungeon Adventure/Rebuild boss and floors")]
        private static void RebuildBossAndFloors()
        {
            Run("build-floors", () =>
            {
                Step("Data", DataBuilder.BuildAll);
                Step("Boss", PrefabBuilder.BuildBoss);
                Step("Scenes", () => SceneBuilder.BuildDungeons(SceneNames.Dungeon01, SceneNames.Dungeon02, SceneNames.DungeonBoss));
            });
        }

        private static void Run(string reportName, Action steps)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            report = reportName;
            EditorReport.Begin(report);
            try
            {
                steps();
                AssetDatabase.SaveAssets();
                EditorSceneManager.OpenScene(SceneBuilder.ScenePath("Bootstrap"));
                EditorReport.Line(report, "OK");
                Debug.Log("Đã dựng xong nội dung game.");
            }
            catch (Exception exception)
            {
                EditorReport.Line(report, "FAILED: " + exception);
                Debug.LogException(exception);
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            }
        }

        private static void Step(string name, Action action)
        {
            action();
            AssetDatabase.SaveAssets();
            EditorReport.Line(report, name);
        }

        private static void ConfigurePlayer()
        {
            const string applicationId = "com.bachnguyenkhac.dungeonadventure";
            PlayerSettings.companyName = "bachnguyenkhac";
            PlayerSettings.productName = "Dungeon Adventure";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, applicationId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, applicationId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>(ProjectAssets.Root + "Art/UI/AppIcon.png");
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        }
    }
}
