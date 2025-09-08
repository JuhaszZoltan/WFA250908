namespace WFA250908;

public partial class ColoringForm : Form
{
    public ColoringForm()
    {
        InitializeComponent();
        pbxBlue.Click += ColoredPictureBoxClick;
        pbxGreen.Click += ColoredPictureBoxClick;
        pbxPurple.Click += ColoredPictureBoxClick;
        pbxRed.Click += ColoredPictureBoxClick;
    }

    private void ColoredPictureBoxClick(object? sender, EventArgs e)
    {
        this.BackColor = ((PictureBox)sender).BackColor;
    }
}
