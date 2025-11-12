using UnityEngine;
using System.Collections.Generic;

namespace AudioManagement
{
    /// <summary>
    /// 音频源对象池，用于复用AudioSource以提高性能
    /// </summary>
    public class AudioSourcePool
    {
        /// <summary>对象池中可用的音频源</summary>
        private Stack<AudioSource> availablePool = new Stack<AudioSource>();

        /// <summary>对象池中所有的音频源</summary>
        private List<AudioSource> allAudioSources = new List<AudioSource>();

        /// <summary>对象池的容器</summary>
        private GameObject poolContainer;

        /// <summary>对象池的初始大小</summary>
        private int initialSize;

        /// <summary>对象池的最大大小</summary>
        private int maxSize;

        public AudioSourcePool(int initialSize = AudioConfig.POOL_INITIAL_SIZE, 
                               int maxSize = AudioConfig.POOL_MAX_SIZE)
        {
            this.initialSize = initialSize;
            this.maxSize = maxSize;
            Initialize();
        }

        /// <summary>
        /// 初始化对象池
        /// </summary>
        private void Initialize()
        {
            // 创建对象池容器
            poolContainer = new GameObject("AudioSourcePool");
            Object.DontDestroyOnLoad(poolContainer);

            // 创建初始的音频源
            for (int i = 0; i < initialSize; i++)
            {
                CreateNewAudioSource();
            }

            Debug.Log($"AudioSourcePool initialized with {initialSize} audio sources");
        }

        /// <summary>
        /// 创建新的音频源
        /// </summary>
        private AudioSource CreateNewAudioSource()
        {
            if (allAudioSources.Count >= maxSize)
            {
                Debug.LogWarning($"AudioSourcePool has reached max size: {maxSize}");
                return null;
            }

            GameObject audioSourceObject = new GameObject($"AudioSource_{allAudioSources.Count}");
            audioSourceObject.transform.SetParent(poolContainer.transform);
            
            AudioSource audioSource = audioSourceObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f; // 默认为2D音效

            allAudioSources.Add(audioSource);
            availablePool.Push(audioSource);

            return audioSource;
        }

        /// <summary>
        /// 获取一个音频源
        /// </summary>
        public AudioSource GetAudioSource()
        {
            AudioSource audioSource;

            if (availablePool.Count > 0)
            {
                audioSource = availablePool.Pop();
            }
            else if (allAudioSources.Count < maxSize)
            {
                audioSource = CreateNewAudioSource();
                if (audioSource == null)
                    return null;
            }
            else
            {
                Debug.LogWarning("No available audio sources in pool!");
                return null;
            }

            audioSource.gameObject.SetActive(true);
            return audioSource;
        }

        /// <summary>
        /// 归还音频源到对象池
        /// </summary>
        public void ReturnAudioSource(AudioSource audioSource)
        {
            if (audioSource == null) return;

            audioSource.Stop();
            audioSource.clip = null;
            audioSource.gameObject.SetActive(false);
            availablePool.Push(audioSource);
        }

        /// <summary>
        /// 获取对象池的可用数量
        /// </summary>
        public int GetAvailableCount() => availablePool.Count;

        /// <summary>
        /// 获取对象池的总数量
        /// </summary>
        public int GetTotalCount() => allAudioSources.Count;

        /// <summary>
        /// 清空对象池
        /// </summary>
        public void Clear()
        {
            foreach (var audioSource in allAudioSources)
            {
                if (audioSource != null && audioSource.gameObject != null)
                {
                    Object.Destroy(audioSource.gameObject);
                }
            }

            allAudioSources.Clear();
            availablePool.Clear();

            if (poolContainer != null)
            {
                Object.Destroy(poolContainer);
            }

            Debug.Log("AudioSourcePool cleared");
        }

        /// <summary>
        /// 扩展对象池大小
        /// </summary>
        public void Expand(int count)
        {
            int toAdd = Mathf.Min(count, maxSize - allAudioSources.Count);
            for (int i = 0; i < toAdd; i++)
            {
                CreateNewAudioSource();
            }

            Debug.Log($"AudioSourcePool expanded by {toAdd} sources");
        }
    }
}
