using BCGF.AudioEngine;
using UnityEngine;

public class AE_AudioStream : MonoBehaviour
{
    public AudioChannelData audioData;

    void Start()
    {
        AudioEngine.Instance.PlayBGM(audioData);
    }
}
