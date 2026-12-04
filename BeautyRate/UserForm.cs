using System;
using System.Windows.Forms;

namespace BeautyRate
{
    public partial class UserForm : Form
    {
        public UserForm()
        {
            InitializeComponent();
        }

        // 1. Заполняем категории при открытии формы
        private void UserForm_Load(object sender, EventArgs e)
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("Работа мастера");
            cmbCategory.Items.Add("Качество услуг");
            cmbCategory.Items.Add("Чистота и комфорт");
            cmbCategory.Items.Add("Цены и сервис");
            cmbCategory.SelectedIndex = 0;
        }

        // 2. Логика кнопки "Отправить отзыв"
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Введите имя!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtReviewText.Text))
            {
                MessageBox.Show("Напишите текст отзыва!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Review newReview = new Review
            {
                Date = dtpDate.Value.ToString("dd.MM.yyyy"),
                Author = txtAuthor.Text,
                Category = cmbCategory.SelectedItem.ToString(),
                Rating = (int)numRating.Value,
                Text = txtReviewText.Text
            };

            DataManager.AddReview(newReview);

            MessageBox.Show("Спасибо! Отзыв добавлен.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtAuthor.Clear();
            txtReviewText.Clear();
            numRating.Value = 5;
        }

        // 3. Логика кнопки "Выйти"
        private void btnExit_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Close();
        }
    }
}
//конец кода