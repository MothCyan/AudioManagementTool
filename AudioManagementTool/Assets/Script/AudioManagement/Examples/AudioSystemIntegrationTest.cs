using UnityEngine;

namespace AudioManagement
{
    /// <summary>
    /// 音频系统集成测试脚本
    /// 用于验证所有功能是否正常工作
    /// </summary>
    public class AudioSystemIntegrationTest : MonoBehaviour
    {
        [SerializeField] private bool runTestsOnStart = true;
        private int testsPassed = 0;
        private int testsFailed = 0;

        private void Start()
        {
            if (runTestsOnStart)
            {
                RunAllTests();
            }
        }

        /// <summary>
        /// 运行所有测试
        /// </summary>
        public void RunAllTests()
        {
            Debug.Log("========== Audio System Integration Tests Start ==========");
            
            TestAudioManagerSingleton();
            TestVolumeController();
            TestAudioLoading();
            TestAudioSourcePool();
            TestAudioFactory();
            TestResourceManager();
            TestIntegration();

            PrintTestResults();
        }

        /// <summary>
        /// 测试AudioManager单例
        /// </summary>
        private void TestAudioManagerSingleton()
        {
            Debug.Log("[TEST] AudioManager Singleton");
            
            try
            {
                var instance1 = AudioManager.Instance;
                var instance2 = AudioManager.Instance;
                
                Assert(instance1 != null, "Instance 1 is not null");
                Assert(instance2 != null, "Instance 2 is not null");
                Assert(instance1 == instance2, "Both instances are the same");
                
                PassedTest("AudioManager Singleton");
            }
            catch (System.Exception ex)
            {
                FailedTest("AudioManager Singleton", ex.Message);
            }
        }

        /// <summary>
        /// 测试音量控制器
        /// </summary>
        private void TestVolumeController()
        {
            Debug.Log("[TEST] VolumeController");
            
            try
            {
                var audioManager = AudioManager.Instance;
                var volumeController = audioManager.GetComponent<VolumeController>();
                
                Assert(volumeController != null, "VolumeController exists");
                
                // 测试主音量
                audioManager.SetMasterVolume(0.5f);
                Assert(audioManager.GetMasterVolume() == 0.5f, "Master volume set correctly");
                
                // 测试BGM音量
                audioManager.SetBGMVolume(0.7f);
                Assert(audioManager.GetBGMVolume() == 0.7f, "BGM volume set correctly");
                
                // 测试SFX音量
                audioManager.SetSFXVolume(0.8f);
                Assert(audioManager.GetSFXVolume() == 0.8f, "SFX volume set correctly");
                
                // 测试静音
                audioManager.SetMuted(true);
                Assert(audioManager.IsMuted() == true, "Mute works");
                audioManager.SetMuted(false);
                
                PassedTest("VolumeController");
            }
            catch (System.Exception ex)
            {
                FailedTest("VolumeController", ex.Message);
            }
        }

        /// <summary>
        /// 测试音频加载
        /// </summary>
        private void TestAudioLoading()
        {
            Debug.Log("[TEST] AudioLoader");
            
            try
            {
                var audioManager = AudioManager.Instance;
                
                // 测试预加载
                audioManager.PreloadAudio("test", AudioType.SFX);
                
                PassedTest("AudioLoader");
            }
            catch (System.Exception ex)
            {
                FailedTest("AudioLoader", ex.Message);
            }
        }

        /// <summary>
        /// 测试对象池
        /// </summary>
        private void TestAudioSourcePool()
        {
            Debug.Log("[TEST] AudioSourcePool");
            
            try
            {
                var audioManager = AudioManager.Instance;
                var (available, total) = audioManager.GetPoolStatistics();
                
                Assert(total > 0, "Pool has objects");
                Assert(available > 0, "Pool has available objects");
                Assert(available <= total, "Available <= Total");
                
                PassedTest("AudioSourcePool");
            }
            catch (System.Exception ex)
            {
                FailedTest("AudioSourcePool", ex.Message);
            }
        }

        /// <summary>
        /// 测试音频工厂
        /// </summary>
        private void TestAudioFactory()
        {
            Debug.Log("[TEST] AudioFactory");
            
            try
            {
                var audioManager = AudioManager.Instance;
                var (bgm, sfx, audio3d) = audioManager.GetFactoryStatistics();
                
                Assert(bgm >= 0, "BGM count is valid");
                Assert(sfx >= 0, "SFX count is valid");
                Assert(audio3d >= 0, "3D sound count is valid");
                
                PassedTest("AudioFactory");
            }
            catch (System.Exception ex)
            {
                FailedTest("AudioFactory", ex.Message);
            }
        }

        /// <summary>
        /// 测试资源管理器
        /// </summary>
        private void TestResourceManager()
        {
            Debug.Log("[TEST] AudioResourceManager");
            
            try
            {
                var audioManager = AudioManager.Instance;
                var resourceManager = audioManager.GetResourceManager();
                
                Assert(resourceManager != null, "ResourceManager exists");
                
                int count = resourceManager.GetLoadedResourceCount();
                Assert(count >= 0, "Resource count is valid");
                
                float memory = resourceManager.GetMemoryUsage();
                Assert(memory >= 0, "Memory usage is valid");
                
                PassedTest("AudioResourceManager");
            }
            catch (System.Exception ex)
            {
                FailedTest("AudioResourceManager", ex.Message);
            }
        }

        /// <summary>
        /// 集成测试
        /// </summary>
        private void TestIntegration()
        {
            Debug.Log("[TEST] Integration");
            
            try
            {
                var audioManager = AudioManager.Instance;
                
                // 测试完整流程
                audioManager.SetMasterVolume(0.8f);
                audioManager.SetBGMVolume(0.6f);
                audioManager.SetSFXVolume(0.9f);
                
                var (poolAvail, poolTotal) = audioManager.GetPoolStatistics();
                var (bgm, sfx, audio3d) = audioManager.GetFactoryStatistics();
                
                Assert(poolAvail >= 0 && poolTotal > 0, "Pool statistics valid");
                Assert(bgm >= 0 && sfx >= 0 && audio3d >= 0, "Factory statistics valid");
                
                PassedTest("Integration");
            }
            catch (System.Exception ex)
            {
                FailedTest("Integration", ex.Message);
            }
        }

        /// <summary>
        /// 断言
        /// </summary>
        private void Assert(bool condition, string message)
        {
            if (!condition)
            {
                throw new AssertionException(message);
            }
            Debug.Log($"  ✓ {message}");
        }

        /// <summary>
        /// 测试通过
        /// </summary>
        private void PassedTest(string testName)
        {
            testsPassed++;
            Debug.Log($"✓ {testName} PASSED\n");
        }

        /// <summary>
        /// 测试失败
        /// </summary>
        private void FailedTest(string testName, string reason)
        {
            testsFailed++;
            Debug.LogError($"✗ {testName} FAILED: {reason}\n");
        }

        /// <summary>
        /// 打印测试结果
        /// </summary>
        private void PrintTestResults()
        {
            int total = testsPassed + testsFailed;
            Debug.Log("========== Test Results ==========");
            Debug.Log($"Total Tests: {total}");
            Debug.Log($"Passed: {testsPassed}");
            Debug.Log($"Failed: {testsFailed}");
            
            if (testsFailed == 0)
            {
                Debug.Log("✓ ALL TESTS PASSED!");
            }
            else
            {
                Debug.LogError("✗ Some tests failed!");
            }
            Debug.Log("===================================\n");
        }
    }

    /// <summary>
    /// 自定义断言异常
    /// </summary>
    public class AssertionException : System.Exception
    {
        public AssertionException(string message) : base(message) { }
    }
}
