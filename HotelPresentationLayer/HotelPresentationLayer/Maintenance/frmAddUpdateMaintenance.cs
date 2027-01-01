using HotelBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelPresentationLayer.Maintenance
{
    public partial class frmAddUpdateMaintenance : Form
    {
        private clsMaintenance _Maintenance;
        clsMaintenance.enMode _Mode = clsMaintenance.enMode.AddNew;
        private int _MaintenanceID = -1;

        public frmAddUpdateMaintenance()
        {
            InitializeComponent();
            _Mode = clsMaintenance.enMode.AddNew;
            _MaintenanceID = -1;
        }

        public frmAddUpdateMaintenance(int MaintenanceID)
        {
            InitializeComponent();
            _Mode = clsMaintenance.enMode.Update;
            _MaintenanceID = MaintenanceID;
        }

        private void _ResetControls()
        {
            this.Text = "Add new maintenance";
            _Maintenance = new clsMaintenance();
            lblPath.Text = "النظام / الصيانة / اضافة";
            lblMaintenanceID.Text = "???";
            txtRoomNumber.Text = "";
            txtRoomNumber.ReadOnly = false;
            txtDescription.Text = "";
        }

        private void _LoadData()
        {
            this.Text = "Update maintenance";
            _Maintenance = clsMaintenance.GetMaintenanceInfoByID(_MaintenanceID);

            if (_Maintenance != null)
            {
                lblPath.Text = "النظام / الصيانة / تعديل";
                lblMaintenanceID.Text = _Maintenance.MaintenanceID.ToString();
                txtRoomNumber.Text = _Maintenance.RoomInfo.RoomNumber.ToString();
                txtDescription.Text = _Maintenance.Description;
                txtRoomNumber.ReadOnly = true;
            }
        }

        private void AddUpdateMaintenance_Load(object sender, EventArgs e)
        {
            _ResetControls();

            if (_Mode == clsMaintenance.enMode.Update)
                _LoadData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRoomNumber.Text.Trim()))
            {
                MessageBox.Show("يجب ادخال رقم الغرفة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrEmpty(txtDescription.Text.Trim()))
            {
                MessageBox.Show("يجب ادخال وصف للصيانة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!clsRooms.IsRoomExistByRoomNumber(Convert.ToInt32(txtRoomNumber.Text.Trim())))
            {
                MessageBox.Show("الغرفة المختارة غير متوفرة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int RoomID = clsRooms.GetRoomInfoByRoomNumber(Convert.ToInt32(txtRoomNumber.Text.Trim())).RoomID;
            _Maintenance.RoomID = RoomID;
            _Maintenance.Description = txtDescription.Text.Trim();

            if (_Maintenance.Save())
            {
                lblMaintenanceID.Text = _Maintenance.MaintenanceID.ToString();
                btnSave.Enabled = false;
                MessageBox.Show("تم الحفظ", "Data Saved Successfully.", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("هناك خطأ ما", "ُError", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtRoomNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}