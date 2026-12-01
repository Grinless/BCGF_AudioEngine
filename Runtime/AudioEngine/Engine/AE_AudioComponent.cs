using UnityEngine;

/// <summary>
/// Abstract base class used to define Engine Audio Components. 
/// Provides streamlined interfacing. 
/// </summary>
[RequireComponent(typeof(AudioSource))]
public abstract class AE_AudioComponent : MonoBehaviour
{
    /// <summary>
    /// The audiosource being managed by the audio component. 
    /// </summary>
    public AudioSource source;
    
    /// <summary>
    /// Flag denoting whether the system is active or not. 
    /// </summary>
    public bool active = false;

    /// <summary>
    /// The current clip set to the audio component. 
    /// </summary>
    public abstract AudioClip Clip { set; }

    /// <summary>
    /// The current volume set to the audio component. 
    /// </summary>
    public abstract float Volume { set; }

    /// <summary>
    /// Flag denoting whether the audio component should loop or not. 
    /// </summary>
    public abstract bool Loop { get; set; }

    private void Start()
    {
        //Fetch the reference to the audio source. 
        source = GetComponent<AudioSource>();
    }

    /// <summary>
    /// Calls for the component to play. 
    /// </summary>
    public abstract void Play();

    /// <summary>
    /// Calls for the component to stop playing current audio.
    /// </summary>
    public abstract void Stop();

    /// <summary>
    /// Resets the data currently assigned to the component. 
    /// </summary>
    public abstract void Reset();
}
