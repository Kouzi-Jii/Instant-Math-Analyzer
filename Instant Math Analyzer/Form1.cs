using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Instant_Math_Analyzer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txt1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt4_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt5_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;

            double.TryParse(txt1.Text, out num1);
            double.TryParse(txt2.Text, out num2);
            double.TryParse(txt3.Text, out num3);
            double.TryParse(txt4.Text, out num4);
            double.TryParse(txt5.Text, out num5);

            double absoluteValue1 = Math.Abs(num1);
            double absoluteValue2 = Math.Abs(num2);
            double absoluteValue3 = Math.Abs(num3);
            double absoluteValue4 = Math.Abs(num4);
            double absoluteValue5 = Math.Abs(num5);

            double squareValue1 = Math.Round(Math.Sqrt(num1),2);
            double squareValue2 = Math.Round(Math.Sqrt(num2),2);
            double squareValue3 = Math.Round(Math.Sqrt(num3),2);
            double squareValue4 = Math.Round(Math.Sqrt(num4),2);
            double squareValue5 = Math.Round(Math.Sqrt(num5),2);

            double floorValue1 = Math.Floor(num1); 
            double floorValue2 = Math.Floor(num2);
            double floorValue3 = Math.Floor(num3);
            double floorValue4 = Math.Floor(num4);
            double floorValue5 = Math.Floor(num5);

            double maxvalue = Math.Max(Math.Max(Math.Max(Math.Max(num1, num2), num3), num4), num5);
            double minvalue = Math.Min(Math.Min(Math.Min(Math.Min(num1, num2), num3), num4), num5);
            lblAV.Text = 
                $"Absolute Value: {absoluteValue1}, {absoluteValue2}, {absoluteValue3}, {absoluteValue4}, {absoluteValue5}"
                +$"\nSquare Roots: {squareValue1}, {squareValue2}, {squareValue3}, {squareValue4}, {squareValue5}"
                +$"\nFloor Values: {floorValue1}, {floorValue2}, {floorValue3}, {floorValue4}, {floorValue5}"
                +$"\nMaximum Value: {maxvalue}"
                +$"\nMinimum Value: {minvalue}";
            
        }

        private void btnClr_Click(object sender, EventArgs e)
        {
            txt1.Clear();
            txt2.Clear();
            txt3.Clear();
            txt4.Clear();
            txt5.Clear();
            txt1.Focus();
        }

        private void btnExt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
