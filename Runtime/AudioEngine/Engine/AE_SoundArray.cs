using UnityEngine;

namespace BCGF.AudioEngine
{
    /// <summary>
    /// Class enabling a range of audio clips.
    /// </summary>
    [System.Serializable]
    public class AE_SoundArray
    {
        /// <summary>
        /// The collection of audioclips held by the object. 
        /// </summary>
        public AudioClip[] soundArray;

        /// <summary>
        /// Returns a random clip from the array of sounds. 
        /// </summary>
        public AudioClip GetRandomClip => soundArray[UnityEngine.Random.Range(0, soundArray.Length - 1)];
    }
}