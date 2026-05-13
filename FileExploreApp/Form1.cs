using System;
using System.Windows.Forms;

namespace FileExploreApp
{
    public partial class MainForm : Form
    {
        private FileManager _fileManager;
        private TextBox addressTextBox;
        private ListView filesListView;
        private Button createButton;
        private Button deleteButton;
        private Button renameButton;
        private Button sortByNameButton;
        private Button sortByDateButton;

        public MainForm()
        {
            InitializeComponent();

            this.Text = "Управление файлами и папками";
            this.Size = new System.Drawing.Size(900, 650); // Увеличил размер формы

            // TextBox для адреса
            addressTextBox = new TextBox();
            addressTextBox.Location = new System.Drawing.Point(12, 12);
            addressTextBox.Size = new System.Drawing.Size(860, 20);
            addressTextBox.ReadOnly = true;
            addressTextBox.Text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            // ListView для списка файлов
            filesListView = new ListView();
            filesListView.Location = new System.Drawing.Point(12, 40);
            filesListView.Size = new System.Drawing.Size(860, 480);
            filesListView.View = View.Details;
            filesListView.FullRowSelect = true;
            filesListView.Columns.Add("Имя", 350);  // Увеличил ширину колонок
            filesListView.Columns.Add("Тип/Размер", 200);
            filesListView.Columns.Add("Дата изменения", 180);
            filesListView.MouseDoubleClick += FilesListView_MouseDoubleClick;

            // Кнопки с увеличенной шириной
            createButton = new Button();
            createButton.Text = "Создать";
            createButton.Location = new System.Drawing.Point(12, 530);
            createButton.Size = new System.Drawing.Size(120, 40);
            createButton.Click += CreateButton_Click;

            deleteButton = new Button();
            deleteButton.Text = "Удалить";
            deleteButton.Location = new System.Drawing.Point(142, 530);
            deleteButton.Size = new System.Drawing.Size(120, 40);
            deleteButton.Click += DeleteButton_Click;

            renameButton = new Button();
            renameButton.Text = "Переименовать";
            renameButton.Location = new System.Drawing.Point(272, 530);
            renameButton.Size = new System.Drawing.Size(120, 40);
            renameButton.Click += RenameButton_Click;

            sortByNameButton = new Button();
            sortByNameButton.Text = "По имени";
            sortByNameButton.Location = new System.Drawing.Point(402, 530);
            sortByNameButton.Size = new System.Drawing.Size(120, 40);
            sortByNameButton.Click += SortByNameButton_Click;

            sortByDateButton = new Button();
            sortByDateButton.Text = "По дате";
            sortByDateButton.Location = new System.Drawing.Point(532, 530);
            sortByDateButton.Size = new System.Drawing.Size(120, 40);
            sortByDateButton.Click += SortByDateButton_Click;

            // Добавляем элементы на форму
            this.Controls.Add(addressTextBox);
            this.Controls.Add(filesListView);
            this.Controls.Add(createButton);
            this.Controls.Add(deleteButton);
            this.Controls.Add(renameButton);
            this.Controls.Add(sortByNameButton);
            this.Controls.Add(sortByDateButton);

            // Создаём менеджер файлов
            _fileManager = new FileManager(filesListView);
        }

        private void FilesListView_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            _fileManager.NavigateToFolder();
            addressTextBox.Text = _fileManager.GetCurrentDirectory();
        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            _fileManager.CreateFile();
            addressTextBox.Text = _fileManager.GetCurrentDirectory();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            _fileManager.DeleteSelectedItem();
        }

        private void RenameButton_Click(object sender, EventArgs e)
        {
            _fileManager.RenameSelectedItem();
        }

        private void SortByNameButton_Click(object sender, EventArgs e)
        {
            _fileManager.SortByName();
        }

        private void SortByDateButton_Click(object sender, EventArgs e)
        {
            _fileManager.SortByDate();
        }
    }
}