using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToDoList
{
    public partial class MainForm : Form
    {
        private List<Task> tasks = new List<Task>();
        public MainForm()
        {
            InitializeComponent();
            LoadTasksFromFile();

        }

        private void SaveTasksToFile()
        {
            using (StreamWriter writer = new StreamWriter("tasks.txt"))
            {
                foreach (Task task in tasks)
                {
                    string line = $"{task.Title}|{task.Description}|{task.DueDate}|{task.IsCompleted}";
                    writer.WriteLine(line);
                }
            }
        }

        private void RefreshTaskList()
        { 
            listView1.Items.Clear();
            foreach (Task task in tasks)
            { 
                ListViewItem item = new ListViewItem();
                if (task.IsCompleted)
                {
                    item.Text = "completed";
                    item.ForeColor = Color.Green;
                }
                else
                    item.Text = "awaits";

                item.SubItems.Add(task.Title);
                item.SubItems.Add(task.Description);
                item.SubItems.Add(task.DueDate.ToString("dd.MM.yyyy HH:mm"));
                listView1.Items.Add(item);
            }
        }

        private void LoadTasksFromFile()
        { 
            if(File.Exists("tasks.txt"))
            {
                tasks.Clear();
                string[] lines = File.ReadAllLines("tasks.txt");
                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 4)
                    {
                        Task task = new Task
                        {
                            Title = parts[0],
                            Description = parts[1],
                            DueDate = DateTime.Parse(parts[2]),
                            IsCompleted = bool.Parse(parts[3])
                        };
                        tasks.Add(task);
                    }
                }
                RefreshTaskList();
            }
        }

        private void AddTaskToList(Task task)
        {
            tasks.Add(task);
            SaveTasksToFile();
            RefreshTaskList();
        }

        private void ButtonAdd_Click(object sender, EventArgs e)
        {
            FormAddTask formAdd = new FormAddTask(); 
            if (formAdd.ShowDialog() == DialogResult.OK)
            {
                Task newTask = formAdd.NewTask;
                AddTaskToList(newTask);
            }
        }

        private void ButtonDelete_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("select a task!");
                return;
            }
            int SelectedIndex = listView1.SelectedItems[0].Index;
            tasks.RemoveAt(SelectedIndex);
            SaveTasksToFile();
            RefreshTaskList();
            MessageBox.Show("task deleted!");
        }

        private void complete(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("select a task!");
                return;
            }
            int selectedIndex = listView1.SelectedItems[0].Index;
            tasks[selectedIndex].IsCompleted = true;
            SaveTasksToFile();
            RefreshTaskList();
            MessageBox.Show("task completed!");
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveTasksToFile();
            base.OnFormClosing(e);
        }
    }
}
