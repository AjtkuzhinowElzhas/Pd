using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace SoilTestApp
{
    public partial class ChartForm : Form
    {
        private List<double> timeHistory;
        private List<double> loadHistory;
        private List<double> settlementHistory;

        public ChartForm(List<double> times, List<double> loads, List<double> settlements)
        {
            InitializeComponent();

            timeHistory = times;
            loadHistory = loads;
            settlementHistory = settlements;

            SetupChart();
        }

        private void SetupChart()
        {
            // Создаем график
            Chart chart1 = new Chart();
            chart1.Dock = DockStyle.Fill;
            chart1.Name = "chart1";

            // Область графика
            ChartArea chartArea = new ChartArea();
            chart1.ChartAreas.Add(chartArea);

            // Очищаем старые серии
            chart1.Series.Clear();

            // ===== СИНЯЯ линия - осадка =====
            Series settlementSeries = new Series("Осадка (мм)");
            settlementSeries.ChartType = SeriesChartType.Line;
            settlementSeries.Color = System.Drawing.Color.Blue;
            settlementSeries.BorderWidth = 2;
            settlementSeries.MarkerStyle = MarkerStyle.Circle;
            settlementSeries.MarkerSize = 6;

            // ===== КРАСНАЯ линия - нагрузка =====
            Series loadSeries = new Series("Нагрузка (кг/см²)");
            loadSeries.ChartType = SeriesChartType.Line;
            loadSeries.Color = System.Drawing.Color.Red;
            loadSeries.BorderWidth = 2;
            loadSeries.MarkerStyle = MarkerStyle.Square;
            loadSeries.MarkerSize = 6;
            loadSeries.YAxisType = AxisType.Secondary; // правая ось

            chart1.Series.Add(settlementSeries);
            chart1.Series.Add(loadSeries);

            // ===== НАСТРОЙКА ОСЕЙ =====
            chartArea.AxisX.Title = "Время (мин)";
            chartArea.AxisY.Title = "Осадка (мм)";
            chartArea.AxisY2.Title = "Нагрузка (кг/см²)";
            chartArea.AxisY2.Enabled = AxisEnabled.True;

            // ===== УКОРОЧЕНИЕ ГРАФИКА (ограничение осей) =====
            chartArea.AxisX.Maximum = 100;  // показываем только до 100 минут
            chartArea.AxisY.Maximum = 50;   // осадка до 50 мм
            chartArea.AxisY2.Maximum = 10;  // нагрузка до 10 кг/см²

            chartArea.AxisX.Minimum = 0;
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY2.Minimum = 0;

            // ===== ДОБАВЛЯЕМ ТОЧКИ НА ГРАФИК =====
            for (int i = 0; i < timeHistory.Count; i++)
            {
                settlementSeries.Points.AddXY(timeHistory[i], settlementHistory[i]);
                loadSeries.Points.AddXY(timeHistory[i], loadHistory[i]);
            }

            // Добавляем график на форму
            this.Controls.Add(chart1);
        }
    }
}