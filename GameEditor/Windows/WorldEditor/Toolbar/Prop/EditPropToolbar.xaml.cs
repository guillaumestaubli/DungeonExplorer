using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using GameLib.World.Props;

namespace GameEditor.Windows.WorldEditor.Toolbar.Prop
{
    /// <summary>
    /// Logique d'interaction pour EditPropToolbar.xaml
    /// </summary>
    public partial class EditPropToolbar : System.Windows.Controls.UserControl
    {
        private GameLib.World.Props.Prop? _prop = null;

        public EditPropToolbar()
        {
            InitializeComponent();

            ClearLoadedProp();
        }

        public void LoadProp(GameLib.World.Props.Prop? prop)
        {
            if (prop == null)
            {
                ClearLoadedProp();
                return;
            }

            _prop = prop;

            this.TxtBox_ID.Text = prop.Id.ToString();
            this.TxtBox_GridIndex.Text = $"[{prop.GridIndex.X};{prop.GridIndex.Y}]";
            this.TxtBox_RenderPosition.Text = $"[{prop.GlobalBounds.Position.X};{prop.GlobalBounds.Position.Y}]";
            this.TxtBox_RenderSize.Text = $"[{prop.GlobalBounds.Size.X};{prop.GlobalBounds.Size.Y}]";

            BitmapImage bitmapImage = new();

            bitmapImage.BeginInit();
            bitmapImage.UriSource = new Uri(prop.Texture.Path);

            if (this.Img_Texture.RenderSize.Width < this.Img_Texture.RenderSize.Height)
                bitmapImage.DecodePixelWidth = (int)this.Img_Texture.RenderSize.Width;
            else
                bitmapImage.DecodePixelHeight = (int)this.Img_Texture.RenderSize.Height;

            bitmapImage.EndInit();

            this.Img_Texture.Source = bitmapImage;

            this.Btn_Delete.IsEnabled = true;
        }

        private void ClearLoadedProp()
        {
            _prop = null;

            this.TxtBox_ID.Text = string.Empty;
            this.TxtBox_GridIndex.Text = string.Empty;
            this.TxtBox_RenderPosition.Text = string.Empty;
            this.TxtBox_RenderSize.Text = string.Empty;
            this.Img_Texture.Source = null;

            this.Btn_Delete.IsEnabled = false;
        }

        private void Btn_Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_prop == null)
                return;

            string caption = "DungeonExplorer - GameEditor - DeleteProp";

            string message = "Are you sure you want to delete this prop ?";

            MessageBoxResult result = System.Windows.MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                GameLib.World.World.DeleteProp(_prop);

                ClearLoadedProp();
            }
        }
    }
}
