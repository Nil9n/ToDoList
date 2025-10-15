using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ToDoList
{
    public partial class FormAddTask : Form
    {
        public Task NewTask { get; private set; }
        public FormAddTask()
        {
            InitializeComponent();
            NewTask = new Task();
        }

        private void ButtonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TextBoxTitle.Text))//Проверка на пустое поле(нужно имя для задачи)
            {
                MessageBox.Show("enter the task name!");//Если названия нет, то будет сообщение
                return;//выходим, т.е не сохраняем
            }

            NewTask.Title = TextBoxTitle.Text;
            NewTask.Description = TextBoxDescription.Text;
            NewTask.DueDate = DateTimePicker.Value;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ButtonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
