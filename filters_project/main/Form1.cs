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
        // Соль и перец
        [DllImport("Filter.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double add_salt_and_pepper_noise(IntPtr input, IntPtr output, int width, int height, double noise);

        // Последовательные
        [DllImport("Filter.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double invert_image_posled(IntPtr input, IntPtr output, int width, int height, int threshold);

        [DllImport("Filter.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double brightness_image_posled(IntPtr input, IntPtr output, int width, int height, int threshold); 
        
        [DllImport("Filter.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double median_filter_posled(IntPtr input, IntPtr output, int width, int height, int threshold);

        // OpenMP
        [DllImport("Filter.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double invert_image_openmp(IntPtr input, IntPtr output, int width, int height, int threshold);

        [DllImport("Filter.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double brightness_image_openmp(IntPtr input, IntPtr output, int width, int height, int threshold);

        [DllImport("Filter.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double median_filter_openmp(IntPtr input, IntPtr output, int width, int height, int threshold);


        // CUDA
        [DllImport("Filter.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double invert_image_cuda(IntPtr input, IntPtr output, int width, int height, int threshold);

        [DllImport("Filter.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double brightness_image_cuda(IntPtr input, IntPtr output, int width, int height, int threshold);

        [DllImport("Filter.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern double median_filter_cuda(IntPtr input, IntPtr output, int width, int height, int threshold);

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(numericUpDownPorog, "Допустимые значения [0; 764]");
            comboBox1.SelectedIndex = 0;
        }

        private void uploadButton_Click(object sender, EventArgs e)
        {
            validateNumericUpDownPorog();
            validateNumericUpDownSalt();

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

        private void saveButton_Click(object sender, EventArgs e)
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

        private void calculateButton_Click(object sender, EventArgs e)
        {
            validateNumericUpDownPorog();
            validateNumericUpDownSalt();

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
                if (method == "Инверсия")
                {
                    elapsedTime = invert_image_posled((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
                else if (method == "Яркость")
                {
                    elapsedTime = brightness_image_posled((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
                else
                {
                    threshold = Convert.ToInt32((comboBoxMedian.SelectedItem.ToString()));
                    elapsedTime = median_filter_posled((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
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
                if (method == "Инверсия")
                {
                    elapsedTime = invert_image_openmp((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
                else if (method == "Яркость")
                {
                    elapsedTime = brightness_image_openmp((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
                else
                {
                    threshold = Convert.ToInt32((comboBoxMedian.SelectedItem.ToString()));
                    elapsedTime = median_filter_openmp((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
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
                if (method == "Инверсия")
                {
                    elapsedTime = invert_image_cuda((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
                else if (method == "Яркость")
                {
                    elapsedTime = brightness_image_cuda((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }
                else
                {
                    threshold = Convert.ToInt32((comboBoxMedian.SelectedItem.ToString()));
                    elapsedTime = median_filter_cuda((IntPtr)inputData.Scan0, (IntPtr)outputData.Scan0, width, height, threshold);
                }

            }

            originalBitmap.UnlockBits(inputData);
            processedBitmap.UnlockBits(outputData);

            return processedBitmap;
        }

        private void createNoise_Click(object sender, EventArgs e)
        {
            validateNumericUpDownSalt();

            if (pictureBoxOrig.Image == null)
            {
                MessageBox.Show("Сначала загрузите картинку", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Bitmap originalBitmap = new Bitmap(pictureBoxOrig.Image);

                double noise = (double)(numericUpDownSalt.Value / 100.0m);

                Bitmap noisyBitmap = ProcessSaltAndPaper(originalBitmap, noise);
                pictureBoxOrig.Image = noisyBitmap;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private Bitmap ProcessSaltAndPaper(Bitmap originalBitmap, double noise)
        {
            int width = originalBitmap.Width;
            int height = originalBitmap.Height;
            Bitmap processedBitmap = new Bitmap(width, height, originalBitmap.PixelFormat); 

            BitmapData outputData = processedBitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, processedBitmap.PixelFormat); 
            BitmapData inputData = originalBitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, originalBitmap.PixelFormat);

            try
            {
                add_salt_and_pepper_noise(inputData.Scan0, outputData.Scan0, width, height, noise); 
            }
            finally
            {
                originalBitmap.UnlockBits(inputData);
                processedBitmap.UnlockBits(outputData); 
            }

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
            if (comboBox1.SelectedItem.ToString() == "Инверсия")
            {
                if (numericUpDownPorog.Value < 0)
                {
                    numericUpDownPorog.Value = 0;
                }
                else if (numericUpDownPorog.Value > 764)
                {
                    numericUpDownPorog.Value = 764;
                }
            }
            else if (comboBox1.SelectedItem.ToString() == "Яркость")
            {
                if (numericUpDownPorog.Value < -200)
                {
                    numericUpDownPorog.Value = -200;
                }
                else if (numericUpDownPorog.Value > 200)
                {
                    numericUpDownPorog.Value = 200;
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            numericUpDownPorog.Visible = true;
            label6.Visible = true;

            label5.Visible = false;
            comboBoxMedian.Visible = false;
            label7.Visible = false;
            numericUpDownSalt.Visible = false;
            createNoise.Visible = false;

            if (comboBox1.SelectedItem.ToString() == "Инверсия")
            {
                toolTip1.SetToolTip(numericUpDownPorog, "Допустимые значения [1; 755]");
                numericUpDownPorog.Value = 1;
            }
                
            if (comboBox1.SelectedItem.ToString() == "Яркость")
            {
                toolTip1.SetToolTip(numericUpDownPorog, "Допустимые значения [-200; 200]");
                numericUpDownPorog.Value = 50;
            }

            if (comboBox1.SelectedItem.ToString() == "Медианный")
            {
                numericUpDownPorog.Visible = false;
                label6.Visible = false;

                label5.Visible = true;
                comboBoxMedian.Visible = true;
                comboBoxMedian.SelectedIndex = 0;

                label7.Visible = true;
                numericUpDownSalt.Visible = true;
                createNoise.Visible = true;
                toolTip1.SetToolTip(numericUpDownSalt, "Допустимые значения [1; 100]");
            }

            validateNumericUpDownPorog();
        }

        private void numericUpDownSalt_ValueChanged(object sender, EventArgs e)
        {
            validateNumericUpDownSalt();
        }

        private void numericUpDownSalt_Leave(object sender, EventArgs e)
        {
            validateNumericUpDownSalt();
        }

        private void validateNumericUpDownSalt()
        {
            if (numericUpDownSalt.Value < 1)
            {
                numericUpDownSalt.Value = 1;
            }
            else if (numericUpDownSalt.Value > 100)
            {
                numericUpDownSalt.Value = 100;
            }
        }
    }
}