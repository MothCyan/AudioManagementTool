using UnityEngine;

namespace AudioManagement
{
    /// <summary>
    /// 音量控制器，负责管理不同音频类型的音量
    /// </summary>
    public class VolumeController : MonoBehaviour
    {
        /// <summary>全局音量 (0-1)</summary>
        private float masterVolume = 1f;

        /// <summary>背景音乐音量 (0-1)</summary>
        private float bgmVolume = 0.8f;

        /// <summary>音效音量 (0-1)</summary>
        private float sfxVolume = 1f;

        /// <summary>UI音效音量 (0-1)</summary>
        private float uiVolume = 1f;

        /// <summary>是否静音</summary>
        private bool isMuted = false;

        /// <summary>音量改变事件</summary>
        public event System.Action<float> OnMasterVolumeChanged;
        public event System.Action<float> OnBGMVolumeChanged;
        public event System.Action<float> OnSFXVolumeChanged;
        public event System.Action<float> OnUIVolumeChanged;
        public event System.Action<bool> OnMutedChanged;

        /// <summary>
        /// 设置全局音量
        /// </summary>
        /// <param name="volume">音量值 (0-1)</param>
        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            OnMasterVolumeChanged?.Invoke(masterVolume);
        }

        /// <summary>
        /// 获取全局音量
        /// </summary>
        public float GetMasterVolume() => masterVolume;

        /// <summary>
        /// 设置背景音乐音量
        /// </summary>
        /// <param name="volume">音量值 (0-1)</param>
        public void SetBGMVolume(float volume)
        {
            bgmVolume = Mathf.Clamp01(volume);
            OnBGMVolumeChanged?.Invoke(bgmVolume);
        }

        /// <summary>
        /// 获取背景音乐音量
        /// </summary>
        public float GetBGMVolume() => bgmVolume;

        /// <summary>
        /// 设置音效音量
        /// </summary>
        /// <param name="volume">音量值 (0-1)</param>
        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            OnSFXVolumeChanged?.Invoke(sfxVolume);
        }

        /// <summary>
        /// 获取音效音量
        /// </summary>
        public float GetSFXVolume() => sfxVolume;

        /// <summary>
        /// 设置UI音效音量
        /// </summary>
        /// <param name="volume">音量值 (0-1)</param>
        public void SetUIVolume(float volume)
        {
            uiVolume = Mathf.Clamp01(volume);
            OnUIVolumeChanged?.Invoke(uiVolume);
        }

        /// <summary>
        /// 获取UI音效音量
        /// </summary>
        public float GetUIVolume() => uiVolume;

        /// <summary>
        /// 获取指定类型的音量
        /// </summary>
        public float GetTypeVolume(AudioType audioType)
        {
            return audioType switch
            {
                AudioType.BGM => bgmVolume,
                AudioType.SFX => sfxVolume,
                AudioType.UI => uiVolume,
                AudioType.Audio3D => sfxVolume,
                _ => 1f
            };
        }

        /// <summary>
        /// 设置静音
        /// </summary>
        public void SetMuted(bool muted)
        {
            isMuted = muted;
            OnMutedChanged?.Invoke(isMuted);
        }

        /// <summary>
        /// 获取是否静音
        /// </summary>
        public bool IsMuted() => isMuted;

        /// <summary>
        /// 切换静音状态
        /// </summary>
        public void ToggleMute()
        {
            SetMuted(!isMuted);
        }

        /// <summary>
        /// 计算最终音量 (考虑全局和静音状态)
        /// </summary>
        public float CalculateFinalVolume(float typeVolume)
        {
            if (isMuted) return 0f;
            return masterVolume * typeVolume;
        }

        /// <summary>
        /// 重置所有音量为默认值
        /// </summary>
        public void ResetToDefault()
        {
            SetMasterVolume(1f);
            SetBGMVolume(0.8f);
            SetSFXVolume(1f);
            SetUIVolume(1f);
            SetMuted(false);
        }
    }
}
