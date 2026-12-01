using UnityEngine;
using UnityEngine.SceneManagement;

namespace BCGF.AudioEngine
{
    public class AudioEngine : MonoBehaviour
    {
        private static AudioEngine instance;
        public static AudioEngine Instance { get => instance; }

        [Header("Audio Engine State.")]
        public bool initalized = false;

        [Header("Sound Effect Settings.")]
        public AudioSFXProcessor audioSfxHandler;

        [Header("Audio Channel Settings.")]
        public AudioStreamProcessor channelHandler;

        public void OnEnable()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(this.gameObject);
            }
            if (!initalized)
            {
                initalized = true;
                SetupEngine();
            }
        }

        public void OnDestroy()
        {
            SceneManager.sceneUnloaded -= ClearSounds;
        }

        private void SetupEngine()
        {
            channelHandler = new AudioStreamProcessor(this.gameObject);
            audioSfxHandler = new AudioSFXProcessor(this.gameObject);

            SceneManager.sceneUnloaded += ClearSounds;
        }

        private void ClearSounds(Scene arg0)
        {
            StopBGM();
            audioSfxHandler.Stop();
        }

        public void PlaySFX(AE_AudioData data) => audioSfxHandler.PlaySoundEffect(data);

        public AE_SFX_OneShot Get() => audioSfxHandler.Get();

        public void PlayBGM(AE_AudioData data) => channelHandler.PlayBGM(data);

        public void StopBGM() => channelHandler.Stop();

        public void PlayAmbience()
        {

        }

        public void StopAmbience()
        {

        }

        public static AudioStream ReserveChannel()
        {
            AudioStream channel = Instance.channelHandler.Get();
            channel.reserved = true;
            return channel;
        }

        public static void ReleaseChannel(AudioStream channel)
        {
            channel.reserved = false;
        }
    }
}

