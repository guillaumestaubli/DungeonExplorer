using GameEditor.Helper;
using GameLib.World.Props;
using GameLib.World.Tiles;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GameEditor.Windows.WorldEditor.Toolbar.Prop
{
    /// <summary>
    /// Logique d'interaction pour ViewPropToolbar.xaml
    /// </summary>
    public partial class ViewPropToolbar : UserControl
    {
        GameLib.World.Props.Prop? _currentProp = null;

        public ViewPropToolbar()
        {
            _currentProp = null;

            InitializeComponent();
        }

        public void LoadProp(GameLib.World.Props.Prop prop)
        {
            _currentProp = prop;

            this.TxtBox_ID.Text = prop.Id.ToString();
            this.TxtBox_GridIndex.Text = $"[{prop.GridIndex.X};{prop.GridIndex.Y}]";
            this.TxtBox_RenderPosition.Text = $"[{prop.GlobalBounds.Position.X};{prop.GlobalBounds.Position.Y}]";
            this.TxtBox_RenderSize.Text = $"[{prop.GlobalBounds.Size.X};{prop.GlobalBounds.Size.Y}]";
            this.TxtBox_TextureName.Text = prop.Texture.Name;

            BitmapImage bitmapImage = new();

            bitmapImage.BeginInit();
            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            bitmapImage.UriSource = new Uri(prop.Texture.Path);
            bitmapImage.EndInit();

            this.Img_Texture.Source = bitmapImage;

            this.Btn_Delete.IsEnabled = true;
        }

        public void ClearCurrentProp()
        {
            _currentProp = null;

            this.TxtBox_ID.Text = string.Empty;
            this.TxtBox_GridIndex.Text = string.Empty;
            this.TxtBox_RenderPosition.Text = string.Empty;
            this.TxtBox_RenderSize.Text = string.Empty;
            this.TxtBox_TextureName.Text = string.Empty;
            this.Img_Texture.Source = null;
            this.Btn_Delete.IsEnabled = false;
        }

        private void Btn_Delete_Click(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            if (_currentProp == null)
                return;

            string message = $"Are you sure you want to delete this prop ?";
            string caption = $"DungeonExplorer - WorldEditor - ViewProp";

            MessageBoxResult result = MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                GameLib.World.World.DeleteProp(_currentProp);

                ClearCurrentProp();
            }
        }
    }
}
