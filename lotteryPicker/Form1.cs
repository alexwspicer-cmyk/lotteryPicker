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
            //Picks a random number

            int max = 100;
            //Max number 
            
            List<int> numbers = new List<int>();
            //Creates a list

            while (numbers.Count < 6) //Caps the list at 6 so it only outputs 6 numbers
            {
                int n = randNum.Next(max); //Picks the random numbers
                if (!numbers.Contains(n))
                {
                    numbers.Add(n); //Adds the random number to the list
                }
            }

            numbers.Sort(); //Sorts the numbers from highest to lowest

            outputLabel.Text = string.Join(" ", numbers); //Displays the numbers on the output box 

        }
    }
}
