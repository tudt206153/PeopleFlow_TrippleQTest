using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace BonbonGame.Ultils
{
    public enum ExtraRotationStyle
    {
        TwoD,
        ThreeD
    }
    public enum ExtraRotationType
    {
        RotateLeft,
        RotateRight,
        RotateUp,
        RotateDown,
        RotateClockwise,
        RotateCounterClockwise
    }
    public class ExtraRotation : MonoBehaviour
    {
        public ExtraRotationStyle rotationStyle = ExtraRotationStyle.TwoD;
        public ExtraRotationType rotationType = ExtraRotationType.RotateLeft;
        public bool startRotation = false;
        public float rotationSpeed = 100f; // Degrees per second
        public float rotationAngle = 90f; // Degrees to rotate
        private float currentRotation = 0f; // Current rotation in degrees

        public bool loop = false;

        // Start is called before the first frame update
        void Start()
        {
            currentRotation = 0f;
        }

        // Update is called once per frame
        void Update()
        {
            if (startRotation)
            {
                RotateObject();
            }
        }

        private void RotateObject()
        {
            float rotationStep = rotationSpeed * Time.deltaTime;

            // Check if we've completed the rotation
            if (!loop && currentRotation >= rotationAngle)
            {
                return;
            }

            // Calculate rotation vector based on style and type
            Vector3 rotationVector = GetRotationVector();

            // Apply rotation
            transform.Rotate(rotationVector * rotationStep);

            // Update current rotation
            currentRotation += rotationStep;

            // Reset rotation if looping and completed a full cycle
            if (loop && currentRotation >= rotationAngle)
            {
                currentRotation = 0f;
            }
        }

        private Vector3 GetRotationVector()
        {
            Vector3 rotationVector = Vector3.zero;

            if (rotationStyle == ExtraRotationStyle.TwoD)
            {
                switch (rotationType)
                {
                    case ExtraRotationType.RotateLeft:
                        rotationVector = Vector3.forward; // Rotate counter-clockwise around Z-axis
                        break;
                    case ExtraRotationType.RotateRight:
                        rotationVector = Vector3.back; // Rotate clockwise around Z-axis
                        break;
                }
            }
            else if (rotationStyle == ExtraRotationStyle.ThreeD)
            {
                switch (rotationType)
                {
                    case ExtraRotationType.RotateLeft:
                        rotationVector = Vector3.up; // Rotate around Y-axis (left)
                        break;
                    case ExtraRotationType.RotateRight:
                        rotationVector = Vector3.down; // Rotate around Y-axis (right)
                        break;
                    case ExtraRotationType.RotateUp:
                        rotationVector = Vector3.right; // Rotate around X-axis (up)
                        break;
                    case ExtraRotationType.RotateDown:
                        rotationVector = Vector3.left; // Rotate around X-axis (down)
                        break;
                    case ExtraRotationType.RotateClockwise:
                        rotationVector = Vector3.forward; // Rotate around Z-axis (clockwise when looking down the axis)
                        break;
                    case ExtraRotationType.RotateCounterClockwise:
                        rotationVector = Vector3.back; // Rotate around Z-axis (counter-clockwise)
                        break;
                }
            }

            return rotationVector;
        }

        // Public method to start rotation
        public void StartRotation()
        {
            startRotation = true;
            currentRotation = 0f;
        }

        // Public method to stop rotation
        public void StopRotation()
        {
            startRotation = false;
        }

        // Public method to reset rotation
        public void ResetRotation()
        {
            currentRotation = 0f;
            startRotation = false;
        }
    }
}
