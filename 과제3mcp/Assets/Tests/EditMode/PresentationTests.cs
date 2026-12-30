using System;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace RebornBoss.Tests
{
    public sealed class PresentationTests
    {
        [Test]
        public void PrefabReferencesTheCompleteRuntimeCatalog()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Game.prefab");
            var game = new SerializedObject(prefab.GetComponent<Game>());
            Assert.IsNotNull(game.FindProperty("viewport").objectReferenceValue);
            var media = game.FindProperty("media");
            Assert.IsNotNull(media.FindPropertyRelative("heading").objectReferenceValue);
            Assert.IsNotNull(media.FindPropertyRelative("body").objectReferenceValue);
            CheckArray(media.FindPropertyRelative("images"), Enum.GetNames(typeof(Art)));
            CheckArray(media.FindPropertyRelative("sounds"), Enum.GetNames(typeof(Sound)));
        }

        private static void CheckArray(SerializedProperty property, string[] names)
        {
            Assert.AreEqual(names.Length, property.arraySize);
            for (int i = 0; i < property.arraySize; i++)
            {
                Assert.IsNotNull(property.GetArrayElementAtIndex(i).objectReferenceValue, names[i]);
            }
        }

        [Test]
        public void PooledLayersAlwaysHaveACanvasRenderer()
        {
            var node = new GameObject("Layer check", typeof(RectTransform), typeof(ArtLayer));
            try
            {
                Assert.IsNotNull(node.GetComponent<CanvasRenderer>());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(node);
            }
        }

        [Test]
        public void AllStageDialogueHasASpeakerAndTwoLines()
        {
            int total = 0;
            for (int stage = 1; stage <= 3; stage++)
            {
                foreach (var phase in new[] { StagePhase.Intro, StagePhase.BossIntro, StagePhase.ClearDialogue, StagePhase.Ending })
                {
                    if (phase == StagePhase.Ending && stage != 3)
                    {
                        continue;
                    }
                    var lines = Dialogue.Lines(phase, stage);
                    Assert.AreEqual(phase == StagePhase.BossIntro ? 14 : phase == StagePhase.ClearDialogue ? 6 : 8, lines.Length);
                    foreach (var line in lines)
                    {
                        Assert.IsNotEmpty(line.Name);
                        Assert.IsNotEmpty(line.First);
                        Assert.IsNotEmpty(line.Second);
                        total++;
                    }
                }
            }
            Assert.AreEqual(92, total);
        }
    }
}
