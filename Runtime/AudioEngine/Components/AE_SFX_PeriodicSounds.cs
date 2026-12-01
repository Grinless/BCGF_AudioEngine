using BCGF.AudioEngine;
using UnityEngine;

/// <summary>
/// Class creating a monobehaviour for playing repeated sound effects. 
/// </summary>
public class AE_SFX_PeriodicSounds : AE_SoundEffectBase
{
    /// <summary>
    /// The range of sound effects to be played periodically. 
    /// </summary>
    public AE_SoundArray soundArray;

    /// <summary>
    /// Timer providing delays between clip play events. 
    /// </summary>
    public AE_Timer delayTimer;

    /// <summary>
    /// The volume of the sound effect. 
    /// </summary>
    [Range(0f, 1f)]
    public float volume = 1;

    public override void Setup()
    {
        delayTimer.StartTimer(OnElapsed);
        base.SoundEffect.Volume = volume;
    }

    public void OnElapsed()
    {
        AudioClip clip = soundArray.GetRandomClip;
        SoundEffect.Stop();
        SoundEffect.Clip = clip;
        SoundEffect.Play();
    }

    public override void OnRelease()
    {

    }

}
