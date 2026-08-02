using System;

namespace ZombieBattles.Logic.Save
{
    [Serializable]
    public sealed class SimpleSaveData
    {
        public int version = 1;
        public bool tutorialStarted;
        public string currentScene = "ProvisionalTutorial";
        public string createdUtc;
        public string updatedUtc;
    }
}
