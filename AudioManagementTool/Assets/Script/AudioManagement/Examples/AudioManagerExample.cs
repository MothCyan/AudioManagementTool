using UnityEngine;

namespace AudioManagement
{
    /// <summary>
    /// 音频管理系统使用示例
    /// </summary>
    public class AudioManagerExample : MonoBehaviour
    {
        private void Start()
        {
            // 初始化示例
            InitializeAudioManager();
        }

        private void Update()
        {
            // 响应用户输入示例
            HandleAudioInput();
        }

        /// <summary>
        /// 初始化音频管理器
        /// </summary>
        private void InitializeAudioManager()
        {
            Debug.Log("Initializing AudioManager...");
            
            // 获取全局音频管理器实例（单例）
            // 第一次调用会自动创建
            var audioManager = AudioManager.Instance;

            // 打印系统统计信息
            audioManager.PrintStatistics();
        }

        /// <summary>
        /// 处理音频输入
        /// </summary>
        private void HandleAudioInput()
        {
            var audioManager = AudioManager.Instance;

            // 1: 播放背景音乐
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                Debug.Log("Playing BGM...");
                // 假设Resources/Audio/BGM文件夹中有music.mp3
                audioManager.PlayBGM("music", true, 0.8f);
            }

            // 2: 停止背景音乐
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                Debug.Log("Stopping BGM...");
                audioManager.StopAllBGM();
            }

            // 3: 播放音效
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                Debug.Log("Playing SFX...");
                // 假设Resources/Audio/SFX文件夹中有click.mp3
                audioManager.PlaySFX("click", 1f, false);
            }

            // 4: 播放UI音效
            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                Debug.Log("Playing UI Sound...");
                audioManager.PlayUISound("ui_click", 1f);
            }

            // 5: 播放3D音效
            if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                Debug.Log("Playing 3D Sound...");
                Vector3 soundPosition = transform.position + Vector3.forward * 10f;
                audioManager.Play3DSound("explosion", soundPosition, 1f, false);
            }

            // M: 切换静音
            if (Input.GetKeyDown(KeyCode.M))
            {
                audioManager.ToggleMute();
                Debug.Log($"Muted: {audioManager.IsMuted()}");
            }

            // +: 增加主音量
            if (Input.GetKeyDown(KeyCode.Plus))
            {
                float newVolume = audioManager.GetMasterVolume() + 0.1f;
                audioManager.SetMasterVolume(newVolume);
                Debug.Log($"Master Volume: {newVolume}");
            }

            // -: 降低主音量
            if (Input.GetKeyDown(KeyCode.Minus))
            {
                float newVolume = audioManager.GetMasterVolume() - 0.1f;
                audioManager.SetMasterVolume(newVolume);
                Debug.Log($"Master Volume: {newVolume}");
            }

            // P: 打印统计信息
            if (Input.GetKeyDown(KeyCode.P))
            {
                audioManager.PrintStatistics();
            }

            // U: 卸载所有音频
            if (Input.GetKeyDown(KeyCode.U))
            {
                Debug.Log("Unloading all audio resources...");
                audioManager.UnloadAllAudios();
            }
        }

        /// <summary>
        /// 播放背景音乐的示例方法
        /// </summary>
        public void PlayBackgroundMusic(string musicName)
        {
            AudioManager.Instance.PlayBGM(musicName, true, AudioManager.Instance.GetBGMVolume());
        }

        /// <summary>
        /// 播放音效的示例方法
        /// </summary>
        public void PlaySoundEffect(string sfxName, float volume = 1f)
        {
            AudioManager.Instance.PlaySFX(sfxName, volume);
        }

        /// <summary>
        /// 设置音量的示例方法
        /// </summary>
        public void SetVolume(float volume)
        {
            AudioManager.Instance.SetMasterVolume(Mathf.Clamp01(volume));
        }

        /// <summary>
        /// 播放按钮点击音效的示例
        /// </summary>
        public void OnButtonClicked()
        {
            AudioManager.Instance.PlayUISound("button_click");
        }
    }
}
