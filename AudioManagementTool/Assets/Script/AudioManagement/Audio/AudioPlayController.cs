using UnityEngine;
using System;
using System.Collections;

namespace AudioManagement
{
    /// <summary>
    /// 音频播放控制器，提供淡入淡出等高级功能
    /// </summary>
    public class AudioPlayController
    {
        private AudioSource audioSource;
        private MonoBehaviour coroutineRunner;
        private float originalVolume;

        public AudioPlayController(AudioSource source)
        {
            audioSource = source;
            originalVolume = source.volume;
            coroutineRunner = GetOrCreateCoroutineRunner();
        }

        /// <summary>
        /// 淡入音频
        /// </summary>
        public void FadeIn(float duration)
        {
            if (coroutineRunner != null)
            {
                coroutineRunner.StopCoroutine(FadeAudio(duration, 0, originalVolume));
                coroutineRunner.StartCoroutine(FadeAudio(duration, 0, originalVolume));
            }
        }

        /// <summary>
        /// 淡出音频
        /// </summary>
        public void FadeOut(float duration)
        {
            if (coroutineRunner != null)
            {
                coroutineRunner.StopCoroutine(FadeAudio(duration, originalVolume, 0));
                coroutineRunner.StartCoroutine(FadeAudio(duration, originalVolume, 0));
            }
        }

        /// <summary>
        /// 淡入淡出切换
        /// </summary>
        public void CrossFade(float duration)
        {
            FadeOut(duration);
        }

        /// <summary>
        /// 淡化音频（内部协程）
        /// </summary>
        private IEnumerator FadeAudio(float duration, float startVolume, float endVolume)
        {
            if (audioSource == null) yield break;

            float elapsedTime = 0;
            while (elapsedTime < duration)
            {
                elapsedTime += Time.deltaTime;
                audioSource.volume = Mathf.Lerp(startVolume, endVolume, elapsedTime / duration);
                yield return null;
            }

            audioSource.volume = endVolume;
        }

        /// <summary>
        /// 获取或创建协程运行器
        /// </summary>
        private MonoBehaviour GetOrCreateCoroutineRunner()
        {
            GameObject runnerObject = GameObject.Find("AudioCoroutineRunner");
            if (runnerObject == null)
            {
                runnerObject = new GameObject("AudioCoroutineRunner");
                UnityEngine.Object.DontDestroyOnLoad(runnerObject);
            }

            MonoBehaviour runner = runnerObject.GetComponent<MonoBehaviour>();
            if (runner == null)
            {
                runner = runnerObject.AddComponent<AudioCoroutineRunner>();
            }

            return runner;
        }

        /// <summary>
        /// 设置音频播放速度
        /// </summary>
        public void SetPlaySpeed(float speed)
        {
            if (audioSource != null)
                audioSource.pitch = speed;
        }

        /// <summary>
        /// 获取音频播放速度
        /// </summary>
        public float GetPlaySpeed()
        {
            return audioSource?.pitch ?? 1f;
        }

        /// <summary>
        /// 设置音频时间位置
        /// </summary>
        public void SetTime(float time)
        {
            if (audioSource != null)
                audioSource.time = Mathf.Clamp(time, 0, audioSource.clip.length);
        }

        /// <summary>
        /// 获取音频当前时间
        /// </summary>
        public float GetTime()
        {
            return audioSource?.time ?? 0;
        }
    }

    /// <summary>
    /// 音频播放队列管理器，可以按顺序播放多个音效
    /// </summary>
    public class AudioPlayQueue
    {
        private System.Collections.Generic.Queue<AudioQueueItem> playQueue = 
            new System.Collections.Generic.Queue<AudioQueueItem>();
        private MonoBehaviour coroutineRunner;
        private AudioFactory audioFactory;

        public AudioPlayQueue(AudioFactory factory)
        {
            audioFactory = factory;
            coroutineRunner = GetOrCreateCoroutineRunner();
        }

        /// <summary>
        /// 添加音频到队列
        /// </summary>
        public void Enqueue(string audioName, AudioType audioType = AudioType.SFX, float volume = 1f)
        {
            playQueue.Enqueue(new AudioQueueItem
            {
                audioName = audioName,
                audioType = audioType,
                volume = volume
            });
        }

        /// <summary>
        /// 开始播放队列中的音频
        /// </summary>
        public void Play()
        {
            if (coroutineRunner != null)
                coroutineRunner.StartCoroutine(PlayQueueCoroutine());
        }

        /// <summary>
        /// 清空队列
        /// </summary>
        public void Clear()
        {
            playQueue.Clear();
        }

        /// <summary>
        /// 获取队列中的音频数量
        /// </summary>
        public int GetQueueCount()
        {
            return playQueue.Count;
        }

        /// <summary>
        /// 播放队列协程
        /// </summary>
        private IEnumerator PlayQueueCoroutine()
        {
            while (playQueue.Count > 0)
            {
                AudioQueueItem item = playQueue.Dequeue();

                AudioSource audioSource = null;
                if (item.audioType == AudioType.BGM)
                {
                    audioSource = audioFactory.PlayBGM(item.audioName, false, item.volume);
                }
                else if (item.audioType == AudioType.SFX)
                {
                    audioSource = audioFactory.PlaySFX(item.audioName, item.volume, false);
                }
                else if (item.audioType == AudioType.UI)
                {
                    audioSource = audioFactory.PlayUISound(item.audioName, item.volume);
                }

                if (audioSource != null)
                {
                    float duration = audioSource.clip.length / audioSource.pitch;
                    yield return new WaitForSeconds(duration);
                }
                else
                {
                    yield return new WaitForSeconds(0.1f);
                }
            }
        }

        /// <summary>
        /// 获取或创建协程运行器
        /// </summary>
        private MonoBehaviour GetOrCreateCoroutineRunner()
        {
            GameObject runnerObject = GameObject.Find("AudioCoroutineRunner");
            if (runnerObject == null)
            {
                runnerObject = new GameObject("AudioCoroutineRunner");
                UnityEngine.Object.DontDestroyOnLoad(runnerObject);
            }

            MonoBehaviour runner = runnerObject.GetComponent<MonoBehaviour>();
            if (runner == null)
            {
                runner = runnerObject.AddComponent<AudioCoroutineRunner>();
            }

            return runner;
        }
    }

    /// <summary>
    /// 音频队列项
    /// </summary>
    public struct AudioQueueItem
    {
        public string audioName;
        public AudioType audioType;
        public float volume;
    }

    /// <summary>
    /// 音频混音器，支持多个音频源的实时处理
    /// </summary>
    public class AudioMixer
    {
        private System.Collections.Generic.Dictionary<string, AudioSource> mixingSources = 
            new System.Collections.Generic.Dictionary<string, AudioSource>();

        /// <summary>
        /// 添加音源到混音器
        /// </summary>
        public void AddSource(string name, AudioSource source)
        {
            if (source != null)
            {
                mixingSources[name] = source;
            }
        }

        /// <summary>
        /// 移除音源
        /// </summary>
        public void RemoveSource(string name)
        {
            mixingSources.Remove(name);
        }

        /// <summary>
        /// 设置所有音源的音量
        /// </summary>
        public void SetAllVolume(float volume)
        {
            foreach (var source in mixingSources.Values)
            {
                if (source != null)
                    source.volume = volume;
            }
        }

        /// <summary>
        /// 设置特定音源的音量
        /// </summary>
        public void SetSourceVolume(string name, float volume)
        {
            if (mixingSources.ContainsKey(name) && mixingSources[name] != null)
            {
                mixingSources[name].volume = volume;
            }
        }

        /// <summary>
        /// 暂停所有音源
        /// </summary>
        public void PauseAll()
        {
            foreach (var source in mixingSources.Values)
            {
                if (source != null && source.isPlaying)
                    source.Pause();
            }
        }

        /// <summary>
        /// 继续播放所有音源
        /// </summary>
        public void ResumeAll()
        {
            foreach (var source in mixingSources.Values)
            {
                if (source != null && !source.isPlaying)
                    source.UnPause();
            }
        }

        /// <summary>
        /// 停止所有音源
        /// </summary>
        public void StopAll()
        {
            foreach (var source in mixingSources.Values)
            {
                if (source != null)
                    source.Stop();
            }
        }

        /// <summary>
        /// 获取音源数量
        /// </summary>
        public int GetSourceCount()
        {
            return mixingSources.Count;
        }
    }
}
