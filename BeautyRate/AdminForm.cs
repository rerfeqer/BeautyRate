using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BeautyRate
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            // Загружаем данные при старте
            LoadData();
        }

        // Метод для загрузки и фильтрации данных
        private void LoadData()
        {
            // 1. Получаем все отзывы из файла
            List<Review> allReviews = DataManager.GetAllReviews();

            // 2. Очищаем таблицы
            dgvReviews.Rows.Clear();
            if (dgvCritical != null) dgvCritical.Rows.Clear();

            // 3. Заполняем фильтры (только один раз)
            if (cmbFilterCategory.Items.Count == 0)
            {
                cmbFilterCategory.Items.Add("Все категории");
                cmbFilterCategory.Items.Add("Работа мастера");
                cmbFilterCategory.Items.Add("Качество услуг");
                cmbFilterCategory.Items.Add("Чистота и комфорт");
                cmbFilterCategory.Items.Add("Цены и сервис");
                cmbFilterCategory.SelectedIndex = 0;

                cmbFilterRating.Items.Add("Все оценки");
                cmbFilterRating.Items.Add("5");
                cmbFilterRating.Items.Add("4");
                cmbFilterRating.Items.Add("3");
                cmbFilterRating.Items.Add("2");
                cmbFilterRating.Items.Add("1");
                cmbFilterRating.SelectedIndex = 0;
            }

            // 4. Фильтрация и добавление в таблицу
            string filterCat = cmbFilterCategory.SelectedItem.ToString();
            string filterRating = cmbFilterRating.SelectedItem.ToString();

            foreach (Review r in allReviews)
            {
                // Пропускаем, если не совпадает категория
                if (filterCat != "Все категории" && r.Category != filterCat) continue;

                // Пропускаем, если не совпадает оценка
                if (filterRating != "Все оценки" && r.Rating.ToString() != filterRating) continue;

                // Добавляем строку в таблицу
                int rowIndex = dgvReviews.Rows.Add(r.Date, r.Author, r.Category, r.Rating, r.Text);

                // Красим в красный, если оценка 1 или 2
                if (r.Rating <= 2)
                {
                    dgvReviews.Rows[rowIndex].DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }

            // 5. Считаем аналитику
            UpdateAnalytics(allReviews);
        }

        // Метод для аналитики
        private void UpdateAnalytics(List<Review> reviews)
        {
            if (reviews.Count == 0)
            {
                lblAverage.Text = "Общая средняя оценка: нет данных";
                if (lblStats != null) lblStats.Text = "";
                return;
            }

            // Средняя оценка
            double totalAvg = reviews.Average(r => r.Rating);
            lblAverage.Text = $"Общая средняя оценка: {totalAvg:F2} из 5 (отзывов: {reviews.Count})";

            // Средние по категориям
            string stats = "";
            string[] categories = { "Работа мастера", "Качество услуг", "Чистота и комфорт", "Цены и сервис" };

            foreach (string cat in categories)
            {
                var catReviews = reviews.Where(r => r.Category == cat).ToList();
                double avg = catReviews.Count > 0 ? catReviews.Average(r => r.Rating) : 0;
                stats += $"{cat}: {avg:F2}\n";
            }
            if (lblStats != null) lblStats.Text = stats;

            // Критические отзывы
            if (dgvCritical != null)
            {
                dgvCritical.Rows.Clear();
                foreach (Review r in reviews)
                {
                    if (r.Rating <= 2)
                    {
                        dgvCritical.Rows.Add(r.Date, r.Author, r.Category, r.Rating, r.Text);
                    }
                }
            }
        }

        // Событие загрузки формы (на всякий случай, если Designer его требует)
        private void AdminForm_Load(object sender, EventArgs e)
        {
            // Всё уже загружено в конструкторе
        }
        private void cmbFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cmbFilterRating_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
//конец кода