using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace Gamebox.HiddenObject.Tests
{
    public sealed class LevelConfigValidationTests
    {
        private const string LevelFile = "test_level.json";
        private const string SecondLevelFile = "test_level_b.json";
        private const string MissingLevelFile = "missing_level.json";
        private const string FirstLevelId = "test_level";
        private const string SecondLevelId = "test_level_b";
        private const int ValidItemCount = 2;
        private const float OutsideBounds = 5000f;

        private const string ValidLevelJson = @"{
            ""levelId"": ""test_level"",
            ""sceneArtKey"": ""test/scene"",
            ""sceneBounds"": { ""x"": 0, ""y"": 0, ""width"": 100, ""height"": 200 },
            ""findListStyle"": ""names"",
            ""items"": [
                { ""id"": ""a"", ""displayNameKey"": ""item.a"", ""spriteKey"": ""test/a"",
                  ""position"": { ""x"": 10, ""y"": 20 }, ""sortingOrder"": 2, ""hitArea"": { ""width"": 5, ""height"": 5 } },
                { ""id"": ""b"", ""displayNameKey"": ""item.b"", ""spriteKey"": ""test/b"",
                  ""position"": { ""x"": 50, ""y"": 150 }, ""sortingOrder"": 1, ""hitArea"": { ""width"": 5, ""height"": 5 } }
            ]
        }";

        private string _configsDirectory;
        private LevelConfigLoader _loader;

        [SetUp]
        public void SetUp()
        {
            _configsDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            Directory.CreateDirectory(Path.Combine(_configsDirectory, LevelConfigLoader.LevelsFolderName));
            _loader = new LevelConfigLoader(_configsDirectory);
        }

        [TearDown]
        public void TearDown() => Directory.Delete(_configsDirectory, true);

        [Test]
        public void ValidLevel_Loads()
        {
            WriteLevel(LevelFile, JObject.Parse(ValidLevelJson));

            LevelConfig level = _loader.LoadLevel(LevelFile);

            Assert.AreEqual(FindListStyle.Names, level.FindListStyle);
            Assert.AreEqual(ValidItemCount, level.Items.Count);
        }

        [Test]
        public void MissingSceneArtKey_Throws()
        {
            AssertLoadFails(level => level.Remove("sceneArtKey"), "sceneArtKey");
        }

        [Test]
        public void EmptySpriteKey_Throws()
        {
            AssertLoadFails(level => level["items"][1]["spriteKey"] = "", "items[1] 'b'.spriteKey");
        }

        [Test]
        public void DuplicateItemId_Throws()
        {
            AssertLoadFails(level => level["items"][1]["id"] = "a", "items[1].id");
        }

        [Test]
        public void ItemOutsideBounds_Throws()
        {
            AssertLoadFails(level => level["items"][0]["position"]["x"] = OutsideBounds, "items[0] 'a'.position");
        }

        [Test]
        public void MissingPosition_ThrowsNamingItem()
        {
            AssertLoadFails(level => ((JObject)level["items"][1]).Remove("position"), "items[1] 'b'.position");
        }

        [Test]
        public void MissingSortingOrder_ThrowsNamingItem()
        {
            AssertLoadFails(level => ((JObject)level["items"][0]).Remove("sortingOrder"), "items[0] 'a'.sortingOrder");
        }

        [Test]
        public void MissingItemList_Throws()
        {
            AssertLoadFails(level => level.Remove("items"), "items");
        }

        [Test]
        public void EmptyItemList_Loads()
        {
            JObject level = JObject.Parse(ValidLevelJson);
            level["items"] = new JArray();
            WriteLevel(LevelFile, level);

            Assert.IsEmpty(_loader.LoadLevel(LevelFile).Items);
        }

        [Test]
        public void UnknownFindListStyle_Throws()
        {
            AssertLoadFails(level => level["findListStyle"] = "maps", "findListStyle");
        }

        [Test]
        public void MalformedJson_ThrowsNamingFile()
        {
            File.WriteAllText(LevelPath(LevelFile), ValidLevelJson.Substring(1));

            var error = Assert.Throws<InvalidDataException>(() => _loader.LoadLevel(LevelFile));
            StringAssert.Contains(LevelFile, error.Message);
        }

        [Test]
        public void LevelsList_ReturnsLevelsInListOrder()
        {
            WriteLevel(LevelFile, JObject.Parse(ValidLevelJson));
            JObject second = JObject.Parse(ValidLevelJson);
            second["levelId"] = SecondLevelId;
            WriteLevel(SecondLevelFile, second);
            WriteLevelsList(SecondLevelFile, LevelFile);

            string[] ids = _loader.LoadLevels().Select(level => level.LevelId).ToArray();

            CollectionAssert.AreEqual(new[] { SecondLevelId, FirstLevelId }, ids);
        }

        [Test]
        public void LevelsList_EntryWithoutFile_ThrowsNamingFile()
        {
            WriteLevelsList(MissingLevelFile);

            var error = Assert.Throws<InvalidDataException>(() => _loader.LoadLevels());
            StringAssert.Contains(MissingLevelFile, error.Message);
        }

        private void AssertLoadFails(System.Action<JObject> breakLevel, string field)
        {
            JObject level = JObject.Parse(ValidLevelJson);
            breakLevel(level);
            WriteLevel(LevelFile, level);

            var error = Assert.Throws<InvalidDataException>(() => _loader.LoadLevel(LevelFile));
            StringAssert.Contains(LevelFile, error.Message);
            StringAssert.Contains(field, error.Message);
        }

        private string LevelPath(string fileName) =>
            Path.Combine(_configsDirectory, LevelConfigLoader.LevelsFolderName, fileName);

        private void WriteLevel(string fileName, JObject level) =>
            File.WriteAllText(LevelPath(fileName), level.ToString());

        private void WriteLevelsList(params string[] fileNames) =>
            File.WriteAllText(
                Path.Combine(_configsDirectory, LevelConfigLoader.LevelsListFileName),
                new JObject { ["levels"] = new JArray(fileNames) }.ToString());
    }
}
