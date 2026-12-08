using System.IO;
using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class AtomicFileTests
    {
        string folder;
        string save;

        [SetUp]
        public void CreateFolder()
        {
            folder = Path.Combine(Path.GetTempPath(), "enma-save-" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            save = Path.Combine(folder, "save.json");
        }

        [TearDown]
        public void DeleteFolder() => Directory.Delete(folder, true);

        [Test]
        public void NewSave_IsWritten()
        {
            AtomicFile.Write(save, "{\"coins\":3}");
            Assert.AreEqual("{\"coins\":3}", File.ReadAllText(save), "sem save antes, o arquivo nasce com o texto");
        }

        [Test]
        public void ExistingSave_IsReplacedWhole()
        {
            File.WriteAllText(save, "{\"coins\":120,\"weapon\":\"Kusarigama\"}");
            AtomicFile.Write(save, "{\"coins\":4}");
            Assert.AreEqual("{\"coins\":4}", File.ReadAllText(save), "o save novo entra inteiro, sem sobra do antigo");
        }

        [Test]
        public void NoTemporaryFileIsLeft()
        {
            AtomicFile.Write(save, "{}");
            Assert.AreEqual(new[] { save }, Directory.GetFiles(folder), "o arquivo ao lado some depois da troca");
        }
    }
}
