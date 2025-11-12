using UnityEngine;

namespace AudioManagement
{
    /// <summary>
    /// 全局音频管理器，单例模式
    /// 协调所有音频管理模块
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        /// <summary>单例实例</summary>
        private static AudioManager instance;

        /// <summary>音量控制器</summary>
        private VolumeController volumeController;

        /// <summary>音量混合器</summary>
        private VolumeMixer volumeMixer;

        /// <summary>音频加载器</summary>
        private AudioLoader audioLoader;

        /// <summary>音频对象池</summary>
        private AudioSourcePool audioSourcePool;

        /// <summary>音频工厂</summary>
        private AudioFactory audioFactory;

        /// <summary>资源管理器</summary>
        private AudioResourceManager resourceManager;

        public static AudioManager Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject audioManagerObject = new GameObject("AudioManager");
                    instance = audioManagerObject.AddComponent<AudioManager>();
                    DontDestroyOnLoad(audioManagerObject);
                }
                return instance;
            }
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            Initialize();
        }

        /// <summary>
        /// 初始化所有模块
        /// </summary>
        private void Initialize()
        {
            // 创建各个模块
            volumeController = gameObject.AddComponent<VolumeController>();
            volumeMixer = new VolumeMixer(volumeController);
            audioLoader = new AudioLoader();
            audioSourcePool = new AudioSourcePool(
                AudioConfig.POOL_INITIAL_SIZE,
                AudioConfig.POOL_MAX_SIZE
            );
            audioFactory = new AudioFactory(audioSourcePool, audioLoader, volumeMixer);
            resourceManager = new AudioResourceManager();

            Debug.Log("AudioManager initialized successfully!");
        }

        // ==================== 音量控制相关 ====================

        /// <summary>
        /// 设置全局音量
        /// </summary>
        public void SetMasterVolume(float volume)
        {
            volumeController.SetMasterVolume(volume);
        }

        /// <summary>
        /// 获取全局音量
        /// </summary>
        public float GetMasterVolume()
        {
            return volumeController.GetMasterVolume();
        }

        /// <summary>
        /// 设置背景音乐音量
        /// </summary>
        public void SetBGMVolume(float volume)
        {
            volumeController.SetBGMVolume(volume);
        }

        /// <summary>
        /// 获取背景音乐音量
        /// </summary>
        public float GetBGMVolume()
        {
            return volumeController.GetBGMVolume();
        }

        /// <summary>
        /// 设置音效音量
        /// </summary>
        public void SetSFXVolume(float volume)
        {
            volumeController.SetSFXVolume(volume);
        }

        /// <summary>
        /// 获取音效音量
        /// </summary>
        public float GetSFXVolume()
        {
            return volumeController.GetSFXVolume();
        }

        /// <summary>
        /// 设置UI音效音量
        /// </summary>
        public void SetUIVolume(float volume)
        {
            volumeController.SetUIVolume(volume);
        }

        /// <summary>
        /// 获取UI音效音量
        /// </summary>
        public float GetUIVolume()
        {
            return volumeController.GetUIVolume();
        }

        /// <summary>
        /// 设置静音
        /// </summary>
        public void SetMuted(bool muted)
        {
            volumeController.SetMuted(muted);
        }

        /// <summary>
        /// 获取是否静音
        /// </summary>
        public bool IsMuted()
        {
            return volumeController.IsMuted();
        }

        /// <summary>
        /// 切换静音
        /// </summary>
        public void ToggleMute()
        {
            volumeController.ToggleMute();
        }

        // ==================== 背景音乐相关 ====================

        /// <summary>
        /// 播放背景音乐
        /// </summary>
        public AudioSource PlayBGM(string audioName, bool loop = true, float volume = 1f)
        {
            return audioFactory.PlayBGM(audioName, loop, volume);
        }

        /// <summary>
        /// 停止背景音乐
        /// </summary>
        public void StopBGM(string audioName)
        {
            audioFactory.StopBGM(audioName);
        }

        /// <summary>
        /// 停止所有背景音乐
        /// </summary>
        public void StopAllBGM()
        {
            audioFactory.StopAllBGM();
        }

        /// <summary>
        /// 暂停指定背景音乐
        /// </summary>
        public void PauseBGM(string audioName)
        {
            audioFactory.PauseBGM(audioName);
        }

        /// <summary>
        /// 暂停所有背景音乐
        /// </summary>
        public void PauseAllBGM()
        {
            audioFactory.PauseAllBGM();
        }

        /// <summary>
        /// 恢复指定背景音乐
        /// </summary>
        public void ResumeBGM(string audioName)
        {
            audioFactory.ResumeBGM(audioName);
        }

        /// <summary>
        /// 恢复所有背景音乐
        /// </summary>
        public void ResumeAllBGM()
        {
            audioFactory.ResumeAllBGM();
        }

        // ==================== 音效相关 ====================

        /// <summary>
        /// 播放音效
        /// </summary>
        public AudioSource PlaySFX(string audioName, float volume = 1f, bool loop = false)
        {
            return audioFactory.PlaySFX(audioName, volume, loop);
        }

        /// <summary>
        /// 播放UI音效
        /// </summary>
        public AudioSource PlayUISound(string audioName, float volume = 1f)
        {
            return audioFactory.PlayUISound(audioName, volume);
        }

        /// <summary>
        /// 停止所有音效
        /// </summary>
        public void StopAllSFX()
        {
            audioFactory.StopAllSFX();
        }

        /// <summary>
        /// 暂停所有音效
        /// </summary>
        public void PauseAllSFX()
        {
            audioFactory.PauseAllSFX();
        }

        /// <summary>
        /// 恢复所有音效
        /// </summary>
        public void ResumeAllSFX()
        {
            audioFactory.ResumeAllSFX();
        }

        // ==================== 3D音效相关 ====================

        /// <summary>
        /// 播放3D音效
        /// </summary>
        public AudioSource3D Play3DSound(string audioName, Vector3 position, float volume = 1f, bool loop = false)
        {
            return audioFactory.Play3DSound(audioName, position, volume, loop);
        }

        /// <summary>
        /// 播放3D音效（关联到对象）
        /// </summary>
        public AudioSource3D Play3DSoundAttached(string audioName, Transform owner, float volume = 1f, bool loop = false)
        {
            return audioFactory.Play3DSoundAttached(audioName, owner, volume, loop);
        }

        /// <summary>
        /// 停止3D音效
        /// </summary>
        public void Stop3DSound(AudioSource3D audio3D)
        {
            audioFactory.Stop3DSound(audio3D);
        }

        // ==================== 资源管理相关 ====================

        /// <summary>
        /// 预加载音频资源
        /// </summary>
        public void PreloadAudio(string audioName, AudioType audioType)
        {
            audioLoader.PreloadAudio(audioName, audioType, (clip) =>
            {
                if (clip != null)
                {
                    Debug.Log($"Audio preloaded: {audioName}");
                }
            });
        }

        /// <summary>
        /// 卸载音频资源
        /// </summary>
        public void UnloadAudio(string audioName)
        {
            audioLoader.UnloadAudio(audioName);
        }

        /// <summary>
        /// 卸载所有音频资源
        /// </summary>
        public void UnloadAllAudios()
        {
            audioFactory.Clear();
            audioLoader.UnloadAllAudios();
            resourceManager.UnloadAllResources();
        }

        /// <summary>
        /// 获取资源管理器
        /// </summary>
        public AudioResourceManager GetResourceManager()
        {
            return resourceManager;
        }

        /// <summary>
        /// 获取对象池统计信息
        /// </summary>
        public (int available, int total) GetPoolStatistics()
        {
            return (audioSourcePool.GetAvailableCount(), audioSourcePool.GetTotalCount());
        }

        /// <summary>
        /// 获取工厂统计信息
        /// </summary>
        public (int bgm, int sfx, int audio3d) GetFactoryStatistics()
        {
            return (audioFactory.GetBGMCount(), audioFactory.GetSFXCount(), audioFactory.Get3DSoundCount());
        }

        /// <summary>
        /// 打印全部统计信息
        /// </summary>
        public void PrintStatistics()
        {
            Debug.Log("========== Audio System Statistics ==========");
            Debug.Log($"Master Volume: {GetMasterVolume()}");
            Debug.Log($"BGM Volume: {GetBGMVolume()}");
            Debug.Log($"SFX Volume: {GetSFXVolume()}");
            Debug.Log($"UI Volume: {GetUIVolume()}");
            Debug.Log($"Muted: {IsMuted()}");

            var (poolAvailable, poolTotal) = GetPoolStatistics();
            Debug.Log($"Pool: {poolAvailable}/{poolTotal} available");

            var (bgm, sfx, audio3d) = GetFactoryStatistics();
            Debug.Log($"Playing Audio - BGM: {bgm}, SFX: {sfx}, 3D: {audio3d}");

            resourceManager.PrintStatistics();
            Debug.Log("=============================================");
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                audioFactory.Clear();
                audioSourcePool.Clear();
                audioLoader.UnloadAllAudios();
                resourceManager.UnloadAllResources();
                
                if (volumeMixer != null)
                    volumeMixer.Dispose();

                instance = null;
            }
        }
    }
}
