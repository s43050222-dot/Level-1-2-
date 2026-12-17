namespace ChangeCalc
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtPrice = new TextBox();
            txtPaid = new TextBox();
            btnCalc = new Button();
            btnClr = new Button();
            lblChange = new Label();
            lstDetail = new ListBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(67, 12);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(100, 23);
            txtPrice.TabIndex = 0;
            // 
            // txtPaid
            // 
            txtPaid.Location = new Point(67, 92);
            txtPaid.Name = "txtPaid";
            txtPaid.Size = new Size(100, 23);
            txtPaid.TabIndex = 0;
            // 
            // btnCalc
            // 
            btnCalc.Location = new Point(27, 137);
            btnCalc.Name = "btnCalc";
            btnCalc.Size = new Size(115, 23);
            btnCalc.TabIndex = 1;
            btnCalc.Text = "計算";
            btnCalc.UseVisualStyleBackColor = true;
            btnCalc.Click += btnCalc_Click;
            // 
            // btnClr
            // 
            btnClr.Location = new Point(27, 192);
            btnClr.Name = "btnClr";
            btnClr.Size = new Size(115, 23);
            btnClr.TabIndex = 1;
            btnClr.Text = "清空";
            btnClr.UseVisualStyleBackColor = true;
            btnClr.Click += btnClr_Click;
            // 
            // lblChange
            // 
            lblChange.AutoSize = true;
            lblChange.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lblChange.Location = new Point(187, 192);
            lblChange.Name = "lblChange";
            lblChange.Size = new Size(87, 20);
            lblChange.TabIndex = 2;
            lblChange.Text = "應找：0 元";
            // 
            // lstDetail
            // 
            lstDetail.FormattingEnabled = true;
            lstDetail.Location = new Point(187, 12);
            lstDetail.Name = "lstDetail";
            lstDetail.Size = new Size(139, 154);
            lstDetail.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 15);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 4;
            label1.Text = "商品價格";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 95);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 4;
            label2.Text = "客人付款";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(343, 240);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lstDetail);
            Controls.Add(lblChange);
            Controls.Add(btnClr);
            Controls.Add(btnCalc);
            Controls.Add(txtPaid);
            Controls.Add(txtPrice);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPrice;
        private TextBox txtPaid;
        private Button btnCalc;
        private Button btnClr;
        private Label lblChange;
        private ListBox lstDetail;
        private Label label1;
        private Label label2;
    }
}
