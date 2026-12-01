using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BCGF.AudioEngine
{
    [System.Serializable]
    public class AudioStreamProcessor
    {
        private GameObject parent;
        private GameObject channelParent;
        public int initialChannels = 4;
        public List<AudioStream> audioStreams = new List<AudioStream>();

        public AudioStreamProcessor(GameObject parent)
        {
            this.parent = parent;
            channelParent = new GameObject() { name = "Channels" };
            MoveToParent(channelParent, this.parent);

            //Create the initial audio stream channels. 
            for (int i = 0; i < initialChannels; i++)
                Add();
        }

        public void Add() => audioStreams.Add(CreateAudioStream());

        private AudioStream CreateAudioStream()
        {
            GameObject host = new GameObject();
            host.name = "[AudioChannel#" + audioStreams.Count + "]";
            AudioStream _channel = host.AddComponent<AudioStream>();
            _channel.source = host.GetComponent<AudioSource>();
            MoveToParent(host, channelParent);
            return _channel;
        }

        private void MoveToParent(GameObject obj, GameObject parentTransform)
        {
            Scene audioManagerScene = parent.scene;
            SceneManager.MoveGameObjectToScene(obj, audioManagerScene);
            obj.transform.parent = parentTransform.transform;
        }

        public AudioStream Get()
        {
            AudioStream channel = null;

            foreach (AudioStream c in audioStreams)
            {
                if (c.active == false && !c.source.isPlaying && !c.reserved)
                {
                    channel = c;
                    break;
                }
            }

            if (channel == null)
            {
                channel = CreateAudioStream();
            }

            return channel;
        }

        public void PlayBGM(AE_AudioData data)
        {
            AudioStream channel = Get();
            channel.Clip = data.clip;
            channel.Volume = data.volume;
            channel.Loop = data.loop;
            channel.Play();
        }

        public void Stop()
        {
            foreach (AudioStream channel in audioStreams)
            {
                channel.Stop();
            }
        }
    }
}