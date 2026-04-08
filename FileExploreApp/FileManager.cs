using System;
using System.IO;
using System.Windows.Forms;

namespace FileExploreApp
{
    public class FileManager
    {
        private string _currentDirectory;
        private ListView _listView;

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
                foreach (string dir in Directory.GetDirectories(_currentDirectory))
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(dir);
                    ListViewItem item = new ListViewItem(dirInfo.Name);
                    item.SubItems.Add("Папка");
                    item.SubItems.Add(dirInfo.LastWriteTime.ToString());
                    item.Tag = dirInfo.FullName;
                    _listView.Items.Add(item);
                }

                foreach (string file in Directory.GetFiles(_currentDirectory))
                {
                    FileInfo fileInfo = new FileInfo(file);
                    ListViewItem item = new ListViewItem(fileInfo.Name);
                    item.SubItems.Add(fileInfo.Length.ToString() + " байт");
                    item.SubItems.Add(fileInfo.LastWriteTime.ToString());
                    item.Tag = fileInfo.FullName;
                    _listView.Items.Add(item);
                }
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
                dialog.Filter = "Текстовые файлы (*.txt)|*.txt";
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
            MessageBox.Show("Функция переименования временно недоступна.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void SortByName()
        {
            MessageBox.Show("Функция сортировки временно недоступна.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void SortByDate()
        {
            MessageBox.Show("Функция сортировки временно недоступна.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}