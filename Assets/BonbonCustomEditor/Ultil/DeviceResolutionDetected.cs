using UnityEngine;
namespace Bonbongame.Ultils
{
    public static class DeviceResolutionDetected
    {
        public static bool IsTabletResolution(this Camera camera)
        {
            float aspect = camera.aspect;
            if (Screen.width > Screen.height)
            {
                return aspect is >= 1.2f and <= 1.45f;
            }
            else if (Screen.width < Screen.height)
            {
                return aspect is >= 0.68f and <= 0.75f;
            }

            return false;
        }

        public static bool IsMobileResolution(this Camera camera)
        {
            float aspect = camera.aspect;
            if (Screen.width > Screen.height)
            {
                return aspect is >= 1.6f and <= 1.8f;
            }
            else if (Screen.width < Screen.height)
            {
                return aspect is >= 0.45f and <= 0.6f;
            }

            return false;
        }

        public static bool IPhoneX(this Camera camera)
        {
            float aspect = camera.aspect;
            if (Screen.width > Screen.height)
            {
                return aspect is >= 1.6f and <= 1.8f;
            }
            else if (Screen.width < Screen.height)
            {
                return aspect is >= 1.9f and <= 2.1f;
            }

            return false;
        }

        public static bool SSTabA7(this Camera camera)
        {
            float aspect = camera.aspect;
            if (Screen.width > Screen.height)
            {
                return aspect is >= 1.6f and <= 1.7f;
            }
            else if (Screen.width < Screen.height)
            {
                return aspect is 0.6f;
            }
            return false;
        }
    }
}
