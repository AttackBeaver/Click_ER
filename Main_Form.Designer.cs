namespace Кликер
{
    partial class Main_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main_Form));
            this.group_Mouse = new System.Windows.Forms.GroupBox();
            this.chk_Point_3 = new System.Windows.Forms.CheckBox();
            this.nud_Y_3 = new System.Windows.Forms.NumericUpDown();
            this.nud_X_3 = new System.Windows.Forms.NumericUpDown();
            this.chk_Point_2 = new System.Windows.Forms.CheckBox();
            this.nud_Y_2 = new System.Windows.Forms.NumericUpDown();
            this.nud_X_2 = new System.Windows.Forms.NumericUpDown();
            this.chk_Point_1 = new System.Windows.Forms.CheckBox();
            this.lbl_2 = new System.Windows.Forms.Label();
            this.lbl_1 = new System.Windows.Forms.Label();
            this.nud_Y_1 = new System.Windows.Forms.NumericUpDown();
            this.nud_X_1 = new System.Windows.Forms.NumericUpDown();
            this.rb_Coords = new System.Windows.Forms.RadioButton();
            this.rb_Cursor = new System.Windows.Forms.RadioButton();
            this.group_Time = new System.Windows.Forms.GroupBox();
            this.nud_Interval_3 = new System.Windows.Forms.NumericUpDown();
            this.nud_Interval_2 = new System.Windows.Forms.NumericUpDown();
            this.nud_Interval_1 = new System.Windows.Forms.NumericUpDown();
            this.chk_Interval_3 = new System.Windows.Forms.CheckBox();
            this.chk_Interval_2 = new System.Windows.Forms.CheckBox();
            this.chk_Interval_1 = new System.Windows.Forms.CheckBox();
            this.chk_Interval = new System.Windows.Forms.CheckBox();
            this.cbx_Unit = new System.Windows.Forms.ComboBox();
            this.nud_Interval = new System.Windows.Forms.NumericUpDown();
            this.group_Key = new System.Windows.Forms.GroupBox();
            this.chk_KeyEnable = new System.Windows.Forms.CheckBox();
            this.tbx_KeySequence = new System.Windows.Forms.TextBox();
            this.lbl_3 = new System.Windows.Forms.Label();
            this.tbx_HotKey = new System.Windows.Forms.TextBox();
            this.btn_StartStop = new System.Windows.Forms.Button();
            this.timerClick = new System.Windows.Forms.Timer(this.components);
            this.btn_Update = new System.Windows.Forms.Button();
            this.chk_Paint = new System.Windows.Forms.CheckBox();
            this.group_Mouse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Y_3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_X_3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Y_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_X_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Y_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_X_1)).BeginInit();
            this.group_Time.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Interval_3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Interval_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Interval_1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Interval)).BeginInit();
            this.group_Key.SuspendLayout();
            this.SuspendLayout();
            // 
            // group_Mouse
            // 
            this.group_Mouse.Controls.Add(this.chk_Point_3);
            this.group_Mouse.Controls.Add(this.nud_Y_3);
            this.group_Mouse.Controls.Add(this.nud_X_3);
            this.group_Mouse.Controls.Add(this.chk_Point_2);
            this.group_Mouse.Controls.Add(this.nud_Y_2);
            this.group_Mouse.Controls.Add(this.nud_X_2);
            this.group_Mouse.Controls.Add(this.chk_Point_1);
            this.group_Mouse.Controls.Add(this.lbl_2);
            this.group_Mouse.Controls.Add(this.lbl_1);
            this.group_Mouse.Controls.Add(this.nud_Y_1);
            this.group_Mouse.Controls.Add(this.nud_X_1);
            this.group_Mouse.Controls.Add(this.rb_Coords);
            this.group_Mouse.Controls.Add(this.rb_Cursor);
            this.group_Mouse.Location = new System.Drawing.Point(12, 12);
            this.group_Mouse.Name = "group_Mouse";
            this.group_Mouse.Size = new System.Drawing.Size(284, 221);
            this.group_Mouse.TabIndex = 0;
            this.group_Mouse.TabStop = false;
            this.group_Mouse.Text = "Мышь";
            // 
            // chk_Point_3
            // 
            this.chk_Point_3.AutoSize = true;
            this.chk_Point_3.Location = new System.Drawing.Point(15, 183);
            this.chk_Point_3.Name = "chk_Point_3";
            this.chk_Point_3.Size = new System.Drawing.Size(92, 24);
            this.chk_Point_3.TabIndex = 11;
            this.chk_Point_3.Text = "3 точки";
            this.chk_Point_3.UseVisualStyleBackColor = true;
            // 
            // nud_Y_3
            // 
            this.nud_Y_3.Enabled = false;
            this.nud_Y_3.Location = new System.Drawing.Point(210, 181);
            this.nud_Y_3.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nud_Y_3.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            -2147483648});
            this.nud_Y_3.Name = "nud_Y_3";
            this.nud_Y_3.Size = new System.Drawing.Size(59, 26);
            this.nud_Y_3.TabIndex = 10;
            // 
            // nud_X_3
            // 
            this.nud_X_3.Enabled = false;
            this.nud_X_3.Location = new System.Drawing.Point(123, 181);
            this.nud_X_3.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nud_X_3.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            -2147483648});
            this.nud_X_3.Name = "nud_X_3";
            this.nud_X_3.Size = new System.Drawing.Size(59, 26);
            this.nud_X_3.TabIndex = 9;
            // 
            // chk_Point_2
            // 
            this.chk_Point_2.AutoSize = true;
            this.chk_Point_2.Location = new System.Drawing.Point(15, 151);
            this.chk_Point_2.Name = "chk_Point_2";
            this.chk_Point_2.Size = new System.Drawing.Size(92, 24);
            this.chk_Point_2.TabIndex = 8;
            this.chk_Point_2.Text = "2 точки";
            this.chk_Point_2.UseVisualStyleBackColor = true;
            // 
            // nud_Y_2
            // 
            this.nud_Y_2.Enabled = false;
            this.nud_Y_2.Location = new System.Drawing.Point(210, 149);
            this.nud_Y_2.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nud_Y_2.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            -2147483648});
            this.nud_Y_2.Name = "nud_Y_2";
            this.nud_Y_2.Size = new System.Drawing.Size(59, 26);
            this.nud_Y_2.TabIndex = 7;
            // 
            // nud_X_2
            // 
            this.nud_X_2.Enabled = false;
            this.nud_X_2.Location = new System.Drawing.Point(123, 149);
            this.nud_X_2.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nud_X_2.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            -2147483648});
            this.nud_X_2.Name = "nud_X_2";
            this.nud_X_2.Size = new System.Drawing.Size(59, 26);
            this.nud_X_2.TabIndex = 6;
            // 
            // chk_Point_1
            // 
            this.chk_Point_1.AutoSize = true;
            this.chk_Point_1.Location = new System.Drawing.Point(15, 120);
            this.chk_Point_1.Name = "chk_Point_1";
            this.chk_Point_1.Size = new System.Drawing.Size(92, 24);
            this.chk_Point_1.TabIndex = 5;
            this.chk_Point_1.Text = "1 точка";
            this.chk_Point_1.UseVisualStyleBackColor = true;
            // 
            // lbl_2
            // 
            this.lbl_2.AutoSize = true;
            this.lbl_2.Location = new System.Drawing.Point(230, 91);
            this.lbl_2.Name = "lbl_2";
            this.lbl_2.Size = new System.Drawing.Size(20, 20);
            this.lbl_2.TabIndex = 4;
            this.lbl_2.Text = "Y";
            // 
            // lbl_1
            // 
            this.lbl_1.AutoSize = true;
            this.lbl_1.Location = new System.Drawing.Point(142, 91);
            this.lbl_1.Name = "lbl_1";
            this.lbl_1.Size = new System.Drawing.Size(20, 20);
            this.lbl_1.TabIndex = 1;
            this.lbl_1.Text = "X";
            // 
            // nud_Y_1
            // 
            this.nud_Y_1.Enabled = false;
            this.nud_Y_1.Location = new System.Drawing.Point(210, 118);
            this.nud_Y_1.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nud_Y_1.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            -2147483648});
            this.nud_Y_1.Name = "nud_Y_1";
            this.nud_Y_1.Size = new System.Drawing.Size(59, 26);
            this.nud_Y_1.TabIndex = 3;
            // 
            // nud_X_1
            // 
            this.nud_X_1.Enabled = false;
            this.nud_X_1.Location = new System.Drawing.Point(123, 118);
            this.nud_X_1.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nud_X_1.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            -2147483648});
            this.nud_X_1.Name = "nud_X_1";
            this.nud_X_1.Size = new System.Drawing.Size(59, 26);
            this.nud_X_1.TabIndex = 2;
            // 
            // rb_Coords
            // 
            this.rb_Coords.AutoSize = true;
            this.rb_Coords.Location = new System.Drawing.Point(6, 55);
            this.rb_Coords.Name = "rb_Coords";
            this.rb_Coords.Size = new System.Drawing.Size(161, 24);
            this.rb_Coords.TabIndex = 1;
            this.rb_Coords.TabStop = true;
            this.rb_Coords.Text = "По координатам";
            this.rb_Coords.UseVisualStyleBackColor = true;
            this.rb_Coords.CheckedChanged += new System.EventHandler(this.rb_Coords_CheckedChanged);
            // 
            // rb_Cursor
            // 
            this.rb_Cursor.AutoSize = true;
            this.rb_Cursor.Location = new System.Drawing.Point(6, 25);
            this.rb_Cursor.Name = "rb_Cursor";
            this.rb_Cursor.Size = new System.Drawing.Size(209, 24);
            this.rb_Cursor.TabIndex = 0;
            this.rb_Cursor.TabStop = true;
            this.rb_Cursor.Text = "По положению курсора";
            this.rb_Cursor.UseVisualStyleBackColor = true;
            this.rb_Cursor.CheckedChanged += new System.EventHandler(this.rb_Cursor_CheckedChanged);
            // 
            // group_Time
            // 
            this.group_Time.Controls.Add(this.nud_Interval_3);
            this.group_Time.Controls.Add(this.nud_Interval_2);
            this.group_Time.Controls.Add(this.nud_Interval_1);
            this.group_Time.Controls.Add(this.chk_Interval_3);
            this.group_Time.Controls.Add(this.chk_Interval_2);
            this.group_Time.Controls.Add(this.chk_Interval_1);
            this.group_Time.Controls.Add(this.chk_Interval);
            this.group_Time.Controls.Add(this.cbx_Unit);
            this.group_Time.Controls.Add(this.nud_Interval);
            this.group_Time.Location = new System.Drawing.Point(302, 12);
            this.group_Time.Name = "group_Time";
            this.group_Time.Size = new System.Drawing.Size(284, 221);
            this.group_Time.TabIndex = 5;
            this.group_Time.TabStop = false;
            this.group_Time.Text = "Интервал";
            // 
            // nud_Interval_3
            // 
            this.nud_Interval_3.Enabled = false;
            this.nud_Interval_3.Location = new System.Drawing.Point(157, 182);
            this.nud_Interval_3.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.nud_Interval_3.Name = "nud_Interval_3";
            this.nud_Interval_3.Size = new System.Drawing.Size(120, 26);
            this.nud_Interval_3.TabIndex = 18;
            // 
            // nud_Interval_2
            // 
            this.nud_Interval_2.Enabled = false;
            this.nud_Interval_2.Location = new System.Drawing.Point(157, 150);
            this.nud_Interval_2.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.nud_Interval_2.Name = "nud_Interval_2";
            this.nud_Interval_2.Size = new System.Drawing.Size(120, 26);
            this.nud_Interval_2.TabIndex = 17;
            // 
            // nud_Interval_1
            // 
            this.nud_Interval_1.Enabled = false;
            this.nud_Interval_1.Location = new System.Drawing.Point(157, 118);
            this.nud_Interval_1.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.nud_Interval_1.Name = "nud_Interval_1";
            this.nud_Interval_1.Size = new System.Drawing.Size(120, 26);
            this.nud_Interval_1.TabIndex = 16;
            // 
            // chk_Interval_3
            // 
            this.chk_Interval_3.AutoSize = true;
            this.chk_Interval_3.Enabled = false;
            this.chk_Interval_3.Location = new System.Drawing.Point(30, 183);
            this.chk_Interval_3.Name = "chk_Interval_3";
            this.chk_Interval_3.Size = new System.Drawing.Size(121, 24);
            this.chk_Interval_3.TabIndex = 15;
            this.chk_Interval_3.Text = "3 интервал";
            this.chk_Interval_3.UseVisualStyleBackColor = true;
            // 
            // chk_Interval_2
            // 
            this.chk_Interval_2.AutoSize = true;
            this.chk_Interval_2.Enabled = false;
            this.chk_Interval_2.Location = new System.Drawing.Point(30, 151);
            this.chk_Interval_2.Name = "chk_Interval_2";
            this.chk_Interval_2.Size = new System.Drawing.Size(121, 24);
            this.chk_Interval_2.TabIndex = 14;
            this.chk_Interval_2.Text = "2 интервал";
            this.chk_Interval_2.UseVisualStyleBackColor = true;
            // 
            // chk_Interval_1
            // 
            this.chk_Interval_1.AutoSize = true;
            this.chk_Interval_1.Enabled = false;
            this.chk_Interval_1.Location = new System.Drawing.Point(30, 120);
            this.chk_Interval_1.Name = "chk_Interval_1";
            this.chk_Interval_1.Size = new System.Drawing.Size(121, 24);
            this.chk_Interval_1.TabIndex = 13;
            this.chk_Interval_1.Text = "1 интервал";
            this.chk_Interval_1.UseVisualStyleBackColor = true;
            // 
            // chk_Interval
            // 
            this.chk_Interval.AutoSize = true;
            this.chk_Interval.Location = new System.Drawing.Point(6, 91);
            this.chk_Interval.Name = "chk_Interval";
            this.chk_Interval.Size = new System.Drawing.Size(179, 24);
            this.chk_Interval.TabIndex = 12;
            this.chk_Interval.Text = "Разные интервалы";
            this.chk_Interval.UseVisualStyleBackColor = true;
            this.chk_Interval.CheckedChanged += new System.EventHandler(this.chk_Interval_CheckedChanged);
            // 
            // cbx_Unit
            // 
            this.cbx_Unit.FormattingEnabled = true;
            this.cbx_Unit.Location = new System.Drawing.Point(7, 25);
            this.cbx_Unit.Name = "cbx_Unit";
            this.cbx_Unit.Size = new System.Drawing.Size(271, 28);
            this.cbx_Unit.TabIndex = 1;
            // 
            // nud_Interval
            // 
            this.nud_Interval.Location = new System.Drawing.Point(157, 59);
            this.nud_Interval.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.nud_Interval.Name = "nud_Interval";
            this.nud_Interval.Size = new System.Drawing.Size(120, 26);
            this.nud_Interval.TabIndex = 0;
            // 
            // group_Key
            // 
            this.group_Key.Controls.Add(this.chk_KeyEnable);
            this.group_Key.Controls.Add(this.tbx_KeySequence);
            this.group_Key.Location = new System.Drawing.Point(12, 239);
            this.group_Key.Name = "group_Key";
            this.group_Key.Size = new System.Drawing.Size(284, 111);
            this.group_Key.TabIndex = 6;
            this.group_Key.TabStop = false;
            this.group_Key.Text = "Клавиатура";
            // 
            // chk_KeyEnable
            // 
            this.chk_KeyEnable.AutoSize = true;
            this.chk_KeyEnable.Location = new System.Drawing.Point(86, 72);
            this.chk_KeyEnable.Name = "chk_KeyEnable";
            this.chk_KeyEnable.Size = new System.Drawing.Size(112, 24);
            this.chk_KeyEnable.TabIndex = 1;
            this.chk_KeyEnable.Text = "Включить";
            this.chk_KeyEnable.UseVisualStyleBackColor = true;
            // 
            // tbx_KeySequence
            // 
            this.tbx_KeySequence.Location = new System.Drawing.Point(6, 34);
            this.tbx_KeySequence.Name = "tbx_KeySequence";
            this.tbx_KeySequence.Size = new System.Drawing.Size(272, 26);
            this.tbx_KeySequence.TabIndex = 0;
            // 
            // lbl_3
            // 
            this.lbl_3.AutoSize = true;
            this.lbl_3.Location = new System.Drawing.Point(306, 248);
            this.lbl_3.Name = "lbl_3";
            this.lbl_3.Size = new System.Drawing.Size(147, 20);
            this.lbl_3.TabIndex = 5;
            this.lbl_3.Text = "Горячая клавиша:";
            // 
            // tbx_HotKey
            // 
            this.tbx_HotKey.Location = new System.Drawing.Point(319, 273);
            this.tbx_HotKey.Name = "tbx_HotKey";
            this.tbx_HotKey.Size = new System.Drawing.Size(119, 26);
            this.tbx_HotKey.TabIndex = 2;
            // 
            // btn_StartStop
            // 
            this.btn_StartStop.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_StartStop.Location = new System.Drawing.Point(205, 356);
            this.btn_StartStop.Name = "btn_StartStop";
            this.btn_StartStop.Size = new System.Drawing.Size(189, 59);
            this.btn_StartStop.TabIndex = 7;
            this.btn_StartStop.Text = "Старт/Стоп";
            this.btn_StartStop.UseVisualStyleBackColor = true;
            this.btn_StartStop.Click += new System.EventHandler(this.btn_StartStop_Click);
            // 
            // timerClick
            // 
            this.timerClick.Interval = 1000;
            this.timerClick.Tick += new System.EventHandler(this.timerClick_Tick);
            // 
            // btn_Update
            // 
            this.btn_Update.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_Update.Location = new System.Drawing.Point(459, 265);
            this.btn_Update.Name = "btn_Update";
            this.btn_Update.Size = new System.Drawing.Size(121, 42);
            this.btn_Update.TabIndex = 8;
            this.btn_Update.Text = "Назначить";
            this.btn_Update.UseVisualStyleBackColor = true;
            this.btn_Update.Click += new System.EventHandler(this.btn_Update_Click);
            // 
            // chk_Paint
            // 
            this.chk_Paint.AutoSize = true;
            this.chk_Paint.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chk_Paint.Location = new System.Drawing.Point(420, 326);
            this.chk_Paint.Name = "chk_Paint";
            this.chk_Paint.Size = new System.Drawing.Size(166, 24);
            this.chk_Paint.TabIndex = 9;
            this.chk_Paint.Text = "Отрисовать клик";
            this.chk_Paint.UseVisualStyleBackColor = true;
            // 
            // Main_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(598, 424);
            this.Controls.Add(this.chk_Paint);
            this.Controls.Add(this.btn_Update);
            this.Controls.Add(this.btn_StartStop);
            this.Controls.Add(this.tbx_HotKey);
            this.Controls.Add(this.lbl_3);
            this.Controls.Add(this.group_Key);
            this.Controls.Add(this.group_Time);
            this.Controls.Add(this.group_Mouse);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Main_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Кликер";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Main_Form_FormClosing);
            this.group_Mouse.ResumeLayout(false);
            this.group_Mouse.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Y_3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_X_3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Y_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_X_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Y_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_X_1)).EndInit();
            this.group_Time.ResumeLayout(false);
            this.group_Time.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Interval_3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Interval_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Interval_1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_Interval)).EndInit();
            this.group_Key.ResumeLayout(false);
            this.group_Key.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox group_Mouse;
        private System.Windows.Forms.Label lbl_2;
        private System.Windows.Forms.Label lbl_1;
        private System.Windows.Forms.NumericUpDown nud_Y_1;
        private System.Windows.Forms.NumericUpDown nud_X_1;
        private System.Windows.Forms.RadioButton rb_Coords;
        private System.Windows.Forms.RadioButton rb_Cursor;
        private System.Windows.Forms.GroupBox group_Time;
        private System.Windows.Forms.ComboBox cbx_Unit;
        private System.Windows.Forms.NumericUpDown nud_Interval;
        private System.Windows.Forms.GroupBox group_Key;
        private System.Windows.Forms.TextBox tbx_KeySequence;
        private System.Windows.Forms.CheckBox chk_KeyEnable;
        private System.Windows.Forms.Label lbl_3;
        private System.Windows.Forms.TextBox tbx_HotKey;
        private System.Windows.Forms.Button btn_StartStop;
        private System.Windows.Forms.Timer timerClick;
        private System.Windows.Forms.Button btn_Update;
        private System.Windows.Forms.CheckBox chk_Point_3;
        private System.Windows.Forms.NumericUpDown nud_Y_3;
        private System.Windows.Forms.NumericUpDown nud_X_3;
        private System.Windows.Forms.CheckBox chk_Point_2;
        private System.Windows.Forms.NumericUpDown nud_Y_2;
        private System.Windows.Forms.NumericUpDown nud_X_2;
        private System.Windows.Forms.CheckBox chk_Point_1;
        private System.Windows.Forms.CheckBox chk_Paint;
        private System.Windows.Forms.CheckBox chk_Interval;
        private System.Windows.Forms.CheckBox chk_Interval_3;
        private System.Windows.Forms.CheckBox chk_Interval_2;
        private System.Windows.Forms.CheckBox chk_Interval_1;
        private System.Windows.Forms.NumericUpDown nud_Interval_3;
        private System.Windows.Forms.NumericUpDown nud_Interval_2;
        private System.Windows.Forms.NumericUpDown nud_Interval_1;
    }
}

