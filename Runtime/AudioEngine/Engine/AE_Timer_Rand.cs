using System;

namespace BCGF.AudioEngine
{
    /// <summary>
    /// Timer, utilizes a base range of [a, b] and randomizes time output as a + [0 -> b-a].
    /// </summary>
    public class AE_Timer_Rand : AE_Timer
    {
        /// <summary>
        /// The current random time.
        /// </summary>
        public float currentRandomTime;

        /// <summary>
        /// The time range that the component uses to generate random times. 
        /// x = a + [0, b-a].
        /// </summary>
        public AE_Range timeRange;

        /// <summary>
        /// Returns a random time constructed from the range. 
        /// </summary>
        private float GetRandTime => timeRange.min + UnityEngine.Random.Range(timeRange.max / 10, timeRange.max);

        /// <summary>
        /// Get the current time of the timer. 
        /// </summary>
        public override float GetTime => currentRandomTime;

        public override void StartTimer(Action action)
        {
            //Set the action and create the new random timer.
            base.onElapsedCallback = action;
            currentRandomTime = GetRandTime;

            //Enable the timer. 
            timerActive = true;
        }

        public override void OnCompleted()
        {
            base.onElapsedCallback?.Invoke();
            if (!looping)
                timerActive = false;
            else
            {
                currentRandomTime = GetRandTime;
                ResetTime();
            }
        }

        public override void ResetTime()
        {
            currentTime = 0;
        }
    }
}
