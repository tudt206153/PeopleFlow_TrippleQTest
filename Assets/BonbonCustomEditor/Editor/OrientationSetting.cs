using UnityEditor;
using UnityEditor.DeviceSimulation;
using UnityEngine;


namespace Bonbongame.EditorConfig
{
    public class OrientationSetting
    {
        private static void Poitrait()
        {
            //Set Scene orientation to Portrait 
            Screen.orientation = ScreenOrientation.Portrait;
            Debug.Log("------------------------Poitrait-----------------------");

        }
        private static void LandscapeLeft()
        {
            //Set Scene orientation to Landscape Left 
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Debug.Log("------------------------LandscapeLeft-----------------------");
        }
        private static void LandscapeRight()
        {
            //Set Scene orientation to Landscape Right 
            Screen.orientation = ScreenOrientation.LandscapeRight;
            Debug.Log("------------------------LandscapeRight-----------------------");
        }

        public static void SetRealOrientation(bool isPortrait, bool isPortraitUpSideDown, bool isLandscapeLeft, bool isLandscapeRight)
        {
            // Set the allowed orientations
            if (isPortrait) PlayerSettings.allowedAutorotateToPortrait = isPortrait;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = isPortraitUpSideDown;
            PlayerSettings.allowedAutorotateToLandscapeLeft = isLandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeRight = isLandscapeRight;
        }
        [MenuItem("BonBonGame/ChangeSceneRotation/Poitrait #&1", false, 0)]
        private static void RealPoitrait()
        {
            //Set Scene orientation to Portrait
            SetRealOrientation(true, true, false, false);
            Poitrait();
        }

        [MenuItem("BonBonGame/ChangeSceneRotation/LandscapeLeft #&2", false, 0)]
        private static void RealLandscapeLeft()
        {
            //Set Scene orientation to Landscape Left 
            SetRealOrientation(false, false, true, false);
            LandscapeLeft();
        }
        [MenuItem("BonBonGame/ChangeSceneRotation/LandscapeRight #&3", false, 0)]
        private static void RealLandscapeRight()
        {
            //Set Scene orientation to Landscape Right 
            SetRealOrientation(false, false, false, true);
            LandscapeRight();
        }

        [MenuItem("BonBonGame/ChangeSceneRotation/Auto #&4", false, 0)]
        private static void RealAuto()
        {
            //Set Scene orientation to Auto 
            SetRealOrientation(true, true, true, true);
            Debug.Log("------------------------AutoRotation-----------------------");
        }

    }
}

