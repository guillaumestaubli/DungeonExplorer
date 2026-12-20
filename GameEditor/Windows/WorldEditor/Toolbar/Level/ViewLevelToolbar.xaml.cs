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

using GameEditor.Helper;
using GameEditor.Windows.NpcEntity;
using GameEditor.Windows.Props;

namespace GameEditor.Windows.WorldEditor.Toolbar.Level
{
    /// <summary>
    /// Logique d'interaction pour ViewLevelToolbar.xaml
    /// </summary>
    public partial class ViewLevelToolbar : UserControl
    {
        public ViewLevelToolbar()
        {
            InitializeComponent();

            LoadDetails(GameLib.World.World.CurrentLevel);
        }

        private void LoadDetails(GameLib.World.Level level)
        {
            this.StackPanel_Details.Children.Clear();

            Grid grid = new();

            WpfHelper.AddColumns(ref grid, 1, GridUnitType.Star, 1);
            WpfHelper.AddColumns(ref grid, 1, GridUnitType.Star, 2);
            WpfHelper.AddRows(ref grid, 9);

            // ROW 0 - ID
            grid.Children.Add(WpfHelper.CreateLabel("Id : ", 0, 0));

            TextBox txt_id = WpfHelper.CreateTextBox(0, 1, true);
            txt_id.IsEnabled = false;
            txt_id.Text = level.ID.ToString();

            grid.Children.Add(txt_id);

            // ROW 1 - NAME
            grid.Children.Add(WpfHelper.CreateLabel("Name : ", 1, 0));

            TextBox txt_name = WpfHelper.CreateTextBox(1, 1, true);
            txt_name.IsEnabled = false;
            txt_name.Text = level.Name;

            grid.Children.Add(txt_name);

            // ROW 2 - INDEX
            grid.Children.Add(WpfHelper.CreateLabel("Index : ", 2, 0));

            TextBox txt_index = WpfHelper.CreateTextBox(2, 1, true);
            txt_index.IsEnabled = false;
            txt_index.Text = level.Index.ToString();

            grid.Children.Add(txt_index);

            // ROW 3 - GRID SIZE
            grid.Children.Add(WpfHelper.CreateLabel("Grid Size : ", 3, 0));

            TextBox txt_gridSize = WpfHelper.CreateTextBox(3, 1, true);
            txt_gridSize.IsEnabled = false;
            txt_gridSize.Text = $"{level.GridSize.X};{level.GridSize.Y}";

            grid.Children.Add(txt_gridSize);

            // ROW 4 - TILE RENDER SIZE
            grid.Children.Add(WpfHelper.CreateLabel("Tile Render Size [px] : ", 4, 0));

            TextBox txt_tileSize = WpfHelper.CreateTextBox(4, 1, true);
            txt_tileSize.IsEnabled = false;
            txt_tileSize.Text = $"{level.TileRenderSize.X};{level.TileRenderSize.Y}";

            grid.Children.Add(txt_tileSize);

            // ROW 5 - PLAYER SPAWN TILE INDEX
            grid.Children.Add(WpfHelper.CreateLabel("Player Spawn Tile Index : ", 5, 0));

            TextBox txt_spawn = WpfHelper.CreateTextBox(5, 1, true);
            txt_spawn.IsEnabled = false;
            txt_spawn.Text = $"{level.PlayerSpawnTile.X};{level.PlayerSpawnTile.Y}";

            grid.Children.Add(txt_spawn);

            // ROW 6 - TILES COUNT
            grid.Children.Add(WpfHelper.CreateLabel("Tiles Count : ", 6, 0));

            TextBox txt_tiles = WpfHelper.CreateTextBox(6, 1, true);
            txt_tiles.IsEnabled = false;
            txt_tiles.Text = $"{level.GridSize.X * level.GridSize.Y}";

            grid.Children.Add(txt_tiles);

            // ROW 7 - PROPS COUNT
            grid.Children.Add(WpfHelper.CreateLabel("Props Count : ", 7, 0));

            Grid grid_props = new();

            Grid.SetRow(grid_props, 7);
            Grid.SetColumn(grid_props, 1);
            WpfHelper.AddRows(ref grid_props, 1);
            WpfHelper.AddColumns(ref grid_props, 1, GridUnitType.Star, 1);
            WpfHelper.AddColumns(ref grid_props, 1);

            TextBox txt_props = WpfHelper.CreateTextBox(0, 0, true);
            txt_props.IsEnabled = false;
            txt_props.Text = level.Props.Count.ToString();

            grid_props.Children.Add(txt_props);

            Button btn_props = WpfHelper.CreateButton("List", 0, 1, true);
            btn_props.Click += Btn_PropsList_Clicked;

            grid_props.Children.Add(btn_props);

            grid.Children.Add(grid_props);

            // ROW 8 - NPC ENTITIES COUNT
            grid.Children.Add(WpfHelper.CreateLabel("NPC Entities Count : ", 8, 0));

            Grid grid_npcs = new();
            Grid.SetRow(grid_npcs, 8);
            Grid.SetColumn(grid_npcs, 1);
            WpfHelper.AddRows(ref grid_npcs, 1);
            WpfHelper.AddColumns(ref grid_npcs, 1, GridUnitType.Star, 1);
            WpfHelper.AddColumns(ref grid_npcs, 1);

            TextBox txt_npcs = WpfHelper.CreateTextBox(0, 0, true);
            txt_npcs.IsEnabled = false;
            txt_npcs.Text = level.NpcEntities.Count.ToString();

            grid_npcs.Children.Add(txt_npcs);

            Button btn_npcs = WpfHelper.CreateButton("List", 0, 1, true);
            btn_npcs.Click += Btn_NpcsList_Clicked;

            grid_npcs.Children.Add(btn_npcs);

            grid.Children.Add(grid_npcs);

            this.StackPanel_Details.Children.Add(grid);
        }

        private void Btn_PropsList_Clicked(object sender, RoutedEventArgs e)
        {
            WindowPropsList window = new();
            window.Show();
        }

        private void Btn_NpcsList_Clicked(object sender, RoutedEventArgs e)
        {
            WindowNpcEntitiesList window = new();
            window.Show();
        }
    }
}
