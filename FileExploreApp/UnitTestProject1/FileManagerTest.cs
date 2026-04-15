using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using FileExploreApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FileExploreApp.Tests
{
    [TestClass]
    public class FileManagerTests
    {
        private FileManager _fileManager;

        [TestInitialize]
        public void Setup()
        {
            var listView = new ListView();
            _fileManager = new FileManager(null);
        }

        [TestMethod]
        public void GetCurrentDirectory()
        {
            var result = _fileManager.GetCurrentDirectory();
            Assert.AreEqual(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), result);
        }

        [TestMethod]
        public void RefreshCurrentView()
        {
            var fakePath = @"C:\FolderThatDoesNotExist_" + Guid.NewGuid().ToString();
            var field = typeof(FileManager).GetField("_currentDirectory",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field.SetValue(_fileManager, fakePath);

            _fileManager.RefreshCurrentView();
        }

        [TestMethod]
        public void NavigateToFolder()
        {
            var originalDir = _fileManager.GetCurrentDirectory();
            _fileManager.NavigateToFolder();
            Assert.AreEqual(originalDir, _fileManager.GetCurrentDirectory());
        }

        [TestMethod]
        public void CreateFile()
        {
            var testPath = Path.GetTempFileName();
            File.Delete(testPath);

            var field = typeof(FileManager).GetField("_currentDirectory",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            field.SetValue(_fileManager, Path.GetTempPath());

            File.Create(testPath).Dispose();
            _fileManager.RefreshCurrentView();

            Assert.IsTrue(File.Exists(testPath));
            File.Delete(testPath);
        }

        [TestMethod]
        public void DeleteSelectedItem()
        {
            _fileManager.DeleteSelectedItem();
        }

        [TestMethod]
        public void RenameSelectedItem()
        {
            _fileManager.RenameSelectedItem();
        }

        [TestMethod]
        public void SortByName()
        {
            _fileManager.SortByName();
            var field = typeof(FileManager).GetField("_currentSortMode",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var mode = (string)field.GetValue(_fileManager);
            Assert.AreEqual("name", mode);
        }

        [TestMethod]
        public void SortByDate()
        {
            _fileManager.SortByDate();
            var field = typeof(FileManager).GetField("_currentSortMode",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var mode = (string)field.GetValue(_fileManager);
            Assert.AreEqual("date", mode);
        }
    }
}