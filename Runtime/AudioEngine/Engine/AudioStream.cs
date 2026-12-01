using UnityEngine;

namespace BCGF.AudioEngine
{
    public class AudioStream : AE_AudioComponent
    {
        public AE_AudioTrackTag audioTag;

        public bool reserved = false;

        public override AudioClip Clip
        {
            set => source.clip = value;
        }

        public override float Volume
        {
            set => source.volume = value;
        }

        public AE_AudioTrackTag Tag
        {
            get => audioTag;
            set => audioTag = value;
        }

        public override bool Loop
        {
            get => source.loop;
            set => source.loop = value;
        }

        public override void Reset()
        {
            source.Stop();
            source.volume = 1;
            source.clip = null;
        }

        public override void Play() => source.Play();

        public override void Stop() => source.Stop();

        public void OnDestroy() => Reset();

        public bool Active() => active && source.isPlaying;

        public bool IsReserved() => reserved;
    }
}