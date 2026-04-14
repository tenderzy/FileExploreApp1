using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace FileExploreApp
{
    public class FileManager
    {
        private string _currentDirectory;
        private ListView _listView;
        private string _currentSortMode = "name"; // name, date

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

        public void RefreshCurrentView()
        {
            _listView.Items.Clear();

            if (Directory.GetParent(_currentDirectory) != null)
            {
                var upItem = new ListViewItem("..");
                upItem.SubItems.Add("Папка");
                upItem.SubItems.Add("");
                upItem.Tag = "..";
                upItem.ForeColor = System.Drawing.Color.Gray;
                _listView.Items.Add(upItem);
            }

            try
            {
                var items = new System.Collections.Generic.List<ListViewItem>();

                foreach (string dir in Directory.GetDirectories(_currentDirectory))
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(dir);
                    ListViewItem item = new ListViewItem(dirInfo.Name);
                    item.SubItems.Add("Папка");
                    item.SubItems.Add(dirInfo.LastWriteTime.ToString());
                    item.Tag = dirInfo.FullName;
                    items.Add(item);
                }

                foreach (string file in Directory.GetFiles(_currentDirectory))
                {
                    FileInfo fileInfo = new FileInfo(file);
                    ListViewItem item = new ListViewItem(fileInfo.Name);
                    item.SubItems.Add(fileInfo.Length.ToString() + " байт");
                    item.SubItems.Add(fileInfo.LastWriteTime.ToString());
                    item.Tag = fileInfo.FullName;
                    items.Add(item);
                }

                // Применяем текущую сортировку
                if (_currentSortMode == "name")
                {
                    items = items.OrderBy(i => i.Text).ToList();
                }
                else if (_currentSortMode == "date")
                {
                    items = items.OrderBy(i =>
                    {
                        if (DateTime.TryParse(i.SubItems[2].Text, out DateTime date))
                            return date;
                        return DateTime.MinValue;
                    }).ToList();
                }

                _listView.Items.AddRange(items.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        public void NavigateToFolder()
        {
            if (_listView.SelectedItems.Count == 0) return;

            ListViewItem selectedItem = _listView.SelectedItems[0];
            string fullPath = selectedItem.Tag?.ToString();

            if (selectedItem.Text == "..")
            {
                _currentDirectory = Directory.GetParent(_currentDirectory).FullName;
                RefreshCurrentView();
            }
            else if (Directory.Exists(fullPath))
            {
                _currentDirectory = fullPath;
                RefreshCurrentView();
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
