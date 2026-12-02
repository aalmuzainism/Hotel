using HotelBusinessLayer;
using HotelPresentationLayer.Payment;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelPresentationLayer.Reservations
{
    public partial class frmAddUpdateReservationRoom : Form
    {
        private List<int> _ListUnits;

        clsReservations NewReservation;

        clsReservationRooms NewReservationRoom;

        DateTime CheckInDate;
        DateTime CheckOutDate;

        public frmAddUpdateReservationRoom(List<int> ListUnits)
        {
            InitializeComponent();

            _ListUnits = ListUnits;
        }

        private void frmAddUpdateReservationRoom_Load(object sender, EventArgs e)
        {
            txtListUnits.Text = "";
            for (int index = 0; index < _ListUnits.Count(); index++)
            {
                txtListUnits.Text += _ListUnits[index].ToString();
                if (index != _ListUnits.Count() - 1)
                    txtListUnits.Text += ", ";
            }


            dtpCheckInDate.MinDate = DateTime.Now;
            dtpCheckOutDate.MinDate = dtpCheckInDate.Value.AddDays(1);
        }

        private void HandleIfCheckInDateAfter12AMOrBefore()
        {
            if (DateTime.Now.ToShortDateString() == dtpCheckInDate.Value.ToShortDateString())
            {
                string DateAfterِAddingTwelveHours = DateTime.Now.AddHours(12).ToShortDateString();

                if (dtpCheckInDate.Value.ToShortDateString() == DateAfterِAddingTwelveHours)
                {
                    dtpCheckOutDate.MinDate = dtpCheckInDate.Value;
                }
                else
                {
                    dtpCheckOutDate.MinDate = dtpCheckInDate.Value.AddDays(1);
                }
            }
            else
            {
                dtpCheckOutDate.MinDate = dtpCheckInDate.Value.AddDays(1);
            }
        }

        private void CheckConflicts()
        {
            string strCheckInDate = dtpCheckInDate.Value.ToShortDateString();
            string strCheckOutDate = dtpCheckOutDate.Value.ToShortDateString();


            if (strCheckInDate == strCheckOutDate)
                CheckInDate = dtpCheckInDate.Value;
            else
                CheckInDate = Convert.ToDateTime(strCheckInDate).Add(new TimeSpan(14, 0, 0));


            CheckOutDate = Convert.ToDateTime(strCheckOutDate).Add(new TimeSpan(12, 0, 0));

            DataTable dt = clsReservationRooms.GetConflictByRoomNumberAndDates(_ListUnits, CheckInDate, CheckOutDate);

            bool IsConflict = false;
            if (dt.Rows.Count > 0)
            {
                lblAlert.Text = "";
                IsConflict = true;

                foreach (DataRow row in dt.Rows)
                {
                    lblAlert.Text += $"{row["RoomNumber"]} Is Booked From {Convert.ToDateTime(row["CheckInDate"]).ToShortDateString()} To {Convert.ToDateTime(row["CheckOutDate"]).ToShortDateString()}\n";
                }
            }

            if (IsConflict)
            {
                btnSave.Enabled = false;
                lblAlert.Visible = true;
            }
            else
            {
                btnSave.Enabled = true;
                lblAlert.Visible = false;
            }
        }

        private void dtpCheckInDate_ValueChanged(object sender, EventArgs e)
        {
            HandleIfCheckInDateAfter12AMOrBefore();

            CheckConflicts();
        }

        private void dtpCheckOutDate_ValueChanged(object sender, EventArgs e)
        {
            CheckConflicts();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ctrPersonInfoWithFilter1.PersonID == -1)
            {
                MessageBox.Show("الرجاء اختيار نزيل", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_ListUnits.Count > 0)
            {
                frmAddPayment frm = new frmAddPayment(ctrPersonInfoWithFilter1.PersonID, _ListUnits, CheckInDate, CheckOutDate);
                frm.ShowDialog();
                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}