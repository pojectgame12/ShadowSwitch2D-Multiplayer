using UnityEngine.SceneManagement;

namespace ShadowHomework8
{
    internal static class Homework8Game
    {
        internal const string SaveKey = "shadow_hw8_2d_v1";
        internal const string Title = "Shadow Switch 2D";
        private const string TutorialScene = "ShadowTutorial";
        private const string EasyScene = "ShadowStage1";
        private const string MediumScene = "ShadowStage2";
        private const string HardScene = "ShadowStage3";

        internal static bool MenuAvailable()
        {
            return SceneManager.GetActiveScene().name == "MainMenu";
        }

        internal static int MissionIndex(string scene)
        {
            switch (scene)
            {
                case TutorialScene:
                    return 0;
                case EasyScene:
                    return 1;
                case MediumScene:
                    return 2;
                case HardScene:
                    return 3;
                default:
                    return -1;
            }
        }

        internal static void Resume(int mission)
        {
            switch (mission)
            {
                case 0:
                    ShadowCampaignProgress.LeaveCampaign();
                    SceneManager.LoadScene(TutorialScene);
                    break;
                case 1:
                    ShadowCampaignProgress.StartPracticeStage(ShadowGameTuning.FirstStage,
                        ShadowCampaignProgress.Difficulty.Apprentice);
                    break;
                case 2:
                    ShadowCampaignProgress.StartPracticeStage(ShadowGameTuning.ArchiveStage,
                        ShadowCampaignProgress.Difficulty.Explorer);
                    break;
                default:
                    ShadowCampaignProgress.StartPracticeStage(ShadowGameTuning.FinalStage,
                        ShadowCampaignProgress.Difficulty.Keeper);
                    break;
            }
        }
    }
}
