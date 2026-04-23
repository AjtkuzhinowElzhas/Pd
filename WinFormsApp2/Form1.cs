using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;

namespace SoilTestApp
{
    public partial class Form1 : Form
    {
        // ===== ОСНОВНЫЕ ПЕРЕМЕННЫЕ =====
        double totalSettlement = 0;
        double totalMinutes = 0;
        double? lastSavg = null;

        // ===== СПИСКИ ДЛЯ ГРАФИКА (public - чтобы видела вторая форма) =====
        public List<double> loadHistory = new List<double>();
        public List<double> settlementHistory = new List<double>();
        public List<double> timeHistory = new List<double>();

        public Form1()
        {
            InitializeComponent();
            SetupTable();
            // SetupChart(); - отключено, график в отдельной форме
            txtDate.Text = DateTime.Now.ToString("dd.MM.yyyy");
        }


        // ===== НАСТРОЙКА ТАБЛИЦЫ (12 колонок) =====
        private void SetupTable()
        {
            dgvMeasurements.Columns.Clear();
            dgvMeasurements.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 10 основных колонок
            dgvMeasurements.Columns.Add("Date", "Дата");
            dgvMeasurements.Columns.Add("Time", "Время");
            dgvMeasurements.Columns.Add("Interval", "Интервал");
            dgvMeasurements.Columns.Add("Load", "Нагрузка");
            dgvMeasurements.Columns.Add("S1", "S1");
            dgvMeasurements.Columns.Add("S2", "S2");
            dgvMeasurements.Columns.Add("Savg", "Перемещ. (S сред.)");
            dgvMeasurements.Columns.Add("DeltaS", "Приращ. перемещ. ΔS");
            dgvMeasurements.Columns.Add("SumS", "Сумм. перемещ. ΣS");
            dgvMeasurements.Columns.Add("TotalTime", "Сумм. время");

            // 2 дополнительные колонки для графика
            dgvMeasurements.Columns.Add("LoadOnChart", "Нагрузка на графике");
            dgvMeasurements.Columns.Add("SettlementOnChart", "Осадка на графике");
        }

        // ===== КНОПКА "ДОБАВИТЬ" =====
        private void btnAddAndCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double interval = ParseDouble(txtInterval.Text);
                double load = ParseDouble(txtLoad.Text);
                double s1 = ParseDouble(txtS1.Text);
                double s2 = ParseDouble(txtS2.Text);

                totalMinutes += interval;
                double currentSavg = (s1 + s2) / 2.0;
                double deltaS = 0;

                if (lastSavg.HasValue)
                {
                    deltaS = Math.Abs(lastSavg.Value - currentSavg);
                }

                totalSettlement += deltaS;
                lastSavg = currentSavg;

                // Сохраняем данные для графика
                timeHistory.Add(totalMinutes);
                loadHistory.Add(load);
                settlementHistory.Add(totalSettlement);

                // Укорочение графика (оставляем последние 20 точек)
                if (timeHistory.Count > 20)
                {
                    timeHistory.RemoveAt(0);
                    loadHistory.RemoveAt(0);
                    settlementHistory.RemoveAt(0);
                }

                // Добавляем строку в таблицу
                dgvMeasurements.Rows.Add(
                    txtDate.Text,
                    txtTime.Text,
                    interval.ToString(),
                    load.ToString(),
                    s1.ToString(),
                    s2.ToString(),
                    currentSavg.ToString("F3"),
                    deltaS.ToString("F3"),
                    totalSettlement.ToString("F3"),
                    totalMinutes.ToString(),
                    load.ToString("F3"),
                    totalSettlement.ToString("F3")
                );

                txtS1.Clear();
                txtS2.Clear();
                txtS1.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        // ===== КНОПКА "ПОКАЗАТЬ ГРАФИК" (открывает отдельную форму) =====
        private void btnShowChart_Click(object sender, EventArgs e)
        {
            if (timeHistory.Count == 0)
            {
                MessageBox.Show("Нет данных для отображения графика. Сначала добавьте измерения.",
                                "Предупреждение",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            ChartForm chartForm = new ChartForm(timeHistory, loadHistory, settlementHistory);
            chartForm.Text = "График осадки и нагрузки";
            chartForm.Size = new System.Drawing.Size(900, 600);
            chartForm.ShowDialog();
        }

        // ===== ПАРСИНГ ЧИСЕЛ =====
        private double ParseDouble(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return 0;
            input = input.Replace(',', '.');
            double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double result);
            return result;
        }

        // ===== КНОПКА СБРОСА (опционально) =====
        private void btnReset_Click(object sender, EventArgs e)
        {
            totalSettlement = 0;
            totalMinutes = 0;
            lastSavg = null;
            timeHistory.Clear();
            loadHistory.Clear();
            settlementHistory.Clear();
            dgvMeasurements.Rows.Clear();
            MessageBox.Show("Все данные сброшены!");
        }

        // ===== ПУСТЫЕ ОБРАБОТЧИКИ =====
        private void Form1_Load(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }

        private void btnShowChart_Click_1(object sender, EventArgs e)
        {
            if (timeHistory.Count == 0)
            {
                MessageBox.Show("Нет данных для отображения графика. Сначала добавьте измерения.",
                                "Предупреждение",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            ChartForm chartForm = new ChartForm(timeHistory, loadHistory, settlementHistory);
            chartForm.Text = "График осадки и нагрузки";
            chartForm.Size = new System.Drawing.Size(900, 600);
            chartForm.ShowDialog();
        }
    }
}