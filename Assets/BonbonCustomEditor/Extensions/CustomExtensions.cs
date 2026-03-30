using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Bonbongame.Extensions
{
    public static class CustomExtensions
    {
        #region OtherExtensions
        /// <summary>
        /// Delays the activation or deactivation of a GameObject.
        /// </summary>
        /// <param name="gameObject">The GameObject to set active or inactive.</param>
        /// <param name="active">The active state to set.</param>
        /// <param name="delay">The delay in seconds before applying the active state.</param>
        /// <param name="caller">The MonoBehaviour instance to run the coroutine. Defaults to the calling script's MonoBehaviour.</param>
        public static void SetActiveDelayed(this GameObject gameObject, bool active, float delay, MonoBehaviour caller)
        {
            if (caller == null)
            {
                Debug.LogError("SetActiveDelayed requires a MonoBehaviour to start the coroutine. Pass the caller explicitly.");
                return;
            }

            caller.StartCoroutine(SetActiveAfterDelayCoroutine(gameObject, active, delay));
        }

        /// <summary>
        /// Coroutine that sets the GameObject active or inactive after a delay.
        /// </summary>
        private static IEnumerator SetActiveAfterDelayCoroutine(GameObject gameObject, bool active, float delay)
        {
            yield return new WaitForSeconds(delay);
            gameObject.SetActive(active);
        }

        public static void Instantiate<T>(T original, Vector3 position, Quaternion rotation, float delay, MonoBehaviour caller) where T : Object
        {
            if (caller != null)
            {
                caller.StartCoroutine(InstantiateDelay(original, position, rotation, delay));
            }

        }

        /// <summary>
        /// Instantiates Object with a delay.
        /// </summary>
        private static IEnumerator InstantiateDelay<T>(T original, Vector3 position, Quaternion rotation, float delay) where T : Object
        {
            yield return new WaitForSeconds(delay);
            Object.Instantiate(original, position, rotation);
        }

        public static Coroutine slowMotionCoroutine = null;
        /// <summary>
        /// Activate SlowMotion.
        /// </summary>
        /// <param name="monoBehaviour">The MonoBehaviour to set active.</param>
        /// <param name="slowMotionDuration">SlowMotion Duration.</param>
        /// <param name="slowMotionScale"> Target time scale for slow-motion.</param>
        /// <param name="returnSpeed">Transition speed to return to normal time.</param>
        public static void ActivateSlowMotion(this MonoBehaviour monoBehaviour, float slowMotionDuration = 2f, float slowMotionScale = 0.1f, float returnSpeed = 1f)
        {
            if (monoBehaviour != null)
            {
                if (slowMotionCoroutine != null)
                {
                    monoBehaviour.StopCoroutine(slowMotionCoroutine);
                }
                slowMotionCoroutine = monoBehaviour.StartCoroutine(ActivateSlowMotionDelay(slowMotionDuration, slowMotionScale, returnSpeed));
            }

        }
        /// <summary>
        /// Coroutine that Activate SlowMotion.
        /// </summary>
        public static IEnumerator ActivateSlowMotionDelay(float slowMotionDuration = 2f, float slowMotionScale = 0.1f, float returnSpeed = 1f)
        {

            // Set time scale to slow-motion value
            Time.timeScale = slowMotionScale;

            // Adjust fixed delta time to maintain smooth physics
            Time.fixedDeltaTime = 0.02f * Time.timeScale;

            // Wait for the slow-motion duration
            yield return new WaitForSecondsRealtime(slowMotionDuration);

            // Gradually return to normal time
            while (Time.timeScale < 1f)
            {
                Time.timeScale += Time.unscaledDeltaTime * returnSpeed;
                Time.fixedDeltaTime = 0.02f * Time.timeScale; // Update physics step
                yield return null;
            }

            // Ensure time scale returns exactly to 1
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;
        }

        /// <summary>
        /// Destroys a GameObject after a specified delay using unscaled time.      
        /// </summary>
        /// <param name="gameObject">The GameObject to destroy.</param>
        /// <param name="delay">The delay in seconds before destroying the GameObject.</param>
        /// <param name="caller">The MonoBehaviour instance to run the coroutine.</param>
        public static void DestroyDelayedUnscaled(this GameObject gameObject, float delay = 0, MonoBehaviour caller = null)
        {
            if (caller == null)
            {
                Debug.LogError("DestroyDelayedUnscaled requires a MonoBehaviour to start the coroutine. Pass the caller explicitly.");
                return;
            }

            caller.StartCoroutine(DestroyAfterDelayUnscaledCoroutine(gameObject, delay));
        }

        /// <summary>
        /// Coroutine that destroys a GameObject after a delay using unscaled time.
        /// </summary>
        private static IEnumerator DestroyAfterDelayUnscaledCoroutine(GameObject gameObject, float delay = 0)
        {
            yield return new WaitForSecondsRealtime(delay);
            if (gameObject != null)
            {
                Object.Destroy(gameObject);
            }
        }

        /// <summary>
        /// Destroys a Component after a specified delay using unscaled time.      
        /// </summary>
        /// <param name="component">The Component to destroy.</param>
        /// <param name="delay">The delay in seconds before destroying the Component.</param>
        /// <param name="caller">The MonoBehaviour instance to run the coroutine.</param>
        public static void DestroyDelayedUnscaled(this Component component, float delay = 0, MonoBehaviour caller = null)
        {
            if (caller == null)
            {
                Debug.LogError("DestroyDelayedUnscaled requires a MonoBehaviour to start the coroutine. Pass the caller explicitly.");
                return;
            }

            caller.StartCoroutine(DestroyComponentAfterDelayUnscaledCoroutine(component, delay));
        }

        /// <summary>
        /// Coroutine that destroys a Component after a delay using unscaled time.
        /// </summary>
        private static IEnumerator DestroyComponentAfterDelayUnscaledCoroutine(Component component, float delay = 0)
        {
            yield return new WaitForSecondsRealtime(delay);
            if (component != null)
            {
                Object.Destroy(component);
            }
        }

        /// <summary>
        /// Chuyển đổi số từ 1-9 thành định dạng 01-09
        /// </summary>
        /// <param name="number">Số cần chuyển đổi (1-9)</param>
        /// <returns>Chuỗi định dạng với số 0 ở đầu (01-09)</returns>
        public static string FormatToTwoDigits(int number)
        {
            if (number >= 1 && number <= 9)
            {
                return number.ToString("D2"); // "D2" định dạng số thành 2 chữ số, thêm 0 ở đầu nếu cần
            }
            else
            {
                return number.ToString(); // Trả về số gốc nếu không trong khoảng 1-9
            }
        }

        /// <summary>
        /// Extension method cho int để chuyển đổi số từ 1-9 thành định dạng 01-09
        /// </summary>
        /// <param name="number">Số cần chuyển đổi</param>
        /// <returns>Chuỗi định dạng với số 0 ở đầu nếu là số từ 1-9</returns>
        public static string ToTwoDigitFormat(this int number)
        {
            return FormatToTwoDigits(number);
        }


        #endregion
    }
}
