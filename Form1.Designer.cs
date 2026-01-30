namespace Kolo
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
            pictureBox1 = new PictureBox();
            btnAdd = new Button();
            textBox1 = new TextBox();
            btnInOrder = new Button();
            label1 = new Label();
            label2 = new Label();
            btnPreOrder = new Button();
            label3 = new Label();
            btnPostOrder = new Button();
            label4 = new Label();
            button1 = new Button();
            label5 = new Label();
            btnZigZag = new Button();
            btnRemove = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pictureBox1.Location = new Point(-11, 128);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(917, 332);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 62);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(97, 38);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 33);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(195, 23);
            textBox1.TabIndex = 2;
            // 
            // btnInOrder
            // 
            btnInOrder.Location = new Point(213, 62);
            btnInOrder.Name = "btnInOrder";
            btnInOrder.Size = new Size(100, 39);
            btnInOrder.TabIndex = 3;
            btnInOrder.Text = "InOrder";
            btnInOrder.UseVisualStyleBackColor = true;
            btnInOrder.Click += btnInOrder_Click;
            // 
            // label1
            // 
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(213, 36);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 4;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Location = new Point(331, 36);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 6;
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPreOrder
            // 
            btnPreOrder.Location = new Point(331, 62);
            btnPreOrder.Name = "btnPreOrder";
            btnPreOrder.Size = new Size(100, 39);
            btnPreOrder.TabIndex = 5;
            btnPreOrder.Text = "PreOrder";
            btnPreOrder.UseVisualStyleBackColor = true;
            btnPreOrder.Click += btnPreOrder_Click;
            // 
            // label3
            // 
            label3.BackColor = SystemColors.ActiveCaption;
            label3.Location = new Point(437, 36);
            label3.Name = "label3";
            label3.Size = new Size(100, 23);
            label3.TabIndex = 8;
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPostOrder
            // 
            btnPostOrder.Location = new Point(437, 62);
            btnPostOrder.Name = "btnPostOrder";
            btnPostOrder.Size = new Size(100, 39);
            btnPostOrder.TabIndex = 7;
            btnPostOrder.Text = "PostOrder";
            btnPostOrder.UseVisualStyleBackColor = true;
            btnPostOrder.Click += btnPostOrder_Click;
            // 
            // label4
            // 
            label4.BackColor = SystemColors.ActiveCaption;
            label4.Location = new Point(543, 36);
            label4.Name = "label4";
            label4.Size = new Size(100, 23);
            label4.TabIndex = 10;
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.Location = new Point(543, 62);
            button1.Name = "button1";
            button1.Size = new Size(100, 39);
            button1.TabIndex = 9;
            button1.Text = "LevelOrder";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label5
            // 
            label5.BackColor = SystemColors.ActiveCaption;
            label5.Location = new Point(649, 36);
            label5.Name = "label5";
            label5.Size = new Size(100, 23);
            label5.TabIndex = 12;
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnZigZag
            // 
            btnZigZag.Location = new Point(649, 62);
            btnZigZag.Name = "btnZigZag";
            btnZigZag.Size = new Size(100, 39);
            btnZigZag.TabIndex = 11;
            btnZigZag.Text = "ZigZag";
            btnZigZag.UseVisualStyleBackColor = true;
            btnZigZag.Click += btnZigZag_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(110, 62);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(97, 38);
            btnRemove.TabIndex = 13;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(918, 450);
            Controls.Add(btnRemove);
            Controls.Add(label5);
            Controls.Add(btnZigZag);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(btnPostOrder);
            Controls.Add(label2);
            Controls.Add(btnPreOrder);
            Controls.Add(label1);
            Controls.Add(btnInOrder);
            Controls.Add(textBox1);
            Controls.Add(btnAdd);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btnAdd;
        private TextBox textBox1;
        private Button btnInOrder;
        private Label label1;
        private Label label2;
        private Button btnPreOrder;
        private Label label3;
        private Button btnPostOrder;
        private Label label4;
        private Button button1;
        private Label label5;
        private Button btnZigZag;
        private Button btnRemove;
    }
}
