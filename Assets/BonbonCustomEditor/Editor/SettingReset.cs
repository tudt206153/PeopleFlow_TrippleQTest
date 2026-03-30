#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Bonbongame.EditorConfig
{
    [InitializeOnLoad]
    public static class SettingReset
    {
        static SettingReset()
        {
            // Subscribe to the play mode state change event
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            // Detect when exiting Play mode
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                ResetPhysics2DSettings();
                ResetTimeSettings();
                AssetDatabase.SaveAssets();
                Debug.Log("---------------Settings reset---------------");
            }
        }

        private static void ResetPhysics2DSettings()
        {
            // Reset Physics2D settings to default values
            Physics2D.gravity = new Vector2(0, -9.81f);
            Physics.gravity = new Vector3(0, -9.81f, 0);
            Physics2D.velocityIterations = 8;
            Physics2D.positionIterations = 3;
            Physics2D.bounceThreshold = 1;
            Physics2D.maxLinearCorrection = 0.2f;
            Physics2D.maxAngularCorrection = 8;
            Physics2D.maxTranslationSpeed = 100;
            Physics2D.maxRotationSpeed = 360;
            Physics2D.defaultContactOffset = 0.01f;
            Physics2D.baumgarteScale = 0.2f;
            Physics2D.baumgarteTOIScale = 0.75f;
            Physics2D.linearSleepTolerance = 0.01f;
            Physics2D.angularSleepTolerance = 2;
            Physics2D.simulationMode = SimulationMode2D.FixedUpdate;
            Physics2D.queriesHitTriggers= true;
            Physics2D.queriesStartInColliders = true;
            Physics2D.callbacksOnDisable = true;
            Physics2D.reuseCollisionCallbacks = true;
            Physics2D.autoSyncTransforms = false;
            for (int i = 0; i < 32; i++)
            {
                for (int j = 0; j < 32; j++)
                {
                    // Set all layer collision rules to false (enable collisions)
                    Physics2D.IgnoreLayerCollision(i, j, false);
                }
            }
            Debug.Log("Physics2D settings reset.");
        }

        private static void ResetTimeSettings()
        {
            // Reset Time settings to default values
            Time.timeScale = 1.0f;
            Time.fixedDeltaTime = 0.02f;
            Time.maximumDeltaTime = 0.33333334f;
            Time.maximumParticleDeltaTime = 0.03f;
            Debug.Log("Time settings reset.");
        }
    }
}
#endif
