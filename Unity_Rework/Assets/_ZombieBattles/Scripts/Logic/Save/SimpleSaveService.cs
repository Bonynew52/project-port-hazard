using System;
using System.IO;
using UnityEngine;

namespace ZombieBattles.Logic.Save
{
    public static class SimpleSaveService
    {
        private const string SaveFileName = "project_port_hazard_save.json";

        public static string SavePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        public static bool HasSave()
        {
            return ReadSaveFile() != null;
        }

        public static SimpleSaveData Load()
        {
            var data = ReadSaveFile();
            if (data == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(data.currentScene)
                || data.currentScene == "ProvisionalTutorial"
                || data.currentScene == "Main"
                || data.currentScene == "QuestMap")
            {
                data.currentScene = "ImagePreview";
                data.tutorialCompleted = true;
                Save(data);
            }

            return data;
        }

        public static void DeleteSave()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }

        public static SimpleSaveData StartNewGame()
        {
            var now = DateTime.UtcNow.ToString("O");
            var data = new SimpleSaveData
            {
                tutorialStarted = true,
                tutorialCompleted = false,
                questMapTutorialStep = 0,
                currentScene = "ImagePreview",
                createdUtc = now,
                updatedUtc = now
            };

            Save(data);
            return data;
        }

        public static void Save(SimpleSaveData data)
        {
            data.updatedUtc = DateTime.UtcNow.ToString("O");
            var directory = Path.GetDirectoryName(SavePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
        }

        private static SimpleSaveData ReadSaveFile()
        {
            if (!File.Exists(SavePath))
            {
                return null;
            }

            try
            {
                var json = File.ReadAllText(SavePath);
                var data = JsonUtility.FromJson<SimpleSaveData>(json);
                if (data == null || data.version <= 0)
                {
                    return null;
                }

                return data;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not read local save file. It will be ignored. " + exception.Message);
                return null;
            }
        }
    }
}
