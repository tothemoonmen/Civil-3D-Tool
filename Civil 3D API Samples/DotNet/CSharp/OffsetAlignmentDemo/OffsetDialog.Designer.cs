namespace OffsetAlignmentDemo
{
    partial class OffsetDialog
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
            this.chkETW = new System.Windows.Forms.CheckBox();
            this.chkBoC = new System.Windows.Forms.CheckBox();
            this.chkSidewalkIn = new System.Windows.Forms.CheckBox();
            this.chkSidewalkOut = new System.Windows.Forms.CheckBox();
            this.chkROW = new System.Windows.Forms.CheckBox();
            this.txtETW = new System.Windows.Forms.TextBox();
            this.txtBoC = new System.Windows.Forms.TextBox();
            this.txtSidewalkIn = new System.Windows.Forms.TextBox();
            this.txtSidewalkOut = new System.Windows.Forms.TextBox();
            this.txtROW = new System.Windows.Forms.TextBox();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // chkETW
            // 
            this.chkETW.AutoSize = true;
            this.chkETW.Location = new System.Drawing.Point(13, 39);
            this.chkETW.Name = "chkETW";
            this.chkETW.Size = new System.Drawing.Size(82, 17);
            this.chkETW.TabIndex = 0;
            this.chkETW.Text = "Offset ETW";
            this.chkETW.UseVisualStyleBackColor = true;
            // 
            // chkBoC
            // 
            this.chkBoC.AutoSize = true;
            this.chkBoC.Location = new System.Drawing.Point(13, 117);
            this.chkBoC.Name = "chkBoC";
            this.chkBoC.Size = new System.Drawing.Size(77, 17);
            this.chkBoC.TabIndex = 1;
            this.chkBoC.Text = "Offset BoC";
            this.chkBoC.UseVisualStyleBackColor = true;
            // 
            // chkSidewalkIn
            // 
            this.chkSidewalkIn.AutoSize = true;
            this.chkSidewalkIn.Location = new System.Drawing.Point(13, 195);
            this.chkSidewalkIn.Name = "chkSidewalkIn";
            this.chkSidewalkIn.Size = new System.Drawing.Size(106, 17);
            this.chkSidewalkIn.TabIndex = 2;
            this.chkSidewalkIn.Text = "OffsetSidewalkIn";
            this.chkSidewalkIn.UseVisualStyleBackColor = true;
            // 
            // chkSidewalkOut
            // 
            this.chkSidewalkOut.AutoSize = true;
            this.chkSidewalkOut.Location = new System.Drawing.Point(13, 273);
            this.chkSidewalkOut.Name = "chkSidewalkOut";
            this.chkSidewalkOut.Size = new System.Drawing.Size(117, 17);
            this.chkSidewalkOut.TabIndex = 3;
            this.chkSidewalkOut.Text = "Offset SidewalkOut";
            this.chkSidewalkOut.UseVisualStyleBackColor = true;
            // 
            // chkROW
            // 
            this.chkROW.AutoSize = true;
            this.chkROW.Location = new System.Drawing.Point(13, 351);
            this.chkROW.Name = "chkROW";
            this.chkROW.Size = new System.Drawing.Size(84, 17);
            this.chkROW.TabIndex = 4;
            this.chkROW.Text = "Offset ROW";
            this.chkROW.UseVisualStyleBackColor = true;
            // 
            // txtETW
            // 
            this.txtETW.Location = new System.Drawing.Point(161, 56);
            this.txtETW.Name = "txtETW";
            this.txtETW.Size = new System.Drawing.Size(100, 20);
            this.txtETW.TabIndex = 5;
            this.txtETW.Text = "12";
            // 
            // txtBoC
            // 
            this.txtBoC.Location = new System.Drawing.Point(161, 141);
            this.txtBoC.Name = "txtBoC";
            this.txtBoC.Size = new System.Drawing.Size(100, 20);
            this.txtBoC.TabIndex = 6;
            this.txtBoC.Text = "14";
            // 
            // txtSidewalkIn
            // 
            this.txtSidewalkIn.Location = new System.Drawing.Point(161, 226);
            this.txtSidewalkIn.Name = "txtSidewalkIn";
            this.txtSidewalkIn.Size = new System.Drawing.Size(100, 20);
            this.txtSidewalkIn.TabIndex = 7;
            this.txtSidewalkIn.Text = "17";
            // 
            // txtSidewalkOut
            // 
            this.txtSidewalkOut.Location = new System.Drawing.Point(161, 311);
            this.txtSidewalkOut.Name = "txtSidewalkOut";
            this.txtSidewalkOut.Size = new System.Drawing.Size(100, 20);
            this.txtSidewalkOut.TabIndex = 8;
            this.txtSidewalkOut.Text = "21";
            // 
            // txtROW
            // 
            this.txtROW.Location = new System.Drawing.Point(161, 396);
            this.txtROW.Name = "txtROW";
            this.txtROW.Size = new System.Drawing.Size(100, 20);
            this.txtROW.TabIndex = 9;
            this.txtROW.Text = "25";
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(210, 467);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 10;
            this.btnOk.Text = "Ok";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(291, 467);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // OffsetDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(388, 506);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.txtROW);
            this.Controls.Add(this.txtSidewalkOut);
            this.Controls.Add(this.txtSidewalkIn);
            this.Controls.Add(this.txtBoC);
            this.Controls.Add(this.txtETW);
            this.Controls.Add(this.chkROW);
            this.Controls.Add(this.chkSidewalkOut);
            this.Controls.Add(this.chkSidewalkIn);
            this.Controls.Add(this.chkBoC);
            this.Controls.Add(this.chkETW);
            this.Name = "OffsetDialog";
            this.Text = "OffsetDialog";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkETW;
        private System.Windows.Forms.CheckBox chkBoC;
        private System.Windows.Forms.CheckBox chkSidewalkIn;
        private System.Windows.Forms.CheckBox chkSidewalkOut;
        private System.Windows.Forms.CheckBox chkROW;
        private System.Windows.Forms.TextBox txtETW;
        private System.Windows.Forms.TextBox txtBoC;
        private System.Windows.Forms.TextBox txtSidewalkIn;
        private System.Windows.Forms.TextBox txtSidewalkOut;
        private System.Windows.Forms.TextBox txtROW;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
    }
}