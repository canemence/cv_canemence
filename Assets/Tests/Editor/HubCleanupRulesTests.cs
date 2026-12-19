using System.IO;
using CvCanemence.EditorTools;
using NUnit.Framework;

namespace CvCanemence.EditorTools.Tests
{
    public class HubCleanupRulesTests
    {
        private string m_TempFolder;

        [SetUp]
        public void SetUp()
        {
            m_TempFolder = Path.Combine(Path.GetTempPath(), "HubCleanupRulesTests_" + Path.GetRandomFileName());
            Directory.CreateDirectory(m_TempFolder);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(m_TempFolder))
            {
                Directory.Delete(m_TempFolder, true);
            }
        }

        [Test]
        public void AssetPaths_UseForwardSlashes()
        {
            Assert.IsFalse(HubCleanupRules.ScriptPath.Contains("\\"), HubCleanupRules.ScriptPath);
            Assert.IsFalse(HubCleanupRules.EditorFolderPath.Contains("\\"), HubCleanupRules.EditorFolderPath);
            Assert.AreEqual("Assets/Editor/HubForceResolve.cs", HubCleanupRules.ScriptPath);
        }

        [Test]
        public void EditorFolderPath_ResolvesAsAssetsSubfolder_OnEveryPlatform()
        {
            string resolved = HubCleanupRules.ToAbsolutePath(HubCleanupRules.EditorFolderPath);

            Assert.AreEqual("Editor", Path.GetFileName(resolved));
            Assert.AreEqual("Assets", Path.GetFileName(Path.GetDirectoryName(resolved)));
        }

        [Test]
        public void IsEmptyFolder_WithOnlyDsStore_ReturnsTrue()
        {
            File.WriteAllText(Path.Combine(m_TempFolder, ".DS_Store"), "");

            Assert.IsTrue(HubCleanupRules.IsEmptyFolder(m_TempFolder));
        }

        [Test]
        public void IsEmptyFolder_WithOtherFile_ReturnsFalse()
        {
            File.WriteAllText(Path.Combine(m_TempFolder, "Other.cs"), "");

            Assert.IsFalse(HubCleanupRules.IsEmptyFolder(m_TempFolder));
        }

        [Test]
        public void IsEmptyFolder_WithSubfolder_ReturnsFalse()
        {
            Directory.CreateDirectory(Path.Combine(m_TempFolder, "Subfolder"));

            Assert.IsFalse(HubCleanupRules.IsEmptyFolder(m_TempFolder));
        }

        [Test]
        public void IsEmptyFolder_WithMissingFolder_ReturnsFalse()
        {
            string missing = Path.Combine(m_TempFolder, "Missing");

            Assert.IsFalse(HubCleanupRules.IsEmptyFolder(missing));
        }
    }
}
