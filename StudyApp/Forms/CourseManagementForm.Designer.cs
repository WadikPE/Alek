#nullable disable
using StudyApp.UI;

namespace StudyApp.Forms;

partial class CourseManagementForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblHeader;
    private DataGridView gridCourses;
    private Panel pnlEditor;
    private Label lblCreateCaption;
    private Label lblEnrollCaption;
    private TextBox txtTitle;
    private TextBox txtDescription;
    private TextBox txtGroup;
    private TextBox txtSemester;
    private ComboBox cmbTeacher;
    private ComboBox cmbStudent;
    private Button btnCreateCourse;
    private Button btnEnroll;
    private Label lblStatus;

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
        lblHeader = new Label();
        gridCourses = new DataGridView();
        pnlEditor = new Panel();
        lblCreateCaption = new Label();
        txtTitle = new TextBox();
        txtDescription = new TextBox();
        txtGroup = new TextBox();
        txtSemester = new TextBox();
        cmbTeacher = new ComboBox();
        lblEnrollCaption = new Label();
        cmbStudent = new ComboBox();
        btnCreateCourse = new Button();
        btnEnroll = new Button();
        lblStatus = new Label();
        ((System.ComponentModel.ISupportInitialize)gridCourses).BeginInit();
        pnlEditor.SuspendLayout();
        SuspendLayout();
        lblHeader.AutoSize = true;
        lblHeader.Font = AppTheme.HeaderFont;
        lblHeader.Location = new Point(28, 22);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(218, 41);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Курсы и дисциплины";
        gridCourses.Location = new Point(31, 82);
        gridCourses.Name = "gridCourses";
        gridCourses.Size = new Size(800, 520);
        gridCourses.TabIndex = 1;
        pnlEditor.BackColor = Color.White;
        pnlEditor.Controls.Add(lblCreateCaption);
        pnlEditor.Controls.Add(txtTitle);
        pnlEditor.Controls.Add(txtDescription);
        pnlEditor.Controls.Add(txtGroup);
        pnlEditor.Controls.Add(txtSemester);
        pnlEditor.Controls.Add(cmbTeacher);
        pnlEditor.Controls.Add(lblEnrollCaption);
        pnlEditor.Controls.Add(cmbStudent);
        pnlEditor.Controls.Add(btnCreateCourse);
        pnlEditor.Controls.Add(btnEnroll);
        pnlEditor.Controls.Add(lblStatus);
        pnlEditor.Location = new Point(856, 82);
        pnlEditor.Name = "pnlEditor";
        pnlEditor.Size = new Size(430, 520);
        pnlEditor.TabIndex = 2;
        pnlEditor.Paint += Card_Paint;
        lblCreateCaption.AutoSize = true;
        lblCreateCaption.Font = AppTheme.SectionFont;
        lblCreateCaption.Location = new Point(25, 20);
        lblCreateCaption.Name = "lblCreateCaption";
        lblCreateCaption.Size = new Size(155, 25);
        lblCreateCaption.TabIndex = 0;
        lblCreateCaption.Text = "Настройка курса";
        txtTitle.Location = new Point(25, 52);
        txtTitle.Name = "txtTitle";
        txtTitle.PlaceholderText = "Например: Базы данных";
        txtTitle.Size = new Size(376, 30);
        txtTitle.TabIndex = 1;
        txtDescription.Location = new Point(25, 98);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.PlaceholderText = "Краткое описание курса и содержания";
        txtDescription.Size = new Size(376, 86);
        txtDescription.TabIndex = 2;
        txtGroup.Location = new Point(25, 198);
        txtGroup.Name = "txtGroup";
        txtGroup.PlaceholderText = "Например: ИС-21";
        txtGroup.Size = new Size(376, 30);
        txtGroup.TabIndex = 3;
        txtSemester.Location = new Point(25, 244);
        txtSemester.Name = "txtSemester";
        txtSemester.PlaceholderText = "Например: Весенний семестр 2026";
        txtSemester.Size = new Size(376, 30);
        txtSemester.TabIndex = 4;
        cmbTeacher.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbTeacher.FormattingEnabled = true;
        cmbTeacher.Location = new Point(25, 290);
        cmbTeacher.Name = "cmbTeacher";
        cmbTeacher.Size = new Size(376, 31);
        cmbTeacher.TabIndex = 5;
        lblEnrollCaption.AutoSize = true;
        lblEnrollCaption.Font = AppTheme.SectionFont;
        lblEnrollCaption.Location = new Point(25, 338);
        lblEnrollCaption.Name = "lblEnrollCaption";
        lblEnrollCaption.Size = new Size(188, 25);
        lblEnrollCaption.TabIndex = 6;
        lblEnrollCaption.Text = "Добавление студента";
        cmbStudent.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStudent.FormattingEnabled = true;
        cmbStudent.Location = new Point(25, 370);
        cmbStudent.Name = "cmbStudent";
        cmbStudent.Size = new Size(376, 31);
        cmbStudent.TabIndex = 7;
        btnCreateCourse.Location = new Point(25, 436);
        btnCreateCourse.Name = "btnCreateCourse";
        btnCreateCourse.Size = new Size(158, 42);
        btnCreateCourse.TabIndex = 8;
        btnCreateCourse.Text = "Создать курс";
        btnCreateCourse.UseVisualStyleBackColor = false;
        btnCreateCourse.Click += btnCreateCourse_Click;
        btnEnroll.Location = new Point(223, 436);
        btnEnroll.Name = "btnEnroll";
        btnEnroll.Size = new Size(158, 42);
        btnEnroll.TabIndex = 9;
        btnEnroll.Text = "Добавить в курс";
        btnEnroll.UseVisualStyleBackColor = false;
        btnEnroll.Click += btnEnroll_Click;
        lblStatus.Location = new Point(25, 486);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(376, 23);
        lblStatus.TabIndex = 10;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1320, 650);
        Controls.Add(pnlEditor);
        Controls.Add(gridCourses);
        Controls.Add(lblHeader);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "CourseManagementForm";
        Text = "StudyPractice - Курсы и дисциплины";
        ((System.ComponentModel.ISupportInitialize)gridCourses).EndInit();
        pnlEditor.ResumeLayout(false);
        pnlEditor.PerformLayout();
        ResumeLayout(false);
        PerformLayout();

        AppTheme.StyleGrid(gridCourses);
        AppTheme.StylePrimaryButton(btnCreateCourse);
        AppTheme.StyleGhostButton(btnEnroll);
    }

    private void Card_Paint(object sender, PaintEventArgs e)
    {
        var panel = (Panel)sender;
        AppTheme.ApplyCard(e, new Rectangle(0, 0, panel.Width - 1, panel.Height - 1));
    }
}
