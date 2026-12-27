using GameEditor.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace GameEditor.Windows.Dialog
{
    /// <summary>
    /// Logique d'interaction pour DialogWindowImage.xaml
    /// </summary>
    public partial class DialogWindowImage : Window
    {
        public DialogWindowImage(string caption, string message, string imgPath)
        {
            InitializeComponent();

            this.SizeToContent = SizeToContent.WidthAndHeight;

            this.Title = caption;
            this.LblMessage.Content = message;

            try
            {
                BitmapImage bitmapImage = new();

                bitmapImage.BeginInit();

                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapImage.UriSource = new Uri(imgPath);

                bitmapImage.EndInit();

                if (bitmapImage.Width > this.ImgImage.Width || bitmapImage.Height > this.ImgImage.Height)
                {
                    this.ImgImage.Width = bitmapImage.Width;
                    this.ImgImage.Height = bitmapImage.Height;
                }

                this.ImgImage.Source = bitmapImage;
            }
            catch (Exception e)
            {
                Logger.Error("DialogWindowImage.DialogWindowImage", "Failed to load image from source", e);
            }


        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
