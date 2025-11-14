using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lotteryPicker
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();
        }

        private void inputButton_Click(object sender, EventArgs e)
        {
            Random randNum = new Random();
            int max = 100;
            
            List<int> numbers = new List<int>();

            while (numbers.Count < 6)
            {
                int n = randNum.Next(max);
                if (!numbers.Contains(n))
                {
                    numbers.Add(n);
                }
            }

            numbers.Sort();

            outputLabel.Text = string.Join(" ", numbers);

        }
    }
}
