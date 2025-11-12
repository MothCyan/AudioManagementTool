using UnityEngine;

namespace AudioManagement
{
    /// <summary>
    /// 音量混合器，应用音量到AudioSource
    /// </summary>
    public class VolumeMixer
    {
        private readonly VolumeController volumeController;

        public VolumeMixer(VolumeController controller)
        {
            volumeController = controller;
            
            // 订阅音量改变事件
            volumeController.OnMasterVolumeChanged += RefreshAllAudioSources;
            volumeController.OnBGMVolumeChanged += RefreshAllAudioSources;
            volumeController.OnSFXVolumeChanged += RefreshAllAudioSources;
            volumeController.OnUIVolumeChanged += RefreshAllAudioSources;
            volumeController.OnMutedChanged += RefreshAllAudioSourcesOnMuted;
        }

        /// <summary>
        /// 应用音量到AudioSource
        /// </summary>
        public void ApplyVolume(AudioSource audioSource, AudioType audioType)
        {
            if (audioSource == null) return;

            float typeVolume = volumeController.GetTypeVolume(audioType);
            float finalVolume = volumeController.CalculateFinalVolume(typeVolume);
            audioSource.volume = finalVolume;
        }

        /// <summary>
        /// 刷新所有音频源的音量
        /// </summary>
        public void RefreshAllAudioSources(float volume = 0)
        {
            AudioSource[] allAudioSources = Object.FindObjectsOfType<AudioSource>();
            foreach (AudioSource audioSource in allAudioSources)
            {
                // 尝试从标签或名称获取音频类型
                AudioType audioType = GetAudioTypeFromSource(audioSource);
                ApplyVolume(audioSource, audioType);
            }
        }

        /// <summary>
        /// 处理静音改变事件的回调
        /// </summary>
        private void RefreshAllAudioSourcesOnMuted(bool muted)
        {
            RefreshAllAudioSources();
        }

        /// <summary>
        /// 从AudioSource获取音频类型
        /// </summary>
        private AudioType GetAudioTypeFromSource(AudioSource audioSource)
        {
            if (audioSource.CompareTag("BGM"))
                return AudioType.BGM;
            else if (audioSource.CompareTag("SFX"))
                return AudioType.SFX;
            else if (audioSource.CompareTag("UI"))
                return AudioType.UI;
            else if (audioSource.CompareTag("Audio3D"))
                return AudioType.Audio3D;
            else
                return AudioType.SFX;
        }

        /// <summary>
        /// 销毁时取消订阅
        /// </summary>
        public void Dispose()
        {
            volumeController.OnMasterVolumeChanged -= RefreshAllAudioSources;
            volumeController.OnBGMVolumeChanged -= RefreshAllAudioSources;
            volumeController.OnSFXVolumeChanged -= RefreshAllAudioSources;
            volumeController.OnUIVolumeChanged -= RefreshAllAudioSources;
            volumeController.OnMutedChanged -= RefreshAllAudioSourcesOnMuted;
        }
    }
}
