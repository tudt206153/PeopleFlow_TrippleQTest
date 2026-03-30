using DG.Tweening;
// using Spine.Unity;
// using Spine;
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Bonbongame.Extensions
{
    public static class DOTweenExtensions
    {

        #region SpriteRendererExtensions
        public static Tweener Extensions_DOSize(this SpriteRenderer target, Vector2 endSize, float duration)
        {
            // Use DOTween.To to animate the size property
            return DOTween.To(() => target.size, x => target.size = x, endSize, duration).SetTarget(target);
        }
        public static Tweener Extensions_DOSizeX(this SpriteRenderer target, float endSize, float duration)
        {
            // Use DOTween.To to animate the size property
            return DOTween.To(() => target.size, x => target.size = x, new Vector2(endSize, target.size.y), duration).SetTarget(target);
        }
        public static Tweener Extensions_DOSizeY(this SpriteRenderer target, float endSize, float duration)
        {
            // Use DOTween.To to animate the size property
            return DOTween.To(() => target.size, x => target.size = x, new Vector2(target.size.x, endSize), duration).SetTarget(target);
        }
        #endregion

        #region SpineExtensions

        // #region DOFade
        // /// <summary>
        // /// Sets the alpha value of the entire skeleton.
        // /// </summary>
        // /// <param name="skeleton">The skeleton to set the alpha value.</param>
        // /// <param name="alpha">The alpha value to set.</param>
        // public static Tweener Extensions_DOFade(this SkeletonAnimation skeletonAnimation, float endValue, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null. Cannot apply DOFade.");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null. Cannot apply DOFade.");
        //         return null;
        //     }

        //     float startValue = skeleton.A;
        //     return DOTween.To(() => startValue, x =>
        //     {
        //         startValue = x;
        //         skeleton.A = x;
        //     }, endValue, duration).OnUpdate(() =>
        //     {
        //         skeletonAnimation.Skeleton.SetAlpha(startValue);
        //     });
        // }
        // /// <summary>
        // /// Sets the alpha value of the entire skeleton.
        // /// </summary>
        // /// <param name="skeleton">The skeleton to set the alpha value.</param>
        // /// <param name="alpha">The alpha value to set.</param>
        // public static Tweener Extensions_DOFade(this SkeletonGraphic skeletonAnimation, float endValue, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null. Cannot apply DOFade.");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null. Cannot apply DOFade.");
        //         return null;
        //     }

        //     float startValue = skeleton.A;
        //     return DOTween.To(() => startValue, x =>
        //     {
        //         startValue = x;
        //         skeleton.A = x;
        //     }, endValue, duration).OnUpdate(() =>
        //     {
        //         skeletonAnimation.Skeleton.SetAlpha(startValue);
        //     });
        // }

        // /// <summary>
        // /// Tweens the alpha value of a specific Spine Slot.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation component containing the slot.</param>
        // /// <param name="slotName">The name of the slot to fade.</param>
        // /// <param name="endValue">The target alpha value.</param>
        // /// <param name="duration">The duration of the fade animation.</param>
        // /// <returns>A Tweener for the fade operation.</returns>
        // public static Tweener Extensions_DOFade(this SkeletonAnimation skeletonAnimation, string slotName, float endValue, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     var slot = skeleton.FindSlot(slotName);
        //     if (slot == null)
        //     {
        //         Debug.LogError($"Slot with name '{slotName}' not found. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     float startValue = slot.GetColor().a;
        //     return DOTween.To(() => startValue, x =>
        //     {
        //         startValue = x;
        //         var color = slot.GetColor();
        //         color.a = x;
        //         slot.SetColor(color);
        //     }, endValue, duration);
        // }


        // /// <summary>
        // /// Tweens the alpha value of a specific Spine Slot.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation component containing the slot.</param>
        // /// <param name="slotNames">The names of the slots to fade.</param>
        // /// <param name="endValue">The target alpha value.</param>
        // /// <param name="duration">The duration of the fade animation.</param>
        // /// <returns>A Tweener for the fade operation.</returns>
        // public static DG.Tweening.Sequence Extensions_DOFade(this SkeletonAnimation skeletonAnimation, string[] slotNames, float endValue, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     if (slotNames == null || slotNames.Length == 0)
        //     {
        //         Debug.LogError("Slot names array is null or empty. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     // Create a sequence for handling multiple slot fade animations
        //     DG.Tweening.Sequence fadeSequence = DOTween.Sequence();

        //     foreach (var slotName in slotNames)
        //     {
        //         var slot = skeleton.FindSlot(slotName);
        //         if (slot == null)
        //         {
        //             Debug.LogError($"Slot with name '{slotName}' not found. Skipping this slot.");
        //             continue;
        //         }

        //         float startValue = slot.GetColor().a;
        //         fadeSequence.Join(DOTween.To(() => startValue, x =>
        //         {
        //             startValue = x;
        //             var color = slot.GetColor();
        //             color.a = x;
        //             slot.SetColor(color);
        //         }, endValue, duration));
        //     }

        //     return fadeSequence;
        // }




        // /// <summary>
        // /// Tweens the alpha value of a specific Spine Slot.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic component containing the slot.</param>
        // /// <param name="slotName">The name of the slot to fade.</param>
        // /// <param name="endValue">The target alpha value.</param>
        // /// <param name="duration">The duration of the fade animation.</param>
        // /// <returns>A Tweener for the fade operation.</returns>
        // public static Tweener Extensions_DOFade(this SkeletonGraphic skeletonAnimation, string slotName, float endValue, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     var slot = skeleton.FindSlot(slotName);
        //     if (slot == null)
        //     {
        //         Debug.LogError($"Slot with name '{slotName}' not found. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     float startValue = slot.GetColor().a;
        //     return DOTween.To(() => startValue, x =>
        //     {
        //         startValue = x;
        //         var color = slot.GetColor();
        //         color.a = x;
        //         slot.SetColor(color);
        //     }, endValue, duration);
        // }

        // public static void SetAlpha(this Skeleton skeleton, float alpha)
        // {
        //     foreach (Slot slot in skeleton.Slots)
        //     {
        //         var color = slot.GetColor();
        //         color.a = alpha;
        //         slot.SetColor(color);
        //     }
        // }

        // /// <summary>
        // /// Tweens the alpha value of a specific Spine Slot.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic component containing the slot.</param>
        // /// <param name="slotNames">The names of the slots to fade.</param>
        // /// <param name="endValue">The target alpha value.</param>
        // /// <param name="duration">The duration of the fade animation.</param>
        // /// <returns>A Tweener for the fade operation.</returns>
        // public static DG.Tweening.Sequence Extensions_DOFade(this SkeletonGraphic skeletonAnimation, string[] slotNames, float endValue, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     if (slotNames == null || slotNames.Length == 0)
        //     {
        //         Debug.LogError("Slot names array is null or empty. Cannot apply DOFadeSlot.");
        //         return null;
        //     }

        //     // Create a sequence for handling multiple slot fade animations
        //     DG.Tweening.Sequence fadeSequence = DOTween.Sequence();

        //     foreach (var slotName in slotNames)
        //     {
        //         var slot = skeleton.FindSlot(slotName);
        //         if (slot == null)
        //         {
        //             Debug.LogError($"Slot with name '{slotName}' not found. Skipping this slot.");
        //             continue;
        //         }

        //         float startValue = slot.GetColor().a;
        //         fadeSequence.Join(DOTween.To(() => startValue, x =>
        //         {
        //             startValue = x;
        //             var color = slot.GetColor();
        //             color.a = x;
        //             slot.SetColor(color);
        //         }, endValue, duration));
        //     }

        //     return fadeSequence;
        // }
        // #endregion

        // #region DOColor
        // /// <summary>
        // /// Tweens the color of a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation to tween.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DOColor(this SkeletonAnimation skeletonAnimation, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Store the starting color
        //     Color startColor = new Color(skeleton.R, skeleton.G, skeleton.B, skeleton.A);

        //     // Create the DOColor tween
        //     return DOTween.To(
        //         () => startColor,
        //         x =>
        //         {
        //             startColor = x;
        //             skeleton.SetColor(startColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         skeleton.SetColor(startColor);
        //     });
        // }

        // /// <summary>
        // /// Tweens the color of a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation to tween.</param>
        // /// <param name="startColor">The SkeletonAnimation start Color.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DOColor(this SkeletonAnimation skeletonAnimation, Color startColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }
        //     var currentColor = skeleton.GetColor();
        //     if (currentColor != startColor)
        //     {
        //         currentColor = startColor;
        //     }
        //     // Create the DOColor tween
        //     return DOTween.To(
        //         () => currentColor,
        //         x =>
        //         {
        //             currentColor = x;
        //             skeleton.SetColor(currentColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         skeleton.SetColor(currentColor);
        //     });
        // }

        // /// <summary>
        // /// Tweens the color of a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic to tween.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DOColor(this SkeletonGraphic skeletonAnimation, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Store the starting color
        //     Color startColor = new Color(skeleton.R, skeleton.G, skeleton.B, skeleton.A);

        //     // Create the DOColor tween
        //     return DOTween.To(
        //         () => startColor,
        //         x =>
        //         {
        //             startColor = x;
        //             skeleton.SetColor(startColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         skeleton.SetColor(startColor);
        //     });
        // }

        // /// <summary>
        // /// Tweens the color of a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic to tween.</param>
        // /// <param name="startColor">The SkeletonGraphic start Color.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DOColor(this SkeletonGraphic skeletonAnimation, Color startColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }
        //     var currentColor = skeleton.GetColor();
        //     if (currentColor != startColor)
        //     {
        //         currentColor = startColor;
        //     }
        //     // Create the DOColor tween
        //     return DOTween.To(
        //         () => currentColor,
        //         x =>
        //         {
        //             currentColor = x;
        //             skeleton.SetColor(currentColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         skeleton.SetColor(currentColor);
        //     });
        // }



        // /// <summary>
        // /// Tweens the color of a specific slot in a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation containing the slot.</param>
        // /// <param name="slotName">The name of the slot to tween.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DOColor(this SkeletonAnimation skeletonAnimation, string slotName, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var slot = skeleton.FindSlot(slotName);
        //     if (slot == null)
        //     {
        //         Debug.LogError($"Slot with name '{slotName}' not found");
        //         return null;
        //     }

        //     // Store the starting color
        //     Color startColor = new Color(slot.R, slot.G, slot.B, slot.A);

        //     // Create the DOColor tween
        //     return DOTween.To(
        //         () => startColor,
        //         x =>
        //         {
        //             startColor = x;
        //             slot.SetColor(startColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         slot.SetColor(startColor);
        //     });
        // }

        // /// <summary>
        // /// Tweens the color of a specific slots in a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation containing the slot.</param>
        // /// <param name="slotNames">The name of the slot to tween.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static DG.Tweening.Sequence Extensions_DOColor(this SkeletonAnimation skeletonAnimation, string[] slotNames, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Create a sequence to manage all tweens
        //     DG.Tweening.Sequence sequence = DOTween.Sequence();

        //     foreach (var slotName in slotNames)
        //     {
        //         var slot = skeleton.FindSlot(slotName);
        //         if (slot == null)
        //         {
        //             Debug.LogError($"Slot with name '{slotName}' not found");
        //             continue;
        //         }

        //         // Store the starting color for this slot
        //         Color startColor = new Color(slot.R, slot.G, slot.B, slot.A);

        //         // Create the DOColor tween for this slot
        //         var tweener = DOTween.To(
        //             () => startColor,
        //             x =>
        //             {
        //                 startColor = x;
        //                 slot.SetColor(startColor);
        //             },
        //             endColor,
        //             duration
        //         ).OnUpdate(() =>
        //         {
        //             slot.SetColor(startColor);
        //         });

        //         // Add the tweener to the sequence
        //         sequence.Join(tweener);
        //     }

        //     // Return the sequence containing all tweens
        //     return sequence;
        // }

        // /// <summary>
        // /// Tweens the color of a specific slot in a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation containing the slot.</param>
        // /// <param name="slotName">The name of the slot to tween.</param>
        // /// <param name="startColor">The slot start Color.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DOColor(this SkeletonAnimation skeletonAnimation, string slotName, Color startColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var slot = skeleton.FindSlot(slotName);
        //     if (slot == null)
        //     {
        //         Debug.LogError($"Slot with name '{slotName}' not found");
        //         return null;
        //     }
        //     var currentColor = slot.GetColor();
        //     if (currentColor != startColor)
        //     {
        //         currentColor = startColor;
        //     }
        //     // Create the DOColor tween
        //     return DOTween.To(
        //         () => currentColor,
        //         x =>
        //         {
        //             currentColor = x;
        //             slot.SetColor(currentColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         slot.SetColor(currentColor);
        //     });
        // }

        // /// <summary>
        // /// Tweens the color of a specific slots in a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation containing the slot.</param>
        // /// <param name="slotNames">The name of the slot to tween.</param>
        // /// <param name="startColor">The start color.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static DG.Tweening.Sequence Extensions_DOColor(this SkeletonAnimation skeletonAnimation, string[] slotNames, Color startColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Create a sequence to manage all tweens
        //     DG.Tweening.Sequence sequence = DOTween.Sequence();

        //     foreach (var slotName in slotNames)
        //     {
        //         var slot = skeleton.FindSlot(slotName);
        //         if (slot == null)
        //         {
        //             Debug.LogError($"Slot with name '{slotName}' not found");
        //             continue;
        //         }
        //         var currentColor = slot.GetColor();
        //         if (currentColor != startColor)
        //         {
        //             currentColor = startColor;
        //         }
        //         // Create the DOColor tween for this slot
        //         var tweener = DOTween.To(
        //             () => currentColor,
        //             x =>
        //             {
        //                 currentColor = x;
        //                 slot.SetColor(currentColor);
        //             },
        //             endColor,
        //             duration
        //         ).OnUpdate(() =>
        //         {
        //             slot.SetColor(currentColor);
        //         });

        //         // Add the tweener to the sequence
        //         sequence.Join(tweener);
        //     }

        //     // Return the sequence containing all tweens
        //     return sequence;
        // }


        // /// <summary>
        // /// Tweens the color of a specific slot in a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic containing the slot.</param>
        // /// <param name="slotName">The name of the slot to tween.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DOColor(this SkeletonGraphic skeletonAnimation, string slotName, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var slot = skeleton.FindSlot(slotName);
        //     if (slot == null)
        //     {
        //         Debug.LogError($"Slot with name '{slotName}' not found");
        //         return null;
        //     }

        //     // Store the starting color
        //     Color startColor = new Color(slot.R, slot.G, slot.B, slot.A);

        //     // Create the DOColor tween
        //     return DOTween.To(
        //         () => startColor,
        //         x =>
        //         {
        //             startColor = x;
        //             slot.SetColor(startColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         slot.SetColor(startColor);
        //     });
        // }

        // /// <summary>
        // /// Tweens the color of a specific slots in a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic containing the slot.</param>
        // /// <param name="slotNames">The name of the slot to tween.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static DG.Tweening.Sequence Extensions_DOColor(this SkeletonGraphic skeletonAnimation, string[] slotNames, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Create a sequence to manage all tweens
        //     DG.Tweening.Sequence sequence = DOTween.Sequence();

        //     foreach (var slotName in slotNames)
        //     {
        //         var slot = skeleton.FindSlot(slotName);
        //         if (slot == null)
        //         {
        //             Debug.LogError($"Slot with name '{slotName}' not found");
        //             continue;
        //         }

        //         // Store the starting color for this slot
        //         Color startColor = new Color(slot.R, slot.G, slot.B, slot.A);

        //         // Create the DOColor tween for this slot
        //         var tweener = DOTween.To(
        //             () => startColor,
        //             x =>
        //             {
        //                 startColor = x;
        //                 slot.SetColor(startColor);
        //             },
        //             endColor,
        //             duration
        //         ).OnUpdate(() =>
        //         {
        //             slot.SetColor(startColor);
        //         });

        //         // Add the tweener to the sequence
        //         sequence.Join(tweener);
        //     }

        //     // Return the sequence containing all tweens
        //     return sequence;
        // }

        // /// <summary>
        // /// Tweens the color of a specific slot in a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic containing the slot.</param>
        // /// <param name="slotName">The name of the slot to tween.</param>
        // /// <param name="startColor">The slot start Color.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DOColor(this SkeletonGraphic skeletonAnimation, string slotName, Color startColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var slot = skeleton.FindSlot(slotName);
        //     if (slot == null)
        //     {
        //         Debug.LogError($"Slot with name '{slotName}' not found");
        //         return null;
        //     }
        //     var currentColor = slot.GetColor();
        //     if (currentColor != startColor)
        //     {
        //         currentColor = startColor;
        //     }
        //     // Create the DOColor tween
        //     return DOTween.To(
        //         () => currentColor,
        //         x =>
        //         {
        //             currentColor = x;
        //             slot.SetColor(currentColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         slot.SetColor(currentColor);
        //     });
        // }

        // /// <summary>
        // /// Tweens the color of a specific slots in a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic containing the slot.</param>
        // /// <param name="slotNames">The name of the slot to tween.</param>
        // /// <param name="startColor">The start color.</param>
        // /// <param name="endColor">The color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static DG.Tweening.Sequence Extensions_DOColor(this SkeletonGraphic skeletonAnimation, string[] slotNames, Color startColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Create a sequence to manage all tweens
        //     DG.Tweening.Sequence sequence = DOTween.Sequence();

        //     foreach (var slotName in slotNames)
        //     {
        //         var slot = skeleton.FindSlot(slotName);
        //         if (slot == null)
        //         {
        //             Debug.LogError($"Slot with name '{slotName}' not found");
        //             continue;
        //         }
        //         var currentColor = slot.GetColor();
        //         if (currentColor != startColor)
        //         {
        //             currentColor = startColor;
        //         }
        //         // Create the DOColor tween for this slot
        //         var tweener = DOTween.To(
        //             () => currentColor,
        //             x =>
        //             {
        //                 currentColor = x;
        //                 slot.SetColor(currentColor);
        //             },
        //             endColor,
        //             duration
        //         ).OnUpdate(() =>
        //         {
        //             slot.SetColor(currentColor);
        //         });

        //         // Add the tweener to the sequence
        //         sequence.Join(tweener);
        //     }

        //     // Return the sequence containing all tweens
        //     return sequence;
        // }
        // #endregion

        // #region DODarkColor
        // /// <summary>
        // /// Tweens the dark color of a specific slot in a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation containing the slot.</param>
        // /// <param name="slotName">The name of the slot to tween.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DODarkColor(this SkeletonAnimation skeletonAnimation, string slotName, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var slot = skeleton.FindSlot(slotName);
        //     if (slot == null)
        //     {
        //         Debug.LogError($"Slot with name '{slotName}' not found");
        //         return null;
        //     }

        //     // Store the starting dark color
        //     Color startDarkColor = new Color(slot.R2, slot.G2, slot.B2, slot.A);

        //     // Create the DOSlotDarkColor tween
        //     return DOTween.To(
        //         () => startDarkColor,
        //         x =>
        //         {
        //             startDarkColor = x;
        //             slot.SetDarkColor(startDarkColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         slot.SetDarkColor(startDarkColor);
        //     });
        // }

        // /// <summary>
        // /// Tweens the dark color of a specific slots in a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation containing the slot.</param>
        // /// <param name="slotNames">The name of the slot to tween.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static DG.Tweening.Sequence Extensions_DODarkColor(this SkeletonAnimation skeletonAnimation, string[] slotNames, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Create a sequence to manage all tweens
        //     DG.Tweening.Sequence sequence = DOTween.Sequence();

        //     foreach (var slotName in slotNames)
        //     {
        //         var slot = skeleton.FindSlot(slotName);
        //         if (slot == null)
        //         {
        //             Debug.LogError($"Slot with name '{slotName}' not found");
        //             continue;
        //         }

        //         // Store the starting dark color for this slot
        //         Color startDarkColor = new Color(slot.R2, slot.G2, slot.B2, slot.A);

        //         // Create the DOColor tween for this slot
        //         var tweener = DOTween.To(
        //             () => startDarkColor,
        //             x =>
        //             {
        //                 startDarkColor = x;
        //                 slot.SetDarkColor(startDarkColor);
        //             },
        //             endColor,
        //             duration
        //         ).OnUpdate(() =>
        //         {
        //             slot.SetDarkColor(startDarkColor);
        //         });

        //         // Add the tweener to the sequence
        //         sequence.Join(tweener);
        //     }

        //     // Return the sequence containing all tweens
        //     return sequence;
        // }


        // /// <summary>
        // /// Tweens the dark color of a specific slot in a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation containing the slot.</param>
        // /// <param name="slotName">The name of the slot to tween.</param>
        // /// <param name="startDarkColor">The start dark color.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DODarkColor(this SkeletonAnimation skeletonAnimation, string slotName, Color startDarkColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var slot = skeleton.FindSlot(slotName);
        //     if (slot == null)
        //     {
        //         Debug.LogError($"Slot with name '{slotName}' not found");
        //         return null;
        //     }
        //     var currentDarkColor = new Color(slot.R2, slot.G2, slot.B2, slot.A);
        //     if (currentDarkColor != startDarkColor)
        //     {
        //         currentDarkColor = startDarkColor;
        //     }
        //     // Create the DOSlotDarkColor tween
        //     return DOTween.To(
        //         () => currentDarkColor,
        //         x =>
        //         {
        //             currentDarkColor = x;
        //             slot.SetDarkColor(currentDarkColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         slot.SetDarkColor(currentDarkColor);
        //     });
        // }

        // /// <summary>
        // /// Tweens the dark color of a specific slots in a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation containing the slot.</param>
        // /// <param name="slotNames">The name of the slot to tween.</param>
        // /// <param name="startDarkColor">The start dark color.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static DG.Tweening.Sequence Extensions_DODarkColor(this SkeletonAnimation skeletonAnimation, string[] slotNames, Color startDarkColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Create a sequence to manage all tweens
        //     DG.Tweening.Sequence sequence = DOTween.Sequence();

        //     foreach (var slotName in slotNames)
        //     {
        //         var slot = skeleton.FindSlot(slotName);
        //         if (slot == null)
        //         {
        //             Debug.LogError($"Slot with name '{slotName}' not found");
        //             continue;
        //         }
        //         var currentDarkColor = new Color(slot.R2, slot.G2, slot.B2, slot.A);
        //         if (currentDarkColor != startDarkColor)
        //         {
        //             currentDarkColor = startDarkColor;
        //         }
        //         // Create the DOColor tween for this slot
        //         var tweener = DOTween.To(
        //             () => currentDarkColor,
        //             x =>
        //             {
        //                 currentDarkColor = x;
        //                 slot.SetDarkColor(currentDarkColor);
        //             },
        //             endColor,
        //             duration
        //         ).OnUpdate(() =>
        //         {
        //             slot.SetDarkColor(currentDarkColor);
        //         });

        //         // Add the tweener to the sequence
        //         sequence.Join(tweener);
        //     }

        //     // Return the sequence containing all tweens
        //     return sequence;
        // }


        // /// <summary>
        // /// Tweens the dark color of a specific slot in a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic containing the slot.</param>
        // /// <param name="slotName">The name of the slot to tween.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DODarkColor(this SkeletonGraphic skeletonAnimation, string slotName, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var slot = skeleton.FindSlot(slotName);
        //     if (slot == null)
        //     {
        //         Debug.LogError($"Slot with name '{slotName}' not found");
        //         return null;
        //     }

        //     // Store the starting dark color
        //     Color startDarkColor = new Color(slot.R2, slot.G2, slot.B2, slot.A);

        //     // Create the DOSlotDarkColor tween
        //     return DOTween.To(
        //         () => startDarkColor,
        //         x =>
        //         {
        //             startDarkColor = x;
        //             slot.SetDarkColor(startDarkColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         slot.SetDarkColor(startDarkColor);
        //     });
        // }

        // /// <summary>
        // /// Tweens the dark color of a specific slots in a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic containing the slot.</param>
        // /// <param name="slotNames">The name of the slot to tween.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static DG.Tweening.Sequence Extensions_DODarkColor(this SkeletonGraphic skeletonAnimation, string[] slotNames, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Create a sequence to manage all tweens
        //     DG.Tweening.Sequence sequence = DOTween.Sequence();

        //     foreach (var slotName in slotNames)
        //     {
        //         var slot = skeleton.FindSlot(slotName);
        //         if (slot == null)
        //         {
        //             Debug.LogError($"Slot with name '{slotName}' not found");
        //             continue;
        //         }

        //         // Store the starting dark color for this slot
        //         Color startDarkColor = new Color(slot.R2, slot.G2, slot.B2, slot.A);

        //         // Create the DOColor tween for this slot
        //         var tweener = DOTween.To(
        //             () => startDarkColor,
        //             x =>
        //             {
        //                 startDarkColor = x;
        //                 slot.SetDarkColor(startDarkColor);
        //             },
        //             endColor,
        //             duration
        //         ).OnUpdate(() =>
        //         {
        //             slot.SetDarkColor(startDarkColor);
        //         });

        //         // Add the tweener to the sequence
        //         sequence.Join(tweener);
        //     }

        //     // Return the sequence containing all tweens
        //     return sequence;
        // }


        // /// <summary>
        // /// Tweens the dark color of a specific slot in a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic containing the slot.</param>
        // /// <param name="slotName">The name of the slot to tween.</param>
        // /// <param name="startDarkColor">The start dark color.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DODarkColor(this SkeletonGraphic skeletonAnimation, string slotName, Color startDarkColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var slot = skeleton.FindSlot(slotName);
        //     if (slot == null)
        //     {
        //         Debug.LogError($"Slot with name '{slotName}' not found");
        //         return null;
        //     }
        //     var currentDarkColor = new Color(slot.R2, slot.G2, slot.B2, slot.A);
        //     if (currentDarkColor != startDarkColor)
        //     {
        //         currentDarkColor = startDarkColor;
        //     }
        //     // Create the DOSlotDarkColor tween
        //     return DOTween.To(
        //         () => currentDarkColor,
        //         x =>
        //         {
        //             currentDarkColor = x;
        //             slot.SetDarkColor(currentDarkColor);
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         slot.SetDarkColor(currentDarkColor);
        //     });
        // }

        // /// <summary>
        // /// Tweens the dark color of a specific slots in a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic containing the slot.</param>
        // /// <param name="slotNames">The name of the slot to tween.</param>
        // /// <param name="startDarkColor">The start dark color.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static DG.Tweening.Sequence Extensions_DODarkColor(this SkeletonGraphic skeletonAnimation, string[] slotNames, Color startDarkColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Create a sequence to manage all tweens
        //     DG.Tweening.Sequence sequence = DOTween.Sequence();

        //     foreach (var slotName in slotNames)
        //     {
        //         var slot = skeleton.FindSlot(slotName);
        //         if (slot == null)
        //         {
        //             Debug.LogError($"Slot with name '{slotName}' not found");
        //             continue;
        //         }
        //         var currentDarkColor = new Color(slot.R2, slot.G2, slot.B2, slot.A);
        //         if (currentDarkColor != startDarkColor)
        //         {
        //             currentDarkColor = startDarkColor;
        //         }
        //         // Create the DOColor tween for this slot
        //         var tweener = DOTween.To(
        //             () => currentDarkColor,
        //             x =>
        //             {
        //                 currentDarkColor = x;
        //                 slot.SetDarkColor(currentDarkColor);
        //             },
        //             endColor,
        //             duration
        //         ).OnUpdate(() =>
        //         {
        //             slot.SetDarkColor(currentDarkColor);
        //         });

        //         // Add the tweener to the sequence
        //         sequence.Join(tweener);
        //     }

        //     // Return the sequence containing all tweens
        //     return sequence;
        // }

        // /// <summary>
        // /// Tweens the dark color of all slots in a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation to tween.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DODarkColor(this SkeletonAnimation skeletonAnimation, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Store the starting dark color
        //     Color startDarkColor = new Color(skeleton.Slots.Items[0].R2, skeleton.Slots.Items[0].G2, skeleton.Slots.Items[0].B2, skeleton.Slots.Items[0].A);

        //     // Create the DODarkColorAllSlots tween
        //     return DOTween.To(
        //         () => startDarkColor,
        //         x =>
        //         {
        //             startDarkColor = x;
        //             foreach (var slot in skeleton.Slots)
        //             {
        //                 slot.SetDarkColor(startDarkColor);
        //             }
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         foreach (var slot in skeleton.Slots)
        //         {
        //             slot.SetDarkColor(startDarkColor);
        //         }
        //     });
        // }

        // /// <summary>
        // /// Tweens the dark color of all slots in a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation to tween.</param>
        // /// <param name="startDarkColor">The start dark color.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DODarkColor(this SkeletonAnimation skeletonAnimation, Color startDarkColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Create the DODarkColorAllSlots tween
        //     return DOTween.To(
        //         () => startDarkColor,
        //         x =>
        //         {
        //             startDarkColor = x;
        //             foreach (var slot in skeleton.Slots)
        //             {
        //                 slot.SetDarkColor(startDarkColor);
        //             }
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         foreach (var slot in skeleton.Slots)
        //         {
        //             slot.SetDarkColor(startDarkColor);
        //         }
        //     });
        // }


        // /// <summary>
        // /// Tweens the dark color of all slots in a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic to tween.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DODarkColor(this SkeletonGraphic skeletonAnimation, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     // Store the starting dark color
        //     Color startDarkColor = new Color(skeleton.Slots.Items[0].R2, skeleton.Slots.Items[0].G2, skeleton.Slots.Items[0].B2, skeleton.Slots.Items[0].A);

        //     // Create the DODarkColorAllSlots tween
        //     return DOTween.To(
        //         () => startDarkColor,
        //         x =>
        //         {
        //             startDarkColor = x;
        //             foreach (var slot in skeleton.Slots)
        //             {
        //                 slot.SetDarkColor(startDarkColor);
        //             }
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         foreach (var slot in skeleton.Slots)
        //         {
        //             slot.SetDarkColor(startDarkColor);
        //         }
        //     });
        // }

        // /// <summary>
        // /// Tweens the dark color of all slots in a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonGraphic to tween.</param>
        // /// <param name="startDarkColor">The start dark color.</param>
        // /// <param name="endColor">The dark color to tween to.</param>
        // /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DODarkColor(this SkeletonGraphic skeletonAnimation, Color startDarkColor, Color endColor, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }
        //     // Create the DODarkColorAllSlots tween
        //     return DOTween.To(
        //         () => startDarkColor,
        //         x =>
        //         {
        //             startDarkColor = x;
        //             foreach (var slot in skeleton.Slots)
        //             {
        //                 slot.SetDarkColor(startDarkColor);
        //             }
        //         },
        //         endColor,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         foreach (var slot in skeleton.Slots)
        //         {
        //             slot.SetDarkColor(startDarkColor);
        //         }
        //     });
        // }


        // #endregion

        // private static void SetColor(this Spine.Skeleton skeleton, Color color)
        // {
        //     skeleton.A = color.a;
        //     skeleton.R = color.r;
        //     skeleton.G = color.g;
        //     skeleton.B = color.b;
        // }
        // private static void SetColor(this Spine.Slot slot, Color color)
        // {
        //     slot.A = color.a;
        //     slot.R = color.r;
        //     slot.G = color.g;
        //     slot.B = color.b;
        // }
        // public static void SetDarkColor(this Spine.Slot slot, Color darkColor)
        // {
        //     slot.R2 = darkColor.r;
        //     slot.G2 = darkColor.g;
        //     slot.B2 = darkColor.b;
        // }
        // #region DOScale
        // //Create a method to tween the scale of bone of SkeletonAnimation
        // /// <summary>
        // /// Tweens the scale of a specific bone in a Spine SkeletonAnimation.
        // /// </summary>
        // /// <param name="skeletonAnimation">The SkeletonAnimation containing the bone.</param>
        // /// <param name="boneName">The name of the bone to tween.</param>
        // /// <param name="endScale">The scale to tween to.</param>
        // /// /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DOBoneScale(this SkeletonAnimation skeletonAnimation, string boneName, Vector2 endScale, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var bone = skeleton.FindBone(boneName);
        //     if (bone == null)
        //     {
        //         Debug.LogError($"Bone with name '{boneName}' not found");
        //         return null;
        //     }

        //     // Store the starting scale
        //     Vector2 startScale = new Vector2(bone.ScaleX, bone.ScaleY);

        //     // Create the DOScale tween
        //     return DOTween.To(
        //         () => startScale,
        //         x =>
        //         {
        //             startScale = x;
        //             bone.ScaleX = startScale.x;
        //             bone.ScaleY = startScale.y;
        //         },
        //         endScale,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         bone.ScaleX = startScale.x;
        //         bone.ScaleY = startScale.y;
        //     });
        // }
        // public static Tweener Extensions_DOBoneScale(this SkeletonAnimation skeletonAnimation, string boneName, float endScale, float duration)
        // {
        //     if (skeletonAnimation == null)
        //     {
        //         Debug.LogError("SkeletonAnimation is null");
        //         return null;
        //     }

        //     var skeleton = skeletonAnimation.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var bone = skeleton.FindBone(boneName);
        //     if (bone == null)
        //     {
        //         Debug.LogError($"Bone with name '{boneName}' not found");
        //         return null;
        //     }

        //     // Store the starting scale
        //     float startScale = bone.ScaleX;

        //     // Create the DOScale tween
        //     return DOTween.To(
        //         () => startScale,
        //         x =>
        //         {
        //             startScale = x;
        //             bone.ScaleX = startScale;
        //             bone.ScaleY = startScale;
        //         },
        //         endScale,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         bone.ScaleX = startScale;
        //         bone.ScaleY = startScale;
        //     });
        // }
        // //Create a method to tween the scale of bone of SkeletonGraphic
        // /// <summary>
        // /// Tweens the scale of a specific bone in a Spine SkeletonGraphic.
        // /// </summary>
        // /// <param name="skeletonGraphic">The SkeletonGraphic containing the bone.</param>
        // /// <param name="boneName">The name of the bone to tween.</param>
        // /// <param name="endScale">The scale to tween to.</param>
        // /// /// <param name="duration">The duration of the tween.</param>
        // /// <returns>Returns a Tweener object.</returns>
        // public static Tweener Extensions_DOBoneScale(this SkeletonGraphic skeletonGraphic, string boneName, Vector2 endScale, float duration)
        // {
        //     if (skeletonGraphic == null)
        //     {
        //         Debug.LogError("SkeletonGraphic is null");
        //         return null;
        //     }

        //     var skeleton = skeletonGraphic.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var bone = skeleton.FindBone(boneName);
        //     if (bone == null)
        //     {
        //         Debug.LogError($"Bone with name '{boneName}' not found");
        //         return null;
        //     }

        //     // Store the starting scale
        //     Vector2 startScale = new Vector2(bone.ScaleX, bone.ScaleY);

        //     // Create the DOScale tween
        //     return DOTween.To(
        //         () => startScale,
        //         x =>
        //         {
        //             startScale = x;
        //             bone.ScaleX = startScale.x;
        //             bone.ScaleY = startScale.y;
        //         },
        //         endScale,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         bone.ScaleX = startScale.x;
        //         bone.ScaleY = startScale.y;
        //     });
        // }
        // public static Tweener Extensions_DOBoneScale(this SkeletonGraphic skeletonGraphic, string boneName, float endScale, float duration)
        // {
        //     if (skeletonGraphic == null)
        //     {
        //         Debug.LogError("SkeletonGraphic is null");
        //         return null;
        //     }

        //     var skeleton = skeletonGraphic.Skeleton;
        //     if (skeleton == null)
        //     {
        //         Debug.LogError("Skeleton is null");
        //         return null;
        //     }

        //     var bone = skeleton.FindBone(boneName);
        //     if (bone == null)
        //     {
        //         Debug.LogError($"Bone with name '{boneName}' not found");
        //         return null;
        //     }

        //     // Store the starting scale
        //     float startScale = bone.ScaleX;

        //     // Create the DOScale tween
        //     return DOTween.To(
        //         () => startScale,
        //         x =>
        //         {
        //             startScale = x;
        //             bone.ScaleX = startScale;
        //             bone.ScaleY = startScale;
        //         },
        //         endScale,
        //         duration
        //     ).OnUpdate(() =>
        //     {
        //         bone.ScaleX = startScale;
        //         bone.ScaleY = startScale;
        //     });
        // }
        // #endregion

        #endregion

        #region ValueExtensions
        /// <summary>
        /// Tweens a numeric value from its current value to a target value over a specified duration.
        /// Supports primitive numeric types like int, float, double, etc.<br/>
        /// Example target.Extensions_DOValue(value => target = value, endValue, duration).
        /// </summary>
        /// <typeparam name="T">The numeric type to be tweened.</typeparam>
        /// <param name="target">The current value of the field to tween (not used, included for extension method syntax).</param>
        /// <param name="endValue">The target value to tween to.</param>
        /// <param name="duration">The duration of the tween in seconds.</param>

        public static Tweener Extensions_DOValue<T>(this T target, Action<T> setter, T endValue, float duration) where T : struct, IComparable, IConvertible, IComparable<T>, IEquatable<T>
        {
            if (!typeof(T).IsPrimitive || typeof(T) == typeof(bool) || typeof(T) == typeof(char))
            {
                throw new InvalidOperationException("Unsupported type for tweening");
            }

            // Handle different numeric types dynamically
            float startValue = Convert.ToSingle(target);
            float finalValue = Convert.ToSingle(endValue);

            return DOTween.To(() => startValue, x =>
            {
                startValue = x;
                setter((T)Convert.ChangeType(x, typeof(T)));
            }, finalValue, duration);
        }
        #endregion
        #region LineRendererExtensions
        /// <summary>
        /// Tweens the color of a LineRenderer.
        /// </summary>
        /// <param name="lineRenderer">The LineRenderer to tween.</param>
        /// <param name="endColor">The color to tween to.</param>
        /// <param name="duration">The duration of the tween.</param>
        /// <returns>Returns a Tweener object.</returns>
        public static Tweener Extensions_DOColor(this LineRenderer lineRenderer, Color endColor, float duration)
        {
            if (lineRenderer == null)
            {
                Debug.LogError("LineRenderer is null");
                return null;
            }

            // Store the starting color
            Color startColor = lineRenderer.startColor;

            // Create the DOColor tween
            return DOTween.To(
                () => startColor,
                x =>
                {
                    startColor = x;
                    lineRenderer.startColor = startColor;
                    lineRenderer.endColor = startColor;
                },
                endColor,
                duration
            ).OnUpdate(() =>
            {
                lineRenderer.startColor = startColor;
                lineRenderer.endColor = startColor;
            });
        }

        /// <summary>
        /// Tweens the fade of a LineRenderer.
        /// </summary>
        /// <param name="lineRenderer">The LineRenderer to tween.</param>
        /// <param name="endAlpha">The alpha value to tween to.</param>
        /// <param name="duration">The duration of the tween.</param>
        /// <returns>Returns a Tweener object.</returns>
        public static Tweener Extensions_DOFade(this LineRenderer lineRenderer, float endAlpha, float duration)
        {
            if (lineRenderer == null)
            {
                Debug.LogError("LineRenderer is null");
                return null;
            }

            // Store the starting alpha
            float startAlpha = lineRenderer.startColor.a;

            // Create the DOFade tween
            return DOTween.To(
                () => startAlpha,
                x =>
                {
                    startAlpha = x;
                    Color color = lineRenderer.startColor;
                    color.a = startAlpha;
                    lineRenderer.startColor = color;
                    lineRenderer.endColor = color;
                },
                endAlpha,
                duration
            ).OnUpdate(() =>
            {
                Color color = lineRenderer.startColor;
                color.a = startAlpha;
                lineRenderer.startColor = color;
                lineRenderer.endColor = color;
            });
        }

        // create a method Tweens the color of a LineRenderer with start and end colors
        /// <summary>
        /// Tweens the color of a LineRenderer from a start color to an end color.
        /// /// </summary>
        /// <param name="lineRenderer">The LineRenderer to tween.</param>
        /// <param name="startColor">The color to start the tween from.</param>
        /// <param name="endColor">The color to tween to.</param>
        /// /// <param name="duration">The duration of the tween.</param>
        /// /// <returns>Returns a Tweener object.</returns>
        public static DG.Tweening.Sequence Extensions_DOColor(this LineRenderer lineRenderer, Color startColor, Color endColor, float duration)
        {
            if (lineRenderer == null)
            {
                Debug.LogError("LineRenderer is null");
                return null;
            }

            // Create a sequence to manage the tween
            DG.Tweening.Sequence sequence = DOTween.Sequence();
            Color beginColor = lineRenderer.startColor;
            Color lastColor = lineRenderer.endColor;

            // Create the DOColor tween
            var beginColorTweener = DOTween.To(
                () => beginColor,
                x =>
                {
                    beginColor = x;
                    lineRenderer.startColor = beginColor;
                },
                startColor,
                duration
            ).OnUpdate(() =>
            {
                lineRenderer.startColor = beginColor;
            });
            var endColorTweener = DOTween.To(
                () => lastColor,
                x =>
                {
                    lastColor = x;
                    lineRenderer.endColor = lastColor;
                },
                endColor,
                duration
            ).OnUpdate(() =>
            {
                lineRenderer.endColor = lastColor;
            });

            // Add the tweener to the sequence
            sequence.Append(beginColorTweener);
            sequence.Join(endColorTweener);

            // Return the sequence containing the tween
            return sequence;
        }


        #endregion
    }
}



