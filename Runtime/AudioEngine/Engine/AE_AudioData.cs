using UnityEngine;

/// <summary>
/// Custom data class for audio data.
/// </summary>
[System.Serializable]
public class AE_AudioData
{
    /// <summary>
    /// The clip to play. 
    /// </summary>
    public AudioClip clip;

    /// <summary>
    /// The volume the clip should play at. 
    /// </summary>
    [UnityEngine.Range(0, 1)]
    public float volume;

    /// <summary>
    /// The time it takes to fade in/out the clip. 
    /// </summary>
    [UnityEngine.Range(0, 1)]
    public float fadeTime;

    /// <summary>
    /// Should the track loop. 
    /// </summary>
    public bool loop = false;

    /// <summary>
    /// CTOR
    /// </summary>
    /// <param name="clip"> The clip to play. </param>
    /// <param name="volume"> The volume to play the clip at. </param>
    /// <param name="fadeTime"> The time to fade the clip. </param>
    public AE_AudioData(AudioClip clip, float volume = 1, float fadeTime = 0.5F)
    {
        this.clip = clip;
        this.volume = volume;
        this.fadeTime = fadeTime;
    }

    /// <summary>
    /// CTOR
    /// </summary>
    /// <param name="clip"> The clip to play. </param>
    /// <param name="volume"> The volume to play the clip at. </param>
    /// <param name="fadeTime"> The time to fade the clip. </param>
    /// <param name="loop"> Whether or not the clip should loop. </param>
    public AE_AudioData(AudioClip clip, float volume = 1, float fadeTime = 0.5F, bool loop = false)
    {
        this.clip = clip;
        this.volume = volume;
        this.fadeTime = fadeTime;
        this.loop = loop;
    }
}
