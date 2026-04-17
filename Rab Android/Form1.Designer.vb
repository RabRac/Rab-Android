<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        RichViewScreen = New RichTextBox()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        CopyToolStripMenuItem = New ToolStripMenuItem()
        TextBoxSend = New TextBox()
        ButtonSend = New Button()
        CheckBox1 = New CheckBox()
        ButtonCorrectSentence = New Button()
        lblstatus = New Label()
        ToolStrip1 = New ToolStrip()
        ToolStripButton1 = New ToolStripButton()
        ToolStripButton2 = New ToolStripButton()
        ToolStripButton3 = New ToolStripButton()
        ToolStripButton4 = New ToolStripButton()
        ToolStripButton5 = New ToolStripButton()
        ToolStripButton6 = New ToolStripButton()
        ToolStripButton7 = New ToolStripButton()
        ToolStripButton8 = New ToolStripButton()
        ToolStripButton9 = New ToolStripButton()
        ToolStripButton10 = New ToolStripButton()
        ToolStripButton11 = New ToolStripButton()
        ToolStripButton12 = New ToolStripButton()
        ToolStripButton13 = New ToolStripButton()
        ToolStripButton14 = New ToolStripButton()
        ToolStripButton15 = New ToolStripButton()
        Label1 = New Label()
        ContextMenuStrip1.SuspendLayout()
        ToolStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' RichViewScreen
        ' 
        RichViewScreen.BackColor = SystemColors.InactiveCaptionText
        RichViewScreen.ContextMenuStrip = ContextMenuStrip1
        RichViewScreen.Font = New Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        RichViewScreen.ForeColor = SystemColors.ScrollBar
        RichViewScreen.Location = New Point(12, 56)
        RichViewScreen.Name = "RichViewScreen"
        RichViewScreen.Size = New Size(770, 338)
        RichViewScreen.TabIndex = 0
        RichViewScreen.Text = ""
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.Items.AddRange(New ToolStripItem() {CopyToolStripMenuItem})
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(103, 26)
        ' 
        ' CopyToolStripMenuItem
        ' 
        CopyToolStripMenuItem.Name = "CopyToolStripMenuItem"
        CopyToolStripMenuItem.Size = New Size(102, 22)
        CopyToolStripMenuItem.Text = "&Copy"
        ' 
        ' TextBoxSend
        ' 
        TextBoxSend.Font = New Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBoxSend.Location = New Point(12, 400)
        TextBoxSend.Name = "TextBoxSend"
        TextBoxSend.Size = New Size(704, 25)
        TextBoxSend.TabIndex = 1
        ' 
        ' ButtonSend
        ' 
        ButtonSend.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ButtonSend.Location = New Point(722, 398)
        ButtonSend.Name = "ButtonSend"
        ButtonSend.Size = New Size(60, 29)
        ButtonSend.TabIndex = 2
        ButtonSend.Text = "Send"
        ButtonSend.UseVisualStyleBackColor = True
        ' 
        ' CheckBox1
        ' 
        CheckBox1.AutoSize = True
        CheckBox1.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckBox1.Location = New Point(788, 59)
        CheckBox1.Name = "CheckBox1"
        CheckBox1.Size = New Size(147, 20)
        CheckBox1.TabIndex = 9
        CheckBox1.Text = "Lernning Sentence"
        CheckBox1.UseVisualStyleBackColor = True
        ' 
        ' ButtonCorrectSentence
        ' 
        ButtonCorrectSentence.Font = New Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ButtonCorrectSentence.Location = New Point(788, 398)
        ButtonCorrectSentence.Name = "ButtonCorrectSentence"
        ButtonCorrectSentence.Size = New Size(141, 29)
        ButtonCorrectSentence.TabIndex = 10
        ButtonCorrectSentence.Text = "Incorrect Sentence"
        ButtonCorrectSentence.UseVisualStyleBackColor = True
        ' 
        ' lblstatus
        ' 
        lblstatus.AutoSize = True
        lblstatus.Font = New Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblstatus.Location = New Point(12, 35)
        lblstatus.Name = "lblstatus"
        lblstatus.Size = New Size(59, 18)
        lblstatus.TabIndex = 14
        lblstatus.Text = "status "
        ' 
        ' ToolStrip1
        ' 
        ToolStrip1.Items.AddRange(New ToolStripItem() {ToolStripButton1, ToolStripButton2, ToolStripButton3, ToolStripButton4, ToolStripButton5, ToolStripButton6, ToolStripButton7, ToolStripButton8, ToolStripButton9, ToolStripButton10, ToolStripButton11, ToolStripButton12, ToolStripButton13, ToolStripButton14, ToolStripButton15})
        ToolStrip1.Location = New Point(0, 0)
        ToolStrip1.Name = "ToolStrip1"
        ToolStrip1.Size = New Size(941, 25)
        ToolStrip1.TabIndex = 18
        ToolStrip1.Text = "ToolStrip1"
        ' 
        ' ToolStripButton1
        ' 
        ToolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton1.Image = CType(resources.GetObject("ToolStripButton1.Image"), Image)
        ToolStripButton1.ImageTransparentColor = Color.Magenta
        ToolStripButton1.Name = "ToolStripButton1"
        ToolStripButton1.Size = New Size(23, 22)
        ToolStripButton1.Text = "ToolStripButton1"
        ToolStripButton1.ToolTipText = "List Words Learned"
        ' 
        ' ToolStripButton2
        ' 
        ToolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton2.Image = CType(resources.GetObject("ToolStripButton2.Image"), Image)
        ToolStripButton2.ImageTransparentColor = Color.Magenta
        ToolStripButton2.Name = "ToolStripButton2"
        ToolStripButton2.Size = New Size(23, 22)
        ToolStripButton2.Text = "ToolStripButton2"
        ToolStripButton2.ToolTipText = "List Learned Sentences"
        ' 
        ' ToolStripButton3
        ' 
        ToolStripButton3.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton3.Image = CType(resources.GetObject("ToolStripButton3.Image"), Image)
        ToolStripButton3.ImageTransparentColor = Color.Magenta
        ToolStripButton3.Name = "ToolStripButton3"
        ToolStripButton3.Size = New Size(23, 22)
        ToolStripButton3.Text = "Show Word Frequency"
        ' 
        ' ToolStripButton4
        ' 
        ToolStripButton4.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton4.Image = CType(resources.GetObject("ToolStripButton4.Image"), Image)
        ToolStripButton4.ImageTransparentColor = Color.Magenta
        ToolStripButton4.Name = "ToolStripButton4"
        ToolStripButton4.Size = New Size(23, 22)
        ToolStripButton4.Text = "ToolStripButton4"
        ToolStripButton4.ToolTipText = "Learn A Word"
        ' 
        ' ToolStripButton5
        ' 
        ToolStripButton5.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton5.Image = CType(resources.GetObject("ToolStripButton5.Image"), Image)
        ToolStripButton5.ImageTransparentColor = Color.Magenta
        ToolStripButton5.Name = "ToolStripButton5"
        ToolStripButton5.Size = New Size(23, 22)
        ToolStripButton5.Text = "ToolStripButton5"
        ToolStripButton5.ToolTipText = "Add Word"
        ' 
        ' ToolStripButton6
        ' 
        ToolStripButton6.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton6.Image = CType(resources.GetObject("ToolStripButton6.Image"), Image)
        ToolStripButton6.ImageTransparentColor = Color.Magenta
        ToolStripButton6.Name = "ToolStripButton6"
        ToolStripButton6.Size = New Size(23, 22)
        ToolStripButton6.Text = "ToolStripButton6"
        ToolStripButton6.ToolTipText = "Speak"
        ' 
        ' ToolStripButton7
        ' 
        ToolStripButton7.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton7.Image = CType(resources.GetObject("ToolStripButton7.Image"), Image)
        ToolStripButton7.ImageTransparentColor = Color.Magenta
        ToolStripButton7.Name = "ToolStripButton7"
        ToolStripButton7.Size = New Size(23, 22)
        ToolStripButton7.Text = "ToolStripButton7"
        ToolStripButton7.ToolTipText = "Clear Last Question"
        ' 
        ' ToolStripButton8
        ' 
        ToolStripButton8.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton8.Image = CType(resources.GetObject("ToolStripButton8.Image"), Image)
        ToolStripButton8.ImageTransparentColor = Color.Magenta
        ToolStripButton8.Name = "ToolStripButton8"
        ToolStripButton8.Size = New Size(23, 22)
        ToolStripButton8.Text = "ToolStripButton8"
        ToolStripButton8.ToolTipText = "Form A Setences"
        ' 
        ' ToolStripButton9
        ' 
        ToolStripButton9.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton9.Image = CType(resources.GetObject("ToolStripButton9.Image"), Image)
        ToolStripButton9.ImageTransparentColor = Color.Magenta
        ToolStripButton9.Name = "ToolStripButton9"
        ToolStripButton9.Size = New Size(23, 22)
        ToolStripButton9.Text = "ToolStripButton9"
        ToolStripButton9.ToolTipText = "Wrong Sentnces"
        ' 
        ' ToolStripButton10
        ' 
        ToolStripButton10.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton10.Image = CType(resources.GetObject("ToolStripButton10.Image"), Image)
        ToolStripButton10.ImageTransparentColor = Color.Magenta
        ToolStripButton10.Name = "ToolStripButton10"
        ToolStripButton10.Size = New Size(23, 22)
        ToolStripButton10.Text = "ToolStripButton10"
        ToolStripButton10.ToolTipText = "Say Leared sentences"
        ' 
        ' ToolStripButton11
        ' 
        ToolStripButton11.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton11.Image = CType(resources.GetObject("ToolStripButton11.Image"), Image)
        ToolStripButton11.ImageTransparentColor = Color.Magenta
        ToolStripButton11.Name = "ToolStripButton11"
        ToolStripButton11.Size = New Size(23, 22)
        ToolStripButton11.Text = "ToolStripButton11"
        ToolStripButton11.ToolTipText = "Clear Screen"
        ' 
        ' ToolStripButton12
        ' 
        ToolStripButton12.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton12.Image = CType(resources.GetObject("ToolStripButton12.Image"), Image)
        ToolStripButton12.ImageTransparentColor = Color.Magenta
        ToolStripButton12.Name = "ToolStripButton12"
        ToolStripButton12.Size = New Size(23, 22)
        ToolStripButton12.Text = "ToolStripButton12"
        ToolStripButton12.TextImageRelation = TextImageRelation.ImageAboveText
        ToolStripButton12.ToolTipText = "Scanmer Memory For Virus"
        ' 
        ' ToolStripButton13
        ' 
        ToolStripButton13.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton13.Image = CType(resources.GetObject("ToolStripButton13.Image"), Image)
        ToolStripButton13.ImageTransparentColor = Color.Magenta
        ToolStripButton13.Name = "ToolStripButton13"
        ToolStripButton13.Size = New Size(23, 22)
        ToolStripButton13.Text = "ToolStripButton13"
        ToolStripButton13.ToolTipText = "Correct Sentence"
        ' 
        ' ToolStripButton14
        ' 
        ToolStripButton14.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton14.Image = CType(resources.GetObject("ToolStripButton14.Image"), Image)
        ToolStripButton14.ImageTransparentColor = Color.Magenta
        ToolStripButton14.Name = "ToolStripButton14"
        ToolStripButton14.Size = New Size(23, 22)
        ToolStripButton14.Text = "ToolStripButton14"
        ToolStripButton14.ToolTipText = "About"
        ' 
        ' ToolStripButton15
        ' 
        ToolStripButton15.DisplayStyle = ToolStripItemDisplayStyle.Image
        ToolStripButton15.Image = CType(resources.GetObject("ToolStripButton15.Image"), Image)
        ToolStripButton15.ImageTransparentColor = Color.Magenta
        ToolStripButton15.Name = "ToolStripButton15"
        ToolStripButton15.Size = New Size(23, 22)
        ToolStripButton15.Text = "ToolStripButton15"
        ToolStripButton15.ToolTipText = "Help"
        ' 
        ' Label1
        ' 
        Label1.Location = New Point(788, 82)
        Label1.Name = "Label1"
        Label1.Size = New Size(137, 81)
        Label1.TabIndex = 19
        Label1.Text = "Click the checkbox to Learn a sentence. to learn a sentence type your sentence  in the textbox. Then click send  "
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(941, 450)
        Controls.Add(Label1)
        Controls.Add(ToolStrip1)
        Controls.Add(lblstatus)
        Controls.Add(ButtonCorrectSentence)
        Controls.Add(CheckBox1)
        Controls.Add(ButtonSend)
        Controls.Add(TextBoxSend)
        Controls.Add(RichViewScreen)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Rab Android Ver 1.0"
        ContextMenuStrip1.ResumeLayout(False)
        ToolStrip1.ResumeLayout(False)
        ToolStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents RichViewScreen As RichTextBox
    Friend WithEvents TextBoxSend As TextBox
    Friend WithEvents ButtonSend As Button
    Friend WithEvents CheckBox1 As CheckBox
    Friend WithEvents ButtonCorrectSentence As Button
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents CopyToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lblstatus As Label
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents ToolStripButton1 As ToolStripButton
    Friend WithEvents ToolStripButton2 As ToolStripButton
    Friend WithEvents ToolStripButton3 As ToolStripButton
    Friend WithEvents ToolStripButton4 As ToolStripButton
    Friend WithEvents ToolStripButton5 As ToolStripButton
    Friend WithEvents ToolStripButton6 As ToolStripButton
    Friend WithEvents ToolStripButton7 As ToolStripButton
    Friend WithEvents ToolStripButton8 As ToolStripButton
    Friend WithEvents ToolStripButton9 As ToolStripButton
    Friend WithEvents ToolStripButton10 As ToolStripButton
    Friend WithEvents ToolStripButton11 As ToolStripButton
    Friend WithEvents ToolStripButton12 As ToolStripButton
    Friend WithEvents ToolStripButton13 As ToolStripButton
    Friend WithEvents ToolStripButton14 As ToolStripButton
    Friend WithEvents Label1 As Label
    Friend WithEvents ToolStripButton15 As ToolStripButton

End Class
