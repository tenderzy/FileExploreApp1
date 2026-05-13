using System;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace FileExploreApp
{
    public class FileManager
    {
        private ListView _listView;
        private string _currentDirectory;
        private string _currentSortMode = "name"; // "name" или "date"

        public FileManager(ListView listView)
        {
            _listView = listView;
            _currentDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            RefreshCurrentView();
        }

        public string GetCurrentDirectory()
        {
            return _currentDirectory;
        }

        private List<FileSystemInfo> GetItems()
        {
            var items = new List<FileSystemInfo>();

            try
            {
                // Добавляем папки
                var directories = Directory.GetDirectories(_currentDirectory);
                foreach (var dir in directories)
                {
                    items.Add(new DirectoryInfo(dir));
                }

                // Добавляем файлы
                var files = Directory.GetFiles(_currentDirectory);
                foreach (var file in files)
                {
                    items.Add(new FileInfo(file));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка доступа к директории: {ex.Message}");
            }

            return items;
        }

        private List<FileSystemInfo> SortItems(List<FileSystemInfo> items)
        {
            if (_currentSortMode == "name")
            {
                // Папки сверху, затем файлы
                var folders = items.Where(x => x is DirectoryInfo).ToList();
                var files = items.Where(x => x is FileInfo).ToList();

                // Сортируем с учетом: сначала латиница, потом кириллица
                var sortedFolders = SortWithLatinFirst(folders);
                var sortedFiles = SortWithLatinFirst(files);

                var result = new List<FileSystemInfo>();
                result.AddRange(sortedFolders);
                result.AddRange(sortedFiles);
                return result;
            }
            else if (_currentSortMode == "date")
            {
                // Папки сверху, затем файлы, сортировка по дате
                var folders = items.Where(x => x is DirectoryInfo).OrderByDescending(x => x.LastWriteTime).ToList();
                var files = items.Where(x => x is FileInfo).OrderByDescending(x => x.LastWriteTime).ToList();

                var result = new List<FileSystemInfo>();
                result.AddRange(folders);
                result.AddRange(files);
                return result;
            }

            return items;
        }

        private List<FileSystemInfo> SortWithLatinFirst(List<FileSystemInfo> items)
        {
            // Разделяем на латиницу и кириллицу
            var latinItems = items.Where(x => IsLatin(x.Name)).OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList();
            var cyrillicItems = items.Where(x => !IsLatin(x.Name)).OrderBy(x => x.Name, StringComparer.OrdinalIgnoreCase).ToList();

            var result = new List<FileSystemInfo>();
            result.AddRange(latinItems);
            result.AddRange(cyrillicItems);
            return result;
        }

        private bool IsLatin(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;

            // Проверяем первый символ имени
            char firstChar = text[0];

            // Латинские буквы (A-Z, a-z)
            return (firstChar >= 'A' && firstChar <= 'Z') || (firstChar >= 'a' && firstChar <= 'z');
        }

        public void RefreshCurrentView()
        {
            _listView.Items.Clear();

            // Добавляем ".." для перехода вверх
            if (_currentDirectory != Path.GetPathRoot(_currentDirectory))
            {
                ListViewItem upItem = new ListViewItem("..");
                upItem.Tag = Directory.GetParent(_currentDirectory)?.FullName;
                upItem.SubItems.Add("Папка");
                upItem.SubItems.Add("");
                _listView.Items.Add(upItem);
            }

            try
            {
                var items = GetItems();
                var sortedItems = SortItems(items);

                foreach (var item in sortedItems)
                {
                    ListViewItem listItem = new ListViewItem(item.Name);
                    listItem.Tag = item.FullName;

                    if (item is DirectoryInfo)
                    {
                        listItem.SubItems.Add("Папка");
                    }
                    else if (item is FileInfo file)
                    {
                        listItem.SubItems.Add(FormatFileSize(file.Length));
                    }

                    listItem.SubItems.Add(item.LastWriteTime.ToString("dd.MM.yyyy HH:mm:ss"));
                    _listView.Items.Add(listItem);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private string FormatFileSize(long bytes)
        {
            if (bytes < 1024)
                return $"{bytes} Б";
            else if (bytes < 1024 * 1024)
                return $"{bytes / 1024.0:F1} КБ";
            else if (bytes < 1024 * 1024 * 1024)
                return $"{bytes / (1024.0 * 1024):F1} МБ";
            else
                return $"{bytes / (1024.0 * 1024 * 1024):F1} ГБ";
        }

        public void NavigateToFolder()
        {
            if (_listView.SelectedItems.Count > 0)
            {
                ListViewItem selected = _listView.SelectedItems[0];
                string fullPath = selected.Tag?.ToString();

                if (selected.Text == ".." && Directory.Exists(fullPath))
                {
                    _currentDirectory = fullPath;
                    RefreshCurrentView();
                }
                else if (Directory.Exists(fullPath))
                {
                    _currentDirectory = fullPath;
                    RefreshCurrentView();
                }
            }
        }

        public void CreateFile()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.InitialDirectory = _currentDirectory;
                dialog.Title = "Создать новый файл";
                dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.Create(dialog.FileName).Dispose();
                        RefreshCurrentView();
                        MessageBox.Show("Файл создан!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }
        }

        public void DeleteSelectedItem()
        {
            if (_listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите файл или папку.");
                return;
            }

            ListViewItem selectedItem = _listView.SelectedItems[0];
            string fullPath = selectedItem.Tag?.ToString();
            if (string.IsNullOrEmpty(fullPath) || selectedItem.Text == "..") return;

            DialogResult result = MessageBox.Show($"Удалить '{selectedItem.Text}'?", "Подтверждение", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                    else if (Directory.Exists(fullPath))
                        Directory.Delete(fullPath, true);

                    RefreshCurrentView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
        }

        public void RenameSelectedItem()
        {
            if (_listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите файл или папку для переименования.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ListViewItem selectedItem = _listView.SelectedItems[0];
            string oldPath = selectedItem.Tag?.ToString();

            if (string.IsNullOrEmpty(oldPath) || selectedItem.Text == "..")
            {
                MessageBox.Show("Невозможно переименовать этот элемент.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string newName = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите новое имя:",
                "Переименование",
                selectedItem.Text,
                -1, -1);

            if (string.IsNullOrEmpty(newName)) return;

            try
            {
                string directory = Path.GetDirectoryName(oldPath);
                string newPath = Path.Combine(directory, newName);

                if (File.Exists(oldPath))
                {
                    File.Move(oldPath, newPath);
                }
                else if (Directory.Exists(oldPath))
                {
                    Directory.Move(oldPath, newPath);
                }

                RefreshCurrentView();
                MessageBox.Show("Элемент успешно переименован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка переименования: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void SortByName()
        {
            _currentSortMode = "name";
            RefreshCurrentView();
            MessageBox.Show("Сортировка по имени применена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void SortByDate()
        {
            _currentSortMode = "date";
            RefreshCurrentView();
            MessageBox.Show("Сортировка по дате применена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}