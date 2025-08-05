using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Task5FormApp
{
    public partial class Form1 : Form
    {
        Person person = new Person();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void ResultBtn_Click(object sender, EventArgs e)
        {
            person.Username = txtName.Text;
            person.Birthday = birthDatePicker.Value.ToShortDateString();
            person.Gender = radioMale.Checked ? radioMale.Text : radioFemale.Text;
            person.Status = ComboStatus.Text;
            person.Hobbies = string.Empty;
            if (footballcheck.Checked)
            {
                person.Hobbies += footballcheck.Text;
            }
            if (readCheck.Checked)
            {
                person.Hobbies += " - " + readCheck.Text;
            }
            if (swimCheck.Checked)
            {
                person.Hobbies += " - " + swimCheck.Text;
            }
            if (BodyCheck.Checked)
            {
                person.Hobbies += " - " + BodyCheck.Text + " ";
            }
            person.English = EnglishProgress.Value.ToString();
            person.Arabic = ArabicProgress.Value.ToString();


            //Environment.NewLine ==\n -> to create new line in textbox
            richTextBox1.Text = string.Format($"-------------------- Your Information ----------------------\n " +
                $"Name: {person.Username}\n---------------------------------------------------------------\n Birthday: {person.Birthday}\n -------------------------------------------------------------- \n Gender: {person.Gender} \n Status : {person.Status}" +
                $"\n---------------------------------------------------------------\n Hobbies: {person.Hobbies} \n---------------------------------------------------------------" +
                $"\n Languages :\n English : {person.English}\n Arabic: {person.Arabic}");
        }

        private void radioMale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void NUDEnglish_ValueChanged(object sender, EventArgs e)
        {
            EnglishProgress.Value = (int)NUDEnglish.Value;
        }

        private void NUDArabic_ValueChanged(object sender, EventArgs e)
        {
            ArabicProgress.Value = (int)NUDArabic.Value;
        }

        private void btnSetup_Click(object sender, EventArgs e)
        {
            pageSetupDialog1.ShowDialog();
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.ShowDialog();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            printDialog1.ShowDialog();
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(richTextBox1.Text, new Font("Tahoma", 16), Brushes.Blue , 10 ,10);
        }
    }
}
