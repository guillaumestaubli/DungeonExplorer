using GameEditor.Helper;
using SFML.System;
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

namespace GameEditor.Windows.WorldEditor.Toolbar.Level
{
    /// <summary>
    /// Logique d'interaction pour EditLevelToolbar.xaml
    /// </summary>
    public partial class EditLevelToolbar : UserControl
    {
        private GameLib.World.Level _level;

        public EditLevelToolbar(GameLib.World.Level level)
        {
            _level = level;

            InitializeComponent();

            LoadLevel(level);
        }

        private void LoadLevel(GameLib.World.Level level)
        {
            _level = level;

            this.TxtBox_ID.Text = level.ID.ToString();
            this.TxtBox_Index.Text = level.Index.ToString();
            this.TxtBox_Name.Text = level.Name;
            this.TxtBox_GridSize.Text = $"{level.GridSize.X};{level.GridSize.Y}";
            this.TxtBox_TileRenderSize.Text = $"{level.TileRenderSize.X};{level.TileRenderSize.Y}";
            this.TxtBox_PlayerSpawnTile.Text = $"{level.PlayerSpawnTile.X};{level.PlayerSpawnTile.Y}";
            this.TxtBox_TilesCount.Text = $"{level.GridSize.X * level.GridSize.Y}";
            this.TxtBox_PropsCount.Text = level.Props.Count.ToString();
        }

        private void Btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            LoadLevel(_level);
        }

        private void Btn_Validate_Click(object sender, RoutedEventArgs e)
        {
            Vector2i playerSpawnTile = new(0, 0);

            if (!ParsingHelper.TryParse(this.TxtBox_PlayerSpawnTile.Text, out playerSpawnTile))
            {
                _ = MessageBox.Show("Player Spawn Tile - Input incorrect. Format : 0;0", "DungeonExplorer - GameEditor - EditLevel", MessageBoxButton.OK);
                return;
            }

            bool success = GameLib.World.World.SetPlayerSpawnTile(playerSpawnTile);

            if (!success)
                _ = MessageBox.Show("An error occured when changing the player spawn tile");
        }
    }
}
