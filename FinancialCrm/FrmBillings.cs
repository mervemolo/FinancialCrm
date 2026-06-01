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
    public partial class FrmBillings : Form
    {
        public FrmBillings()
        {
            InitializeComponent();
        }

        FinancialCrmDbEntities db=new FinancialCrmDbEntities();
        private void FrmBİllings_Load(object sender, EventArgs e)
        {
            var values = db.Bills.ToList();
            dataGridView1.DataSource = values;
        }

        private void btnBİllList_Click(object sender, EventArgs e)
        {
            var values = db.Bills.ToList();
            dataGridView1.DataSource = values;
        }

        private void btnReadBill_Click(object sender, EventArgs e)
        {
            string billTitle=txtBillTitle.Text;
            decimal billAmount=decimal.Parse(txtBillAmount.Text);
            string billPeriod=txtBillPEriod.Text;
            Bills bills = new Bills();
            bills.BillPeriod = billPeriod;
            bills.BillTitle = billTitle;
            bills.BillAmount = billAmount;
            db.Bills.Add(bills);
            db.SaveChanges();
            MessageBox.Show("Ödeme Başarılı Bir Şekilde Sisteme İşlendi","Ödeme & Faturalar",MessageBoxButtons.OK,MessageBoxIcon.Information );
            var values = db.Bills.ToList();
            dataGridView1.DataSource = values;
        }

        private void btnBillDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(BtnBanks_Form.Text);
            var deletedValue = db.Bills.Where(x => x.BillId.Equals(id)).FirstOrDefault();
            db.Bills.Remove(deletedValue);
            db.SaveChanges();
            MessageBox.Show("Silme işlemi başarılı");
            var values = db.Bills.ToList();
            dataGridView1.DataSource = values;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            int id = int.Parse(BtnBanks_Form.Text);
            var updatedValue=db.Bills.Where(x=>x.BillId.Equals((int)id)).FirstOrDefault();
            updatedValue.BillTitle = txtBillTitle.Text;
            updatedValue.BillAmount = decimal.Parse(txtBillAmount.Text);
            updatedValue.BillPeriod=txtBillPEriod.Text;
            db.SaveChanges();
            MessageBox.Show("Ödeme Başarılı Bir Şekilde Sisteme Güncellendi", "Ödeme & Faturalar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            var values = db.Bills.ToList();
            dataGridView1.DataSource = values;
            

        }

        private void btnBanksForm_Click(object sender, EventArgs e)
        {
            btnBİllForm frmBanks = new btnBİllForm();
            frmBanks.Show();
            this.Hide();

        }
    }
}
