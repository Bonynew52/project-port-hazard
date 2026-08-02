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
            return File.Exists(SavePath);
        }

        public static SimpleSaveData Load()
        {
            if (!HasSave())
            {
                return null;
            }

            var json = File.ReadAllText(SavePath);
            return JsonUtility.FromJson<SimpleSaveData>(json);
        }

        public static SimpleSaveData StartNewGame()
        {
            var now = DateTime.UtcNow.ToString("O");
            var data = new SimpleSaveData
            {
                tutorialStarted = true,
                currentScene = "ProvisionalTutorial",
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
    }
}
