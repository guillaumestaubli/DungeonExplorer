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

using GameLib;
using GameLib.World;
using GameLib.Entities;
using GameLib.Ressources.Textures;
using GameLib.Ressources;
using System.Linq;
using GameEditor.Helper;
using System.Diagnostics;
using GameEditor.Windows.Dialog;
using Newtonsoft.Json;

namespace GameEditor.Windows.Player
{
    /// <summary>
    /// Logique d'interaction pour WindowBindPlayerTextureToAction.xaml
    /// </summary>
    public partial class WindowBindPlayerTextureToAction : Window
    {
        private bool _loaded = false;

        private const string TEX_NONE = "NONE";

        private Dictionary<GameLib.Entities.Action, string> _textureNameByActions = [];
        private Dictionary<GameLib.Entities.Action, Button> _buttonByAction = [];
        private Dictionary<GameLib.Entities.Action, ComboBox> _comboBoxByAction = [];

        public WindowBindPlayerTextureToAction()
        {
            InitializeComponent();

            this.Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DisplayTextureByActionList();

            _loaded = true;
        }

        private void DisplayTextureByActionList()
        {
            PlayerTexture[] playerTextures = RessourcesManager.PlayerTextures.ToArray();

            this.StackPanel_List.Children.Clear();

            Grid grid = new();

            WpfHelper.AddRows(ref grid, 1);

            WpfHelper.AddColumns(ref grid, 1);
            WpfHelper.AddColumns(ref grid, 2, GridUnitType.Star, 1);

            grid.Children.Add(WpfHelper.CreateLabel("Action", 0, 0));
            grid.Children.Add(WpfHelper.CreateLabel("Texture", 0, 1));
            grid.Children.Add(WpfHelper.CreateLabel("Preview", 0, 2));

            int row = 0;

            foreach (KeyValuePair<GameLib.Entities.Action, PlayerTexture> keyVal in World.Player.Textures)
            {
                ++row;
                _textureNameByActions.Add(keyVal.Key, TEX_NONE);
                WpfHelper.AddRows(ref grid, 1);

                Label lblAction = WpfHelper.CreateLabel(keyVal.Key.ToString(), row, 0);
                grid.Children.Add(lblAction);

                ComboBox comboBox = WpfHelper.CreateComboBox(row, 1, true);
                comboBox.Tag = (int)keyVal.Key;
                comboBox.SelectionChanged += ComboBoxTexture_SelectionChanged;

                PlayerTexture[] textures = playerTextures.Where(x => x.Action == keyVal.Key).ToArray();

                // default item when no texture is selected for the action
                ComboBoxItem itemNone = new()
                {
                    Content = TEX_NONE,
                    Tag = TEX_NONE
                };

                comboBox.Items.Add(itemNone);

                bool itemSelected = false;

                // create an item for each texture for the corresponding action
                for (int i = 0; i < textures.Length; ++i)
                {
                    ComboBoxItem item = new()
                    {
                        Content = textures[i].Name,
                        Tag = textures[i].Name,
                        IsSelected = keyVal.Value.Name == textures[i].Name
                    };

                    if (keyVal.Value.Name == textures[i].Name)
                    {
                        item.IsSelected = true;
                        itemSelected = true;
                        _textureNameByActions[keyVal.Key] = textures[i].Name;
                    }

                    comboBox.Items.Add(item);
                }

                // select the NONE element is no texture was selected for the current action
                if (itemSelected == false)
                {
                    comboBox.SelectedIndex = 0;
                }

                _comboBoxByAction.Add(keyVal.Key, comboBox);
                grid.Children.Add(comboBox);

                Button btnPreview = WpfHelper.CreateButton("Preview", row, 2, true);
                btnPreview.Tag = (int)keyVal.Key;
                btnPreview.IsEnabled = _textureNameByActions[keyVal.Key] != TEX_NONE;
                btnPreview.Click += BtnPreview_Click;

                _buttonByAction.Add(keyVal.Key, btnPreview);
                grid.Children.Add(btnPreview);
            }

            this.StackPanel_List.Children.Add(grid);
        }

        private void ComboBoxTexture_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_loaded)
                return;

            if (sender == null || sender is not ComboBox)
                return;

            ComboBox comboBox = (ComboBox)sender;

            GameLib.Entities.Action action = (GameLib.Entities.Action)comboBox.Tag;

            ComboBoxItem itemSelected = (ComboBoxItem)comboBox.SelectedItem;

            string texName = itemSelected.Tag.ToString() ?? TEX_NONE;

            _textureNameByActions[action] = texName;

            _buttonByAction[action].IsEnabled = texName != TEX_NONE;
        }

        private void BtnPreview_Click(object sender, RoutedEventArgs e)
        {
            if (!_loaded)
                return;

            if (sender == null || sender is not Button)
                return;

            Button btn = (Button)sender;

            GameLib.Entities.Action action = (GameLib.Entities.Action)btn.Tag;

            string texName = _textureNameByActions[action];

            PlayerTexture playerTex = RessourcesManager.GetPlayerTexture(texName);

            DialogWindowImage dialog = new($"DungeonExplorer - GameEditor - Preview Texture", $"Preview : {playerTex.Name}", playerTex.Path);

            _ = dialog.ShowDialog();
        }

        private void Btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Btn_Apply_Click(object sender, RoutedEventArgs e)
        {
            foreach (KeyValuePair<GameLib.Entities.Action, string> item in _textureNameByActions)
            {
                PlayerTexture texture;

                if (item.Value == TEX_NONE)
                    texture = RessourcesManager.PlayerTextureNotFound;
                else
                    texture = RessourcesManager.GetPlayerTexture(item.Value);

                World.SetPlayerTextureForAction(item.Key, texture);
            }

            this.Close();
        }
    }
}
