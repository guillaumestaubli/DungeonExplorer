using GameEditor.Helper;
using GameEditor.Windows.Dialog;
using GameLib.Ressources;
using GameLib.Ressources.Textures;
using GameLib.World;
using GameLib.World.Props;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace GameEditor.Windows.Props
{
    /// <summary>
    /// Logique d'interaction pour WindowPropsList.xaml
    /// </summary>
    public partial class WindowPropsList : Window
    {
        public WindowPropsList()
        {
            InitializeComponent();

            ClearProps();
            LoadProps();
        }

        private void ClearProps()
        {
            this.StackPanel_List.Children.Clear();
        }

        private void LoadProps()
        {
            List<Prop> props = World.CurrentLevel.Props.OrderBy(x => x.GridIndex.X).ThenBy(x => x.GridIndex.Y).ToList();

            Grid grid = new();
            WpfHelper.AddRows(ref grid, 1);
            WpfHelper.AddColumns(ref grid, 7, GridUnitType.Star, 1);

            // HEADER
            grid.Children.Add(WpfHelper.CreateLabel("Id", 0, 0));
            grid.Children.Add(WpfHelper.CreateLabel("Grid Index", 0, 1));
            grid.Children.Add(WpfHelper.CreateLabel("Render Position", 0, 2));
            grid.Children.Add(WpfHelper.CreateLabel("Render Size", 0, 3));
            grid.Children.Add(WpfHelper.CreateLabel("Texture Name", 0, 4));
            grid.Children.Add(WpfHelper.CreateLabel("Texture View", 0, 5));
            grid.Children.Add(WpfHelper.CreateLabel("Delete", 0, 6));

            int row = 0;

            // COL 0 - ID
            // COL 1 - GRID INDEX
            // COL 2 - RENDER POSITION
            // COL 3 - RENDER SIZE
            // COL 4 - TEXTURE NAME
            // COL 5 - TEXTURE VIEW
            // COL 6 - /!\ DELETE /!\
            foreach (Prop prop in props)
            {
                WpfHelper.AddRows(ref grid, 1);
                ++row;

                grid.Children.Add(WpfHelper.CreateLabel(prop.Id.ToString(), row, 0));
                grid.Children.Add(WpfHelper.CreateLabel($"{prop.GridIndex.X};{prop.GridIndex.Y}", row, 1));
                grid.Children.Add(WpfHelper.CreateLabel($"{prop.RenderPosition.X};{prop.RenderPosition.Y}", row, 2));
                grid.Children.Add(WpfHelper.CreateLabel($"{prop.RenderSize.X};{prop.RenderSize.Y}", row, 3));
                grid.Children.Add(WpfHelper.CreateLabel(prop.Texture.Name, row, 4));

                Button btn_tex = WpfHelper.CreateButton("View", row, 5, true);
                btn_tex.Tag = prop.Texture.Name;
                btn_tex.Click += Btn_ViewTexture_Clicked;

                grid.Children.Add(btn_tex);

                Button btn_del = WpfHelper.CreateButton("Delete", row, 6, true);
                btn_del.Tag = prop.Id.ToString();
                btn_del.Background = Brushes.Red;
                btn_del.Click += Btn_DeleteProp_Clicked;

                grid.Children.Add(btn_del);
            }

            this.StackPanel_List.Children.Add(grid);
        }

        private void Btn_ViewTexture_Clicked(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            Button btn = (Button)sender;

            string? texName = btn.Tag.ToString();

            if (texName == null)
                return;

            PropTexture texture = RessourcesManager.GetPropTexture(texName);

            DialogWindowImage dialog = new("DungeonExplorer - WorldEditor - PropsList", $"Texture name : {texture.Name}", texture.Path);
            _ = dialog.ShowDialog();
        }

        private void Btn_DeleteProp_Clicked(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            Button btn = (Button)sender;

            string? strId = btn.Tag.ToString();

            if (strId == null)
                return;

            Guid id = new(strId);

            Prop? prop = World.CurrentLevel.Props.FirstOrDefault(x => x.Id == id);

            if (prop == null)
                return;

            string caption = "DungeonExplorer - WorldEditor - PropsList";
            string message = $"Are you really sure you want to delete this prop (id : {prop.Id})";

            MessageBoxResult result = System.Windows.MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                World.DeleteProp(prop);
                
                ClearProps();
                LoadProps();
            }
        }
    }
}
