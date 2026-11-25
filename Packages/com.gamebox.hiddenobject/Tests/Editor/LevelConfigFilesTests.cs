using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using VContainer;

namespace Gamebox.HiddenObject.Tests
{
    // Project-wide config test: every shipped level file and the levels list must load and validate.
    public sealed class LevelConfigFilesTests
    {
        private const string JsonPattern = "*.json";
        private const int MinimumSampleLevels = 2;

        private LevelConfigLoader _loader;

        [SetUp]
        public void SetUp()
        {
            // Same registration as HiddenObjectLifetimeScope, so the test proves VContainer can build the loader.
            var builder = new ContainerBuilder();
            builder.Register<LevelConfigLoader>(Lifetime.Singleton).WithParameter(LevelConfigLoader.PackageConfigsDirectory);
            _loader = builder.Build().Resolve<LevelConfigLoader>();
        }

        private static IEnumerable<string> LevelFiles()
        {
            string folder = Path.Combine(LevelConfigLoader.PackageConfigsDirectory, LevelConfigLoader.LevelsFolderName);
            foreach (string path in Directory.GetFiles(folder, JsonPattern))
            {
                yield return Path.GetFileName(path);
            }
        }

        [TestCaseSource(nameof(LevelFiles))]
        public void LevelFile_LoadsAndValidates(string fileName)
        {
            Assert.DoesNotThrow(() => _loader.LoadLevel(fileName));
        }

        [Test]
        public void LevelsList_LoadsEveryListedLevel()
        {
            Assert.GreaterOrEqual(_loader.LoadLevels().Count, MinimumSampleLevels);
        }
    }
}
