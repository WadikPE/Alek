#nullable disable
using StudyApp.UI;

namespace StudyApp.Forms;

partial class AssignmentCenterForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblHeader;
    private Label lblCourseCaption;
    private ComboBox cmbCourse;
    private DataGridView gridAssignments;
    private DataGridView gridSubmissions;
    private Panel pnlCreateCard;
    private Panel pnlSubmitCard;
    private Panel pnlReviewCard;
    private Label lblCreateSection;
    private TextBox txtTitle;
    private TextBox txtDescription;
    private TextBox txtRequirements;
    private DateTimePicker dtDeadline;
    private NumericUpDown numMaxScore;
    private Button btnAttachFile;
    private Label lblAttachment;
    private Button btnCreateAssignment;
    private Label lblSubmitSection;
    private Button btnChooseSubmission;
    private Label lblSubmissionFile;
    private TextBox txtSubmissionNote;
    private Button btnSubmit;
    private Label lblGradeSection;
    private NumericUpDown numScore;
    private TextBox txtComment;
    private Button btnGrade;
    private Label lblStatus;
    private Label lblCurrentAssignment;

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
        lblCourseCaption = new Label();
        cmbCourse = new ComboBox();
        gridAssignments = new DataGridView();
        gridSubmissions = new DataGridView();
        pnlCreateCard = new Panel();
        lblCreateSection = new Label();
        txtTitle = new TextBox();
        txtDescription = new TextBox();
        txtRequirements = new TextBox();
        dtDeadline = new DateTimePicker();
        numMaxScore = new NumericUpDown();
        btnAttachFile = new Button();
        lblAttachment = new Label();
        btnCreateAssignment = new Button();
        pnlSubmitCard = new Panel();
        lblSubmitSection = new Label();
        btnChooseSubmission = new Button();
        lblSubmissionFile = new Label();
        txtSubmissionNote = new TextBox();
        btnSubmit = new Button();
        pnlReviewCard = new Panel();
        lblGradeSection = new Label();
        numScore = new NumericUpDown();
        txtComment = new TextBox();
        btnGrade = new Button();
        lblStatus = new Label();
        lblCurrentAssignment = new Label();
        ((System.ComponentModel.ISupportInitialize)gridAssignments).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridSubmissions).BeginInit();
        pnlCreateCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numMaxScore).BeginInit();
        pnlSubmitCard.SuspendLayout();
        pnlReviewCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numScore).BeginInit();
        SuspendLayout();
        // 
        // lblHeader
        // 
        lblHeader.AutoSize = true;
        lblHeader.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
        lblHeader.Location = new Point(24, 18);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new Size(241, 32);
        lblHeader.TabIndex = 0;
        lblHeader.Text = "Задания и отправки";
        // 
        // lblCourseCaption
        // 
        lblCourseCaption.AutoSize = true;
        lblCourseCaption.ForeColor = Color.FromArgb(98, 112, 126);
        lblCourseCaption.Location = new Point(28, 73);
        lblCourseCaption.Name = "lblCourseCaption";
        lblCourseCaption.Size = new Size(33, 15);
        lblCourseCaption.TabIndex = 1;
        lblCourseCaption.Text = "Курс";
        // 
        // cmbCourse
        // 
        cmbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCourse.FormattingEnabled = true;
        cmbCourse.Location = new Point(24, 100);
        cmbCourse.Name = "cmbCourse";
        cmbCourse.Size = new Size(940, 23);
        cmbCourse.TabIndex = 2;
        cmbCourse.SelectedIndexChanged += cmbCourse_SelectedIndexChanged;
        // 
        // gridAssignments
        // 
        gridAssignments.Location = new Point(24, 152);
        gridAssignments.Name = "gridAssignments";
        gridAssignments.Size = new Size(940, 252);
        gridAssignments.TabIndex = 3;
        gridAssignments.SelectionChanged += gridAssignments_SelectionChanged;
        // 
        // gridSubmissions
        // 
        gridSubmissions.Location = new Point(24, 462);
        gridSubmissions.Name = "gridSubmissions";
        gridSubmissions.Size = new Size(940, 314);
        gridSubmissions.TabIndex = 5;
        // 
        // pnlCreateCard
        // 
        pnlCreateCard.BackColor = Color.White;
        pnlCreateCard.Controls.Add(lblCreateSection);
        pnlCreateCard.Controls.Add(txtTitle);
        pnlCreateCard.Controls.Add(txtDescription);
        pnlCreateCard.Controls.Add(txtRequirements);
        pnlCreateCard.Controls.Add(dtDeadline);
        pnlCreateCard.Controls.Add(numMaxScore);
        pnlCreateCard.Controls.Add(btnAttachFile);
        pnlCreateCard.Controls.Add(lblAttachment);
        pnlCreateCard.Controls.Add(btnCreateAssignment);
        pnlCreateCard.Location = new Point(992, 100);
        pnlCreateCard.Name = "pnlCreateCard";
        pnlCreateCard.Size = new Size(394, 410);
        pnlCreateCard.TabIndex = 6;
        pnlCreateCard.Paint += Card_Paint;
        // 
        // lblCreateSection
        // 
        lblCreateSection.AutoSize = true;
        lblCreateSection.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblCreateSection.Location = new Point(24, 20);
        lblCreateSection.Name = "lblCreateSection";
        lblCreateSection.Size = new Size(139, 20);
        lblCreateSection.TabIndex = 0;
        lblCreateSection.Text = "Создание задания";
        // 
        // txtTitle
        // 
        txtTitle.Location = new Point(24, 54);
        txtTitle.Name = "txtTitle";
        txtTitle.PlaceholderText = "Название задания";
        txtTitle.Size = new Size(346, 23);
        txtTitle.TabIndex = 1;
        // 
        // txtDescription
        // 
        txtDescription.Location = new Point(24, 94);
        txtDescription.Multiline = true;
        txtDescription.Name = "txtDescription";
        txtDescription.PlaceholderText = "Описание задания для студентов";
        txtDescription.Size = new Size(346, 66);
        txtDescription.TabIndex = 2;
        // 
        // txtRequirements
        // 
        txtRequirements.Location = new Point(24, 176);
        txtRequirements.Multiline = true;
        txtRequirements.Name = "txtRequirements";
        txtRequirements.PlaceholderText = "Требования, критерии и формат сдачи";
        txtRequirements.Size = new Size(346, 76);
        txtRequirements.TabIndex = 3;
        // 
        // dtDeadline
        // 
        dtDeadline.CustomFormat = "dd.MM.yyyy HH:mm";
        dtDeadline.Format = DateTimePickerFormat.Custom;
        dtDeadline.Location = new Point(24, 270);
        dtDeadline.Name = "dtDeadline";
        dtDeadline.Size = new Size(210, 23);
        dtDeadline.TabIndex = 4;
        // 
        // numMaxScore
        // 
        numMaxScore.DecimalPlaces = 1;
        numMaxScore.Location = new Point(258, 270);
        numMaxScore.Name = "numMaxScore";
        numMaxScore.Size = new Size(112, 23);
        numMaxScore.TabIndex = 5;
        numMaxScore.Value = new decimal(new int[] { 100, 0, 0, 0 });
        // 
        // btnAttachFile
        // 
        btnAttachFile.Location = new Point(24, 314);
        btnAttachFile.Name = "btnAttachFile";
        btnAttachFile.Size = new Size(156, 32);
        btnAttachFile.TabIndex = 6;
        btnAttachFile.Text = "Прикрепить";
        btnAttachFile.UseVisualStyleBackColor = false;
        btnAttachFile.Click += btnAttachFile_Click;
        // 
        // lblAttachment
        // 
        lblAttachment.Location = new Point(192, 319);
        lblAttachment.Name = "lblAttachment";
        lblAttachment.Size = new Size(178, 23);
        lblAttachment.TabIndex = 7;
        lblAttachment.Text = "Файл не выбран";
        // 
        // btnCreateAssignment
        // 
        btnCreateAssignment.Location = new Point(24, 350);
        btnCreateAssignment.Name = "btnCreateAssignment";
        btnCreateAssignment.Size = new Size(346, 40);
        btnCreateAssignment.TabIndex = 8;
        btnCreateAssignment.Text = "Опубликовать задание";
        btnCreateAssignment.UseVisualStyleBackColor = false;
        btnCreateAssignment.Click += btnCreateAssignment_Click;
        // 
        // pnlSubmitCard
        // 
        pnlSubmitCard.BackColor = Color.White;
        pnlSubmitCard.Controls.Add(lblSubmitSection);
        pnlSubmitCard.Controls.Add(btnChooseSubmission);
        pnlSubmitCard.Controls.Add(lblSubmissionFile);
        pnlSubmitCard.Controls.Add(txtSubmissionNote);
        pnlSubmitCard.Controls.Add(btnSubmit);
        pnlSubmitCard.Location = new Point(992, 100);
        pnlSubmitCard.Name = "pnlSubmitCard";
        pnlSubmitCard.Size = new Size(394, 220);
        pnlSubmitCard.TabIndex = 7;
        pnlSubmitCard.Paint += Card_Paint;
        // 
        // lblSubmitSection
        // 
        lblSubmitSection.AutoSize = true;
        lblSubmitSection.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblSubmitSection.Location = new Point(24, 20);
        lblSubmitSection.Name = "lblSubmitSection";
        lblSubmitSection.Size = new Size(124, 20);
        lblSubmitSection.TabIndex = 9;
        lblSubmitSection.Text = "Отправка файла";
        // 
        // btnChooseSubmission
        // 
        btnChooseSubmission.Location = new Point(24, 62);
        btnChooseSubmission.Name = "btnChooseSubmission";
        btnChooseSubmission.Size = new Size(156, 32);
        btnChooseSubmission.TabIndex = 10;
        btnChooseSubmission.Text = "Выбрать файл";
        btnChooseSubmission.UseVisualStyleBackColor = false;
        btnChooseSubmission.Click += btnChooseSubmission_Click;
        // 
        // lblSubmissionFile
        // 
        lblSubmissionFile.Location = new Point(192, 67);
        lblSubmissionFile.Name = "lblSubmissionFile";
        lblSubmissionFile.Size = new Size(178, 23);
        lblSubmissionFile.TabIndex = 11;
        lblSubmissionFile.Text = "Файл не выбран";
        // 
        // txtSubmissionNote
        // 
        txtSubmissionNote.Location = new Point(24, 112);
        txtSubmissionNote.Name = "txtSubmissionNote";
        txtSubmissionNote.PlaceholderText = "Комментарий к отправке";
        txtSubmissionNote.Size = new Size(346, 23);
        txtSubmissionNote.TabIndex = 12;
        // 
        // btnSubmit
        // 
        btnSubmit.Location = new Point(24, 156);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(346, 40);
        btnSubmit.TabIndex = 13;
        btnSubmit.Text = "Отправить работу";
        btnSubmit.UseVisualStyleBackColor = false;
        btnSubmit.Click += btnSubmit_Click;
        // 
        // pnlReviewCard
        // 
        pnlReviewCard.BackColor = Color.White;
        pnlReviewCard.Controls.Add(lblGradeSection);
        pnlReviewCard.Controls.Add(numScore);
        pnlReviewCard.Controls.Add(txtComment);
        pnlReviewCard.Controls.Add(btnGrade);
        pnlReviewCard.Controls.Add(lblStatus);
        pnlReviewCard.Location = new Point(992, 516);
        pnlReviewCard.Name = "pnlReviewCard";
        pnlReviewCard.Size = new Size(394, 224);
        pnlReviewCard.TabIndex = 8;
        pnlReviewCard.Paint += Card_Paint;
        // 
        // lblGradeSection
        // 
        lblGradeSection.AutoSize = true;
        lblGradeSection.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblGradeSection.Location = new Point(24, 20);
        lblGradeSection.Name = "lblGradeSection";
        lblGradeSection.Size = new Size(79, 20);
        lblGradeSection.TabIndex = 0;
        lblGradeSection.Text = "Проверка";
        // 
        // numScore
        // 
        numScore.DecimalPlaces = 1;
        numScore.Location = new Point(24, 62);
        numScore.Name = "numScore";
        numScore.Size = new Size(116, 23);
        numScore.TabIndex = 1;
        // 
        // txtComment
        // 
        txtComment.Location = new Point(24, 104);
        txtComment.Name = "txtComment";
        txtComment.PlaceholderText = "Комментарий преподавателя";
        txtComment.Size = new Size(346, 23);
        txtComment.TabIndex = 2;
        // 
        // btnGrade
        // 
        btnGrade.Location = new Point(24, 146);
        btnGrade.Name = "btnGrade";
        btnGrade.Size = new Size(346, 40);
        btnGrade.TabIndex = 3;
        btnGrade.Text = "Оценить";
        btnGrade.UseVisualStyleBackColor = false;
        btnGrade.Click += btnGrade_Click;
        // 
        // lblStatus
        // 
        lblStatus.Location = new Point(24, 190);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(346, 24);
        lblStatus.TabIndex = 4;
        // 
        // lblCurrentAssignment
        // 
        lblCurrentAssignment.AutoSize = true;
        lblCurrentAssignment.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblCurrentAssignment.Location = new Point(24, 424);
        lblCurrentAssignment.Name = "lblCurrentAssignment";
        lblCurrentAssignment.Size = new Size(320, 20);
        lblCurrentAssignment.TabIndex = 4;
        lblCurrentAssignment.Text = "Выберите задание для просмотра отправок";
        // 
        // AssignmentCenterForm
        // 
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(1414, 820);
        Controls.Add(pnlReviewCard);
        Controls.Add(pnlSubmitCard);
        Controls.Add(pnlCreateCard);
        Controls.Add(gridSubmissions);
        Controls.Add(lblCurrentAssignment);
        Controls.Add(gridAssignments);
        Controls.Add(cmbCourse);
        Controls.Add(lblCourseCaption);
        Controls.Add(lblHeader);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AssignmentCenterForm";
        Text = "StudyPractice - Задания и отправки";
        ((System.ComponentModel.ISupportInitialize)gridAssignments).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridSubmissions).EndInit();
        pnlCreateCard.ResumeLayout(false);
        pnlCreateCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numMaxScore).EndInit();
        pnlSubmitCard.ResumeLayout(false);
        pnlSubmitCard.PerformLayout();
        pnlReviewCard.ResumeLayout(false);
        pnlReviewCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numScore).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private void Card_Paint(object sender, PaintEventArgs e)
    {
        var panel = (Panel)sender;
        AppTheme.ApplyCard(e, new Rectangle(0, 0, panel.Width - 1, panel.Height - 1));
    }
}
