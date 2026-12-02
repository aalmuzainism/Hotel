using HotelBusinessLayer;
using HotelPresentationLayer.People.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelPresentationLayer.Payment
{
    public partial class frmAddPayment : Form
    {
        private int _PersonID;
        private clsPerson _Person;

        DataTable _dtRooms;
        private List<int> _ListUnits = new List<int>();
        private DateTime _CheckIn, _CheckOut;

        private clsReservations NewReservation;
        private clsReservationRooms NewReservationRoom;
        double _TotalAmount = 0;

        public frmAddPayment(int PersonID, List<int> ListUnits, DateTime CheckIn, DateTime CheckOut)
        {
            InitializeComponent();

            _PersonID = PersonID;
            _ListUnits = ListUnits;
            _CheckIn = CheckIn;
            _CheckOut = CheckOut;
        }

        private void frmAddPayment_Load(object sender, EventArgs e)
        {
            _Person = clsPerson.GetPersonInfoByID(_PersonID);

            if (_Person == null)
                this.Close();

            _dtRooms = clsRooms.GetAllRooms();
            _FillData();
        }

        private void _FillData()
        {
            ctrPersonInfo1.LoadPersonInfo(_PersonID);

            txtListUnits.Text = "";
            for (int index = 0; index < _ListUnits.Count(); index++)
            {
                txtListUnits.Text += _ListUnits[index].ToString();
                if (index != _ListUnits.Count() - 1)
                    txtListUnits.Text += ", ";
            }

            lblCheckInDate.Text = _CheckIn.ToString();
            lblCheckOutDate.Text = _CheckOut.ToString();
            _GetTotalAmount();
        }

        private void _GetTotalAmount()
        {
            _TotalAmount = 0;

            foreach (DataRow row in _dtRooms.Rows)
            {
                if (_ListUnits.Contains(Convert.ToInt32(row["RoomNumber"])))
                {
                    _TotalAmount += Convert.ToDouble(row["Price"]);
                }
            }

            lblAmount.Text = _TotalAmount.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            NewReservation = new clsReservations();

            NewReservation.PersonID = _PersonID;
            NewReservation.CreatedBy = 1;
            NewReservation.Notes = txtNotes.Text.Trim();
            NewReservation.Status = 1;

            if (NewReservation.Save())
            {
                lblReservationID.Text = NewReservation.ReservationID.ToString();
                MessageBox.Show("Saved Successfully Reservation");
            }
            else
            {
                MessageBox.Show("Error In Reservation");
                return;
            }

            List<int> RoomIDs = clsRooms.GetRoomIDsByRoomNumbers(_ListUnits);

            if (RoomIDs == null)
            {
                NewReservation.DeleteReservation();
                MessageBox.Show("No Data In dt");
                return;
            }

            NewReservationRoom = new clsReservationRooms();

            NewReservationRoom.ReservationID = NewReservation.ReservationID;
            NewReservationRoom.ListUnits = RoomIDs;
            NewReservationRoom.CheckInDate = _CheckIn;
            NewReservationRoom.CheckOutDate = _CheckOut;
            NewReservationRoom.Status = 1;

            if (NewReservationRoom.Save())
            {
                MessageBox.Show("Saved Successfully ReservationRoom");
            }
            else
            {
                MessageBox.Show("Error In ReservationRoom");
            }

            clsPayments _Payment = new clsPayments();
            _Payment.ReservationID = NewReservation.ReservationID;
            _Payment.PaymentDate = DateTime.Now;
            _Payment.Amount = _TotalAmount;
            _Payment.Status = 1;

            if(_Payment.Save())
            {
                MessageBox.Show("Saved Successfully Payment");
            }
            else
            {
                MessageBox.Show("Error In Payment");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}