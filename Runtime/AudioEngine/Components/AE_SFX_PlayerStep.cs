using BCGF.AudioEngine;
using UnityEngine;

public class AE_SFX_PlayerStep : MonoBehaviour
{
    private AE_SFX_OneShot _soundEffect;
    public AudioClip[] footstepSoundArray;
    public Rigidbody rBody;
    private float stepTimer = 0.3f;
    private float pitchVariance = 0.35F;
    private float pitchBase;
    public float currentStepTime = 0f;

    private AudioClip GetRandomClip => footstepSoundArray[UnityEngine.Random.Range(0, footstepSoundArray.Length - 1)];
    private float PitchVariance => pitchBase + UnityEngine.Random.Range(-pitchVariance, pitchVariance);

    private Vector3 Velocity => new Vector3(rBody.linearVelocity.x, 0, rBody.linearVelocity.z);

    void Start()
    {
        _soundEffect = AudioEngine.Instance.Get();
        _soundEffect.reserved = true;
        pitchBase = _soundEffect.source.pitch;
    }

    void Update()
    {
        if (_soundEffect == null) return;

        currentStepTime += Time.deltaTime;

        if (!(Velocity.magnitude > 0.1f)) return;

        if (currentStepTime >= stepTimer)
        {
            currentStepTime = 0;
            _soundEffect.Stop();
            _soundEffect.Clip = GetRandomClip;
            _soundEffect.source.pitch = PitchVariance;
            _soundEffect.Play();
        }
    }

    private void OnDisable() => ReleaseSoundfxSource();

    private void OnDestroy() => ReleaseSoundfxSource();

    private void ReleaseSoundfxSource()
    {
        if (_soundEffect == null) return;
        _soundEffect.reserved = false;
        _soundEffect.source.pitch = pitchBase;
        _soundEffect = null;
    }
}

