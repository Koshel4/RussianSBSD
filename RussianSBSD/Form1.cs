using System;
using System.IO;
using System.Threading.Tasks;
using System.Media;
using System.Windows.Forms;
using NAudio.Wave;

namespace RussianSBSD
{
    public partial class Form1 : Form
    {
        OpenFileDialog fileDialog = new OpenFileDialog();
        public string ReadingText = "Text";
        public string Quote = "Quote";
        public int State = 0;
        public int returning = 0;
        public int stage = 1;
        public bool stopsound;
        public bool onlyReading = false;
        public bool onlyRetelling = false;
        RecordAudio recordAudio = new RecordAudio();
        private void Returning(Action methodname, int stagenumber)
        {
            stage = stagenumber;
            methodname();
        }
        private async void LabelTimer(int time, int delay, Label textlabel, string text = "", bool inviseffect = false, bool needDispose = false)
        {
            textlabel.Visible = true;
            while (time != 0)
            {
                textlabel.Text = text + time;
                await Task.Delay(delay);
                time--;
            }
            if (needDispose) textlabel.Dispose();
            if (inviseffect) textlabel.Visible = false;
        }
        public async void PlaySound(string soundpath, int aftertimeinseconds = 0, bool needReturn = false, Action returnMethod = null, int stageNumber = 1)
        {
            stopsound = false;
            SoundPlayer sound = new SoundPlayer(@soundpath);
            await Task.Delay(aftertimeinseconds*1000);
            if (!stopsound)
            {
                sound.Play();
                if (needReturn) Returning(returnMethod, stageNumber);
            }
        }
        public Form1()
        {
            InitializeComponent();
            TimeLabel2.Visible = false; TimeLeftLabel.Visible = false; TextLabel.Visible = false; label2.Visible = false; button2.Visible = false; button3.Visible = false;
            fileDialog.InitialDirectory = @Environment.CurrentDirectory + "\\Texts";
            fileDialog.Filter = "Текстовые файлы|*.txt";
            fileDialog.Title = "Выберите файл с текстом и цитатой:";
        }
        private void RichTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (State == 0) ReadingText = richTextBox1.Text;
            else if (State == 1) Quote = richTextBox1.Text;
        }
        private void Button1_Click(object sender, EventArgs e)
        {
            if (stage == 1)
            {
                switch (State)
                {
                    case 0:
                        State = 1;
                        richTextBox1.Clear();
                        label1.Text = "Цитата для Пересказа (не забудьте имя):";
                        button1.Text = "Чтение и Пересказ";
                        button2.Visible = true; button3.Visible = true;
                        filebutton.Visible = false;
                        break;
                    case 1:
                        richTextBox1.Dispose();
                        button1.Visible = false;
                        StartSB();
                        break;
                    case 2:
                        Application.Exit();
                        break;
                }
            }
            else if (stage == 2) { stage = 3; StartSB(); }
            else if (stage == 4) { stage = 5; StartSB(); }
        }
        private void StartSB()
        {
            label1.Text = "";
            if (stage == 1) Reading();
            else if (stage == 3) Retelling();
            else if (stage == 4) Retelling();
            else if (stage == 5) Ending();
        }
        private async void Reading()
        {
            if (stage == 1)
            {
                button2.Visible = false; button3.Visible = false;
                LabelTimer(10, 1000, startinglabel, "(Чтение текста) \n Начало через: ", true);
                await Task.Delay(10000);
                PlaySound("sound.wav");
                TextLabel.Visible = true;
                label1.Text = "Подготовьтесь к чтению текста: ";
                LabelTimer(120, 1000, TimeLeftLabel, "Оставшееся время: ");
                TextLabel.Text = ReadingText;
                PlaySound("sound.wav", 120, true, Reading, 2);
            }
            else if (stage == 2)
            {
                recordAudio.StartRecording("", "reading");
                button1.Visible = true; button1.Text = "Завершить";
                label1.Text = "Прочитайте текст:";
                LabelTimer(120, 1000, TimeLeftLabel, "Оставшееся время: ");
                if (!onlyReading) PlaySound("sound.wav", 120, true, StartSB, 3);
                else
                {
                    stage = 4;
                    PlaySound("sound.wav", 120, true, StartSB, 5);
                }
            }
        }
        private async void Retelling()
        {
            if (stage == 3)
            {
                if (!onlyRetelling) recordAudio.StopRecording();
                button2.Visible = false; button3.Visible = false;
                Quote = char.ToUpper(Quote[0]) + Quote.Remove(0, 1);
                stopsound = true;
                button1.Visible = false;
                TextLabel.Visible = false;
                TimeLeftLabel.Visible = false;
                LabelTimer(10, 1000, startinglabel, "(Пересказ текста) \n Начало через: ", true);
                await Task.Delay(10000);
                PlaySound("sound.wav");
                label1.Text = "Подготовьтесь к пересказу текста: ";
                LabelTimer(120, 1000, TimeLabel2, "Оставшееся время: ");
                TextLabel.Text = ReadingText + "\nЦитата: " + Quote;
                TextLabel.Visible = true;
                PlaySound("sound.wav", 120, true, StartSB, 4);
            }
            else if (stage == 4)
            {
                recordAudio.StartRecording("", "retelling");
                button1.Visible = true;
                label1.Text = "Перескажите текст. Цитата:";
                TextLabel.Text = Quote;
                LabelTimer(120, 1000, TimeLabel2, "Оставшееся время: ");
                PlaySound("sound.wav", 120, true, StartSB, 5);
            }
        }
        private void Ending()
        {
            recordAudio.StopRecording();
            stopsound = true;
            label1.Visible = false; TimeLabel2.Visible = false; TextLabel.Visible = false; TimeLeftLabel.Visible = false;
            label2.Visible = true;
            stage = 1; State = 2;
            button1.Text = "Выход";
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            stage = 1;
            onlyReading = true;
            richTextBox1.Dispose();
            button1.Visible = false;
            StartSB();
        }
        private void Button2_Click(object sender, EventArgs e)
        {
            stage = 3;
            onlyRetelling = true;
            richTextBox1.Dispose();
            button1.Visible = false;
            StartSB();
        }

        private void Filebutton_Click(object sender, EventArgs e)
        {
            fileDialog.ShowDialog();
            string path = fileDialog.FileName;
            string textfromfile = File.ReadAllText(path);
            ReadingText = textfromfile.Substring(textfromfile.IndexOf("$Текст: ") + 8, textfromfile.IndexOf("Цитата") - 11);
            Quote = textfromfile.Substring(textfromfile.IndexOf("$Цитата: ") + 9);
            button2.Visible = true; button3.Visible = true; filebutton.Visible = false;
            richTextBox1.Dispose(); label1.Text = "Текст и цитата выбраны. Выберите режим:";
            button1.Text = "Чтение и Пересказ"; State = 1;
        }
    }
    public class RecordAudio
    {
            WaveIn waveIn;
            WaveFileWriter audiowrite;
            void WaveIn_DataAvailable(object sender, WaveInEventArgs e)
            {
                audiowrite.Write(e.Buffer, 0, e.BytesRecorded);
            }
            void WaveIn_RecordingStopped(object sender, EventArgs e)
            {
                waveIn.Dispose();
                waveIn = null;
                audiowrite.Close();
                audiowrite = null;
            }
            public void StartRecording(string filepath, string filename)
            {
            waveIn = new WaveIn
            {
                DeviceNumber = 0
            };
            waveIn.DataAvailable += WaveIn_DataAvailable;
                waveIn.RecordingStopped += new EventHandler<StoppedEventArgs>(WaveIn_RecordingStopped);
                waveIn.WaveFormat = new WaveFormat(44100, 2);
                audiowrite = new WaveFileWriter(filepath + filename + ".wav", waveIn.WaveFormat);
                waveIn.StartRecording();
            }
            public void StopRecording()
            {
                waveIn.StopRecording();
            }
    }
}