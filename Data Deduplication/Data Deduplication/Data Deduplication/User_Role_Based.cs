using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Data_Deduplication
{
    public partial class User_Role_Based : Form
    {
        public User_Role_Based(string filecontents)
        {
            InitializeComponent();
            Program.content = filecontents;
            textBox1.Text = Program.content;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Please ensure both text areas have text.");
                return;
            }

            string originalText = textBox1.Text;
            string selectedText = textBox2.Text;

            int startIndex = originalText.IndexOf(selectedText, StringComparison.OrdinalIgnoreCase);
            if (startIndex == -1)
            {
                MessageBox.Show("Selected text not found in the original text.");
                return;
            }

            // Mask the text using '●'
            string maskedText = new string('●', selectedText.Length);
            string resultText = originalText.Remove(startIndex, selectedText.Length)
                                            .Insert(startIndex, maskedText);
            textBox3.Text = resultText;
            Program.maskedcontent = resultText;
            MessageBox.Show("Text has been masked successfully.");

            // Plot the Pie Chart
            PlotPieChart(originalText.Length, maskedText.Length);
            panel1.Visible=true;
        }

        private void PlotPieChart(int originalLength, int maskedLength)
        {
            label5.Text = originalLength.ToString();
            label6.Text = maskedLength.ToString();
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();
            chart1.Titles.Clear();

            // Create Chart Area
            ChartArea chartArea = new ChartArea();
            chart1.ChartAreas.Add(chartArea);

            // Create Series and Set to Pie Chart
            Series series = new Series
            {
                Name = "Text Analysis",
                ChartType = SeriesChartType.Pie
            };

            // Add Data to the Pie Chart
            series.Points.AddXY("Original Text", originalLength - maskedLength);
            series.Points.AddXY("Masked Text", maskedLength);

            // Customize Pie Chart Colors
            series.Points[0].Color = Color.Blue;
            series.Points[1].Color = Color.Red;

            // Add Series to Chart
            chart1.Series.Add(series);

            // Customize Chart Title
            Title chartTitle = new Title("Masked vs Original Text")
            {
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            chart1.Titles.Add(chartTitle);

            // Add Legends
            if (chart1.Legends.Count == 0)
            {
                chart1.Legends.Add(new Legend("Legend"));
            }
            chart1.Legends[0].ForeColor = Color.DarkGreen;

            // Optional - Show Percentage Values
            series.Label = "#PERCENT{P2}";
            series.LegendText = "#VALX: #PERCENT{P2}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            User_ChunkDivision obj=new User_ChunkDivision();
            ActiveForm.Hide();
            obj.Show();
        }
    }
}
