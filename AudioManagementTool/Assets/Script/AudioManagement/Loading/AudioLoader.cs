using UnityEngine;
using System.Collections.Generic;

namespace AudioManagement
{
    /// <summary>
    /// 音频加载器，负责从Resources文件夹加载音频
    /// </summary>
    public class AudioLoader
    {
        /// <summary>缓存加载过的音频</summary>
        private Dictionary<string, AudioClip> audioCache = new Dictionary<string, AudioClip>();

        /// <summary>
        /// 加载音频文件
        /// </summary>
        /// <param name="audioName">音频文件名（不包含.mp3/.wav等扩展名）</param>
        /// <param name="audioType">音频类型</param>
        /// <returns>加载的AudioClip，如果失败则返回null</returns>
        public AudioClip LoadAudio(string audioName, AudioType audioType)
        {
            if (string.IsNullOrEmpty(audioName))
            {
                Debug.LogError("Audio name cannot be null or empty!");
                return null;
            }

            // 检查缓存
            if (audioCache.ContainsKey(audioName))
            {
                Debug.Log($"Loading audio from cache: {audioName}");
                return audioCache[audioName];
            }

            // 构建加载路径
            string path = GetAudioPath(audioName, audioType);

            // 从Resources加载
            AudioClip clip = Resources.Load<AudioClip>(path);

            if (clip == null)
            {
                Debug.LogError($"Failed to load audio: {path}");
                return null;
            }

            // 缓存音频
            audioCache[audioName] = clip;
            Debug.Log($"Audio loaded successfully: {audioName}");

            return clip;
        }

        /// <summary>
        /// 批量加载音频
        /// </summary>
        public Dictionary<string, AudioClip> LoadAudios(List<string> audioNames, AudioType audioType)
        {
            Dictionary<string, AudioClip> loadedAudios = new Dictionary<string, AudioClip>();

            foreach (string audioName in audioNames)
            {
                AudioClip clip = LoadAudio(audioName, audioType);
                if (clip != null)
                {
                    loadedAudios[audioName] = clip;
                }
            }

            return loadedAudios;
        }

        /// <summary>
        /// 构建音频路径
        /// </summary>
        private string GetAudioPath(string audioName, AudioType audioType)
        {
            string basePath = audioType switch
            {
                AudioType.BGM => AudioConfig.BGM_RESOURCE_PATH,
                AudioType.SFX => AudioConfig.SFX_RESOURCE_PATH,
                AudioType.UI => AudioConfig.SFX_RESOURCE_PATH,
                AudioType.Audio3D => AudioConfig.SFX_RESOURCE_PATH,
                _ => AudioConfig.AUDIO_RESOURCE_PATH
            };

            return basePath + audioName;
        }

        /// <summary>
        /// 预加载音频（异步）
        /// </summary>
        public void PreloadAudio(string audioName, AudioType audioType, System.Action<AudioClip> onComplete)
        {
            if (audioCache.ContainsKey(audioName))
            {
                onComplete?.Invoke(audioCache[audioName]);
                return;
            }

            string path = GetAudioPath(audioName, audioType);
            ResourceRequest request = Resources.LoadAsync<AudioClip>(path);

            request.completed += (asyncOp) =>
            {
                AudioClip clip = request.asset as AudioClip;
                if (clip != null)
                {
                    audioCache[audioName] = clip;
                }
                onComplete?.Invoke(clip);
            };
        }

        /// <summary>
        /// 卸载单个音频
        /// </summary>
        public void UnloadAudio(string audioName)
        {
            if (audioCache.ContainsKey(audioName))
            {
                Resources.UnloadAsset(audioCache[audioName]);
                audioCache.Remove(audioName);
            }
        }

        /// <summary>
        /// 卸载所有音频
        /// </summary>
        public void UnloadAllAudios()
        {
            foreach (var audioClip in audioCache.Values)
            {
                Resources.UnloadAsset(audioClip);
            }
            audioCache.Clear();
        }

        /// <summary>
        /// 检查音频是否已加载
        /// </summary>
        public bool IsAudioLoaded(string audioName)
        {
            return audioCache.ContainsKey(audioName);
        }

        /// <summary>
        /// 获取缓存中的音频数量
        /// </summary>
        public int GetCacheCount() => audioCache.Count;
    }
}
