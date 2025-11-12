using UnityEngine;

namespace AudioManagement
{
    /// <summary>
    /// 完整功能演示和测试脚本
    /// </summary>
    public class AudioSystemDemo : MonoBehaviour
    {
        private AudioPlayQueue audioQueue;
        private AudioMixer audioMixer;
        private bool isPaused = false;

        private void Start()
        {
            InitializeAudioSystem();
            DisplayControls();
        }

        private void Update()
        {
            HandleInput();
        }

        /// <summary>
        /// 初始化音频系统
        /// </summary>
        private void InitializeAudioSystem()
        {
            // 获取AudioManager单例
            var audioManager = AudioManager.Instance;

            // 初始化音频队列和混音器
            audioQueue = new AudioPlayQueue(audioManager.GetComponent<AudioFactory>());
            audioMixer = new AudioMixer();

            Debug.Log("[AudioSystem] Demo initialized!");
            audioManager.PrintStatistics();
        }

        /// <summary>
        /// 处理键盘输入
        /// </summary>
        private void HandleInput()
        {
            var audioManager = AudioManager.Instance;

            // ===== 音乐控制 =====
            if (Input.GetKeyDown(KeyCode.B))
                TestBackgroundMusic(audioManager);

            if (Input.GetKeyDown(KeyCode.S))
                TestSoundEffect(audioManager);

            if (Input.GetKeyDown(KeyCode.U))
                TestUISound(audioManager);

            if (Input.GetKeyDown(KeyCode.T))
                Test3DSound(audioManager);

            // ===== 音量控制 =====
            if (Input.GetKeyDown(KeyCode.V))
                TestVolumeControl(audioManager);

            if (Input.GetKeyDown(KeyCode.M))
                TestMute(audioManager);

            // ===== 队列播放 =====
            if (Input.GetKeyDown(KeyCode.Q))
                TestQueuePlayback(audioManager);

            // ===== 播放控制 =====
            if (Input.GetKeyDown(KeyCode.Space))
                TestPlayControl(audioManager);

            // ===== 资源管理 =====
            if (Input.GetKeyDown(KeyCode.R))
                TestResourceManagement(audioManager);

            // ===== 统计信息 =====
            if (Input.GetKeyDown(KeyCode.P))
                audioManager.PrintStatistics();

            // ===== 高级功能 =====
            if (Input.GetKeyDown(KeyCode.A))
                TestAdvancedFeatures(audioManager);

            // ===== 清空所有 =====
            if (Input.GetKeyDown(KeyCode.C))
            {
                audioManager.StopAllBGM();
                audioManager.StopAllSFX();
                Debug.Log("[AudioSystem] All audio stopped!");
            }
        }

        /// <summary>
        /// 显示控制说明
        /// </summary>
        private void DisplayControls()
        {
            string controls = @"
========== Audio System Demo Controls ==========
B - Test Background Music
S - Test Sound Effect
U - Test UI Sound
T - Test 3D Sound
V - Test Volume Control
M - Test Mute
Q - Test Queue Playback
Space - Test Play Control
R - Test Resource Management
P - Print Statistics
A - Test Advanced Features
C - Clear All Sounds
================================================
";
            Debug.Log(controls);
        }

        /// <summary>
        /// 测试背景音乐
        /// </summary>
        private void TestBackgroundMusic(AudioManager audioManager)
        {
            Debug.Log("========== Testing Background Music ==========");
            
            // 播放BGM
            var bgm = audioManager.PlayBGM("BackgroundMusic", true, 0.7f);
            if (bgm != null)
            {
                Debug.Log($"BGM Playing: Clip={bgm.clip.name}, Duration={bgm.clip.length:F2}s");
            }
            else
            {
                Debug.LogWarning("Failed to play BGM - make sure 'BackgroundMusic' exists in Resources/Audio/BGM/");
            }
        }

        /// <summary>
        /// 测试音效
        /// </summary>
        private void TestSoundEffect(AudioManager audioManager)
        {
            Debug.Log("========== Testing Sound Effects ==========");
            
            var sfx = audioManager.PlaySFX("ButtonClick", 1f, false);
            if (sfx != null)
            {
                Debug.Log($"SFX Playing: Clip={sfx.clip.name}, Duration={sfx.clip.length:F2}s");
            }
            else
            {
                Debug.LogWarning("Failed to play SFX - make sure 'ButtonClick' exists in Resources/Audio/SFX/");
            }
        }

        /// <summary>
        /// 测试UI音效
        /// </summary>
        private void TestUISound(AudioManager audioManager)
        {
            Debug.Log("========== Testing UI Sound ==========");
            
            var uiSound = audioManager.PlayUISound("UIClick", 0.8f);
            if (uiSound != null)
            {
                Debug.Log($"UI Sound Playing: Clip={uiSound.clip.name}");
            }
            else
            {
                Debug.LogWarning("Failed to play UI Sound - make sure 'UIClick' exists in Resources/Audio/SFX/");
            }
        }

        /// <summary>
        /// 测试3D音效
        /// </summary>
        private void Test3DSound(AudioManager audioManager)
        {
            Debug.Log("========== Testing 3D Sound ==========");
            
            Vector3 soundPosition = transform.position + transform.forward * 10f;
            var sound3D = audioManager.Play3DSound("Explosion", soundPosition, 1f, false);
            
            if (sound3D != null)
            {
                Debug.Log($"3D Sound Playing at position: {soundPosition}");
                Vector3 listenerPos = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
                Debug.Log($"Distance from listener: {Vector3.Distance(listenerPos, soundPosition):F2}");
            }
            else
            {
                Debug.LogWarning("Failed to play 3D Sound - make sure 'Explosion' exists in Resources/Audio/SFX/");
            }
        }

        /// <summary>
        /// 测试音量控制
        /// </summary>
        private void TestVolumeControl(AudioManager audioManager)
        {
            Debug.Log("========== Testing Volume Control ==========");
            
            // 获取当前音量
            Debug.Log($"Current Master Volume: {audioManager.GetMasterVolume()}");
            Debug.Log($"Current BGM Volume: {audioManager.GetBGMVolume()}");
            Debug.Log($"Current SFX Volume: {audioManager.GetSFXVolume()}");
            Debug.Log($"Current UI Volume: {audioManager.GetUIVolume()}");
            
            // 设置新音量
            audioManager.SetMasterVolume(0.5f);
            audioManager.SetBGMVolume(0.6f);
            audioManager.SetSFXVolume(0.8f);
            audioManager.SetUIVolume(0.9f);
            
            Debug.Log("Volume adjusted!");
        }

        /// <summary>
        /// 测试静音
        /// </summary>
        private void TestMute(AudioManager audioManager)
        {
            Debug.Log("========== Testing Mute ==========");
            
            audioManager.ToggleMute();
            Debug.Log($"Muted: {audioManager.IsMuted()}");
        }

        /// <summary>
        /// 测试队列播放
        /// </summary>
        private void TestQueuePlayback(AudioManager audioManager)
        {
            Debug.Log("========== Testing Queue Playback ==========");
            
            audioQueue.Clear();
            audioQueue.Enqueue("UIClick", AudioType.UI, 1f);
            audioQueue.Enqueue("ButtonClick", AudioType.SFX, 0.8f);
            audioQueue.Enqueue("UIClick", AudioType.UI, 0.9f);
            
            Debug.Log($"Queue size: {audioQueue.GetQueueCount()}");
            audioQueue.Play();
            Debug.Log("Queue playback started!");
        }

        /// <summary>
        /// 测试播放控制
        /// </summary>
        private void TestPlayControl(AudioManager audioManager)
        {
            Debug.Log("========== Testing Play Control ==========");
            
            if (isPaused)
            {
                audioManager.ResumeAllSFX();
                Debug.Log("All SFX resumed!");
                isPaused = false;
            }
            else
            {
                audioManager.PauseAllSFX();
                Debug.Log("All SFX paused!");
                isPaused = true;
            }
        }

        /// <summary>
        /// 测试资源管理
        /// </summary>
        private void TestResourceManagement(AudioManager audioManager)
        {
            Debug.Log("========== Testing Resource Management ==========");
            
            var resourceManager = audioManager.GetResourceManager();
            resourceManager.PrintStatistics();
            
            // 预加载资源
            audioManager.PreloadAudio("BackgroundMusic", AudioType.BGM);
            Debug.Log("Preloading audio...");
        }

        /// <summary>
        /// 测试高级功能
        /// </summary>
        private void TestAdvancedFeatures(AudioManager audioManager)
        {
            Debug.Log("========== Testing Advanced Features ==========");
            
            // 打印对象池统计
            var (poolAvailable, poolTotal) = audioManager.GetPoolStatistics();
            Debug.Log($"Object Pool - Available: {poolAvailable}, Total: {poolTotal}");
            
            // 打印工厂统计
            var (bgmCount, sfxCount, audio3dCount) = audioManager.GetFactoryStatistics();
            Debug.Log($"Playing Audio - BGM: {bgmCount}, SFX: {sfxCount}, 3D: {audio3dCount}");
            
            // 打印资源内存
            var resourceManager = audioManager.GetResourceManager();
            Debug.Log($"Loaded Resources: {resourceManager.GetLoadedResourceCount()}");
            Debug.Log($"Memory Usage: {resourceManager.GetMemoryUsage():F2} MB");
        }
    }
}
