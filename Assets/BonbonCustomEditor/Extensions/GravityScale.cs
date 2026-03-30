using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Bonbongame.Extensions
{
    [DisallowMultipleComponent]
    public class GravityScale : MonoBehaviour
    {
        [HideInInspector] public Rigidbody rb;
        [HideInInspector] public float gravityScale = 1f;

#if UNITY_EDITOR
        void OnValidate()
        {
            this.hideFlags = HideFlags.HideInInspector;
            // If Rigidbody is missing, remove this script
            if (GetComponent<Rigidbody>() == null)
            {
                if (!Application.isPlaying)
                    UnityEditor.EditorApplication.delayCall += () =>
                    {
                        if (this != null)
                            DestroyImmediate(this, true);
                    };
                else
                    Destroy(this);
            }
        }
#endif
        private void Awake()
        {
            // Ensure Unity's gravity is off
            if (rb == null)
            {
                rb = GetComponent<Rigidbody>();
            }
            rb.useGravity = false;
        }

        private void FixedUpdate()
        {
            var gravityForce = Physics.gravity * gravityScale;
            rb.AddForce(gravityForce, ForceMode.Acceleration);
        }
    }

}

