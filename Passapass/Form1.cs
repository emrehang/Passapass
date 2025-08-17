using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace Passapass
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int QuestionNumber = 0,
            CorrectAnswers = 0,
            WrongAnswers = 0;

        private void textBoxAnswer_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                switch (QuestionNumber)
                {
                    case 1:
                        if (textBoxAnswer.Text.Trim().Equals("OOP",StringComparison.OrdinalIgnoreCase))
                        {
                            buttonA.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                          
                        }
                        else
                        {
                            buttonA.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();  

                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 2:
                        if (textBoxAnswer.Text.Trim().Equals("Object", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonB.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }
                        else
                        {
                            buttonB.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 3:
                        if (textBoxAnswer.Text.Trim().Equals("void", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonC.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }
                        else
                        {
                            buttonC.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 4:
                        if (textBoxAnswer.Text.Trim().Equals("0", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonD.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }
                        else
                        {
                            buttonD.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 5:
                        if (textBoxAnswer.Text.Trim().Equals("try", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonE.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }
                        else
                        {
                            buttonE.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 6:
                        if (textBoxAnswer.Text.Trim().Equals(": (colon)", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonF.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }
                        else
                        {
                            buttonF.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 7:
                        if (textBoxAnswer.Text.Trim().Equals("interface", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonG.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonG.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 8:
                        if (textBoxAnswer.Text.Trim().Equals("private", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonH.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonH.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 9:
                        if (textBoxAnswer.Text.Trim().Equals("GC", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonI.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {

                            buttonI.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 10:
                        if (textBoxAnswer.Text.Trim().Equals("if", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonJ.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonJ.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 11:
                        if (textBoxAnswer.Text.Trim().Equals("//", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonK.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonK.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;


                    case 12:
                        if (textBoxAnswer.Text.Trim().Equals("const", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonL.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonL.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;


                    case 13:
                        if (textBoxAnswer.Text.Trim().Equals("for", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonM.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();

                        }

                        else
                        {
                            buttonM.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 14:
                        if (textBoxAnswer.Text.Trim().Equals("INSERT", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonN.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonN.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;


                    case 15:
                        if (textBoxAnswer.Text.Trim().Equals("UPDATE", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonO.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonO.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;


                    case 16:
                        if (textBoxAnswer.Text.Trim().Equals("DELETE", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonP.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonP.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;


                    case 17:
                        if (textBoxAnswer.Text.Trim().Equals("SELECT", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonQ.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonQ.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 18:
                        if (textBoxAnswer.Text.Trim().Equals("*****", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonR.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonR.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 19:
                        if (textBoxAnswer.Text.Trim().Equals("CREATE", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonS.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonS.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;


                    case 20:
                        if (textBoxAnswer.Text.Trim().Equals("DROP", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonT.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonT.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;

                    case 21:
                        if (textBoxAnswer.Text.Trim().Equals("ALTER", StringComparison.OrdinalIgnoreCase))
                        {   
                            buttonU.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonU.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;


                    case 22:
                        if (textBoxAnswer.Text.Trim().Equals("RENAME", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonV.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonV.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;


                    case 23:
                        if (textBoxAnswer.Text.Trim().Equals("WHERE", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonW.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonW.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;


                    case 24:
                        if (textBoxAnswer.Text.Trim().Equals("GROUP", StringComparison.OrdinalIgnoreCase))
                        {   
                            buttonX.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonX.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;


                    case 25:
                        if (textBoxAnswer.Text.Trim().Equals("ORDER", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonY.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonY.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;


                    case 26:
                        if (textBoxAnswer.Text.Trim().Equals("JOIN", StringComparison.OrdinalIgnoreCase))
                        {
                            buttonZ.BackColor = Color.ForestGreen;
                            CorrectAnswers++;
                            labelRight.Text = CorrectAnswers.ToString();
                        }

                        else
                        {
                            buttonZ.BackColor = Color.Red;
                            WrongAnswers++;
                            labelWrong.Text = WrongAnswers.ToString();
                        }
                        linkLabelNext_LinkClicked(null, null);
                        break;
                }
            }
        }

        private void linkLabelNext_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            QuestionNumber++;
            this.Text = "Question " + QuestionNumber.ToString();
            if (QuestionNumber > 1)
            {
                linkLabelPrevious.Visible = true;
            }
            else
            {
                linkLabelPrevious.Visible = false;
            }

            if (QuestionNumber == 1)
            {
                richTextBoxQuestion.Text = "What does Object Oriented Programming stand for?";
                buttonA.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 2)
            {
                richTextBoxQuestion.Text = "Instance of a class?";
                buttonB.BackColor = Color.Yellow;
            }


            if (QuestionNumber == 3)
            {
                richTextBoxQuestion.Text = "Return type for no value?";
                buttonC.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 4)
            {
                richTextBoxQuestion.Text = "First index of arrays?";
                buttonD.BackColor = Color.Yellow;
            }


            if (QuestionNumber == 5)
            {
                richTextBoxQuestion.Text = "Block for error handling?";
                buttonE.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 6)
            {
                richTextBoxQuestion.Text = "Keyword for inheritance?";
                buttonF.BackColor = Color.Yellow;
            }


            if (QuestionNumber == 7)
            {
                richTextBoxQuestion.Text = "Keyword for interface definition?";
                buttonG.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 8)
            {
                richTextBoxQuestion.Text = "Most restricted access modifier?";
                buttonH.BackColor = Color.Yellow;
            }


            if (QuestionNumber == 9)
            {
                richTextBoxQuestion.Text = "Automatic memory cleaner?";
                buttonI.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 10)
            {
                richTextBoxQuestion.Text = "Conditional keyword?";
                buttonJ.BackColor = Color.Yellow;
            }


            if (QuestionNumber == 11)
            {
                richTextBoxQuestion.Text = "Symbol for single-line comment?";
                buttonK.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 12)
            {
                richTextBoxQuestion.Text = "Keyword for constants ? ";
                buttonL.BackColor = Color.Yellow;
            }


            if (QuestionNumber == 13)
            {
                richTextBoxQuestion.Text = "Loop keyword?";
                buttonM.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 14)
            {
                richTextBoxQuestion.Text = "Command to insert data";
                buttonN.BackColor = Color.Yellow;
            }


            if (QuestionNumber == 15)
            {
                richTextBoxQuestion.Text = "Command to update data?";
                buttonO.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 16)
            {
                richTextBoxQuestion.Text = "Command to delete data?";
                buttonP.BackColor = Color.Yellow;
            }


            if (QuestionNumber == 17)
            {
                richTextBoxQuestion.Text = "Command to select data?";
                buttonQ.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 18)
            {
                richTextBoxQuestion.Text = "Symbol to select all columns?";
                buttonR.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 19)
            {
                richTextBoxQuestion.Text = "Command to create a table?";
                buttonS.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 20)
            {
                richTextBoxQuestion.Text = "Command to drop a table?";
                buttonT.BackColor = Color.Yellow;
            }


            if (QuestionNumber == 21)
            {
                richTextBoxQuestion.Text = "Command to change a table structure?";
                buttonU.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 22)
            {
                richTextBoxQuestion.Text = "Command to rename a table ? ";
                buttonV.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 23)
            {
                richTextBoxQuestion.Text = "Clause to filter rows?";
                buttonW.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 24)
            {
                richTextBoxQuestion.Text = "Clause to group rows";
                buttonX.BackColor = Color.Yellow;

            }

            if (QuestionNumber == 25)
            {
                richTextBoxQuestion.Text = "Clause to sort rows?";
                buttonY.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 26)
            {
                richTextBoxQuestion.Text = "Clause to join tables?";
                buttonZ.BackColor = Color.Yellow;
            }

            if (QuestionNumber == 27)
            {
                MessageBox.Show("Quiz completed!\nCorrect Answers: " + CorrectAnswers + "\nWrong Answers: " + WrongAnswers, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void linkLabelStart_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            linkLabelStart.Visible = false;
            linkLabelNext.Visible = true;

            MessageBox.Show("Welcome to Passapass! " +
                "This is a simple quiz game where you will answer questions. " +
                "You can choose to answer them in any order, but you must answer all questions to finish the game. " +
                "Good luck!");

            linkLabelNext_LinkClicked(sender, e);
        }
    }
}
