using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SchoolDatabase
{
    public partial class Database : Form
    {
        private DB db;
        public Database()
        {
            db = new DB();
            InitializeComponent();
        }

        

        private void Database_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Проверяем, что закрытие инициировано пользователем (крестик или Alt+F4)
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти из программы?", "Подтверждение выхода",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Application.Exit(); // Полностью завершаем приложение
                }
                else
                {
                    e.Cancel = true; // Отменяем закрытие формы
                }
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedItem = listBox1.SelectedItem.ToString();
            string name = "";
            switch (selectedItem)
            {
                case "Учителя":
                    name = "Teachers";
                    break;
                case "Ученики":
                    name = "Students";
                    break;
                case "Классы":
                    name = "Classes";
                    break;
                case "Предметы":
                    name = "Subjects";
                    break;
                case "Кабинеты":
                    name = "Classrooms";
                    break;
                case "Преподавание":
                    name = "TeacherSubjects";
                    break;
                case "Оценки":
                    name = "Grades";
                    break;
                case "Расписание":
                    name = "Schedule";
                    break;
                case "Пользователи":
                    name = "Users";
                    break;
            }

            string query = $"SELECT * FROM {name}";

            db.SqlReturnData(query, dataGridView1);
            if (db.SqlReturnData(query, dataGridView1) == null)
            {
                MessageBox.Show("Данные не загружены!", "Ошибка!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
