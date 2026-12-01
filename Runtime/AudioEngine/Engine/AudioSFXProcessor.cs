using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[System.Serializable]
public class AudioSFXProcessor
{
    private GameObject parent;
    private GameObject sfxParent;
    public int initalEffectCount = 10;
    public List<AE_SFX_OneShot> effects = new List<AE_SFX_OneShot>();

    public AudioSFXProcessor(GameObject parent)
    {
        this.parent = parent;
        sfxParent = new GameObject() { name = "SFX" };
        MoveToParent(sfxParent, this.parent);

        //Create the required number of inital effects. 
        for (int i = 0; i < initalEffectCount; i++)
        {
            Add();
        }
    }

    public void PlaySoundEffect(AE_AudioData data)
    {
        AE_SFX_OneShot _effect = Get();

        _effect.Clip = data.clip;
        _effect.Volume = data.volume;
        _effect.Loop = data.loop;
        _effect.Play();
    }

    public AE_SFX_OneShot Get()
    {
        foreach (AE_SFX_OneShot effect in effects)
        {
            if (effect.active == false && !effect.reserved)
            {
                return effect;
            }
        }

        return Add();
    }

    private AE_SFX_OneShot Add()
    {
        GameObject host = new GameObject();
        AE_SFX_OneShot _effect = host.AddComponent<AE_SFX_OneShot>();
        effects.Add(_effect);
        _effect.gameObject.name = "[AudioEffect# " + effects.Count + "]";
        MoveToParent(_effect.gameObject, sfxParent);
        return _effect;
    }

    private void MoveToParent(GameObject obj, GameObject parentTransform)
    {
        Scene audioManagerScene = parent.scene;
        SceneManager.MoveGameObjectToScene(obj, audioManagerScene);
        obj.transform.parent = parentTransform.transform;
    }

    public void Stop()
    {
        foreach (AE_SFX_OneShot sfx in effects)
        {
            if (!sfx.reserved) sfx.Reset();
        }
    }
}
