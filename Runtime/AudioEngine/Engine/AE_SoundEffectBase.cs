using UnityEngine;

namespace BCGF.AudioEngine
{
    public abstract class AE_SoundEffectBase : MonoBehaviour
    {
        private AE_SFX_OneShot _soundEffect;
        public AE_SFX_OneShot SoundEffect => _soundEffect;

        void Start()
        {
            _soundEffect = AudioEngine.Instance.Get();
            _soundEffect.reserved = true;
            Setup();
        }

        private void OnDisable() => ReleaseSoundfxSource();

        private void OnDestroy() => ReleaseSoundfxSource();

        public abstract void Setup();

        public abstract void OnRelease();

        private void ReleaseSoundfxSource()
        {
            OnRelease();

            if (_soundEffect == null) return;
            _soundEffect.reserved = false;
            _soundEffect.source.pitch = 1;
            _soundEffect = null;
        }
    }
}
