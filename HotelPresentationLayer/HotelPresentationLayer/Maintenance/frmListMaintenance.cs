using HotelBusinessLayer;
using HotelPresentationLayer.Rooms.Controls;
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
    public partial class frmListMaintenance : Form
    {
        private int _MaintenanceID = -1;

        DataTable _dtAllMaintenance = new DataTable();

        public frmListMaintenance()
        {
            InitializeComponent();
        }

        private void frmListMaintenance_Load(object sender, EventArgs e)
        {
            cbFilterMaintenance.SelectedIndex = 0;
            _RefreshDGV();
            _FillShortcut();
        }

        private void _RefreshDGV()
        {
            _dtAllMaintenance = clsMaintenance.GetAllMaintenanceAdvanced();
            dgvListMaintenance.DataSource = _dtAllMaintenance;

            if (dgvListMaintenance.Rows.Count > 0)
            {
                dgvListMaintenance.Columns[0].HeaderText = "M.ID";
                dgvListMaintenance.Columns[0].Width = 50;

                dgvListMaintenance.Columns[1].HeaderText = "رقم الغرفة";
                dgvListMaintenance.Columns[1].Width = 50;

                dgvListMaintenance.Columns[2].HeaderText = "الوصف";
                dgvListMaintenance.Columns[2].Width = 200;

                dgvListMaintenance.Columns[3].HeaderText = "الحالة";
                dgvListMaintenance.Columns[3].Width = 70;
            }
        }

        private void _FillShortcut()
        {
            short Temp = 0;

            lblTotalOrders.Text = _dtAllMaintenance.Rows.Count.ToString(); // For Total Orders

            // For Now
            foreach (DataRow row in _dtAllMaintenance.Rows)
            {
                if (row["status"].ToString() == "جديد")
                {
                    Temp++;
                }
            }
            lblNew.Text = Temp.ToString();

            // For Completed
            Temp = 0;
            foreach (DataRow row in _dtAllMaintenance.Rows)
            {
                if (row["status"].ToString() == "مكتمل")
                {
                    Temp++;
                }
            }
            lblCompleted.Text = Temp.ToString();

            // For Cancel
            Temp = 0;
            foreach (DataRow row in _dtAllMaintenance.Rows)
            {
                if (row["status"].ToString() == "ملغي")
                {
                    Temp++;
                }
            }
            lblCancel.Text = Temp.ToString();

            // For Rooms
            Temp = 0;
            HashSet<short> Rooms = new HashSet<short>();

            foreach (DataRow row in _dtAllMaintenance.Rows)
            {
                Rooms.Add(Convert.ToInt16(row["RoomNumber"]));
            }
            lblRooms.Text = Rooms.Count.ToString();

        }

        private void addMaintenaceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateMaintenance frm = new frmAddUpdateMaintenance((int)dgvListMaintenance.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListMaintenance_Load(null, null);
        }

        private void maintenanceCompletedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من انهاء الطلب؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                if (clsMaintenance.MaintenanceComplete(_MaintenanceID))
                {
                    MessageBox.Show("تم الانتهاء من الصيانة");
                    frmListMaintenance_Load(null, null);
                }
                else
                {
                    MessageBox.Show("هناك خطأ ما", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("لا يمكنك انهاء الطلب, الوحدة لا يوجد عليها طلب صيانة", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void canselToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من الغاء الطلب ؟", "تنبيه", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                if (clsMaintenance.MaintenanceCancel(_MaintenanceID))
                {
                    MessageBox.Show("تم الغاء طلب الصيانة");
                    frmListMaintenance_Load(null, null);
                }
                else
                {
                    MessageBox.Show("هناك خطأ ما", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("لا يمكنك الغاء الطلب, الوحدة لا يوجد عليها طلب صيانة", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            _MaintenanceID = (int)dgvListMaintenance.CurrentRow.Cells[0].Value;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilterMaintenance_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearchByRoomNumber.Visible = false;

            if (cbFilterMaintenance.SelectedIndex == 0)
            {
                _dtAllMaintenance.DefaultView.RowFilter = "";
            }
            else if (cbFilterMaintenance.SelectedIndex == 1)
            {
                _dtAllMaintenance.DefaultView.RowFilter = $"[status] = 'جديد'";
            }
            else if (cbFilterMaintenance.SelectedIndex == 2)
            {
                _dtAllMaintenance.DefaultView.RowFilter = $"[status] = 'مكتمل'";
            }
            else if (cbFilterMaintenance.SelectedIndex == 3)
            {
                _dtAllMaintenance.DefaultView.RowFilter = $"[status] = 'ملغي'";
            }
            else if (cbFilterMaintenance.SelectedIndex == 4)
            {
                _dtAllMaintenance.DefaultView.RowFilter = "";
                txtSearchByRoomNumber.Visible = true;
            }
        }

        private void txtSearchByRoomNumber_TextChanged(object sender, EventArgs e)
        {
            if (_dtAllMaintenance.Rows.Count == 0)
                return;

            if (string.IsNullOrEmpty(txtSearchByRoomNumber.Text.Trim()))
            {
                _dtAllMaintenance.DefaultView.RowFilter = "";
                return;
            }
            _dtAllMaintenance.DefaultView.RowFilter = $"[{"RoomNumber"}] = {txtSearchByRoomNumber.Text.Trim()}";

        }

        private void txtSearchByRoomNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmAddUpdateMaintenance frm = new frmAddUpdateMaintenance();
            frm.ShowDialog();
        }
    }
}
