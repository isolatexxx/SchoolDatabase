using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace SchoolDatabase
{
    public partial class Enter : Form
    {
        public Enter()
        {
            InitializeComponent();
        }



        private void buttonAdmin_Click(object sender, EventArgs e)
        {
            string login = null;
            string password = null;

            while (true)
            {
                bool? dialogResult = ShowLoginDialog("Вход в систему", "Введите логин:", "Введите пароль:", ref login, ref password);

                if (dialogResult == false) // Пользователь нажал Отмена
                {
                    return;
                }

                if (dialogResult == true && CheckLogin(login, password))
                {
                    MessageBox.Show("Добро пожалять, администратор!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Database database = new Database();
                    database.ShowDialog();
                    this.Hide();
                    break;
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    // Продолжаем цикл, окно входа откроется снова
                }
            }
        }

        private bool CheckLogin(string login, string password)
        {
            return login == "admin" && password == "admin";
        }

        private bool? ShowLoginDialog(string title, string prompt1, string prompt2, ref string login, ref string password)
        {
            Form dialog = new Form();
            dialog.Text = title;
            dialog.Size = new Size(400, 230);
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.MaximizeBox = false;
            dialog.MinimizeBox = false;

            // Лейбл логина
            Label label1 = new Label();
            label1.Text = prompt1;
            label1.Location = new Point(12, 20);
            label1.Size = new Size(350, 25);
            dialog.Controls.Add(label1);

            // Поле для логина
            TextBox txtLogin = new TextBox();
            txtLogin.Location = new Point(12, 45);
            txtLogin.Size = new Size(360, 25);
            dialog.Controls.Add(txtLogin);

            // Лейбл пароля
            Label label2 = new Label();
            label2.Text = prompt2;
            label2.Location = new Point(12, 75);
            label2.Size = new Size(350, 25);
            dialog.Controls.Add(label2);

            // Поле для пароля
            TextBox txtPassword = new TextBox();
            txtPassword.Location = new Point(12, 100);
            txtPassword.Size = new Size(360, 25);
            txtPassword.PasswordChar = '*';
            dialog.Controls.Add(txtPassword);

            // Кнопка OK
            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.Location = new Point(200, 135);
            okButton.Size = new Size(80, 30);
            okButton.DialogResult = DialogResult.OK;
            dialog.Controls.Add(okButton);

            // Кнопка Отмена
            Button cancelButton = new Button();
            cancelButton.Text = "Отмена";
            cancelButton.Location = new Point(290, 135);
            cancelButton.Size = new Size(80, 30);
            cancelButton.DialogResult = DialogResult.Cancel;
            dialog.Controls.Add(cancelButton);

            dialog.AcceptButton = okButton;
            dialog.CancelButton = cancelButton;

            // Показываем диалог
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                // Проверка на пустые поля
                if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Логин и пароль не могут быть пустыми!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    login = null;
                    password = null;
                    return null; // Возвращаем null, чтобы окно НЕ закрывалось, а цикл повторился
                }

                login = txtLogin.Text;
                password = txtPassword.Text;
                return true;
            }

            login = null;
            password = null;
            return false; // Пользователь нажал Отмена
        }


        private void buttonUser_Click(object sender, EventArgs e)
        {

        }
    }
}
