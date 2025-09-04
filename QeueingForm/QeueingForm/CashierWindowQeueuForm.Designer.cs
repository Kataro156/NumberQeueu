namespace QeueingForm
{
    partial class CashierWindowQeueuForm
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
            this.button1 = new System.Windows.Forms.Button();
            this.btnCashier = new System.Windows.Forms.Button();
            this.ListCashierView = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(23, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Refresh";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnCashier
            // 
            this.btnCashier.Location = new System.Drawing.Point(23, 41);
            this.btnCashier.Name = "btnCashier";
            this.btnCashier.Size = new System.Drawing.Size(75, 23);
            this.btnCashier.TabIndex = 3;
            this.btnCashier.Text = "Next";
            this.btnCashier.UseVisualStyleBackColor = true;
            this.btnCashier.Click += new System.EventHandler(this.btnCashier_Click);
            // 
            // ListCashierView
            // 
            this.ListCashierView.HideSelection = false;
            this.ListCashierView.Location = new System.Drawing.Point(123, 12);
            this.ListCashierView.Name = "ListCashierView";
            this.ListCashierView.Size = new System.Drawing.Size(199, 226);
            this.ListCashierView.TabIndex = 4;
            this.ListCashierView.UseCompatibleStateImageBehavior = false;
            this.ListCashierView.View = System.Windows.Forms.View.List;
            // 
            // CashierWindowQeueuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(358, 268);
            this.Controls.Add(this.ListCashierView);
            this.Controls.Add(this.btnCashier);
            this.Controls.Add(this.button1);
            this.Name = "CashierWindowQeueuForm";
            this.Text = " ";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnCashier;
        private System.Windows.Forms.ListView ListCashierView;
    }
}