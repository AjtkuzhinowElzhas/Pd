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
            Chart chart1 = new Chart();
            chart1.Dock = DockStyle.Fill;

            ChartArea chartArea = new ChartArea();
            chart1.ChartAreas.Add(chartArea);

            chart1.Series.Clear();

            Series settlementSeries = new Series("Осадка (мм)");
            settlementSeries.ChartType = SeriesChartType.Line;
            settlementSeries.Color = System.Drawing.Color.Blue;
            settlementSeries.BorderWidth = 2;
            settlementSeries.MarkerStyle = MarkerStyle.Circle;
            settlementSeries.MarkerSize = 6;

            Series loadSeries = new Series("Нагрузка (кг/см²)");
            loadSeries.ChartType = SeriesChartType.Line;
            loadSeries.Color = System.Drawing.Color.Red;
            loadSeries.BorderWidth = 2;
            loadSeries.MarkerStyle = MarkerStyle.Square;
            loadSeries.MarkerSize = 6;
            loadSeries.YAxisType = AxisType.Secondary;

            chart1.Series.Add(settlementSeries);
            chart1.Series.Add(loadSeries);

            chartArea.AxisX.Title = "Время (мин)";
            chartArea.AxisY.Title = "Осадка (мм)";
            chartArea.AxisY2.Title = "Нагрузка (кг/см²)";
            chartArea.AxisY2.Enabled = AxisEnabled.True;

            chartArea.AxisX.Maximum = 100;
            chartArea.AxisY.Maximum = 50;
            chartArea.AxisY2.Maximum = 10;

            chartArea.AxisX.Minimum = 0;
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY2.Minimum = 0;

            for (int i = 0; i < timeHistory.Count; i++)
            {
                settlementSeries.Points.AddXY(timeHistory[i], settlementHistory[i]);
                loadSeries.Points.AddXY(timeHistory[i], loadHistory[i]);
            }

            this.Controls.Add(chart1);
        }
    }
}