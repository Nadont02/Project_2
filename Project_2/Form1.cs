using System;
using System.Windows.Forms;

namespace Project_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBoxTask.Focus();
        }

        private void buttonAdd_Click(object sender, EventArgs e) => AddTask();

        private void textBoxTask_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                AddTask();
        }

        private void AddTask()
        {
            string task = textBoxTask.Text.Trim();
            if (task != "")
            {
                listBoxTasks.Items.Add(task);
                textBoxTask.Clear();
                textBoxTask.Focus();
            }
        }

        private void listBoxTasks_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int i = listBoxTasks.IndexFromPoint(e.Location);
            if (i >= 0)
            {
                string item = listBoxTasks.Items[i].ToString();
                if (item.StartsWith("✓ "))
                    listBoxTasks.Items[i] = item.Substring(2);  // убрать ✓
                else
                    listBoxTasks.Items[i] = "✓ " + item;        // добавить ✓
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            int i = listBoxTasks.SelectedIndex;
            if (i >= 0)
                listBoxTasks.Items.RemoveAt(i);
            else
                MessageBox.Show("Выбери задачу.");
        }

        private void buttonClearAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Очистить всё?", "Внимание", MessageBoxButtons.YesNo) == DialogResult.Yes)
                listBoxTasks.Items.Clear();
        }
    }
}


