using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Bonbongame.Extensions;
using UnityEngine.UI;

namespace Bonbongame.AllIn1ShaderExtension
{
    public class AllIn1MaterialAnimation : MonoBehaviour
    {
        public bool runAtStart = false;
        public Material defaultTargetMaterial;
        public Material targetMaterial;

        public bool unscaledTime = true;
        public void SetKeyword(string keyword, bool state = false)
        {
            if (targetMaterial == null) return;
            if (!state) targetMaterial.DisableKeyword(keyword);
            else targetMaterial.EnableKeyword(keyword);
        }
        // Start is called before the first frame update
        void Start()
        {
            if (targetMaterial == null)
            {
                if (GetComponent<Renderer>() != null)
                    targetMaterial = GetComponent<Renderer>().material;
                else if (GetComponent<Image>() != null)
                    targetMaterial = GetComponent<Image>().material;
            }
            if (targetMaterial != null && !targetMaterial.shader.name.Contains("AllIn1SpriteShader")) return;
            if (runAtStart)
            {
                if (useFadeBurn) FadeBurn();
                if (useShine) Shine();
            }
        }

        // Update is called once per frame
        void Update()
        {
        }
        #region Fade Burn
        public bool useFadeBurn = false;
        public float fadeBurnStartValue = 0f;
        public float fadeBurnEndValue = 1f;
        public float fadeBurnSpeed = 1f;
        public float fadeBurnDelay = 0f;
        public bool fadeBurnLoop = false;
        public int fadeBurnLoopTimes = -1;
        public float fadeBurnDelayBetweenLoops = 0f; // Delay giữa mỗi lần loop
        public LoopType fadeBurnLoopType = LoopType.Yoyo;
        public Ease fadeBurnEase = Ease.Linear;

        private Coroutine fadeBurnCoroutine;
        public void ResetFadeBurn()
        {
            fadeBurnStartValue = 0f;
            targetMaterial.SetFloat("_FadeAmount", fadeBurnStartValue);
            fadeBurnEndValue = 1f;
            fadeBurnSpeed = 1f;
            fadeBurnDelay = 0f;
            fadeBurnLoop = false;
            fadeBurnLoopTimes = -1;
            fadeBurnDelayBetweenLoops = 0f;
            fadeBurnLoopType = LoopType.Yoyo;
            fadeBurnEase = Ease.Linear;
        }

        public void FadeBurn()
        {
            if (targetMaterial == null) targetMaterial = GetComponent<Renderer>().material;
            if (targetMaterial == null || !targetMaterial.shader.name.Contains("AllIn1SpriteShader")) return;

            if (fadeBurnCoroutine != null)
            {
                StopCoroutine(fadeBurnCoroutine);
            }

            if (fadeBurnLoop && fadeBurnDelayBetweenLoops > 0)
            {
                fadeBurnCoroutine = StartCoroutine(FadeBurnWithDelayCoroutine());
            }
            else
            {
                // Nếu không có delay giữa loop hoặc không loop, dùng cách cũ
                targetMaterial.SetFloat("_FadeAmount", fadeBurnStartValue);
                DOTweenExtensions.Extensions_DOValue(fadeBurnStartValue, (value) =>
                {
                    fadeBurnStartValue = value;
                    targetMaterial.SetFloat("_FadeAmount", fadeBurnStartValue);
                }, fadeBurnEndValue, fadeBurnSpeed).SetDelay(fadeBurnDelay)
                .SetLoops(fadeBurnLoop ? fadeBurnLoopTimes : 0, fadeBurnLoopType)
                .SetEase(fadeBurnEase).SetUpdate(unscaledTime);
            }
        }

        private IEnumerator FadeBurnWithDelayCoroutine()
        {
            int currentLoop = 0;
            int totalLoops = fadeBurnLoopTimes == -1 ? int.MaxValue : fadeBurnLoopTimes;

            // Delay ban đầu
            if (fadeBurnDelay > 0)
            {
                if (unscaledTime)
                    yield return new WaitForSecondsRealtime(fadeBurnDelay);
                else
                    yield return new WaitForSeconds(fadeBurnDelay);
            }

            while (currentLoop < totalLoops)
            {
                targetMaterial.SetFloat("_FadeAmount", fadeBurnStartValue);

                // Tạo tween cho một lần fade burn
                var tween = DOTweenExtensions.Extensions_DOValue(fadeBurnStartValue, (value) =>
                {
                    targetMaterial.SetFloat("_FadeAmount", value);
                }, fadeBurnEndValue, fadeBurnSpeed).SetEase(fadeBurnEase).SetUpdate(unscaledTime);

                // Chờ tween hoàn thành
                yield return tween.WaitForCompletion();

                // Nếu loopType là Yoyo, thực hiện tween ngược lại
                if (fadeBurnLoopType == LoopType.Yoyo)
                {
                    var reverseTween = DOTweenExtensions.Extensions_DOValue(fadeBurnEndValue, (value) =>
                    {
                        targetMaterial.SetFloat("_FadeAmount", value);
                    }, fadeBurnStartValue, fadeBurnSpeed).SetEase(fadeBurnEase).SetUpdate(unscaledTime);

                    yield return reverseTween.WaitForCompletion();
                }

                currentLoop++;

                // Delay giữa các lần loop (trừ lần cuối)
                if (currentLoop < totalLoops && fadeBurnDelayBetweenLoops > 0)
                {
                    if (unscaledTime)
                        yield return new WaitForSecondsRealtime(fadeBurnDelayBetweenLoops);
                    else
                        yield return new WaitForSeconds(fadeBurnDelayBetweenLoops);
                }
            }
        }
        #endregion

        #region Shine
        public bool useShine = false;
        public float shineStartValue = 0f;
        public float shineEndValue = 1f;
        public float shineSpeed = 1f;
        public float shineDelay = 0f;
        public bool shineLoop = false;
        public int shineLoopTimes = -1;
        public float shineDelayBetweenLoops = 0f; // Delay giữa mỗi lần loop
        public LoopType shineLoopType = LoopType.Yoyo;
        public Ease shineEase = Ease.Linear;

        private Coroutine shineCoroutine;

        public void ResetShine()
        {
            shineStartValue = 0f;
            targetMaterial.SetFloat("_ShineLocation", shineStartValue);
            shineEndValue = 1f;
            shineSpeed = 1f;
            shineDelay = 0f;
            shineLoop = false;
            shineLoopTimes = -1;
            shineDelayBetweenLoops = 0f;
            shineLoopType = LoopType.Yoyo;
            shineEase = Ease.Linear;
        }
        public void Shine()
        {
            if (targetMaterial == null) targetMaterial = GetComponent<Renderer>().material;
            if (targetMaterial == null || !targetMaterial.shader.name.Contains("AllIn1SpriteShader")) return;

            if (shineCoroutine != null)
            {
                StopCoroutine(shineCoroutine);
            }
            Debug.Log("Starting Shine Animation");
            if (shineLoop && shineDelayBetweenLoops > 0)
            {
                shineCoroutine = StartCoroutine(ShineWithDelayCoroutine());
            }
            else
            {
                // Nếu không có delay giữa loop hoặc không loop, dùng cách cũ
                targetMaterial.SetFloat("_ShineLocation", shineStartValue);
                DOTweenExtensions.Extensions_DOValue(shineStartValue, (value) =>
                {
                    shineStartValue = value;
                    targetMaterial.SetFloat("_ShineLocation", shineStartValue);
                }, shineEndValue, shineSpeed).SetDelay(shineDelay)
                .SetLoops(shineLoop ? shineLoopTimes : 0, shineLoopType)
                .SetEase(shineEase).SetUpdate(unscaledTime);
            }
        }

        private IEnumerator ShineWithDelayCoroutine()
        {
            int currentLoop = 0;
            int totalLoops = shineLoopTimes == -1 ? int.MaxValue : shineLoopTimes;

            // Delay ban đầu
            if (shineDelay > 0)
            {
                if (unscaledTime)
                    yield return new WaitForSecondsRealtime(shineDelay);
                else
                    yield return new WaitForSeconds(shineDelay);
            }

            while (currentLoop < totalLoops)
            {
                targetMaterial.SetFloat("_ShineLocation", shineStartValue);

                // Tạo tween cho một lần shine
                var tween = DOTweenExtensions.Extensions_DOValue(shineStartValue, (value) =>
                {
                    targetMaterial.SetFloat("_ShineLocation", value);
                }, shineEndValue, shineSpeed).SetEase(shineEase).SetUpdate(unscaledTime);

                // Chờ tween hoàn thành
                yield return tween.WaitForCompletion();

                // Nếu loopType là Yoyo, thực hiện tween ngược lại
                if (shineLoopType == LoopType.Yoyo)
                {
                    var reverseTween = DOTweenExtensions.Extensions_DOValue(shineEndValue, (value) =>
                    {
                        targetMaterial.SetFloat("_ShineLocation", value);
                    }, shineStartValue, shineSpeed).SetEase(shineEase).SetUpdate(unscaledTime);

                    yield return reverseTween.WaitForCompletion();
                }

                currentLoop++;

                // Delay giữa các lần loop (trừ lần cuối)
                if (currentLoop < totalLoops && shineDelayBetweenLoops > 0)
                {
                    if (unscaledTime)
                        yield return new WaitForSecondsRealtime(shineDelayBetweenLoops);
                    else
                        yield return new WaitForSeconds(shineDelayBetweenLoops);
                }
            }
        }
        #endregion

        #region Outline Animation
        // Outline section can be added here in the future
        public bool useOutlineAnimation = false;
        [Range(-50f, 50f)]
        public float speedX = 0f;
        [Range(-50f, 50f)]
        public float speedY = 0f;


        public void ResetOutlineAnimation()
        {
            speedX = 0f;
            targetMaterial.SetFloat("_OutlineTexXSpeed", speedX);
            speedY = 0f;
            targetMaterial.SetFloat("_OutlineTexYSpeed", speedY);
        }

        public void OutlineAnimation()
        {
            targetMaterial.SetFloat("_OutlineTexXSpeed", speedX);
            targetMaterial.SetFloat("_OutlineTexYSpeed", speedY);
        }
        #endregion

    }
}
