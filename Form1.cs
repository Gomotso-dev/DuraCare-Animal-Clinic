using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DuraCare_Animal_Clinic
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {

            // Step 1: read values from the form
            string ownername = txtOnwerName.Text;
            string pettype = cmbPetType.Text;
            string isemergency = radYes.Checked ? "Yes" : "No";
            double result;

            // Step 2 & 3: decide which object to create
            if (chkLoyalty.Checked)
            {
                // loyalty member — read discount and create child object
                double discount = double.Parse(txtDiscount.Text);

                LoyaltyVisit visit = new LoyaltyVisit(
                    ownername, pettype, isemergency, discount);

                // Step 4: call the OVERRIDDEN method
                result = visit.calcBill();
            }
            else
            {
                // standard visit — create parent object
                ClinicVisit visit = new ClinicVisit(
                    ownername, pettype, isemergency);

                result = visit.calcBill();
            }


            // Step 5: display the result
            lblDisplay.Text = "Owner: " + ownername +
                              " — Bill: R" + result.ToString("F2");
        }
    }
}
