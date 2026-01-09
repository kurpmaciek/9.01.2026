using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private List<String> files = new List<String>();

        public Form1()
        {
            InitializeComponent();
            label1.Text = $"Ilość plików PDF: {files.Count}";
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            } 
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                string[] draggedFiles = (string[])e.Data.GetData(DataFormats.FileDrop);

                foreach (string file in draggedFiles)
                {
                    if (file.EndsWith(".pdf"))
                    {
                        files.Add(file);
                    }
                }
                MessageBox.Show($"Dodano {draggedFiles.Length} plików PDF");
                label1.Text = $"Ilość plików PDF: {files.Count}";
            } 
            catch (Exception ex)
            {
                MessageBox.Show($"Drag and drop error: {ex.Message}" );
            }
            

            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] inputFiles;

            if (files.Count > 0)
            {
                inputFiles = files.ToArray();
            }
            else
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Pliki PDF (*.pdf)|*.pdf";
                openFileDialog.Multiselect = true;

                if (openFileDialog.ShowDialog() != DialogResult.OK || openFileDialog.FileNames.Length == 0)
                {
                    MessageBox.Show("Program nie może otworzyć pliku");
                    return;
                }

                inputFiles = openFileDialog.FileNames;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Pliki PDF (*.pdf)|*.pdf";
            saveFileDialog.FileName = "output.pdf";
            
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
            {
                MessageBox.Show("Program nie może zapisać pliku");
                return;
            }
            
            try
            {
                PdfDocument output = new PdfDocument();
            
                foreach (string file in inputFiles)
                {
                    if (!File.Exists(file))
                    {
                        continue;
                    }
            
                    PdfDocument input = PdfReader.Open(file, PdfDocumentOpenMode.Import);
            
                    for (int i = 0; i < input.PageCount; i++)
                    {
                        output.AddPage(input.Pages[i]);
                    }
                }
            
                output.Save(saveFileDialog.FileName);
                MessageBox.Show("Plik PDF został zapisany: " + saveFileDialog.FileName);
                files.Clear();
                label1.Text = $"Ilość plików PDF: {files.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd przy łączeniu PDF: " + ex.Message);
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Pliki PDF (*.pdf)|*.pdf";

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            string plikWejsciowy = ofd.FileName;

            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() != DialogResult.OK)
                return;

            string folderDocelowy = fbd.SelectedPath;

            try
            {
                PdfDocument input = PdfReader.Open(plikWejsciowy, PdfDocumentOpenMode.Import);

                for (int i = 0; i < input.PageCount; i++)
                {
                    PdfDocument output = new PdfDocument();
                    output.AddPage(input.Pages[i]);

                    string nazwaPliku = Path.Combine(folderDocelowy, $"page{i + 1}.pdf");
                    output.Save(nazwaPliku);
                }

                MessageBox.Show("Plik PDF został rozdzielony na osobne strony.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Błąd przy rozdzielaniu PDF: " + ex.Message);
            }
        }
    }
}
