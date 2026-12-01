using UnityEngine;

namespace BCGF.AudioEngine
{
    [System.Serializable]
    public class AudioChannelData : AE_AudioData
    {
        public AE_AudioTrackTag tag;

        public AudioChannelData(AudioClip clip, AE_AudioTrackTag tag, float volume = 1, float fadeTime = 0.5F) : base(clip, volume, fadeTime)
        {
            this.tag = tag;
        }
    }
}