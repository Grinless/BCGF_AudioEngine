
namespace BCGF.AudioEngine
{
    /// <summary>
    /// Enum for diffent types of audio representation.
    /// </summary>
    public enum AE_AudioTrackTag
    {
        /// <summary>
        /// Tag denoting that the audio track is for BGM. 
        /// </summary>
        BGM = 0,
        /// <summary>
        /// Tag denoting that the audio track is ambience.
        /// </summary>
        AMBIENCE = 1,
        /// <summary>
        /// Tag denoting that the audio track is a sound effect. 
        /// </summary>
        SFX = 2,
    }
}