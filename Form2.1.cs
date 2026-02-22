using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pract2._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = btnAccept;
            this.CancelButton = btnClose;

            string[] BrandPatrol = {"92", "95", "98"};
            cBPatrol.Items.AddRange(BrandPatrol);

            string[] Card = {"Так", "Ні"};
            cBCard.Items.AddRange(Card);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void nudLitre_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cBPatrol_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cBCard_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public double Cost {  get; set; }
        private void btnAccept_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(cBPatrol.Text))
            {
                MessageBox.Show("Оберіть тип бензина.");
                return;
            }

            if (string.IsNullOrWhiteSpace(cBCard.Text))
            {
                MessageBox.Show("Оберіть чи маєте Ви картку.");
                return;
            }


            int snikers = (int)nudSnikers.Value;
            int hotdog = (int)nudHotdog.Value;
            int coffe = (int)nudCoffe.Value;
            int antifreeze = (int)nudAntifreeze.Value;
            int _snikers = int.Parse(LableSnikers1.Text);
            int _hotdog = int.Parse(LebelHotdog1.Text);
            int _coffe = int.Parse(LebelCoffe1.Text);
            int _antifreeze = int.Parse(LebelAntifreeze1.Text);

            double CostStuff = snikers * _snikers + hotdog * _hotdog + coffe * _coffe + antifreeze * _antifreeze;

            int litre = (int)nudLitre.Value;
            string selectedPatrol = cBPatrol.SelectedItem.ToString();

            double price = 0;

            if (selectedPatrol == "92")
            {
                price = 59.65;
            }
            else if (selectedPatrol == "95")
            {
                price = 61.22;
            }
            else if (selectedPatrol == "98")
            {
                price = 75.99;
            }
            else return;

            double pricePatrol = litre * price;

            bool hasDiscountCard = cBCard.SelectedItem.ToString() == "Так";
            double priceDiscount = hasDiscountCard ? 0.05 : 0;

            double AllCost = hasDiscountCard ? (CostStuff + pricePatrol) * (1 - priceDiscount) : CostStuff + pricePatrol;

            MessageBox.Show("Ціна за супутні товари: " + CostStuff + " грн." + Environment.NewLine +
                "Ціна за бензин: " + pricePatrol + "грн." + Environment.NewLine +
                "Знижка по дисконтній картці: " + priceDiscount * 100 + "%" + Environment.NewLine +
                "Загальна вартість: " + AllCost + " грн.");

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            nudLitre.Value = 0;
            nudSnikers.Value = 0;
            nudHotdog.Value = 0;
            nudCoffe.Value = 0;
            nudAntifreeze.Value = 0;
            cBCard.Text = string.Empty;
            cBPatrol.Text = string.Empty;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void nudSnikers_ValueChanged(object sender, EventArgs e)
        {

        }

        private void nudHotdog_ValueChanged(object sender, EventArgs e)
        {

        }

        private void nudCoffe_ValueChanged(object sender, EventArgs e)
        {

        }

        private void nudAntifreeze_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
