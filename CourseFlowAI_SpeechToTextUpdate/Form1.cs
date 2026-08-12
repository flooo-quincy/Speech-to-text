using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Speech.Recognition;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CourseFlowAI_SpeechToTextUpdate
{
    public partial class Form1 : Form
    {
        private SpeechRecognitionEngine recognizer;
        public Form1()
        {
            InitializeComponent();

            recognizer = new SpeechRecognitionEngine();
            recognizer.SetInputToDefaultAudioDevice();

            Grammar grammar = new DictationGrammar();
            recognizer.LoadGrammar(grammar);

            recognizer.SpeechRecognized += recognizer_SpeechRecognized;

            btnStop.Enabled = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            richTextBox1.Text += e.Result.Text + "\r\n";
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            recognizer.RecognizeAsync(RecognizeMode.Multiple);
            btnStart.Enabled = false;
            btnStop.Enabled = true;
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            recognizer.RecognizeAsyncStop();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }
    }
}