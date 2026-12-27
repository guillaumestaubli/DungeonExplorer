using GameEditor.Helper;
using GameLib.Entities;
using GameLib.World;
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

namespace GameEditor.Windows.NpcEntity
{
    /// <summary>
    /// Logique d'interaction pour WindowNpcEntitiesList.xaml
    /// </summary>
    public partial class WindowNpcEntitiesList : Window
    {
        public WindowNpcEntitiesList()
        {
            InitializeComponent();

            ClearList();
            LoadList();
        }

        private void ClearList()
        {
            this.StackPanel_List.Children.Clear();
        }

        private void LoadList()
        {
            List<GameLib.Entities.NpcEntity> entities = World.CurrentLevel.NpcEntities.OrderBy(x => x.RenderPosition.X).ThenBy(x => x.RenderPosition.Y).ToList();

            Grid grid = new();
            WpfHelper.AddRows(ref grid, 1);
            WpfHelper.AddColumns(ref grid, 5, GridUnitType.Star);

            // HEADER
            grid.Children.Add(WpfHelper.CreateLabel("Id", 0, 0));
            grid.Children.Add(WpfHelper.CreateLabel("Type", 0, 1));
            grid.Children.Add(WpfHelper.CreateLabel("Render Position", 0, 2));
            grid.Children.Add(WpfHelper.CreateLabel("Render Size", 0, 3));
            grid.Children.Add(WpfHelper.CreateLabel("Delete", 0, 4));

            int row = 0;

            foreach (GameLib.Entities.NpcEntity entity in entities)
            {
                WpfHelper.AddRows(ref grid, 1);
                ++row;

                grid.Children.Add(WpfHelper.CreateLabel(entity.ID.ToString(), row, 0));
                grid.Children.Add(WpfHelper.CreateLabel(entity.Type.ToString(), row, 1));
                grid.Children.Add(WpfHelper.CreateLabel($"{entity.RenderPosition.X};{entity.RenderPosition.Y}", row, 2));
                grid.Children.Add(WpfHelper.CreateLabel($"{entity.RenderSize.X};{entity.RenderSize.Y}", row, 3));

                Button btnDelete = WpfHelper.CreateButton("Delete", row, 4, true);
                btnDelete.IsEnabled = true;
                btnDelete.Background = Brushes.Red;
                btnDelete.Click += Btn_Delete_Clicked;
                btnDelete.Tag = entity.ID.ToString();

                grid.Children.Add(btnDelete);
            }

            this.StackPanel_List.Children.Add(grid);
        }

        private void Btn_Delete_Clicked(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            Button btn = (Button)sender;

            string strId = btn.Tag.ToString() ?? "";

            GameLib.Entities.NpcEntity? npc = World.GetNpcEntity(strId);

            if (npc == null)
                return;

            string message = "Are you really sure you want to delete this NPC ?";
            string caption = "DungeonExplorer - GameEditor - NPC List";

            MessageBoxResult result = MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                World.DeleteNpcEntity(npc);

                ClearList();
                LoadList();
            }
        }
    }
}
