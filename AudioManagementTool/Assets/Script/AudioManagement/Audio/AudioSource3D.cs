using UnityEngine;

namespace AudioManagement
{
    /// <summary>
    /// 3D音频源包装类
    /// </summary>
    public class AudioSource3D
    {
        /// <summary>音频源</summary>
        public AudioSource audioSource { get; private set; }

        /// <summary>音频所有者的Transform</summary>
        public Transform ownerTransform { get; private set; }

        /// <summary>是否正在播放</summary>
        public bool isPlaying { get; private set; }

        /// <summary>
        /// 创建3D音频源
        /// </summary>
        public AudioSource3D(AudioSource source, Transform owner)
        {
            audioSource = source;
            ownerTransform = owner;
            
            // 配置为3D音效
            if (audioSource != null)
            {
                audioSource.spatialBlend = 1f; // 完全3D
                audioSource.maxDistance = AudioConfig.MAX_DISTANCE_3D;
                audioSource.minDistance = AudioConfig.MIN_DISTANCE_3D;
                audioSource.dopplerLevel = 1f;
                audioSource.spread = 360f;
            }
        }

        /// <summary>
        /// 播放音效
        /// </summary>
        public void Play(AudioClip clip, float volume = 1f, bool loop = false)
        {
            if (audioSource == null) return;

            audioSource.clip = clip;
            audioSource.volume = volume;
            audioSource.loop = loop;
            audioSource.Play();
            isPlaying = true;
        }

        /// <summary>
        /// 停止播放
        /// </summary>
        public void Stop()
        {
            if (audioSource != null)
            {
                audioSource.Stop();
                isPlaying = false;
            }
        }

        /// <summary>
        /// 暂停播放
        /// </summary>
        public void Pause()
        {
            if (audioSource != null)
            {
                audioSource.Pause();
                isPlaying = false;
            }
        }

        /// <summary>
        /// 继续播放
        /// </summary>
        public void Resume()
        {
            if (audioSource != null)
            {
                audioSource.UnPause();
                isPlaying = true;
            }
        }

        /// <summary>
        /// 设置3D音效参数
        /// </summary>
        public void Set3DSettings(float minDistance, float maxDistance, float dopplerLevel = 1f)
        {
            if (audioSource == null) return;

            audioSource.minDistance = minDistance;
            audioSource.maxDistance = maxDistance;
            audioSource.dopplerLevel = dopplerLevel;
        }

        /// <summary>
        /// 更新3D音频位置
        /// </summary>
        public void UpdatePosition()
        {
            if (audioSource != null && ownerTransform != null)
            {
                audioSource.transform.position = ownerTransform.position;
            }
        }

        /// <summary>
        /// 获取音效时长
        /// </summary>
        public float GetDuration()
        {
            return audioSource?.clip?.length ?? 0f;
        }

        /// <summary>
        /// 获取当前播放时间
        /// </summary>
        public float GetTime()
        {
            return audioSource?.time ?? 0f;
        }

        /// <summary>
        /// 获取播放进度(0-1)
        /// </summary>
        public float GetProgress()
        {
            if (audioSource?.clip == null) return 0f;
            return audioSource.time / audioSource.clip.length;
        }

        /// <summary>
        /// 是否正在播放
        /// </summary>
        public bool IsPlaying()
        {
            return audioSource != null && audioSource.isPlaying;
        }
    }
}
