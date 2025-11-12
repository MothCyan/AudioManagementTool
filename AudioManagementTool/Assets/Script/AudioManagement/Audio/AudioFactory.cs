using UnityEngine;
using System.Collections.Generic;

namespace AudioManagement
{
    /// <summary>
    /// 音频工厂，负责统一生成和管理音频
    /// </summary>
    public class AudioFactory
    {
        /// <summary>音频源对象池</summary>
        private AudioSourcePool audioSourcePool;

        /// <summary>音频加载器</summary>
        private AudioLoader audioLoader;

        /// <summary>音量混合器</summary>
        private VolumeMixer volumeMixer;

        /// <summary>正在播放的背景音乐</summary>
        private Dictionary<string, AudioSource> bgmSources = new Dictionary<string, AudioSource>();

        /// <summary>正在播放的音效</summary>
        private List<AudioSource> sfxSources = new List<AudioSource>();

        /// <summary>3D音效源</summary>
        private List<AudioSource3D> audio3DSources = new List<AudioSource3D>();

        public AudioFactory(AudioSourcePool pool, AudioLoader loader, VolumeMixer mixer)
        {
            audioSourcePool = pool;
            audioLoader = loader;
            volumeMixer = mixer;
        }

        /// <summary>
        /// 播放背景音乐
        /// </summary>
        public AudioSource PlayBGM(string audioName, bool loop = true, float volume = 1f)
        {
            AudioClip clip = audioLoader.LoadAudio(audioName, AudioType.BGM);
            if (clip == null) return null;

            // 如果同名BGM已在播放，跳过
            if (bgmSources.ContainsKey(audioName) && bgmSources[audioName].isPlaying)
            {
                return bgmSources[audioName];
            }

            AudioSource audioSource = audioSourcePool.GetAudioSource();
            if (audioSource == null) return null;

            // 尝试设置标签，如果标签不存在则跳过
            //try { audioSource.tag = "BGM"; } catch { }
            audioSource.clip = clip;
            audioSource.loop = loop;
            audioSource.volume = volume;
            audioSource.spatialBlend = 0f; // 2D音效
            
            volumeMixer.ApplyVolume(audioSource, AudioType.BGM);
            audioSource.Play();

            if (bgmSources.ContainsKey(audioName))
                bgmSources[audioName] = audioSource;
            else
                bgmSources.Add(audioName, audioSource);

            Debug.Log($"Playing BGM: {audioName}");
            return audioSource;
        }

        /// <summary>
        /// 停止背景音乐
        /// </summary>
        public void StopBGM(string audioName)
        {
            if (bgmSources.ContainsKey(audioName))
            {
                AudioSource audioSource = bgmSources[audioName];
                audioSource.Stop();
                audioSourcePool.ReturnAudioSource(audioSource);
                bgmSources.Remove(audioName);
                Debug.Log($"Stopped BGM: {audioName}");
            }
        }

        /// <summary>
        /// 停止所有背景音乐
        /// </summary>
        public void StopAllBGM()
        {
            foreach (var bgm in bgmSources.Values)
            {
                if (bgm != null)
                {
                    bgm.Stop();
                    audioSourcePool.ReturnAudioSource(bgm);
                }
            }
            bgmSources.Clear();
        }

        /// <summary>
        /// 暂停指定背景音乐
        /// </summary>
        public void PauseBGM(string audioName)
        {
            if (bgmSources.ContainsKey(audioName))
            {
                AudioSource audioSource = bgmSources[audioName];
                if (audioSource != null && audioSource.isPlaying)
                {
                    audioSource.Pause();
                    Debug.Log($"Paused BGM: {audioName}");
                }
            }
        }

        /// <summary>
        /// 暂停所有背景音乐
        /// </summary>
        public void PauseAllBGM()
        {
            foreach (var bgm in bgmSources.Values)
            {
                if (bgm != null && bgm.isPlaying)
                {
                    bgm.Pause();
                }
            }
            Debug.Log("Paused all BGM");
        }

        /// <summary>
        /// 恢复指定背景音乐
        /// </summary>
        public void ResumeBGM(string audioName)
        {
            if (bgmSources.ContainsKey(audioName))
            {
                AudioSource audioSource = bgmSources[audioName];
                if (audioSource != null)
                {
                    audioSource.UnPause();
                    Debug.Log($"Resumed BGM: {audioName}");
                }
            }
        }

        /// <summary>
        /// 恢复所有背景音乐
        /// </summary>
        public void ResumeAllBGM()
        {
            foreach (var bgm in bgmSources.Values)
            {
                if (bgm != null)
                {
                    bgm.UnPause();
                }
            }
            Debug.Log("Resumed all BGM");
        }

        /// <summary>
        /// 播放音效
        /// </summary>
        public AudioSource PlaySFX(string audioName, float volume = 1f, bool loop = false)
        {
            AudioClip clip = audioLoader.LoadAudio(audioName, AudioType.SFX);
            if (clip == null) return null;

            AudioSource audioSource = audioSourcePool.GetAudioSource();
            if (audioSource == null) return null;

            // 尝试设置标签，如果标签不存在则跳过
            //try { audioSource.tag = "SFX"; } catch { }
            audioSource.clip = clip;
            audioSource.loop = loop;
            audioSource.volume = volume;
            audioSource.spatialBlend = 0f; // 2D音效
            
            volumeMixer.ApplyVolume(audioSource, AudioType.SFX);
            audioSource.Play();

            sfxSources.Add(audioSource);

            // 如果不循环，计划在播放完毕后回收
            if (!loop)
            {
                MonoBehaviour coroutineRunner = GetOrCreateCoroutineRunner();
                coroutineRunner.StartCoroutine(WaitForSoundEnd(audioSource, clip.length));
            }

            Debug.Log($"Playing SFX: {audioName}");
            return audioSource;
        }

        /// <summary>
        /// 播放UI音效
        /// </summary>
        public AudioSource PlayUISound(string audioName, float volume = 1f)
        {
            AudioClip clip = audioLoader.LoadAudio(audioName, AudioType.UI);
            if (clip == null) return null;

            AudioSource audioSource = audioSourcePool.GetAudioSource();
            if (audioSource == null) return null;

            // 尝试设置标签，如果标签不存在则跳过
            try { audioSource.tag = "UI"; } catch { }
            audioSource.clip = clip;
            audioSource.loop = false;
            audioSource.volume = volume;
            audioSource.spatialBlend = 0f;
            
            volumeMixer.ApplyVolume(audioSource, AudioType.UI);
            audioSource.Play();

            sfxSources.Add(audioSource);

            // 计划在播放完毕后回收
            MonoBehaviour coroutineRunner = GetOrCreateCoroutineRunner();
            coroutineRunner.StartCoroutine(WaitForSoundEnd(audioSource, clip.length));

            Debug.Log($"Playing UI Sound: {audioName}");
            return audioSource;
        }

        /// <summary>
        /// 播放3D音效
        /// </summary>
        public AudioSource3D Play3DSound(string audioName, Vector3 position, float volume = 1f, bool loop = false)
        {
            AudioClip clip = audioLoader.LoadAudio(audioName, AudioType.Audio3D);
            if (clip == null) return null;

            AudioSource audioSource = audioSourcePool.GetAudioSource();
            if (audioSource == null) return null;

            // 尝试设置标签，如果标签不存在则跳过
            try { audioSource.tag = "Audio3D"; } catch { }
            audioSource.clip = clip;
            audioSource.loop = loop;
            audioSource.volume = volume;
            audioSource.spatialBlend = 1f; // 3D音效
            audioSource.transform.position = position;

            volumeMixer.ApplyVolume(audioSource, AudioType.Audio3D);
            audioSource.Play();

            // 为3D音效创建虚拟Transform
            GameObject sourceObject = audioSource.gameObject;
            AudioSource3D audio3D = new AudioSource3D(audioSource, sourceObject.transform);
            audio3DSources.Add(audio3D);

            // 如果不循环，计划在播放完毕后回收
            if (!loop)
            {
                MonoBehaviour coroutineRunner = GetOrCreateCoroutineRunner();
                coroutineRunner.StartCoroutine(Wait3DSoundEnd(audio3D, clip.length));
            }

            Debug.Log($"Playing 3D Sound: {audioName} at {position}");
            return audio3D;
        }

        /// <summary>
        /// 播放3D音效（关联到对象）
        /// </summary>
        public AudioSource3D Play3DSoundAttached(string audioName, Transform owner, float volume = 1f, bool loop = false)
        {
            AudioClip clip = audioLoader.LoadAudio(audioName, AudioType.Audio3D);
            if (clip == null) return null;

            AudioSource audioSource = audioSourcePool.GetAudioSource();
            if (audioSource == null) return null;

            // 尝试设置标签，如果标签不存在则跳过
            try { audioSource.tag = "Audio3D"; } catch { }
            audioSource.clip = clip;
            audioSource.loop = loop;
            audioSource.volume = volume;
            audioSource.spatialBlend = 1f;
            audioSource.transform.position = owner.position;

            volumeMixer.ApplyVolume(audioSource, AudioType.Audio3D);
            audioSource.Play();

            AudioSource3D audio3D = new AudioSource3D(audioSource, owner);
            audio3DSources.Add(audio3D);

            if (!loop)
            {
                MonoBehaviour coroutineRunner = GetOrCreateCoroutineRunner();
                coroutineRunner.StartCoroutine(Wait3DSoundEnd(audio3D, clip.length));
            }

            return audio3D;
        }

        /// <summary>
        /// 停止音效
        /// </summary>
        public void StopSFX(AudioSource audioSource)
        {
            if (audioSource != null && sfxSources.Contains(audioSource))
            {
                audioSource.Stop();
                audioSourcePool.ReturnAudioSource(audioSource);
                sfxSources.Remove(audioSource);
            }
        }

        /// <summary>
        /// 停止所有音效
        /// </summary>
        public void StopAllSFX()
        {
            foreach (var sfx in sfxSources)
            {
                if (sfx != null)
                {
                    sfx.Stop();
                    audioSourcePool.ReturnAudioSource(sfx);
                }
            }
            sfxSources.Clear();
        }

        /// <summary>
        /// 停止3D音效
        /// </summary>
        public void Stop3DSound(AudioSource3D audio3D)
        {
            if (audio3D != null)
            {
                audio3D.Stop();
                audioSourcePool.ReturnAudioSource(audio3D.audioSource);
                audio3DSources.Remove(audio3D);
            }
        }

        /// <summary>
        /// 等待音效播放完毕
        /// </summary>
        private System.Collections.IEnumerator WaitForSoundEnd(AudioSource audioSource, float duration)
        {
            yield return new WaitForSeconds(duration);
            if (audioSource != null && sfxSources.Contains(audioSource))
            {
                audioSourcePool.ReturnAudioSource(audioSource);
                sfxSources.Remove(audioSource);
            }
        }

        /// <summary>
        /// 等待3D音效播放完毕
        /// </summary>
        private System.Collections.IEnumerator Wait3DSoundEnd(AudioSource3D audio3D, float duration)
        {
            yield return new WaitForSeconds(duration);
            if (audio3D != null)
            {
                audioSourcePool.ReturnAudioSource(audio3D.audioSource);
                audio3DSources.Remove(audio3D);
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
                Object.DontDestroyOnLoad(runnerObject);
            }

            MonoBehaviour runner = runnerObject.GetComponent<MonoBehaviour>();
            if (runner == null)
            {
                runner = runnerObject.AddComponent<AudioCoroutineRunner>();
            }

            return runner;
        }

        /// <summary>
        /// 暂停所有音效
        /// </summary>
        public void PauseAllSFX()
        {
            foreach (var sfx in sfxSources)
            {
                if (sfx != null && sfx.isPlaying)
                    sfx.Pause();
            }
        }

        /// <summary>
        /// 恢复所有音效
        /// </summary>
        public void ResumeAllSFX()
        {
            foreach (var sfx in sfxSources)
            {
                if (sfx != null)
                    sfx.UnPause();
            }
        }

        /// <summary>
        /// 清理所有音频
        /// </summary>
        public void Clear()
        {
            StopAllBGM();
            StopAllSFX();

            foreach (var audio3D in audio3DSources)
            {
                if (audio3D != null && audio3D.audioSource != null)
                {
                    audio3D.Stop();
                    audioSourcePool.ReturnAudioSource(audio3D.audioSource);
                }
            }
            audio3DSources.Clear();
        }

        /// <summary>
        /// 获取BGM数量
        /// </summary>
        public int GetBGMCount() => bgmSources.Count;

        /// <summary>
        /// 获取SFX数量
        /// </summary>
        public int GetSFXCount() => sfxSources.Count;

        /// <summary>
        /// 获取3D音效数量
        /// </summary>
        public int Get3DSoundCount() => audio3DSources.Count;
    }

    /// <summary>
    /// 协程运行器助手类
    /// </summary>
    public class AudioCoroutineRunner : MonoBehaviour
    {
    }
}
