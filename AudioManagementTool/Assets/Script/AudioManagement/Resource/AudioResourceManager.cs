using UnityEngine;
using UnityEngine.Profiling;
using System.Collections.Generic;

namespace AudioManagement
{
    /// <summary>
    /// 音频资源管理器，负责管理音频资源的生命周期
    /// </summary>
    public class AudioResourceManager
    {
        /// <summary>加载的音频资源</summary>
        private Dictionary<string, AudioClip> loadedResources = new Dictionary<string, AudioClip>();

        /// <summary>资源引用计数</summary>
        private Dictionary<string, int> resourceRefCount = new Dictionary<string, int>();

        /// <summary>
        /// 加载音频资源
        /// </summary>
        public AudioClip LoadResource(string resourcePath)
        {
            if (loadedResources.ContainsKey(resourcePath))
            {
                IncrementRefCount(resourcePath);
                return loadedResources[resourcePath];
            }

            AudioClip clip = Resources.Load<AudioClip>(resourcePath);
            if (clip != null)
            {
                loadedResources[resourcePath] = clip;
                InitRefCount(resourcePath);
                Debug.Log($"Resource loaded: {resourcePath}");
            }
            else
            {
                Debug.LogError($"Failed to load resource: {resourcePath}");
            }

            return clip;
        }

        /// <summary>
        /// 卸载资源
        /// </summary>
        public void UnloadResource(string resourcePath)
        {
            if (!loadedResources.ContainsKey(resourcePath)) return;

            DecrementRefCount(resourcePath);

            if (GetRefCount(resourcePath) <= 0)
            {
                AudioClip clip = loadedResources[resourcePath];
                Resources.UnloadAsset(clip);
                loadedResources.Remove(resourcePath);
                resourceRefCount.Remove(resourcePath);
                Debug.Log($"Resource unloaded: {resourcePath}");
            }
        }

        /// <summary>
        /// 卸载所有资源
        /// </summary>
        public void UnloadAllResources()
        {
            var keys = new List<string>(loadedResources.Keys);
            foreach (var key in keys)
            {
                AudioClip clip = loadedResources[key];
                Resources.UnloadAsset(clip);
            }

            loadedResources.Clear();
            resourceRefCount.Clear();
            Resources.UnloadUnusedAssets();
            Debug.Log("All audio resources unloaded");
        }

        /// <summary>
        /// 获取资源
        /// </summary>
        public AudioClip GetResource(string resourcePath)
        {
            if (loadedResources.ContainsKey(resourcePath))
                return loadedResources[resourcePath];
            return null;
        }

        /// <summary>
        /// 检查资源是否已加载
        /// </summary>
        public bool IsResourceLoaded(string resourcePath)
        {
            return loadedResources.ContainsKey(resourcePath);
        }

        /// <summary>
        /// 预加载资源列表
        /// </summary>
        public void PreloadResources(List<string> resourcePaths)
        {
            foreach (var path in resourcePaths)
            {
                LoadResource(path);
            }
        }

        /// <summary>
        /// 获取已加载资源数量
        /// </summary>
        public int GetLoadedResourceCount()
        {
            return loadedResources.Count;
        }

        /// <summary>
        /// 获取资源的引用计数
        /// </summary>
        public int GetRefCount(string resourcePath)
        {
            return resourceRefCount.ContainsKey(resourcePath) ? resourceRefCount[resourcePath] : 0;
        }

        /// <summary>
        /// 初始化引用计数
        /// </summary>
        private void InitRefCount(string resourcePath)
        {
            if (!resourceRefCount.ContainsKey(resourcePath))
                resourceRefCount[resourcePath] = 1;
        }

        /// <summary>
        /// 增加引用计数
        /// </summary>
        private void IncrementRefCount(string resourcePath)
        {
            if (resourceRefCount.ContainsKey(resourcePath))
                resourceRefCount[resourcePath]++;
            else
                resourceRefCount[resourcePath] = 1;
        }

        /// <summary>
        /// 减少引用计数
        /// </summary>
        private void DecrementRefCount(string resourcePath)
        {
            if (resourceRefCount.ContainsKey(resourcePath))
                resourceRefCount[resourcePath]--;
        }

        /// <summary>
        /// 获取内存使用情况
        /// </summary>
        public float GetMemoryUsage()
        {
            float totalSize = 0f;
            foreach (var clip in loadedResources.Values)
            {
                totalSize += Profiler.GetRuntimeMemorySizeLong(clip) / 1024f / 1024f; // Convert to MB
            }
            return totalSize;
        }

        /// <summary>
        /// 打印资源统计信息
        /// </summary>
        public void PrintStatistics()
        {
            Debug.Log("========== Audio Resource Statistics ==========");
            Debug.Log($"Total Loaded Resources: {loadedResources.Count}");
            Debug.Log($"Memory Usage: {GetMemoryUsage():F2} MB");
            
            foreach (var kvp in loadedResources)
            {
                Debug.Log($"  - {kvp.Key}: RefCount={GetRefCount(kvp.Key)}, Duration={kvp.Value.length:F2}s");
            }
            Debug.Log("==============================================");
        }
    }
}
