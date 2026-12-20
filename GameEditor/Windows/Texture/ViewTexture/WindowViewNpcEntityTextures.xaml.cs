using GameEditor.Helper;
using GameLib.Ressources;
using GameLib.Ressources.Textures;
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

namespace GameEditor.Windows.Texture.ViewTexture
{
    /// <summary>
    /// Logique d'interaction pour WindowViewNpcEntityTextures.xaml
    /// </summary>
    public partial class WindowViewNpcEntityTextures : Window
    {
        public WindowViewNpcEntityTextures()
        {
            InitializeComponent();

            this.Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DisplayTexturesList();
        }

        private void DisplayTexturesList()
        {
            NpcEntityTexture[] textures = RessourcesManager.NpcEntityTextures.ToArray();

            this.StackPanel_List.Children.Clear();

            Grid grid = new();

            WpfHelper.AddRows(ref grid, 1);
            WpfHelper.AddColumns(ref grid, 8);

            grid.Children.Add(WpfHelper.CreateLabel("Name", 0, 0));
            grid.Children.Add(WpfHelper.CreateLabel("Size", 0, 1));
            grid.Children.Add(WpfHelper.CreateLabel("Action", 0, 2));
            grid.Children.Add(WpfHelper.CreateLabel("Tile", 0, 3));
            grid.Children.Add(WpfHelper.CreateLabel("Duration", 0, 4));
            grid.Children.Add(WpfHelper.CreateLabel("Lines", 0, 5));

            int row = 0;

            for (int i = 0; i < textures.Length; ++i)
            {
                NpcEntityTexture texture = textures[i];

                WpfHelper.AddRows(ref grid, 1);

                ++row;

                Label lblName = WpfHelper.CreateLabel(texture.Name, row, 0);
                Label lblTexSize = WpfHelper.CreateLabel($"{texture.Image.Size.X} x {texture.Image.Size.X} px", row, 1);
                Label lblAction = WpfHelper.CreateLabel(texture.Action.ToString(), row, 2);
                Label lblTileSize = WpfHelper.CreateLabel($"{texture.TileSize.X} x {texture.TileSize.Y} px", row, 3);
                Label lblAnim = WpfHelper.CreateLabel($"{texture.AnimationDurationMs} ms", row, 4);
                Label lblLinesCount = WpfHelper.CreateLabel($"{texture.Lines.Length} lines", row, 5);

                grid.Children.Add(lblName);
                grid.Children.Add(lblTexSize);
                grid.Children.Add(lblAction);
                grid.Children.Add(lblTileSize);
                grid.Children.Add(lblAnim);
                grid.Children.Add(lblLinesCount);

                Button btnView = WpfHelper.CreateButton("View", row, 6);
                btnView.Tag = texture.Name;
                btnView.Click += BtnView_Clicked;

                Button btnDelete = WpfHelper.CreateButton("Delete", row, 7);
                btnDelete.Tag = texture.Name;
                btnDelete.Click += BtnDelete_Clicked;

                grid.Children.Add(btnView);
                grid.Children.Add(btnDelete);

                WpfHelper.AddRows(ref grid, 1);
                ++row;

                grid.Children.Add(WpfHelper.CreateLabel("Line", row, 1));
                grid.Children.Add(WpfHelper.CreateLabel("Direction", row, 2));
                grid.Children.Add(WpfHelper.CreateLabel("Textures", row, 3));

                for(int j = 0; j < texture.Lines.Length; ++j)
                {
                    NpcEntityTextureLine line = texture.Lines[j];

                    WpfHelper.AddRows(ref grid, 1);
                    ++row;

                    grid.Children.Add(WpfHelper.CreateLabel(line.LineIndex.ToString(), row, 1));
                    grid.Children.Add(WpfHelper.CreateLabel(line.Direction.ToString(), row, 2));
                    grid.Children.Add(WpfHelper.CreateLabel(line.TexturesCount.ToString(), row, 3));
                }
            }

            this.StackPanel_List.Children.Add(grid);
        }

        private void BtnView_Clicked(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            Button btn = (Button)sender;

            if (btn.Tag == null)
                return;

            NpcEntityTexture texture = RessourcesManager.GetNpcEntityTexture(btn.Tag.ToString() ?? "");

            BitmapImage bitmapImage = new();

            bitmapImage.BeginInit();
            bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
            bitmapImage.UriSource = new Uri(texture.Path);

            if (this.Img_Texture.RenderSize.Width < this.Img_Texture.RenderSize.Height)
                bitmapImage.DecodePixelWidth = (int)this.Img_Texture.RenderSize.Width;
            else
                bitmapImage.DecodePixelHeight = (int)this.Img_Texture.RenderSize.Height;

            bitmapImage.EndInit();

            this.Img_Texture.Source = bitmapImage;
        }

        private void BtnDelete_Clicked(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            Button btn = (Button)sender;

            if (btn.Tag == null)
                return;

            NpcEntityTexture texture = RessourcesManager.GetNpcEntityTexture(btn.Tag.ToString() ?? "");

            if (texture.Name == RessourcesManager.PlayerTextureNotFound.Name)
                return;

            string caption = "DungeonExplorer - WorldEditor - View Npc Entity Textures";
            string message = $"Do you really want to delete \"{texture.Name}\" ?";

            MessageBoxResult result = MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                this.Img_Texture.Source = null;

                bool success = RessourcesManager.DeleteNpcEntityTextureFromProject(texture);

                if (success)
                {
                    message = $"The texture {texture.Name} has been successfully deleted from project";

                    _ = MessageBox.Show(message, caption, MessageBoxButton.OK);
                }
                else
                {
                    message = $"An error occured when trying to delete {texture.Name} from project";

                    _ = MessageBox.Show(message, caption, MessageBoxButton.OK);
                }

                DisplayTexturesList();
            }
        }
    }
}
