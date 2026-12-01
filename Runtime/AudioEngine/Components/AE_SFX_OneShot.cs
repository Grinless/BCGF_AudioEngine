using UnityEngine;

public class AE_SFX_OneShot : AE_AudioComponent
{
    public bool reserved = false;

    public override AudioClip Clip
    {
        set => source.clip = value;
    }

    public override float Volume
    {
        set => source.volume = value;
    }
    public override bool Loop
    {
        get => source.loop;
        set => source.loop = value;
    }

    public override void Play()
    {
        source.Play();
    }

    public override void Stop()
    {
        source.Stop();
    }

    public override void Reset()
    {
        source.Stop();
        source.volume = 1;
        source.clip = null;
    }
}
