using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Kurs
{
    public partial class Form1 : Form
    {
        [DllImport("Sobel.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double sobel_edge_detection_posled(IntPtr input, IntPtr output, int width, int height, int threshold);

        [DllImport("Sobel.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double sobel_edge_detection_openmp(IntPtr input, IntPtr output, int width, int height, int threshold);

        [DllImport("Sobel.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double sobel_edge_detection_cuda(IntPtr input, IntPtr output, int width, int height, int threshold);

        [DllImport("Sobel.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double roberts_edge_detection_posled(IntPtr input, IntPtr output, int width, int height, int threshold);

        [DllImport("Sobel.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double roberts_edge_detection_openmp(IntPtr input, IntPtr output, int width, int height, int threshold);

        [DllImport("Sobel.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double roberts_edge_detection_cuda(IntPtr input, IntPtr output, int width, int height, int threshold);

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(numericUpDownPorog, "Допустимые значения [0; 255]");
            comboBox1.SelectedIndex = 0;
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            validateNumericUpDownPorog();

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files (*.bmp;*.jpg;*.jpeg;*.png)|*.bmp;*.jpg;*.jpeg;*.png";
                openFileDialog.Title = "Загрузить изображение";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Bitmap originalBitmap = new Bitmap(openFileDialog.FileName))
                        {
                            pictureBoxOrig.Image = new Bitmap(originalBitmap);
                            pictureBoxOrig.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка загрузки изображeния: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (pictureBoxPosled.Image == null)
            {
                MessageBox.Show("Изображения не существует", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Сохранить изображение";
                saveDialog.Filter = "Images (*.bmp, *.jpg, *.jpeg) | *.jpg;*.bmp;*.jpeg";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Bitmap bitmap = new Bitmap(pictureBoxPosled.Image))
                        {
                            bitmap.Save(saveDialog.FileName);
                        }

                        MessageBox.Show("Изображение сохранено", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void calculateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            validateNumericUpDownPorog();

            if (pictureBoxOrig.Image == null)
            {
                MessageBox.Show("Сначала загрузите картинку", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Bitmap originalBitmap = new Bitmap(pictureBoxOrig.Image);
                double sequentialTime, openmpTime, cudaTime;
                
                int threshold = (int)numericUpDownPorog.Value; 

                Bitmap sequentialBitmap = ProcessImagePosled(originalBitmap, out sequentialTime, (int)numericUpDownPorog.Value, comboBox1.SelectedItem.ToString());
                pictureBoxPosled.Image = sequentialBitmap;
                labelPosled.Text = $"{sequentialTime:F4} секунд";

                Bitmap openmpBitmap = ProcessImageOpenMP(originalBitmap, out openmpTime, (int)numericUpDownPorog.Value, comboBox1.SelectedItem.ToString());
                pictureBoxOpenMP.Image = openmpBitmap;
                labelOpenMP.Text = $"{openmpTime:F4} секунд";

                Bitmap cudaBitmap = ProcessImageCUDA(originalBitmap, out cudaTime, (int)numericUpDownPorog.Value, comboBox1.SelectedItem.ToString());
                pictureBoxCuda.Image = cudaBitmap;
                labelCuda.Text = $"{cudaTime:F4} секунд";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }


        private Bitmap ProcessImagePosled(Bitmap originalBitmap, out double elapsedTime, int threshold, string method)
        {
            int width = originalBitmap.Width;
            int height = originalBitmap.Height;
            Bitmap processedBitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);

            BitmapData inputData = originalBitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, originalBitmap.PixelFormat);
            BitmapData outputData = processedBitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, processedBitmap.PixelFormat);

            unsafe
            {
                if (method == "Собеля")
                {
                    elapsedTime = sobel_edge_detection_posled((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
                else
                {
                    elapsedTime = roberts_edge_detection_posled((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
            }

            originalBitmap.UnlockBits(inputData);
            processedBitmap.UnlockBits(outputData);

            return processedBitmap;
        }
        private Bitmap ProcessImageOpenMP(Bitmap originalBitmap, out double elapsedTime, int threshold, string method)
        {
            int width = originalBitmap.Width;
            int height = originalBitmap.Height;
            Bitmap processedBitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);

            BitmapData inputData = originalBitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, originalBitmap.PixelFormat);
            BitmapData outputData = processedBitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, processedBitmap.PixelFormat);

            unsafe
            {
                if (method == "Собеля")
                {
                    elapsedTime = sobel_edge_detection_openmp((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
                else
                {
                    elapsedTime = roberts_edge_detection_openmp((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
            }

            originalBitmap.UnlockBits(inputData);
            processedBitmap.UnlockBits(outputData);

            return processedBitmap;
        }
        private Bitmap ProcessImageCUDA(Bitmap originalBitmap, out double elapsedTime, int threshold, string method)
        {
            int width = originalBitmap.Width;
            int height = originalBitmap.Height;
            Bitmap processedBitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);

            BitmapData inputData = originalBitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, originalBitmap.PixelFormat);
            BitmapData outputData = processedBitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, processedBitmap.PixelFormat);

            unsafe
            {
                if (method == "Собеля")
                {
                    elapsedTime = sobel_edge_detection_cuda((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
                else
                {
                    elapsedTime = roberts_edge_detection_cuda((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
            }

            originalBitmap.UnlockBits(inputData);
            processedBitmap.UnlockBits(outputData);

            return processedBitmap;
        }

        private void numericUpDownPorog_ValueChanged(object sender, EventArgs e)
        {
            validateNumericUpDownPorog();
        }

        private void numericUpDownPorog_Leave(object sender, EventArgs e)
        {
            validateNumericUpDownPorog();
        }

        private void validateNumericUpDownPorog()
        {
            if (numericUpDownPorog.Value < 0)
            {
                numericUpDownPorog.Value = 0;
            }
            else if (numericUpDownPorog.Value > 255)
            {
                numericUpDownPorog.Value = 255;
            }
        }
    }
}