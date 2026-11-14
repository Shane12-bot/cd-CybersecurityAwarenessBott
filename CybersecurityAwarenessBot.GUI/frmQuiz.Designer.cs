
namespace CybersecurityAwarenessBot.GUI
{
    partial class frmQuiz
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Name = "frmQuiz";
            Text = "Cybersecurity Awareness Quiz";
            ClientSize = new Size(800, 450);
        }
    }
}
