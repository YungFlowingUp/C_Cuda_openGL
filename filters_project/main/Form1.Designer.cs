namespace Kurs
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.pictureBoxPosled = new System.Windows.Forms.PictureBox();
            this.pictureBoxOpenMP = new System.Windows.Forms.PictureBox();
            this.pictureBoxCuda = new System.Windows.Forms.PictureBox();
            this.pictureBoxOrig = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.labelCuda = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.numericUpDownPorog = new System.Windows.Forms.NumericUpDown();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.comboBoxMedian = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.numericUpDownSalt = new System.Windows.Forms.NumericUpDown();
            this.createNoise = new System.Windows.Forms.Button();
            this.uploadButton = new System.Windows.Forms.Button();
            this.saveButton = new System.Windows.Forms.Button();
            this.calculateButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelPosled = new System.Windows.Forms.Label();
            this.labelOpenMP = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPosled)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOpenMP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCuda)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOrig)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPorog)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSalt)).BeginInit();
            this.SuspendLayout();
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.comboBox1.Items.AddRange(new object[] {
            "Инверсия",
            "Яркость",
            "Медианный"});
            this.comboBox1.Location = new System.Drawing.Point(136, 141);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(104, 27);
            this.comboBox1.TabIndex = 2;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // pictureBoxPosled
            // 
            this.pictureBoxPosled.Location = new System.Drawing.Point(611, 67);
            this.pictureBoxPosled.Name = "pictureBoxPosled";
            this.pictureBoxPosled.Size = new System.Drawing.Size(270, 351);
            this.pictureBoxPosled.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPosled.TabIndex = 4;
            this.pictureBoxPosled.TabStop = false;
            // 
            // pictureBoxOpenMP
            // 
            this.pictureBoxOpenMP.Location = new System.Drawing.Point(905, 67);
            this.pictureBoxOpenMP.Name = "pictureBoxOpenMP";
            this.pictureBoxOpenMP.Size = new System.Drawing.Size(270, 351);
            this.pictureBoxOpenMP.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxOpenMP.TabIndex = 5;
            this.pictureBoxOpenMP.TabStop = false;
            // 
            // pictureBoxCuda
            // 
            this.pictureBoxCuda.Location = new System.Drawing.Point(1195, 67);
            this.pictureBoxCuda.Name = "pictureBoxCuda";
            this.pictureBoxCuda.Size = new System.Drawing.Size(270, 351);
            this.pictureBoxCuda.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxCuda.TabIndex = 6;
            this.pictureBoxCuda.TabStop = false;
            // 
            // pictureBoxOrig
            // 
            this.pictureBoxOrig.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxOrig.Location = new System.Drawing.Point(283, 67);
            this.pictureBoxOrig.Name = "pictureBoxOrig";
            this.pictureBoxOrig.Size = new System.Drawing.Size(270, 351);
            this.pictureBoxOrig.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxOrig.TabIndex = 7;
            this.pictureBoxOrig.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(644, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(202, 24);
            this.label1.TabIndex = 8;
            this.label1.Text = "Последовательный";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(994, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 24);
            this.label2.TabIndex = 9;
            this.label2.Text = "OpenMP";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(1297, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 24);
            this.label3.TabIndex = 10;
            this.label3.Text = "Cuda";
            // 
            // labelCuda
            // 
            this.labelCuda.AutoSize = true;
            this.labelCuda.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelCuda.Location = new System.Drawing.Point(1278, 434);
            this.labelCuda.Name = "labelCuda";
            this.labelCuda.Size = new System.Drawing.Size(0, 18);
            this.labelCuda.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(37, 144);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 19);
            this.label4.TabIndex = 14;
            this.label4.Text = "Фильтр";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(37, 195);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 19);
            this.label6.TabIndex = 16;
            this.label6.Text = "Порог";
            // 
            // numericUpDownPorog
            // 
            this.numericUpDownPorog.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDownPorog.Location = new System.Drawing.Point(136, 193);
            this.numericUpDownPorog.Maximum = new decimal(new int[] {
            764,
            0,
            0,
            0});
            this.numericUpDownPorog.Minimum = new decimal(new int[] {
            250,
            0,
            0,
            -2147483648});
            this.numericUpDownPorog.Name = "numericUpDownPorog";
            this.numericUpDownPorog.Size = new System.Drawing.Size(104, 25);
            this.numericUpDownPorog.TabIndex = 17;
            this.numericUpDownPorog.ValueChanged += new System.EventHandler(this.numericUpDownPorog_ValueChanged);
            this.numericUpDownPorog.Leave += new System.EventHandler(this.numericUpDownPorog_Leave);
            // 
            // comboBoxMedian
            // 
            this.comboBoxMedian.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMedian.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxMedian.FormattingEnabled = true;
            this.comboBoxMedian.Items.AddRange(new object[] {
            "3",
            "5",
            "7"});
            this.comboBoxMedian.Location = new System.Drawing.Point(136, 336);
            this.comboBoxMedian.Name = "comboBoxMedian";
            this.comboBoxMedian.Size = new System.Drawing.Size(104, 27);
            this.comboBoxMedian.TabIndex = 19;
            this.comboBoxMedian.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(34, 339);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(89, 19);
            this.label5.TabIndex = 20;
            this.label5.Text = "Размер ядра";
            this.label5.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(34, 195);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 19);
            this.label7.TabIndex = 21;
            this.label7.Text = "Шум в %";
            this.label7.Visible = false;
            // 
            // numericUpDownSalt
            // 
            this.numericUpDownSalt.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDownSalt.Location = new System.Drawing.Point(136, 193);
            this.numericUpDownSalt.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownSalt.Name = "numericUpDownSalt";
            this.numericUpDownSalt.Size = new System.Drawing.Size(104, 25);
            this.numericUpDownSalt.TabIndex = 22;
            this.numericUpDownSalt.Value = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numericUpDownSalt.Visible = false;
            this.numericUpDownSalt.ValueChanged += new System.EventHandler(this.numericUpDownSalt_ValueChanged);
            this.numericUpDownSalt.Leave += new System.EventHandler(this.numericUpDownSalt_Leave);
            // 
            // createNoise
            // 
            this.createNoise.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.createNoise.Location = new System.Drawing.Point(66, 242);
            this.createNoise.Name = "createNoise";
            this.createNoise.Size = new System.Drawing.Size(132, 32);
            this.createNoise.TabIndex = 23;
            this.createNoise.Text = "Создать шум";
            this.createNoise.UseVisualStyleBackColor = true;
            this.createNoise.Visible = false;
            this.createNoise.Click += new System.EventHandler(this.createNoise_Click);
            // 
            // uploadButton
            // 
            this.uploadButton.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uploadButton.Location = new System.Drawing.Point(12, 20);
            this.uploadButton.Name = "uploadButton";
            this.uploadButton.Size = new System.Drawing.Size(95, 32);
            this.uploadButton.TabIndex = 24;
            this.uploadButton.Text = "Загрузить";
            this.uploadButton.UseVisualStyleBackColor = true;
            this.uploadButton.Click += new System.EventHandler(this.uploadButton_Click);
            // 
            // saveButton
            // 
            this.saveButton.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saveButton.Location = new System.Drawing.Point(136, 20);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(104, 32);
            this.saveButton.TabIndex = 25;
            this.saveButton.Text = "Сохранить";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // calculateButton
            // 
            this.calculateButton.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calculateButton.Location = new System.Drawing.Point(326, 434);
            this.calculateButton.Name = "calculateButton";
            this.calculateButton.Size = new System.Drawing.Size(188, 32);
            this.calculateButton.TabIndex = 26;
            this.calculateButton.Text = "Применить фильтр";
            this.calculateButton.UseVisualStyleBackColor = true;
            this.calculateButton.Click += new System.EventHandler(this.calculateButton_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.panel1.Location = new System.Drawing.Point(585, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(10, 493);
            this.panel1.TabIndex = 18;
            // 
            // labelPosled
            // 
            this.labelPosled.AutoSize = true;
            this.labelPosled.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPosled.Location = new System.Drawing.Point(690, 434);
            this.labelPosled.Name = "labelPosled";
            this.labelPosled.Size = new System.Drawing.Size(0, 18);
            this.labelPosled.TabIndex = 27;
            // 
            // labelOpenMP
            // 
            this.labelOpenMP.AutoSize = true;
            this.labelOpenMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelOpenMP.Location = new System.Drawing.Point(980, 434);
            this.labelOpenMP.Name = "labelOpenMP";
            this.labelOpenMP.Size = new System.Drawing.Size(0, 18);
            this.labelOpenMP.TabIndex = 28;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1477, 492);
            this.Controls.Add(this.labelOpenMP);
            this.Controls.Add(this.labelPosled);
            this.Controls.Add(this.calculateButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.uploadButton);
            this.Controls.Add(this.createNoise);
            this.Controls.Add(this.numericUpDownSalt);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboBoxMedian);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.numericUpDownPorog);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.labelCuda);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBoxOrig);
            this.Controls.Add(this.pictureBoxCuda);
            this.Controls.Add(this.pictureBoxOpenMP);
            this.Controls.Add(this.pictureBoxPosled);
            this.Controls.Add(this.comboBox1);
            this.Name = "Form1";
            this.Text = "Фильтрация изображений";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPosled)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOpenMP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCuda)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOrig)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPorog)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownSalt)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.PictureBox pictureBoxPosled;
        private System.Windows.Forms.PictureBox pictureBoxOpenMP;
        private System.Windows.Forms.PictureBox pictureBoxCuda;
        private System.Windows.Forms.PictureBox pictureBoxOrig;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label labelCuda;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numericUpDownPorog;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.ComboBox comboBoxMedian;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numericUpDownSalt;
        private System.Windows.Forms.Button createNoise;
        private System.Windows.Forms.Button uploadButton;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button calculateButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelPosled;
        private System.Windows.Forms.Label labelOpenMP;
    }
}

