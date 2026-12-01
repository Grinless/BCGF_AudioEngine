using System;
using UnityEngine;

namespace BCGF.AudioEngine
{
    [System.Serializable]
    public class AE_Range
    {
        [Header("Component representing a numerical range.")]

        [Header("The start of the range.")]
        public float min;
        [Header("The end of the range.")]
        public float max;
        [Header("The current value in the range.")]
        public float current;

        /// <summary>
        /// Is current value at the maximum of the range. 
        /// </summary>
        public bool AtMax => this == max;

        /// <summary>
        /// Is current value at the minimum of the range. 
        /// </summary>
        public bool AtMin => this == min;

        /// <summary>
        /// Is between the min and max. 
        /// </summary>
        public bool BetweenExtrema => !AtMax && !AtMin;

        #region CTORS
        /// <summary>
        /// CTOR
        /// </summary>
        /// <param name="min"> The minimum value of the range.</param>
        /// <param name="max"> The maximum value of the range.</param>
        public AE_Range(float min, float max)
        {
            this.min = min;
            this.max = max;
            current = this.min;
        }

        /// <summary>
        /// CTOR
        /// </summary>
        /// <param name="min"> The </param>
        /// <param name="max"></param>
        /// <param name="current"></param>
        public AE_Range(float min, float max, float current)
        {
            this.min = min;
            this.max = max;
            this.current = VerifyValue(min, max, current);
        }
        #endregion

        /// <summary>
        /// Reset the current time in the class. 
        /// </summary>
        public void Reset()
        {
            current = min;
        }

        /// <summary>
        /// Remap the value range to another value range. 
        /// </summary>
        /// <param name="startNewRange"> The minimum value of the new range. </param>
        /// <param name="endNewRange"> The maximum value of the new range. </param>
        public float Remap(int startNewRange, int endNewRange)
        {
            return current.Remap(min, max, startNewRange, endNewRange);
        }

        /// <summary>
        /// Returns the value on the range of [0, 1] inclusive. 
        /// </summary>
        public float GetScaled() => Remap(0, 1);

        /// <summary>
        /// Fill the current value to the maximum of the range. 
        /// </summary>
        public void Fill() => this.current = max;

        /// <summary>
        /// Empty the range (set it to the minimum). 
        /// </summary>
        public void Empty() => this.current = min;

        public override bool Equals(object obj)
        {
            Type t = obj.GetType();

            if (t == typeof(AE_Range))
            {
                AE_Range r = (AE_Range)obj;
                return r.current == current;
            }

            if (t == typeof(float))
            {
                float r = (float)obj;
                return r == current;
            }

            if (t == typeof(int))
            {
                int r = (int)obj;
                return r == current;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return "Range { _min: " + min + ", _max: " + max + ", _current: " + current + "}";
        }

        /// <summary>
        /// Verify the value is in the range. 
        /// </summary>
        /// <param name="min"> Minimum in the range </param>
        /// <param name="max"> Maximum in the range. </param>
        /// <param name="n"> The value in the range. </param>
        private static float VerifyValue(float min, float max, float n)
        {
            return Mathf.Clamp(n, min, max);
        }

        #region Operators. 
        public static bool operator ==(AE_Range a, float n) => a.current == n;

        public static bool operator !=(AE_Range a, float n) => a.current != n;

        public static AE_Range operator +(AE_Range a, float n) => new AE_Range(a.min, a.max, a.current + n);

        public static AE_Range operator -(AE_Range a, float n) => new AE_Range(a.min, a.max, a.current - n);

        public static AE_Range operator ++(AE_Range a) => new AE_Range(a.min, a.max, a.current + 1);

        public static AE_Range operator --(AE_Range a) => new AE_Range(a.min, a.max, a.current + 1);
        #endregion
    }
}
