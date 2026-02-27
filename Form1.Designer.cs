using System.Windows.Forms;

namespace lab17
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonShow = new Button();
            this.buttonAdd = new Button();
            this.buttonSub = new Button();
            this.buttonMul = new Button();
            this.buttonDiv = new Button();
            this.textBoxOutput = new TextBox();
            this.labelInfo = new Label();

            this.SuspendLayout();

            // labelInfo
            this.labelInfo.Text = "Робота з Pair (Complex та Rational)";
            this.labelInfo.Location = new System.Drawing.Point(20, 20);
            this.labelInfo.AutoSize = true;

            // buttonShow
            this.buttonShow.Text = "Показати P1 і P2";
            this.buttonShow.Location = new System.Drawing.Point(20, 60);
            this.buttonShow.Click += new System.EventHandler(this.buttonShow_Click);

            // buttonAdd
            this.buttonAdd.Text = "Додавання";
            this.buttonAdd.Location = new System.Drawing.Point(20, 100);
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);

            // buttonSub
            this.buttonSub.Text = "Віднімання";
            this.buttonSub.Location = new System.Drawing.Point(20, 140);
            this.buttonSub.Click += new System.EventHandler(this.buttonSub_Click);

            // buttonMul
            this.buttonMul.Text = "Множення";
            this.buttonMul.Location = new System.Drawing.Point(20, 180);
            this.buttonMul.Click += new System.EventHandler(this.buttonMul_Click);

            // buttonDiv
            this.buttonDiv.Text = "Ділення";
            this.buttonDiv.Location = new System.Drawing.Point(20, 220);
            this.buttonDiv.Click += new System.EventHandler(this.buttonDiv_Click);

            // textBoxOutput
            this.textBoxOutput.Location = new System.Drawing.Point(250, 60);
            this.textBoxOutput.Multiline = true;
            this.textBoxOutput.Width = 400;
            this.textBoxOutput.Height = 250;
            this.textBoxOutput.ScrollBars = ScrollBars.Vertical;

            // Form1
            this.ClientSize = new System.Drawing.Size(700, 350);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.buttonShow);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.buttonSub);
            this.Controls.Add(this.buttonMul);
            this.Controls.Add(this.buttonDiv);
            this.Controls.Add(this.textBoxOutput);
            this.Text = "Коверда Олег";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Button buttonShow;
        private Button buttonAdd;
        private Button buttonSub;
        private Button buttonMul;
        private Button buttonDiv;
        private TextBox textBoxOutput;
        private Label labelInfo;
    }
}