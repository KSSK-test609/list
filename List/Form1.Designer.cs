namespace List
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
            LstList = new ListBox();
            CboItem = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            CboNum = new ComboBox();
            BtnOK = new Button();
            BtnCls = new Button();
            label3 = new Label();
            button1 = new Button();
            priceBox1 = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // LstList
            // 
            LstList.FormattingEnabled = true;
            LstList.ItemHeight = 15;
            LstList.Location = new Point(175, 8);
            LstList.Margin = new Padding(2);
            LstList.Name = "LstList";
            LstList.Size = new Size(152, 94);
            LstList.TabIndex = 0;
            // 
            // CboItem
            // 
            CboItem.FormattingEnabled = true;
            CboItem.Location = new Point(49, 12);
            CboItem.Margin = new Padding(2);
            CboItem.Name = "CboItem";
            CboItem.Size = new Size(117, 23);
            CboItem.TabIndex = 1;
            CboItem.SelectedIndexChanged += CboItem_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 14);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 2;
            label1.Text = "品名";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 74);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 4;
            label2.Text = "數量";
            // 
            // CboNum
            // 
            CboNum.FormattingEnabled = true;
            CboNum.Location = new Point(49, 74);
            CboNum.Margin = new Padding(2);
            CboNum.Name = "CboNum";
            CboNum.Size = new Size(117, 23);
            CboNum.TabIndex = 3;
            // 
            // BtnOK
            // 
            BtnOK.Location = new Point(95, 107);
            BtnOK.Margin = new Padding(2);
            BtnOK.Name = "BtnOK";
            BtnOK.Size = new Size(71, 22);
            BtnOK.TabIndex = 5;
            BtnOK.Text = "確定";
            BtnOK.UseVisualStyleBackColor = true;
            BtnOK.Click += BtnOK_Click;
            // 
            // BtnCls
            // 
            BtnCls.Location = new Point(8, 107);
            BtnCls.Margin = new Padding(2);
            BtnCls.Name = "BtnCls";
            BtnCls.Size = new Size(71, 22);
            BtnCls.TabIndex = 6;
            BtnCls.Text = "清空";
            BtnCls.UseVisualStyleBackColor = true;
            BtnCls.Click += BtnCls_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 45);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 4;
            label3.Text = "單價";
            // 
            // button1
            // 
            button1.Location = new Point(8, 142);
            button1.Margin = new Padding(2);
            button1.Name = "button1";
            button1.Size = new Size(71, 22);
            button1.TabIndex = 6;
            button1.Text = "計算總額";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // priceBox1
            // 
            priceBox1.Location = new Point(49, 42);
            priceBox1.Name = "priceBox1";
            priceBox1.ReadOnly = true;
            priceBox1.Size = new Size(117, 23);
            priceBox1.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(95, 149);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(338, 182);
            Controls.Add(label4);
            Controls.Add(priceBox1);
            Controls.Add(button1);
            Controls.Add(BtnCls);
            Controls.Add(BtnOK);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(CboNum);
            Controls.Add(label1);
            Controls.Add(CboItem);
            Controls.Add(LstList);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "43050234 謝昱謙";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private ListBox LstList;
        private ComboBox CboItem;
        private Label label1;
        private Label label2;
        private ComboBox CboNum;
        private Button BtnOK;
        private Button BtnCls;
        private Label label3;
        private Button button1;
        private TextBox priceBox1;
        private Label label4;
    }
}