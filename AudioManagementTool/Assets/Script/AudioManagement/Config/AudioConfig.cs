using UnityEngine;

namespace AudioManagement
{
    /// <summary>
    /// 音频配置类，定义音频系统的配置参数
    /// </summary>
    public class AudioConfig
    {
        /// <summary>
        /// 音频源对象池的初始大小
        /// </summary>
        public const int POOL_INITIAL_SIZE = 10;

        /// <summary>
        /// 音频源对象池的最大大小
        /// </summary>
        public const int POOL_MAX_SIZE = 50;

        /// <summary>
        /// 背景音乐最大数量
        /// </summary>
        public const int MAX_BGM_COUNT = 2;

        /// <summary>
        /// 音效最大数量
        /// </summary>
        public const int MAX_SFX_COUNT = 10;

        /// <summary>
        /// 3D音频最大距离
        /// </summary>
        public const float MAX_DISTANCE_3D = 500f;

        /// <summary>
        /// 3D音频最小距离
        /// </summary>
        public const float MIN_DISTANCE_3D = 1f;

        /// <summary>
        /// 音频资源加载路径
        /// </summary>
        public const string AUDIO_RESOURCE_PATH = "Audio/";

        /// <summary>
        /// 背景音乐加载路径
        /// </summary>
        public const string BGM_RESOURCE_PATH = "Audio/BGM/";

        /// <summary>
        /// 音效加载路径
        /// </summary>
        public const string SFX_RESOURCE_PATH = "Audio/SFX/";
    }

    /// <summary>
    /// 音频类型枚举
    /// </summary>
    public enum AudioType
    {
        /// <summary>背景音乐</summary>
        BGM = 0,
        /// <summary>音效</summary>
        SFX = 1,
        /// <summary>UI音效</summary>
        UI = 2,
        /// <summary>3D音效</summary>
        Audio3D = 3
    }

    /// <summary>
    /// 音频播放状态枚举
    /// </summary>
    public enum AudioPlayState
    {
        /// <summary>停止</summary>
        Stop = 0,
        /// <summary>播放中</summary>
        Playing = 1,
        /// <summary>暂停</summary>
        Paused = 2
    }
}
