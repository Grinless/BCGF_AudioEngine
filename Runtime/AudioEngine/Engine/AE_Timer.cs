using System;
using UnityEngine;

namespace BCGF.AudioEngine
{
    /// <summary>
    /// Abstract base class for defining tiomer systems. 
    /// </summary>
    public abstract class AE_Timer : MonoBehaviour
    {
        /// <summary>
        /// The current time to play the audio for. 
        /// </summary>
        public float currentTime;
        
        /// <summary>
        /// Is the timer active?
        /// </summary>
        public bool timerActive = false;

        /// <summary>
        /// Should the timer loop. 
        /// </summary>
        public bool looping = false;

        /// <summary>
        /// Callback to call when the timer elapses. 
        /// </summary>
        public Action onElapsedCallback { get; set; }

        /// <summary>
        /// Get the current time elapsed in the timer. 
        /// </summary>
        public abstract float GetTime { get; }

        /// <summary>
        /// Start the timer.
        /// </summary>
        /// <param name="action"> The callback used for notification that the timer has been elapsed. </param>
        public abstract void StartTimer(Action action);

        /// <summary>
        /// Called once the timer is elapsed executing its internal functions. 
        /// </summary>
        public abstract void OnCompleted();

        /// <summary>
        /// Reset the timer to its inital time value. 
        /// </summary>
        public abstract void ResetTime();

        public void Update()
        {
            if (!timerActive) return;

            //Update the current time state. 
            if (currentTime < GetTime)
            {
                currentTime += Time.deltaTime;

                if (currentTime >= GetTime)
                {
                    OnCompleted();
                }
            }
        }
    }
}
