using HotelBusinessLayer;
using HotelPresentationLayer.Global_Classes;
using HotelPresentationLayer.Rooms.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelPresentationLayer.Reservations
{
    public partial class frmListReservationRooms : Form
    {
        clsRooms _Room;

        private int _RoomNumber = -1;

        private List<int> _ListUnits = new List<int>();

        private List<int> _liRoomNumbers = new List<int>();
        private List<int> _liRRIds = new List<int>();

        DataTable _dtReservationRooms = new DataTable();
        DataTable _dtRooms = new DataTable();
        public frmListReservationRooms()
        {
            InitializeComponent();
        }

        private void frmListReservationRooms_Load(object sender, EventArgs e)
        {
            cbFilter.SelectedIndex = 0;

            dtpCheckIn.MinDate = DateTime.Today;

            _RefreshDGV();
            _RefreshFLP();
            FillShortcut();
        }

        private void _RefreshFLP()
        {

            flpListRooms.Controls.Clear();

            _dtRooms = clsRooms.GetAllRooms();

            foreach (DataRow row in _dtRooms.Rows)
            {
                ctrCardRoomDetails RoomCard = new ctrCardRoomDetails();
                RoomCard.LoadRoomInfoByRoomNumber(Convert.ToInt32(row["RoomNumber"]));
                RoomCard.DataBack += DataBack;

                flpListRooms.Controls.Add(RoomCard);
            }

        }

        private void _RefreshDGV()
        {
            _dtReservationRooms = clsReservationRooms.GetAllReservationAdvanced();
            dgvListAllReservationRoomForPerson.DataSource = _dtReservationRooms;

            if (dgvListAllReservationRoomForPerson.Rows.Count > 0)
            {

                dgvListAllReservationRoomForPerson.Columns[0].HeaderText = "R.R.ID";
                dgvListAllReservationRoomForPerson.Columns[0].Width = 100;
                
                dgvListAllReservationRoomForPerson.Columns[1].HeaderText = "R.ID";
                dgvListAllReservationRoomForPerson.Columns[1].Width = 100;

                dgvListAllReservationRoomForPerson.Columns[2].HeaderText = "الهوية الوطنية";
                dgvListAllReservationRoomForPerson.Columns[2].Width = 140;

                dgvListAllReservationRoomForPerson.Columns[3].HeaderText = "الاسم";
                dgvListAllReservationRoomForPerson.Columns[3].Width = 300;

                dgvListAllReservationRoomForPerson.Columns[4].HeaderText = "الرقم";
                dgvListAllReservationRoomForPerson.Columns[4].Width = 120;

                dgvListAllReservationRoomForPerson.Columns[5].HeaderText = "رقم الوحده";
                dgvListAllReservationRoomForPerson.Columns[5].Width = 120;

                dgvListAllReservationRoomForPerson.Columns[6].HeaderText = "تاريخ الدخول";
                dgvListAllReservationRoomForPerson.Columns[6].Width = 200;

                dgvListAllReservationRoomForPerson.Columns[7].HeaderText = "تاريخ الخروج";
                dgvListAllReservationRoomForPerson.Columns[7].Width = 200;

                dgvListAllReservationRoomForPerson.Columns[8].HeaderText = "الحاله";
                dgvListAllReservationRoomForPerson.Columns[8].Width = 140;

            }
        }

        private void DataBack(object sender, int RoomNumber)
        {
            _RoomNumber = RoomNumber;
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            if (_RoomNumber == -1)
                return;

            _Room = clsRooms.GetRoomInfoByRoomNumber(_RoomNumber);

            if (_Room != null)
            {
                clsReservationRooms ReservationRoom = clsReservationRooms.GetReservationRoomInfoByRoomID(_Room.RoomID);

                if (ReservationRoom != null)
                {
                    if (ReservationRoom.Status == 1)
                    {
                        bookingDetailsToolStripMenuItem.Enabled = true;

                    }
                    else if (ReservationRoom.Status == 2)
                    {
                        bookingDetailsToolStripMenuItem.Enabled = true;
                    }
                    else
                    {
                        bookingDetailsToolStripMenuItem.Enabled = false;
                    }
                }
                else
                {
                    bookingDetailsToolStripMenuItem.Enabled = false;
                }
            }

        }

        private void bookingDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (clsReservationRooms.IsRoomBooked(_Room.RoomID))
            {
                clsReservationRooms ReservationRoom = clsReservationRooms.GetReservationRoomInfoByRoomID(_Room.RoomID);

                frmReservationRoomDetails frm = new frmReservationRoomDetails(ReservationRoom.ReservationRoomID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("الوحدة غير محجوزة", "Notes");
            }

        }

        private void reservationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_RoomNumber == -1)
                return;

            _ListUnits.Clear();
            _ListUnits.Add(_RoomNumber);
            _FillTxtListUnits();

            frmAddUpdateReservationRoom frm = new frmAddUpdateReservationRoom(_ListUnits);
            frm.ShowDialog();
            frmListReservationRooms_Load(null, null);
        }

        private void HandelCbFilter()
        {

            if (_dtReservationRooms.Rows.Count == 0)
                return;

            string FilterColumn = "";

            switch (cbFilter.SelectedIndex)
            {
                case 1:

                    FilterColumn = "CheckInDate";
                    break;

                case 2:
                    FilterColumn = "CheckOutDate";
                    break;

                case 3:
                    FilterColumn = "Status";
                    break;

                case 5:
                    FilterColumn = "NationalID";
                    break;
            }


            if (FilterColumn == "CheckInDate")
            {
                DateTime Today = DateTime.Today;
                DateTime Tomorrow = DateTime.Today.AddDays(1);

                _dtReservationRooms.DefaultView.RowFilter = $"[{FilterColumn}] >= #{Today:MM/dd/yyyy}# AND [{FilterColumn}] < #{Tomorrow:MM/dd/yyyy}# AND [{"Status"}] = 'جديد' ";
            }
            else if (FilterColumn == "CheckOutDate")
            {
                DateTime Today = DateTime.Today;
                DateTime Tomorrow = DateTime.Today.AddDays(1);

                _dtReservationRooms.DefaultView.RowFilter = $"[{FilterColumn}] >= #{Today:MM/dd/yyyy}# AND [{FilterColumn}] < #{Tomorrow:MM/dd/yyyy}# AND [{"Status"}] = 'نشط' ";
            }
            else if (FilterColumn == "Status")
            {
                _dtReservationRooms.DefaultView.RowFilter = $"[{FilterColumn}] = 'نشط'";
            }
            else
            {
                _dtReservationRooms.DefaultView.RowFilter = "";
            }

        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.SelectedIndex == 0)
            {
                txtSearchByNationalID.Visible = false;
                dgvListAllReservationRoomForPerson.Visible = false;
                flpListRooms.Visible = true;
                txtSearchByNationalID.Clear();
                _RefreshFLP();
            }
            else if (cbFilter.SelectedIndex == 1 || cbFilter.SelectedIndex == 2 || cbFilter.SelectedIndex == 3)
            {
                txtSearchByNationalID.Visible = false;
                flpListRooms.Visible = false;
                txtSearchByNationalID.Clear();
                HandelCbFilter();
                dgvListAllReservationRoomForPerson.Visible = true;
            }
            else if (cbFilter.SelectedIndex == 4)
            {
                txtSearchByNationalID.Visible = false;
                dgvListAllReservationRoomForPerson.Visible = false;
                flpListRooms.Visible = true;
                txtSearchByNationalID.Clear();
                dtpCheckIn.MinDate = DateTime.Now;
                dtpCheckOut.MinDate = DateTime.Now.AddDays(1);
            }
            else if (cbFilter.SelectedIndex == 5)
            {
                _dtReservationRooms.DefaultView.RowFilter = "";
                txtSearchByNationalID.Visible = true;
                dgvListAllReservationRoomForPerson.Visible = true;
                flpListRooms.Visible = false;
                txtSearchByNationalID.Clear();
            }
            else if (cbFilter.SelectedIndex == 6)
            {
                _dtReservationRooms.DefaultView.RowFilter = "";
                txtSearchByNationalID.Visible = true;
                dgvListAllReservationRoomForPerson.Visible = true;
                flpListRooms.Visible = false;
                txtSearchByNationalID.Clear();
            }
        }

        private void txtSearchByNationalID_TextChanged(object sender, EventArgs e)
        {
            if (_dtReservationRooms.Rows.Count == 0)
                return;

            if (string.IsNullOrEmpty(txtSearchByNationalID.Text.Trim()))
            {
                _dtReservationRooms.DefaultView.RowFilter = "";
                return;
            }

            if (cbFilter.SelectedIndex == 5) // => NationalID
                _dtReservationRooms.DefaultView.RowFilter = $"[{"NationalID"}] = {txtSearchByNationalID.Text.Trim()}";
            else if (cbFilter.SelectedIndex == 6) // => ReservationID
                _dtReservationRooms.DefaultView.RowFilter = $"[{"ReservationID"}] = {txtSearchByNationalID.Text.Trim()}";
        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            dtpCheckOut.MinDate = dtpCheckIn.Value.AddDays(1);
        }

        private void btnSearchByDate_Click(object sender, EventArgs e)
        {
            flpListRooms.Controls.Clear();
            dgvListAllReservationRoomForPerson.Visible = false;
            flpListRooms.Visible = true;
            DataTable dt = clsReservationRooms.GetAllAvailableRooms(dtpCheckIn.Value, dtpCheckOut.Value);

            foreach (DataRow row in dt.Rows)
            {
                ctrCardRoomDetails RoomCard = new ctrCardRoomDetails();
                RoomCard.LoadRoomInfoByRoomNumber(Convert.ToInt32(row["RoomNumber"]));
                RoomCard.DataBack += DataBack;

                flpListRooms.Controls.Add(RoomCard);
            }

        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _FillTxtListUnits()
        {
            txtListUnits.Text = "";
            for (int index = 0; index < _ListUnits.Count(); index++)
            {
                txtListUnits.Text += _ListUnits[index];
                if (index != _ListUnits.Count() - 1)
                    txtListUnits.Text += ", ";
            }
        }

        private void addToListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_RoomNumber == -1 || _ListUnits.Contains(_RoomNumber))
                return;

            _ListUnits.Add(_RoomNumber);
            _FillTxtListUnits();
        }

        private void removeFromListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ListUnits.Remove(_RoomNumber);
            _FillTxtListUnits();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _ListUnits.Clear();
            txtListUnits.Text = "";
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            if (_ListUnits.Count() == 0)
                return;

            frmAddUpdateReservationRoom frm = new frmAddUpdateReservationRoom(_ListUnits);
            frm.ShowDialog();
            _RefreshDGV();
        }

        private void checkInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _liRRIds.Clear();

            if (dgvListAllReservationRoomForPerson.CurrentRow != null)
            {
                int RRID = (int)dgvListAllReservationRoomForPerson.CurrentRow.Cells[0].Value;

                _liRRIds.Add(RRID);

                if (clsReservationRooms.CheckIn(_liRRIds, 1, (DateTime)dgvListAllReservationRoomForPerson.CurrentRow.Cells[6].Value,
                                                             (DateTime)dgvListAllReservationRoomForPerson.CurrentRow.Cells[7].Value))
                {
                    MessageBox.Show("Done");
                    _RefreshDGV(); FillShortcut();
                }
                else
                {
                    MessageBox.Show("error");
                }
            }
        }

        private void checkOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _liRRIds.Clear();

            if (dgvListAllReservationRoomForPerson.CurrentRow != null)
            {
                int RRID = (int)dgvListAllReservationRoomForPerson.CurrentRow.Cells[0].Value;

                _liRRIds.Add(RRID);

                if (clsReservationRooms.CheckOut(_liRRIds, 1))
                {
                    MessageBox.Show("Done");
                    _RefreshDGV(); FillShortcut();
                }
                else
                {
                    MessageBox.Show("Error");
                }
            }
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _liRRIds.Clear();

            if (dgvListAllReservationRoomForPerson.CurrentRow != null)
            {
                int RRID = (int)dgvListAllReservationRoomForPerson.CurrentRow.Cells[0].Value;

                _liRRIds.Add(RRID);

                if (clsReservationRooms.Cancel(_liRRIds))
                {
                    MessageBox.Show("Done");
                    _RefreshDGV(); FillShortcut();
                }
                else
                {
                    MessageBox.Show("Error");
                }
            }
        }

        private void FillShortcut()
        {
            List<short> TempList = new List<short>();
            short TempInt = 0;

            /* For available rooms: */

            foreach(DataRow row in _dtReservationRooms.Rows)
            {
                DateTime CheckInDate = Convert.ToDateTime(row["CheckInDate"]);
                DateTime CheckOutDate = Convert.ToDateTime(row["CheckOutDate"]);

                if(DateTime.Now >= CheckInDate && DateTime.Now <= CheckOutDate && ( row["status"].ToString() == "جديد") || row["status"].ToString() == "نشط")
                {
                    TempList.Add(Convert.ToInt16(row["RoomNumber"]));
                }

            }

            foreach(DataRow row in _dtRooms.Rows)
            {
                if (!TempList.Contains(Convert.ToInt16(row["RoomNumber"])))
                {
                    TempInt++;
                }
            }

            lblRoomAvCount.Text = TempInt.ToString();

            /* For Check-In today: */

            TempList.Clear();
            TempInt = 0;

            foreach (DataRow row in _dtReservationRooms.Rows)
            {
                DateTime CheckInDate = Convert.ToDateTime(row["CheckInDate"]);

                if (CheckInDate.ToShortDateString() == DateTime.Today.ToShortDateString() && (row["status"].ToString() == "جديد"))
                {
                    TempList.Add(Convert.ToInt16(row["RoomNumber"]));
                }
            }

            TempInt = Convert.ToInt16( TempList.Count);
            lblCheckInToday.Text =  TempInt.ToString();

            /* For Check-Out today: */

            TempList.Clear();
            TempInt = 0;

            foreach (DataRow row in _dtReservationRooms.Rows)
            {
                DateTime CheckOutDate = Convert.ToDateTime(row["CheckOutDate"]);

                if (CheckOutDate.ToShortDateString() == DateTime.Today.ToShortDateString() && (row["status"].ToString() == "نشط"))
                {
                    TempList.Add(Convert.ToInt16(row["RoomNumber"]));
                }
            }

            TempInt = Convert.ToInt16(TempList.Count);
            lblCheckOutToday.Text = TempInt.ToString();

            /* For Upcoming Check-In: */

            TempList.Clear();
            TempInt = 0;

            foreach (DataRow row in _dtReservationRooms.Rows)
            {
                DateTime CheckInDate = Convert.ToDateTime(row["CheckInDate"]);

                if (CheckInDate.ToShortDateString() != DateTime.Today.ToShortDateString() && (row["status"].ToString() == "جديد"))
                {
                    TempList.Add(Convert.ToInt16(row["RoomNumber"]));
                }
            }

            TempInt = Convert.ToInt16(TempList.Count);
            lblUpcomingCheckIn.Text = TempInt.ToString();

            /* For active: */

            TempList.Clear();
            TempInt = 0;

            foreach (DataRow row in _dtReservationRooms.Rows)
            {
                if ((row["status"].ToString() == "نشط"))
                {
                    TempList.Add(Convert.ToInt16(row["RoomNumber"]));
                }
            }

            TempInt = Convert.ToInt16(TempList.Count);
            lblActive.Text = TempInt.ToString();

            /* For delayed Check-In: */

            TempList.Clear();
            TempInt = 0;

            foreach (DataRow row in _dtReservationRooms.Rows)
            {
                DateTime DelayedCheckIn = DateTime.Now.AddHours(2);

                if (Convert.ToDateTime(row["CheckInDate"]) >= DelayedCheckIn && (row["status"].ToString() == "جديد") 
                && (DateTime.Now >= Convert.ToDateTime(row["CheckInDate"]) && DateTime.Now <= Convert.ToDateTime(row["CheckOutDate"])))
                {
                    TempList.Add(Convert.ToInt16(row["RoomNumber"]));
                }
            }

            TempInt = Convert.ToInt16(TempList.Count);
            lblDelayedCheckIn.Text = TempInt.ToString();

            /* For Overdue Check-Out: */

            TempList.Clear();
            TempInt = 0;

            foreach (DataRow row in _dtReservationRooms.Rows)
            {
                if (DateTime.Now > Convert.ToDateTime(row["CheckOutDate"]) && (row["status"].ToString() == "نشط"))
                {
                    TempList.Add(Convert.ToInt16(row["RoomNumber"]));
                }
            }

            TempInt = Convert.ToInt16(TempList.Count);
            lblOverdueCheckOut.Text = TempInt.ToString();

        }

        private void txtSearchByNationalID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }


    }
}