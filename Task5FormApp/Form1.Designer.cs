using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task5FormApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            ResultBtn = new Button();
            label10 = new Label();
            txtName = new TextBox();
            label1 = new Label();
            radioMale = new RadioButton();
            radioFemale = new RadioButton();
            genderBox = new GroupBox();
            birthDatePicker = new DateTimePicker();
            groupBox1 = new GroupBox();
            BodyCheck = new CheckBox();
            swimCheck = new CheckBox();
            readCheck = new CheckBox();
            footballcheck = new CheckBox();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            EnglishProgress = new ProgressBar();
            ArabicProgress = new ProgressBar();
            label4 = new Label();
            ComboStatus = new ComboBox();
            NUDEnglish = new NumericUpDown();
            NUDArabic = new NumericUpDown();
            groupBox2 = new GroupBox();
            btnPrint = new Button();
            btnPreview = new Button();
            btnSetup = new Button();
            richTextBox1 = new RichTextBox();
            pageSetupDialog1 = new PageSetupDialog();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            printDialog1 = new PrintDialog();
            genderBox.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUDEnglish).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NUDArabic).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // ResultBtn
            // 
            ResultBtn.Font = new Font("Segoe UI", 11F);
            ResultBtn.ForeColor = Color.Black;
            ResultBtn.Image = (Image)resources.GetObject("ResultBtn.Image");
            ResultBtn.ImageAlign = ContentAlignment.MiddleLeft;
            ResultBtn.Location = new Point(90, 434);
            ResultBtn.Name = "ResultBtn";
            ResultBtn.Size = new Size(161, 48);
            ResultBtn.TabIndex = 0;
            ResultBtn.Text = "Show Result";
            ResultBtn.UseVisualStyleBackColor = true;
            ResultBtn.Click += ResultBtn_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(12, 34);
            label10.Name = "label10";
            label10.Size = new Size(68, 15);
            label10.TabIndex = 1;
            label10.Text = "UserName :";
            // 
            // txtName
            // 
            txtName.Location = new Point(86, 31);
            txtName.Name = "txtName";
            txtName.Size = new Size(204, 23);
            txtName.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 91);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 3;
            label1.Text = "BirthDay:";
            // 
            // radioMale
            // 
            radioMale.AutoSize = true;
            radioMale.Checked = true;
            radioMale.Location = new Point(26, 33);
            radioMale.Name = "radioMale";
            radioMale.Size = new Size(51, 19);
            radioMale.TabIndex = 7;
            radioMale.TabStop = true;
            radioMale.Text = "Male";
            radioMale.UseVisualStyleBackColor = true;
            radioMale.CheckedChanged += radioMale_CheckedChanged;
            // 
            // radioFemale
            // 
            radioFemale.AutoSize = true;
            radioFemale.Location = new Point(173, 33);
            radioFemale.Name = "radioFemale";
            radioFemale.Size = new Size(63, 19);
            radioFemale.TabIndex = 8;
            radioFemale.Text = "Female";
            radioFemale.UseVisualStyleBackColor = true;
            // 
            // genderBox
            // 
            genderBox.Controls.Add(radioMale);
            genderBox.Controls.Add(radioFemale);
            genderBox.Location = new Point(12, 128);
            genderBox.Name = "genderBox";
            genderBox.Size = new Size(278, 73);
            genderBox.TabIndex = 9;
            genderBox.TabStop = false;
            genderBox.Text = "Gender:";
            // 
            // birthDatePicker
            // 
            birthDatePicker.Location = new Point(86, 83);
            birthDatePicker.Name = "birthDatePicker";
            birthDatePicker.Size = new Size(200, 23);
            birthDatePicker.TabIndex = 10;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BodyCheck);
            groupBox1.Controls.Add(swimCheck);
            groupBox1.Controls.Add(readCheck);
            groupBox1.Controls.Add(footballcheck);
            groupBox1.Location = new Point(12, 252);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(278, 100);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            groupBox1.Text = "Hobbies:";
            // 
            // BodyCheck
            // 
            BodyCheck.AutoSize = true;
            BodyCheck.Location = new Point(142, 66);
            BodyCheck.Name = "BodyCheck";
            BodyCheck.Size = new Size(97, 19);
            BodyCheck.TabIndex = 3;
            BodyCheck.Text = "BodyBuilding";
            BodyCheck.UseVisualStyleBackColor = true;
            // 
            // swimCheck
            // 
            swimCheck.AutoSize = true;
            swimCheck.Location = new Point(6, 66);
            swimCheck.Name = "swimCheck";
            swimCheck.Size = new Size(83, 19);
            swimCheck.TabIndex = 2;
            swimCheck.Text = "Swimming";
            swimCheck.UseVisualStyleBackColor = true;
            // 
            // readCheck
            // 
            readCheck.AutoSize = true;
            readCheck.Location = new Point(142, 25);
            readCheck.Name = "readCheck";
            readCheck.Size = new Size(69, 19);
            readCheck.TabIndex = 1;
            readCheck.Text = "Reading";
            readCheck.UseVisualStyleBackColor = true;
            readCheck.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // footballcheck
            // 
            footballcheck.AutoSize = true;
            footballcheck.Location = new Point(6, 25);
            footballcheck.Name = "footballcheck";
            footballcheck.Size = new Size(69, 19);
            footballcheck.TabIndex = 0;
            footballcheck.Text = "Football";
            footballcheck.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 368);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 12;
            label2.Text = "English";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 407);
            label3.Name = "label3";
            label3.Size = new Size(41, 15);
            label3.TabIndex = 13;
            label3.Text = "Arabic";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(140, 407);
            label5.Name = "label5";
            label5.Size = new Size(17, 15);
            label5.TabIndex = 16;
            label5.Text = "%";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(140, 368);
            label6.Name = "label6";
            label6.Size = new Size(17, 15);
            label6.TabIndex = 17;
            label6.Text = "%";
            // 
            // EnglishProgress
            // 
            EnglishProgress.Location = new Point(163, 358);
            EnglishProgress.Name = "EnglishProgress";
            EnglishProgress.Size = new Size(159, 30);
            EnglishProgress.TabIndex = 18;
            // 
            // ArabicProgress
            // 
            ArabicProgress.Location = new Point(163, 398);
            ArabicProgress.Name = "ArabicProgress";
            ArabicProgress.Size = new Size(159, 30);
            ArabicProgress.TabIndex = 19;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 223);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 20;
            label4.Text = "Status";
            // 
            // ComboStatus
            // 
            ComboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            ComboStatus.FormattingEnabled = true;
            ComboStatus.Items.AddRange(new object[] { "متزوج(ة) ", "اعزب(ة)", "مطلق(ة)", "ارمل(ة)" });
            ComboStatus.Location = new Point(69, 220);
            ComboStatus.Name = "ComboStatus";
            ComboStatus.Size = new Size(221, 23);
            ComboStatus.TabIndex = 21;
            ComboStatus.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // NUDEnglish
            // 
            NUDEnglish.Location = new Point(76, 365);
            NUDEnglish.Name = "NUDEnglish";
            NUDEnglish.Size = new Size(43, 23);
            NUDEnglish.TabIndex = 22;
            NUDEnglish.ValueChanged += NUDEnglish_ValueChanged;
            // 
            // NUDArabic
            // 
            NUDArabic.Location = new Point(75, 405);
            NUDArabic.Name = "NUDArabic";
            NUDArabic.Size = new Size(43, 23);
            NUDArabic.TabIndex = 23;
            NUDArabic.ValueChanged += NUDArabic_ValueChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnPrint);
            groupBox2.Controls.Add(btnPreview);
            groupBox2.Controls.Add(btnSetup);
            groupBox2.Controls.Add(richTextBox1);
            groupBox2.Location = new Point(385, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(333, 453);
            groupBox2.TabIndex = 24;
            groupBox2.TabStop = false;
            groupBox2.Text = "Report";
            // 
            // btnPrint
            // 
            btnPrint.Location = new Point(233, 422);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(75, 23);
            btnPrint.TabIndex = 3;
            btnPrint.Text = "Print";
            btnPrint.UseVisualStyleBackColor = true;
            btnPrint.Click += btnPrint_Click;
            // 
            // btnPreview
            // 
            btnPreview.Location = new Point(116, 422);
            btnPreview.Name = "btnPreview";
            btnPreview.Size = new Size(75, 23);
            btnPreview.TabIndex = 2;
            btnPreview.Text = "Preview";
            btnPreview.UseVisualStyleBackColor = true;
            btnPreview.Click += btnPreview_Click;
            // 
            // btnSetup
            // 
            btnSetup.Location = new Point(6, 422);
            btnSetup.Name = "btnSetup";
            btnSetup.Size = new Size(75, 23);
            btnSetup.TabIndex = 1;
            btnSetup.Text = "PageSetup";
            btnSetup.UseVisualStyleBackColor = true;
            btnSetup.Click += btnSetup_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(6, 19);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(323, 391);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            // 
            // pageSetupDialog1
            // 
            pageSetupDialog1.Document = printDocument1;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            printPreviewDialog1.Load += printPreviewDialog1_Load;
            // 
            // printDialog1
            // 
            printDialog1.Document = printDocument1;
            printDialog1.UseEXDialog = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(730, 494);
            Controls.Add(groupBox2);
            Controls.Add(NUDArabic);
            Controls.Add(NUDEnglish);
            Controls.Add(ComboStatus);
            Controls.Add(label4);
            Controls.Add(ArabicProgress);
            Controls.Add(EnglishProgress);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(groupBox1);
            Controls.Add(birthDatePicker);
            Controls.Add(genderBox);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(label10);
            Controls.Add(ResultBtn);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.Black;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Application";
            Load += Form1_Load;
            genderBox.ResumeLayout(false);
            genderBox.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUDEnglish).EndInit();
            ((System.ComponentModel.ISupportInitialize)NUDArabic).EndInit();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ResultBtn;
        private Label label10;
        private TextBox txtName;
        private Label label1;
        private RadioButton radioMale;
        private RadioButton radioFemale;
        private GroupBox genderBox;
        private DateTimePicker birthDatePicker;
        private GroupBox groupBox1;
        private CheckBox BodyCheck;
        private CheckBox swimCheck;
        private CheckBox readCheck;
        private CheckBox footballcheck;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label6;
        private ProgressBar EnglishProgress;
        private ProgressBar ArabicProgress;
        private Label label4;
        private ComboBox ComboStatus;
        private NumericUpDown NUDEnglish;
        private NumericUpDown NUDArabic;
        private GroupBox groupBox2;
        private Button btnPrint;
        private Button btnPreview;
        private Button btnSetup;
        private RichTextBox richTextBox1;
        private PageSetupDialog pageSetupDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
        private PrintDialog printDialog1;
    }
}
