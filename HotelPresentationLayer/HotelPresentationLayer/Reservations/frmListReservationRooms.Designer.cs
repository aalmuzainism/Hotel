namespace HotelPresentationLayer.Reservations
{
    partial class frmListReservationRooms
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.flpListRooms = new System.Windows.Forms.FlowLayoutPanel();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.bookingDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.reservationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripSeparator();
            this.addToListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem6 = new System.Windows.Forms.ToolStripSeparator();
            this.removeFromListToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnClose = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.cbFilter = new System.Windows.Forms.ComboBox();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.btnSearchByDate = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtSearchByNationalID = new System.Windows.Forms.TextBox();
            this.txtListUnits = new System.Windows.Forms.TextBox();
            this.btnReservation = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvListAllReservationRoomForPerson = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.checkInToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.checkOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem4 = new System.Windows.Forms.ToolStripSeparator();
            this.cancelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblCheckInToday = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblRoomAvCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblCheckOutToday = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblUpcomingCheckIn = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblActive = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblDelayedCheckIn = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblOverdueCheckOut = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.contextMenuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListAllReservationRoomForPerson)).BeginInit();
            this.contextMenuStrip2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // flpListRooms
            // 
            this.flpListRooms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpListRooms.ContextMenuStrip = this.contextMenuStrip1;
            this.flpListRooms.Location = new System.Drawing.Point(12, 416);
            this.flpListRooms.Name = "flpListRooms";
            this.flpListRooms.Size = new System.Drawing.Size(1476, 300);
            this.flpListRooms.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bookingDetailsToolStripMenuItem,
            this.toolStripMenuItem2,
            this.reservationToolStripMenuItem,
            this.toolStripMenuItem3,
            this.addToListToolStripMenuItem,
            this.toolStripMenuItem6,
            this.removeFromListToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(222, 142);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // bookingDetailsToolStripMenuItem
            // 
            this.bookingDetailsToolStripMenuItem.Name = "bookingDetailsToolStripMenuItem";
            this.bookingDetailsToolStripMenuItem.Size = new System.Drawing.Size(221, 30);
            this.bookingDetailsToolStripMenuItem.Text = "Booking Details";
            this.bookingDetailsToolStripMenuItem.Click += new System.EventHandler(this.bookingDetailsToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(218, 6);
            // 
            // reservationToolStripMenuItem
            // 
            this.reservationToolStripMenuItem.Name = "reservationToolStripMenuItem";
            this.reservationToolStripMenuItem.Size = new System.Drawing.Size(221, 30);
            this.reservationToolStripMenuItem.Text = "Reservation";
            this.reservationToolStripMenuItem.Click += new System.EventHandler(this.reservationToolStripMenuItem_Click);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(218, 6);
            // 
            // addToListToolStripMenuItem
            // 
            this.addToListToolStripMenuItem.Name = "addToListToolStripMenuItem";
            this.addToListToolStripMenuItem.Size = new System.Drawing.Size(221, 30);
            this.addToListToolStripMenuItem.Text = "AddToList";
            this.addToListToolStripMenuItem.Click += new System.EventHandler(this.addToListToolStripMenuItem_Click);
            // 
            // toolStripMenuItem6
            // 
            this.toolStripMenuItem6.Name = "toolStripMenuItem6";
            this.toolStripMenuItem6.Size = new System.Drawing.Size(218, 6);
            // 
            // removeFromListToolStripMenuItem
            // 
            this.removeFromListToolStripMenuItem.Name = "removeFromListToolStripMenuItem";
            this.removeFromListToolStripMenuItem.Size = new System.Drawing.Size(221, 30);
            this.removeFromListToolStripMenuItem.Text = "RemoveFromList";
            this.removeFromListToolStripMenuItem.Click += new System.EventHandler(this.removeFromListToolStripMenuItem_Click);
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(101)))));
            this.btnClose.Location = new System.Drawing.Point(1398, 723);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 35);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "اغلاق";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 30F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(101)))));
            this.label1.Location = new System.Drawing.Point(609, 9);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(182, 48);
            this.label1.TabIndex = 9;
            this.label1.Text = "الحجوزات ";
            // 
            // cbFilter
            // 
            this.cbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilter.Font = new System.Drawing.Font("Tahoma", 12F);
            this.cbFilter.FormattingEnabled = true;
            this.cbFilter.Items.AddRange(new object[] {
            "شاغر",
            "الوصول اليوم",
            "الخروج اليوم",
            "نشط",
            "المتاح بتاريخ",
            "البحث بالهوية",
            "البحث برقم الحجز"});
            this.cbFilter.Location = new System.Drawing.Point(1298, 383);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(190, 27);
            this.cbFilter.TabIndex = 10;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // dtpCheckIn
            // 
            this.dtpCheckIn.CalendarFont = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCheckIn.CalendarMonthBackground = System.Drawing.Color.White;
            this.dtpCheckIn.Font = new System.Drawing.Font("Tahoma", 12F);
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckIn.Location = new System.Drawing.Point(17, 19);
            this.dtpCheckIn.Name = "dtpCheckIn";
            this.dtpCheckIn.Size = new System.Drawing.Size(130, 27);
            this.dtpCheckIn.TabIndex = 12;
            this.dtpCheckIn.ValueChanged += new System.EventHandler(this.dtpCheckIn_ValueChanged);
            // 
            // dtpCheckOut
            // 
            this.dtpCheckOut.CalendarFont = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCheckOut.CalendarForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(101)))));
            this.dtpCheckOut.Font = new System.Drawing.Font("Tahoma", 12F);
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckOut.Location = new System.Drawing.Point(17, 68);
            this.dtpCheckOut.Name = "dtpCheckOut";
            this.dtpCheckOut.Size = new System.Drawing.Size(130, 27);
            this.dtpCheckOut.TabIndex = 13;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Tahoma", 14F);
            this.lblFrom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(101)))));
            this.lblFrom.Location = new System.Drawing.Point(158, 19);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(34, 23);
            this.lblFrom.TabIndex = 14;
            this.lblFrom.Text = "من";
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Tahoma", 14F);
            this.lblTo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(101)))));
            this.lblTo.Location = new System.Drawing.Point(153, 68);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(39, 23);
            this.lblTo.TabIndex = 15;
            this.lblTo.Text = "الى";
            // 
            // btnSearchByDate
            // 
            this.btnSearchByDate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchByDate.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnSearchByDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(101)))));
            this.btnSearchByDate.Location = new System.Drawing.Point(62, 116);
            this.btnSearchByDate.Name = "btnSearchByDate";
            this.btnSearchByDate.Size = new System.Drawing.Size(73, 30);
            this.btnSearchByDate.TabIndex = 16;
            this.btnSearchByDate.Text = "بحث";
            this.btnSearchByDate.UseVisualStyleBackColor = true;
            this.btnSearchByDate.Click += new System.EventHandler(this.btnSearchByDate_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtpCheckIn);
            this.groupBox1.Controls.Add(this.btnSearchByDate);
            this.groupBox1.Controls.Add(this.dtpCheckOut);
            this.groupBox1.Controls.Add(this.lblTo);
            this.groupBox1.Controls.Add(this.lblFrom);
            this.groupBox1.Location = new System.Drawing.Point(1294, 219);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(194, 158);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            // 
            // txtSearchByNationalID
            // 
            this.txtSearchByNationalID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchByNationalID.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchByNationalID.Location = new System.Drawing.Point(1102, 383);
            this.txtSearchByNationalID.MaxLength = 10;
            this.txtSearchByNationalID.Name = "txtSearchByNationalID";
            this.txtSearchByNationalID.Size = new System.Drawing.Size(190, 27);
            this.txtSearchByNationalID.TabIndex = 20;
            this.txtSearchByNationalID.Visible = false;
            this.txtSearchByNationalID.TextChanged += new System.EventHandler(this.txtSearchByNationalID_TextChanged);
            this.txtSearchByNationalID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSearch_KeyPress);
            // 
            // txtListUnits
            // 
            this.txtListUnits.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(36)))), ((int)(((byte)(58)))));
            this.txtListUnits.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtListUnits.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtListUnits.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(101)))));
            this.txtListUnits.Location = new System.Drawing.Point(1294, 12);
            this.txtListUnits.Multiline = true;
            this.txtListUnits.Name = "txtListUnits";
            this.txtListUnits.ReadOnly = true;
            this.txtListUnits.Size = new System.Drawing.Size(194, 56);
            this.txtListUnits.TabIndex = 23;
            // 
            // btnReservation
            // 
            this.btnReservation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReservation.Font = new System.Drawing.Font("Tahoma", 14F);
            this.btnReservation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(101)))));
            this.btnReservation.Location = new System.Drawing.Point(1396, 74);
            this.btnReservation.Name = "btnReservation";
            this.btnReservation.Size = new System.Drawing.Size(90, 35);
            this.btnReservation.TabIndex = 24;
            this.btnReservation.Text = "حجز";
            this.btnReservation.UseVisualStyleBackColor = true;
            this.btnReservation.Click += new System.EventHandler(this.btnReservation_Click);
            // 
            // btnClear
            // 
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Tahoma", 13F);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(101)))));
            this.btnClear.Location = new System.Drawing.Point(1294, 74);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(96, 35);
            this.btnClear.TabIndex = 25;
            this.btnClear.Text = "حذف الكل";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // dgvListAllReservationRoomForPerson
            // 
            this.dgvListAllReservationRoomForPerson.AllowUserToAddRows = false;
            this.dgvListAllReservationRoomForPerson.AllowUserToDeleteRows = false;
            this.dgvListAllReservationRoomForPerson.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvListAllReservationRoomForPerson.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(36)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 12F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvListAllReservationRoomForPerson.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvListAllReservationRoomForPerson.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListAllReservationRoomForPerson.ContextMenuStrip = this.contextMenuStrip2;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 12F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvListAllReservationRoomForPerson.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvListAllReservationRoomForPerson.Location = new System.Drawing.Point(12, 416);
            this.dgvListAllReservationRoomForPerson.Name = "dgvListAllReservationRoomForPerson";
            this.dgvListAllReservationRoomForPerson.ReadOnly = true;
            this.dgvListAllReservationRoomForPerson.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 12F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvListAllReservationRoomForPerson.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvListAllReservationRoomForPerson.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListAllReservationRoomForPerson.Size = new System.Drawing.Size(1476, 300);
            this.dgvListAllReservationRoomForPerson.TabIndex = 27;
            this.dgvListAllReservationRoomForPerson.Visible = false;
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.contextMenuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.checkInToolStripMenuItem,
            this.toolStripMenuItem1,
            this.checkOutToolStripMenuItem,
            this.toolStripMenuItem4,
            this.cancelToolStripMenuItem});
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(167, 106);
            // 
            // checkInToolStripMenuItem
            // 
            this.checkInToolStripMenuItem.Name = "checkInToolStripMenuItem";
            this.checkInToolStripMenuItem.Size = new System.Drawing.Size(166, 30);
            this.checkInToolStripMenuItem.Text = "CheckIn";
            this.checkInToolStripMenuItem.Click += new System.EventHandler(this.checkInToolStripMenuItem_Click_1);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(163, 6);
            // 
            // checkOutToolStripMenuItem
            // 
            this.checkOutToolStripMenuItem.Name = "checkOutToolStripMenuItem";
            this.checkOutToolStripMenuItem.Size = new System.Drawing.Size(166, 30);
            this.checkOutToolStripMenuItem.Text = "CheckOut";
            this.checkOutToolStripMenuItem.Click += new System.EventHandler(this.checkOutToolStripMenuItem_Click_1);
            // 
            // toolStripMenuItem4
            // 
            this.toolStripMenuItem4.Name = "toolStripMenuItem4";
            this.toolStripMenuItem4.Size = new System.Drawing.Size(163, 6);
            // 
            // cancelToolStripMenuItem
            // 
            this.cancelToolStripMenuItem.Name = "cancelToolStripMenuItem";
            this.cancelToolStripMenuItem.Size = new System.Drawing.Size(166, 30);
            this.cancelToolStripMenuItem.Text = "Cancel";
            this.cancelToolStripMenuItem.Click += new System.EventHandler(this.cancelToolStripMenuItem_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblOverdueCheckOut);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.lblDelayedCheckIn);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.lblActive);
            this.groupBox2.Controls.Add(this.lblUpcomingCheckIn);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.lblCheckOutToday);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.lblCheckInToday);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.lblRoomAvCount);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Font = new System.Drawing.Font("Tahoma", 9F);
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(175)))), ((int)(((byte)(101)))));
            this.groupBox2.Location = new System.Drawing.Point(12, 335);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(1084, 75);
            this.groupBox2.TabIndex = 30;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ملخص";
            // 
            // lblCheckInToday
            // 
            this.lblCheckInToday.AutoSize = true;
            this.lblCheckInToday.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblCheckInToday.Location = new System.Drawing.Point(816, 32);
            this.lblCheckInToday.Name = "lblCheckInToday";
            this.lblCheckInToday.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCheckInToday.Size = new System.Drawing.Size(33, 19);
            this.lblCheckInToday.TabIndex = 3;
            this.lblCheckInToday.Text = "؟؟؟";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label4.Location = new System.Drawing.Point(842, 32);
            this.label4.Name = "label4";
            this.label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label4.Size = new System.Drawing.Size(96, 19);
            this.label4.TabIndex = 2;
            this.label4.Text = "الوصول اليوم:";
            // 
            // lblRoomAvCount
            // 
            this.lblRoomAvCount.AutoSize = true;
            this.lblRoomAvCount.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblRoomAvCount.Location = new System.Drawing.Point(944, 32);
            this.lblRoomAvCount.Name = "lblRoomAvCount";
            this.lblRoomAvCount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblRoomAvCount.Size = new System.Drawing.Size(33, 19);
            this.lblRoomAvCount.TabIndex = 1;
            this.lblRoomAvCount.Text = "؟؟؟";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label2.Location = new System.Drawing.Point(970, 32);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(108, 19);
            this.label2.TabIndex = 0;
            this.label2.Text = "الغرف المتاحه:";
            // 
            // lblCheckOutToday
            // 
            this.lblCheckOutToday.AutoSize = true;
            this.lblCheckOutToday.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblCheckOutToday.Location = new System.Drawing.Point(685, 32);
            this.lblCheckOutToday.Name = "lblCheckOutToday";
            this.lblCheckOutToday.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCheckOutToday.Size = new System.Drawing.Size(33, 19);
            this.lblCheckOutToday.TabIndex = 5;
            this.lblCheckOutToday.Text = "؟؟؟";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label5.Location = new System.Drawing.Point(715, 32);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label5.Size = new System.Drawing.Size(95, 19);
            this.label5.TabIndex = 4;
            this.label5.Text = "الخروج اليوم:";
            // 
            // lblUpcomingCheckIn
            // 
            this.lblUpcomingCheckIn.AutoSize = true;
            this.lblUpcomingCheckIn.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblUpcomingCheckIn.Location = new System.Drawing.Point(458, 32);
            this.lblUpcomingCheckIn.Name = "lblUpcomingCheckIn";
            this.lblUpcomingCheckIn.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblUpcomingCheckIn.Size = new System.Drawing.Size(33, 19);
            this.lblUpcomingCheckIn.TabIndex = 7;
            this.lblUpcomingCheckIn.Text = "؟؟؟";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label6.Location = new System.Drawing.Point(488, 32);
            this.label6.Name = "label6";
            this.label6.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label6.Size = new System.Drawing.Size(103, 19);
            this.label6.TabIndex = 6;
            this.label6.Text = "الوصول القادم:";
            // 
            // lblActive
            // 
            this.lblActive.AutoSize = true;
            this.lblActive.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblActive.Location = new System.Drawing.Point(604, 32);
            this.lblActive.Name = "lblActive";
            this.lblActive.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblActive.Size = new System.Drawing.Size(33, 19);
            this.lblActive.TabIndex = 9;
            this.lblActive.Text = "؟؟؟";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label7.Location = new System.Drawing.Point(632, 32);
            this.label7.Name = "label7";
            this.label7.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label7.Size = new System.Drawing.Size(47, 19);
            this.label7.TabIndex = 8;
            this.label7.Text = "نشط:";
            // 
            // lblDelayedCheckIn
            // 
            this.lblDelayedCheckIn.AutoSize = true;
            this.lblDelayedCheckIn.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblDelayedCheckIn.Location = new System.Drawing.Point(330, 32);
            this.lblDelayedCheckIn.Name = "lblDelayedCheckIn";
            this.lblDelayedCheckIn.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblDelayedCheckIn.Size = new System.Drawing.Size(33, 19);
            this.lblDelayedCheckIn.TabIndex = 11;
            this.lblDelayedCheckIn.Text = "؟؟؟";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label8.Location = new System.Drawing.Point(359, 32);
            this.label8.Name = "label8";
            this.label8.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label8.Size = new System.Drawing.Size(93, 19);
            this.label8.TabIndex = 10;
            this.label8.Text = "وصول متأخر:";
            // 
            // lblOverdueCheckOut
            // 
            this.lblOverdueCheckOut.AutoSize = true;
            this.lblOverdueCheckOut.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblOverdueCheckOut.Location = new System.Drawing.Point(203, 32);
            this.lblOverdueCheckOut.Name = "lblOverdueCheckOut";
            this.lblOverdueCheckOut.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblOverdueCheckOut.Size = new System.Drawing.Size(33, 19);
            this.lblOverdueCheckOut.TabIndex = 13;
            this.lblOverdueCheckOut.Text = "؟؟؟";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label9.Location = new System.Drawing.Point(232, 32);
            this.label9.Name = "label9";
            this.label9.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label9.Size = new System.Drawing.Size(92, 19);
            this.label9.TabIndex = 12;
            this.label9.Text = "خروج متأخر:";
            // 
            // frmListReservationRooms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(36)))), ((int)(((byte)(58)))));
            this.ClientSize = new System.Drawing.Size(1500, 770);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dgvListAllReservationRoomForPerson);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnReservation);
            this.Controls.Add(this.txtListUnits);
            this.Controls.Add(this.txtSearchByNationalID);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cbFilter);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.flpListRooms);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmListReservationRooms";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ListReservationRooms";
            this.Load += new System.EventHandler(this.frmListReservationRooms_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListAllReservationRoomForPerson)).EndInit();
            this.contextMenuStrip2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpListRooms;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem bookingDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem reservationToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem3;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbFilter;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.Button btnSearchByDate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtSearchByNationalID;
        private System.Windows.Forms.TextBox txtListUnits;
        private System.Windows.Forms.Button btnReservation;
        private System.Windows.Forms.ToolStripMenuItem addToListToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem6;
        private System.Windows.Forms.ToolStripMenuItem removeFromListToolStripMenuItem;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvListAllReservationRoomForPerson;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.ToolStripMenuItem checkInToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem checkOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem4;
        private System.Windows.Forms.ToolStripMenuItem cancelToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblRoomAvCount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblCheckInToday;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCheckOutToday;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblUpcomingCheckIn;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblActive;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblDelayedCheckIn;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblOverdueCheckOut;
        private System.Windows.Forms.Label label9;
    }
}