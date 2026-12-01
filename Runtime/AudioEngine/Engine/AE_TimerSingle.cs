using System;

namespace BCGF.AudioEngine
{
    /// <summary>
    /// Represents a linear timer with a set start and end time.
    /// </summary>
    public class AE_TimerSingle : AE_Timer
    {
        /// <summary>
        /// The timespan of the timer. 
        /// </summary>
        public float timespan;

        /// <summary>
        /// Returns the current time that the clip has played for. 
        /// </summary>
        public override float GetTime => timespan;

        /// <summary>
        /// Start the timers execution. 
        /// </summary>
        /// <param name="action"> The callback to be called on completion. </param>
        public override void StartTimer(Action action)
        {
            base.onElapsedCallback = action;
            onElapsedCallback = action;
            timerActive = true;
        }

        /// <summary>
        /// On completion of the timer.
        /// </summary>
        public override void OnCompleted()
        {
            onElapsedCallback?.Invoke();
            if (!looping)
                timerActive = false;
            else
            {
                ResetTime();
            }
        }

        /// <summary>
        /// Reset the timers state. 
        /// </summary>
        public override void ResetTime()
        {
            currentTime = 0;
        }
    }
}
