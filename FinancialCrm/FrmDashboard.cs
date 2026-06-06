using FinancialCrm.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinancialCrm
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
        }

        FinancialCrmDbEntities db=new FinancialCrmDbEntities();
        int count = 0;
        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            var values=db.Banks.Sum(x=>x.BankBalance).ToString();
            lblTotalBalance.Text = values+" ₺";

            //Gelen son havale miktarı
            var lastProccessId=db.BankProcecsses.OrderByDescending(x=>x.BankProcessId).Select(y=>y.BankProcessId).FirstOrDefault();
            var lastProcessAmount=db.BankProcecsses.Where(x=>x.BankProcessId==lastProccessId).Select(y=>y.Amount).FirstOrDefault();
            lblLastBankProcessAmoumt.Text = lastProcessAmount.ToString()+" ₺";

            //Chart 1 kodları
            var bankData = db.Banks.Select(x => new
            {
                x.BankTitle,
                x.BankBalance
            }).ToList();
            chart1.Series.Clear();
            var series = chart1.Series.Add("Series1");
            foreach (var item in bankData)
            {
                series.Points.AddXY(item.BankTitle, item.BankBalance);
            }
             
            //Chart 2 kodları (ödenmesi gereken fatuar tutarları)
            var billData=db.Bills.Select(x=>new
            {
                x.BillTitle,
                x.BillAmount,
            }).ToList();
            chart2.Series.Clear();
            
            var billSeries = chart2.Series.Add("Faturalar");
            billSeries.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            foreach (var item in billData)
            {
                billSeries.Points.AddXY(item.BillTitle, item.BillAmount);

            }



        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            count++;
            if (count % 4 == 0)
            {
                var elektrikFaturasi = db.Bills.Where(x => x.BillTitle == "Elektrik Faturası").Select(y => y.BillAmount).FirstOrDefault();
                lblBİllingTitle.Text = "Elektrik Faturası";
                lblBillAmount.Text = elektrikFaturasi.ToString()+ " ₺";
            }
            if (count % 4 == 2)
            {
                var dogalgazFaturasi = db.Bills.Where(x => x.BillTitle == "Doğalgaz Faturası").Select(y => y.BillAmount).FirstOrDefault();
                lblBİllingTitle.Text = "Doğalgaz Faturası";
                lblBillAmount.Text = dogalgazFaturasi.ToString() + " ₺";
            }
            if (count % 4 == 3)
            {
                var suFaturasi = db.Bills.Where(x => x.BillTitle == "Su Faturası").Select(y => y.BillAmount).FirstOrDefault();
                lblBİllingTitle.Text = "Su Faturası";
                lblBillAmount.Text = suFaturasi.ToString() + " ₺";
            }
            if (count % 4 == 1)
            {
                var internetFaturasi = db.Bills.Where(x => x.BillTitle == "İnternet Faturası").Select(y => y.BillAmount).FirstOrDefault();
                lblBİllingTitle.Text = "İnternet Faturasıı";
                lblBillAmount.Text = internetFaturasi.ToString() + " ₺";
            }

        }
    }
}
