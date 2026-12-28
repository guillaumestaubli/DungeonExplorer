using GameEditor.Helper;
using GameEditor.Windows.NpcEntity;
using GameLib.Ressources;
using GameLib.Ressources.Textures;
using GameLib.World;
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

namespace GameEditor.Windows.WorldEditor.Toolbar.Entity
{
    /// <summary>
    /// Logique d'interaction pour ViewEntityToolbar.xaml
    /// </summary>
    public partial class ViewEntityToolbar : UserControl
    {
        private GameLib.Entities.NpcEntity? _currentNpc = null;
        private WindowSetNpcPath? _windowSetNpcPath = null;

        public ViewEntityToolbar()
        {
            InitializeComponent();
        }

        public void LoadNpc(GameLib.Entities.NpcEntity npc)
        {
            ClearNpc();

            _currentNpc = npc;

            this.TxtBox_ID.Text = npc.ID.ToString();
            this.TxtBox_Type.Text = npc.Type.ToString();
            this.TxtBox_RenderPosition.Text = $"{npc.RenderPosition.X};{npc.RenderPosition.Y}";
            this.TxtBox_RenderSize.Text = $"{npc.RenderSize.X};{npc.RenderSize.Y}";

            Grid texGrid = new();
            WpfHelper.AddColumns(ref texGrid, 1);
            WpfHelper.AddColumns(ref texGrid, 1, GridUnitType.Star, 1);
            WpfHelper.AddColumns(ref texGrid, 1);

            int row = 0;

            foreach (GameLib.Entities.Action action in Enum.GetValues<GameLib.Entities.Action>())
            {
                WpfHelper.AddRows(ref texGrid, 1);

                texGrid.Children.Add(WpfHelper.CreateLabel(action.ToString() + " :", row, 0));

                NpcEntityTexture tex = RessourcesManager.NpcEntityTextureNotFound;

                if (npc.Textures.ContainsKey(action))
                    tex = npc.Textures[action];

                TextBox txtBox = WpfHelper.CreateTextBox(row, 1, true);
                txtBox.IsEnabled = false;
                txtBox.Text = tex.Name;

                texGrid.Children.Add(txtBox);

                Button btnTexView = WpfHelper.CreateButton("View", row, 2);
                btnTexView.Tag = tex.Name;
                btnTexView.Click += Btn_TextureView_Clicked;

                texGrid.Children.Add(btnTexView);

                ++row;
            }

            this.Btn_SetPath.IsEnabled = true;
            this.Btn_Delete.IsEnabled = true;

            this.StackPanel_Textures.Children.Add(texGrid);
        }

        public void ClearNpc()
        {
            _currentNpc = null;

            this.TxtBox_ID.Text = string.Empty;
            this.TxtBox_Type.Text = string.Empty;
            this.TxtBox_RenderPosition.Text = string.Empty;
            this.TxtBox_RenderSize.Text = string.Empty;
            this.StackPanel_Textures.Children.Clear();
            this.Btn_SetPath.IsEnabled = false;
            this.Btn_Delete.IsEnabled = false;
        }

        private void Btn_TextureView_Clicked(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            Button btn = (Button)sender;

            string texName = btn.Tag.ToString() ?? string.Empty;

            NpcEntityTexture texture = RessourcesManager.GetNpcEntityTexture(texName);

            string caption = "DungeonExplorer - GameEditor - View NPC Entity Texture";
            string message = $"Texture : {texture.Name}";
            string path = texture.Path;

            GameEditor.Windows.Dialog.DialogWindowImage dialog = new(caption, message, path);

            _ = dialog.ShowDialog();
        }

        private void Btn_Delete_Click(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            if (_currentNpc == null)
                return;

            string caption = "DungeonExplorer - GameEditor - Delete NPC";
            string message = "Are you sure you really want to delete this NPC ?";

            MessageBoxResult result = MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                World.DeleteNpcEntity(_currentNpc);

                ClearNpc();
            }
        }

        private void Btn_SetPath_Click(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            if (_currentNpc == null)
                return;

            if(_windowSetNpcPath == null)
            {
                _windowSetNpcPath = new(_currentNpc);
                _windowSetNpcPath.Closed += WindowSetNpcPath_Closed;

                _windowSetNpcPath.Show();
            }

        }

        private void WindowSetNpcPath_Closed(object? sender, EventArgs e)
        {
            _windowSetNpcPath = null;
        }
    }
}
