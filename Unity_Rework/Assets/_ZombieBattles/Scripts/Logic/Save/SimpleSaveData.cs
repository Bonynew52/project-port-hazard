using System;

namespace ZombieBattles.Logic.Save
{
    [Serializable]
    public sealed class SimpleSaveData
    {
        public int version = 1;
        public bool tutorialStarted;
        public bool tutorialCompleted;
        public int questMapTutorialStep;
        public string currentScene = "ImagePreview";
        public string createdUtc;
        public string updatedUtc;
    }
}
