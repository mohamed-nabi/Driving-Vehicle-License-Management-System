namespace DVLD
{
    partial class frmMian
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
            this.msMainMenue = new System.Windows.Forms.MenuStrip();
            this.tsmiApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDrivingLicenseServices = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiNewDrivingLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiLocalLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiInternationalLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiRenewDrivingLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiReplacmentForLOrDLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiReleaseDetainedDrvingLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiRetakeTest = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiManageApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiLocalDrvingLicenseApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiInternationalLicenseApplication = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiDetainLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiManageDetainedLicenses = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDetainLicenses = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiReleaseDetainedLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiManageApplicationType = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiManageTestType = new System.Windows.Forms.ToolStripMenuItem();
            this.tmsiPeople = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDrivers = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAccountSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiCurrentUserInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiSignOut = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.msMainMenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // msMainMenue
            // 
            this.msMainMenue.BackColor = System.Drawing.Color.White;
            this.msMainMenue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.msMainMenue.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiApplication,
            this.tmsiPeople,
            this.tsmiDrivers,
            this.tsmiUsers,
            this.tsmiAccountSettings});
            this.msMainMenue.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            this.msMainMenue.Location = new System.Drawing.Point(0, 0);
            this.msMainMenue.Name = "msMainMenue";
            this.msMainMenue.Padding = new System.Windows.Forms.Padding(8, 2, 0, 2);
            this.msMainMenue.Size = new System.Drawing.Size(1115, 72);
            this.msMainMenue.TabIndex = 1;
            this.msMainMenue.Text = "menuStrip1";
            this.msMainMenue.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.msMainMenue_ItemClicked);
            // 
            // tsmiApplication
            // 
            this.tsmiApplication.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiDrivingLicenseServices,
            this.toolStripSeparator1,
            this.tsmiManageApplication,
            this.toolStripSeparator2,
            this.tsmiDetainLicense,
            this.tsmiManageApplicationType,
            this.tsmiManageTestType});
            this.tsmiApplication.Image = global::DVLD.Properties.Resources.Applications_64;
            this.tsmiApplication.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiApplication.Name = "tsmiApplication";
            this.tsmiApplication.Size = new System.Drawing.Size(175, 68);
            this.tsmiApplication.Text = "&Application";
            // 
            // tsmiDrivingLicenseServices
            // 
            this.tsmiDrivingLicenseServices.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiNewDrivingLicense,
            this.tsmiRenewDrivingLicense,
            this.toolStripSeparator4,
            this.tsmiReplacmentForLOrDLicense,
            this.toolStripSeparator3,
            this.tsmiReleaseDetainedDrvingLicense,
            this.tsmiRetakeTest});
            this.tsmiDrivingLicenseServices.Image = global::DVLD.Properties.Resources.Driver_License_48;
            this.tsmiDrivingLicenseServices.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiDrivingLicenseServices.Name = "tsmiDrivingLicenseServices";
            this.tsmiDrivingLicenseServices.Size = new System.Drawing.Size(324, 70);
            this.tsmiDrivingLicenseServices.Text = "&Driving License Services";
            // 
            // tsmiNewDrivingLicense
            // 
            this.tsmiNewDrivingLicense.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiLocalLicense,
            this.tsmiInternationalLicense});
            this.tsmiNewDrivingLicense.Image = global::DVLD.Properties.Resources.New_Driving_License_32;
            this.tsmiNewDrivingLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiNewDrivingLicense.Name = "tsmiNewDrivingLicense";
            this.tsmiNewDrivingLicense.Size = new System.Drawing.Size(419, 38);
            this.tsmiNewDrivingLicense.Text = "&New Driving License";
            // 
            // tsmiLocalLicense
            // 
            this.tsmiLocalLicense.Image = global::DVLD.Properties.Resources.Local_32;
            this.tsmiLocalLicense.Name = "tsmiLocalLicense";
            this.tsmiLocalLicense.Size = new System.Drawing.Size(240, 26);
            this.tsmiLocalLicense.Text = "Local License";
            this.tsmiLocalLicense.Click += new System.EventHandler(this.tsmiLocalLicense_Click);
            // 
            // tsmiInternationalLicense
            // 
            this.tsmiInternationalLicense.Image = global::DVLD.Properties.Resources.International_32;
            this.tsmiInternationalLicense.Name = "tsmiInternationalLicense";
            this.tsmiInternationalLicense.Size = new System.Drawing.Size(240, 26);
            this.tsmiInternationalLicense.Text = "International License";
            this.tsmiInternationalLicense.Click += new System.EventHandler(this.tsmiInternationalLicense_Click);
            // 
            // tsmiRenewDrivingLicense
            // 
            this.tsmiRenewDrivingLicense.Image = global::DVLD.Properties.Resources.Renew_Driving_License_32;
            this.tsmiRenewDrivingLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiRenewDrivingLicense.Name = "tsmiRenewDrivingLicense";
            this.tsmiRenewDrivingLicense.Size = new System.Drawing.Size(419, 38);
            this.tsmiRenewDrivingLicense.Text = "&Renew Driving License";
            this.tsmiRenewDrivingLicense.Click += new System.EventHandler(this.tsmiRenewDrivingLicense_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(416, 6);
            // 
            // tsmiReplacmentForLOrDLicense
            // 
            this.tsmiReplacmentForLOrDLicense.Image = global::DVLD.Properties.Resources.Damaged_Driving_License_32;
            this.tsmiReplacmentForLOrDLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiReplacmentForLOrDLicense.Name = "tsmiReplacmentForLOrDLicense";
            this.tsmiReplacmentForLOrDLicense.Size = new System.Drawing.Size(419, 38);
            this.tsmiReplacmentForLOrDLicense.Text = "Replacement For Lost Or &Damaged License";
            this.tsmiReplacmentForLOrDLicense.Click += new System.EventHandler(this.tsmiReplacmentForLOrDLicense_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(416, 6);
            // 
            // tsmiReleaseDetainedDrvingLicense
            // 
            this.tsmiReleaseDetainedDrvingLicense.Image = global::DVLD.Properties.Resources.Detained_Driving_License_32;
            this.tsmiReleaseDetainedDrvingLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiReleaseDetainedDrvingLicense.Name = "tsmiReleaseDetainedDrvingLicense";
            this.tsmiReleaseDetainedDrvingLicense.Size = new System.Drawing.Size(419, 38);
            this.tsmiReleaseDetainedDrvingLicense.Text = "Release Detained Drving License";
            // 
            // tsmiRetakeTest
            // 
            this.tsmiRetakeTest.Image = global::DVLD.Properties.Resources.Retake_Test_32;
            this.tsmiRetakeTest.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiRetakeTest.Name = "tsmiRetakeTest";
            this.tsmiRetakeTest.Size = new System.Drawing.Size(419, 38);
            this.tsmiRetakeTest.Text = "Retake Test";
            this.tsmiRetakeTest.Click += new System.EventHandler(this.tsmiRetakeTest_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(321, 6);
            // 
            // tsmiManageApplication
            // 
            this.tsmiManageApplication.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiLocalDrvingLicenseApplication,
            this.tsmiInternationalLicenseApplication});
            this.tsmiManageApplication.Image = global::DVLD.Properties.Resources.Manage_Applications_64;
            this.tsmiManageApplication.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiManageApplication.Name = "tsmiManageApplication";
            this.tsmiManageApplication.Size = new System.Drawing.Size(324, 70);
            this.tsmiManageApplication.Text = "Manage Application";
            // 
            // tsmiLocalDrvingLicenseApplication
            // 
            this.tsmiLocalDrvingLicenseApplication.Image = global::DVLD.Properties.Resources.Local_32;
            this.tsmiLocalDrvingLicenseApplication.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiLocalDrvingLicenseApplication.Name = "tsmiLocalDrvingLicenseApplication";
            this.tsmiLocalDrvingLicenseApplication.Size = new System.Drawing.Size(349, 38);
            this.tsmiLocalDrvingLicenseApplication.Text = "Local Drving License Application";
            this.tsmiLocalDrvingLicenseApplication.Click += new System.EventHandler(this.tsmiLocalDrvingLicenseApplication_Click);
            // 
            // tsmiInternationalLicenseApplication
            // 
            this.tsmiInternationalLicenseApplication.Image = global::DVLD.Properties.Resources.International_32;
            this.tsmiInternationalLicenseApplication.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiInternationalLicenseApplication.Name = "tsmiInternationalLicenseApplication";
            this.tsmiInternationalLicenseApplication.Size = new System.Drawing.Size(349, 38);
            this.tsmiInternationalLicenseApplication.Text = "International License Application";
            this.tsmiInternationalLicenseApplication.Click += new System.EventHandler(this.tsmiInternationalLicenseApplication_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(321, 6);
            // 
            // tsmiDetainLicense
            // 
            this.tsmiDetainLicense.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiManageDetainedLicenses,
            this.tsmiDetainLicenses,
            this.tsmiReleaseDetainedLicense});
            this.tsmiDetainLicense.Image = global::DVLD.Properties.Resources.Detain_64;
            this.tsmiDetainLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiDetainLicense.Name = "tsmiDetainLicense";
            this.tsmiDetainLicense.Size = new System.Drawing.Size(324, 70);
            this.tsmiDetainLicense.Text = "Detain License";
            // 
            // tsmiManageDetainedLicenses
            // 
            this.tsmiManageDetainedLicenses.Image = global::DVLD.Properties.Resources.Detain_32;
            this.tsmiManageDetainedLicenses.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiManageDetainedLicenses.Name = "tsmiManageDetainedLicenses";
            this.tsmiManageDetainedLicenses.Size = new System.Drawing.Size(300, 38);
            this.tsmiManageDetainedLicenses.Text = "Manage Detained Licenses";
            this.tsmiManageDetainedLicenses.Click += new System.EventHandler(this.tsmiManageDetainedLicenses_Click);
            // 
            // tsmiDetainLicenses
            // 
            this.tsmiDetainLicenses.Image = global::DVLD.Properties.Resources.Detain_32;
            this.tsmiDetainLicenses.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiDetainLicenses.Name = "tsmiDetainLicenses";
            this.tsmiDetainLicenses.Size = new System.Drawing.Size(300, 38);
            this.tsmiDetainLicenses.Text = "Detain License";
            this.tsmiDetainLicenses.Click += new System.EventHandler(this.tsmiDetainLicenses_Click);
            // 
            // tsmiReleaseDetainedLicense
            // 
            this.tsmiReleaseDetainedLicense.Image = global::DVLD.Properties.Resources.Release_Detained_License_32;
            this.tsmiReleaseDetainedLicense.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiReleaseDetainedLicense.Name = "tsmiReleaseDetainedLicense";
            this.tsmiReleaseDetainedLicense.Size = new System.Drawing.Size(300, 38);
            this.tsmiReleaseDetainedLicense.Text = "Release Detained License";
            this.tsmiReleaseDetainedLicense.Click += new System.EventHandler(this.tsmiReleaseDetainedLicense_Click);
            // 
            // tsmiManageApplicationType
            // 
            this.tsmiManageApplicationType.Image = global::DVLD.Properties.Resources.Application_Types_64;
            this.tsmiManageApplicationType.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiManageApplicationType.Name = "tsmiManageApplicationType";
            this.tsmiManageApplicationType.Size = new System.Drawing.Size(324, 70);
            this.tsmiManageApplicationType.Text = "Manage Application Type";
            this.tsmiManageApplicationType.Click += new System.EventHandler(this.tsmiManageApplicationType_Click);
            // 
            // tsmiManageTestType
            // 
            this.tsmiManageTestType.Image = global::DVLD.Properties.Resources.Test_Type_64;
            this.tsmiManageTestType.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiManageTestType.Name = "tsmiManageTestType";
            this.tsmiManageTestType.Size = new System.Drawing.Size(324, 70);
            this.tsmiManageTestType.Text = "Manage Test Type";
            this.tsmiManageTestType.Click += new System.EventHandler(this.tsmiManageTestType_Click);
            // 
            // tmsiPeople
            // 
            this.tmsiPeople.Image = global::DVLD.Properties.Resources.People_64;
            this.tmsiPeople.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tmsiPeople.Name = "tmsiPeople";
            this.tmsiPeople.Size = new System.Drawing.Size(139, 68);
            this.tmsiPeople.Text = "People";
            this.tmsiPeople.Click += new System.EventHandler(this.tmsiPeople_Click);
            // 
            // tsmiDrivers
            // 
            this.tsmiDrivers.Image = global::DVLD.Properties.Resources.Drivers_64;
            this.tsmiDrivers.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiDrivers.Name = "tsmiDrivers";
            this.tsmiDrivers.Size = new System.Drawing.Size(140, 68);
            this.tsmiDrivers.Text = "Drivers";
            this.tsmiDrivers.Click += new System.EventHandler(this.tsmiDrivers_Click);
            // 
            // tsmiUsers
            // 
            this.tsmiUsers.Image = global::DVLD.Properties.Resources.Users_2_64;
            this.tsmiUsers.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiUsers.Name = "tsmiUsers";
            this.tsmiUsers.Size = new System.Drawing.Size(127, 68);
            this.tsmiUsers.Text = "Users";
            this.tsmiUsers.Click += new System.EventHandler(this.tsmiUsers_Click);
            // 
            // tsmiAccountSettings
            // 
            this.tsmiAccountSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiCurrentUserInfo,
            this.tsmiChangePassword,
            this.toolStripSeparator5,
            this.tsmiSignOut});
            this.tsmiAccountSettings.Image = global::DVLD.Properties.Resources.account_settings_64;
            this.tsmiAccountSettings.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiAccountSettings.Name = "tsmiAccountSettings";
            this.tsmiAccountSettings.Size = new System.Drawing.Size(215, 68);
            this.tsmiAccountSettings.Text = "Account Settings";
            // 
            // tsmiCurrentUserInfo
            // 
            this.tsmiCurrentUserInfo.Image = global::DVLD.Properties.Resources.PersonDetails_32;
            this.tsmiCurrentUserInfo.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiCurrentUserInfo.Name = "tsmiCurrentUserInfo";
            this.tsmiCurrentUserInfo.Size = new System.Drawing.Size(230, 38);
            this.tsmiCurrentUserInfo.Text = "&Current User Info";
            this.tsmiCurrentUserInfo.Click += new System.EventHandler(this.tsmiCurrentUserInfo_Click);
            // 
            // tsmiChangePassword
            // 
            this.tsmiChangePassword.Image = global::DVLD.Properties.Resources.Password_32;
            this.tsmiChangePassword.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiChangePassword.Name = "tsmiChangePassword";
            this.tsmiChangePassword.Size = new System.Drawing.Size(230, 38);
            this.tsmiChangePassword.Text = "Change Password";
            this.tsmiChangePassword.Click += new System.EventHandler(this.tsmiChangePassword_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(227, 6);
            // 
            // tsmiSignOut
            // 
            this.tsmiSignOut.Image = global::DVLD.Properties.Resources.sign_out_32__2;
            this.tsmiSignOut.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.tsmiSignOut.Name = "tsmiSignOut";
            this.tsmiSignOut.Size = new System.Drawing.Size(230, 38);
            this.tsmiSignOut.Text = "Sign &Out";
            this.tsmiSignOut.Click += new System.EventHandler(this.tsmiSignOut_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Black;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Location = new System.Drawing.Point(0, 72);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1115, 378);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // frmMian
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1115, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.msMainMenue);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.msMainMenue;
            this.Name = "frmMian";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mian";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMian_Load);
            this.msMainMenue.ResumeLayout(false);
            this.msMainMenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip msMainMenue;
        private System.Windows.Forms.ToolStripMenuItem tsmiApplication;
        private System.Windows.Forms.ToolStripMenuItem tmsiPeople;
        private System.Windows.Forms.ToolStripMenuItem tsmiDrivers;
        private System.Windows.Forms.ToolStripMenuItem tsmiUsers;
        private System.Windows.Forms.ToolStripMenuItem tsmiAccountSettings;
        private System.Windows.Forms.ToolStripMenuItem tsmiDrivingLicenseServices;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem tsmiManageApplication;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem tsmiDetainLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmiManageApplicationType;
        private System.Windows.Forms.ToolStripMenuItem tsmiManageTestType;
        private System.Windows.Forms.ToolStripMenuItem tsmiNewDrivingLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmiRenewDrivingLicense;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem tsmiReplacmentForLOrDLicense;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem tsmiReleaseDetainedDrvingLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmiRetakeTest;
        private System.Windows.Forms.ToolStripMenuItem tsmiLocalLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmiInternationalLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmiLocalDrvingLicenseApplication;
        private System.Windows.Forms.ToolStripMenuItem tsmiInternationalLicenseApplication;
        private System.Windows.Forms.ToolStripMenuItem tsmiManageDetainedLicenses;
        private System.Windows.Forms.ToolStripMenuItem tsmiDetainLicenses;
        private System.Windows.Forms.ToolStripMenuItem tsmiReleaseDetainedLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmiCurrentUserInfo;
        private System.Windows.Forms.ToolStripMenuItem tsmiChangePassword;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem tsmiSignOut;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

