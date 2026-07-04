namespace DVLD.People
{
    partial class frmShowPersonInfo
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.ctrlPersonCard1 = new DVLD.People.Controls.ctrlPersonCard();
            this.btncClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(156, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(239, 39);
            this.lblTitle.TabIndex = 103;
            this.lblTitle.Text = "Show  Person Info";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ctrlPersonCard1
            // 
            this.ctrlPersonCard1.Location = new System.Drawing.Point(12, 51);
            this.ctrlPersonCard1.Name = "ctrlPersonCard1";
            this.ctrlPersonCard1.Size = new System.Drawing.Size(551, 267);
            this.ctrlPersonCard1.TabIndex = 104;
            // 
            // btncClose
            // 
            this.btncClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btncClose.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btncClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btncClose.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btncClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btncClose.Location = new System.Drawing.Point(476, 325);
            this.btncClose.Margin = new System.Windows.Forms.Padding(4);
            this.btncClose.Name = "btncClose";
            this.btncClose.Size = new System.Drawing.Size(79, 30);
            this.btncClose.TabIndex = 105;
            this.btncClose.Text = "Close";
            this.btncClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btncClose.UseVisualStyleBackColor = true;
            this.btncClose.Click += new System.EventHandler(this.btncClose_Click);
            // 
            // frmShowPersonInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(568, 365);
            this.Controls.Add(this.btncClose);
            this.Controls.Add(this.ctrlPersonCard1);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmShowPersonInfo";
            this.Text = "Show Person Info";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private Controls.ctrlPersonCard ctrlPersonCard1;
        private System.Windows.Forms.Button btncClose;
    }
}