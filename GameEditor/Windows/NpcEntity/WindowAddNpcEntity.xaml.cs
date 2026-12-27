using GameEditor.Helper;
using GameEditor.Logging;
using GameLib.Entities;
using GameLib.Ressources;
using GameLib.Ressources.Textures;
using GameLib.World;
using SFML.System;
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
    /// Logique d'interaction pour WindowAddNpcEntity.xaml
    /// </summary>
    public partial class WindowAddNpcEntity : Window
    {
        private Dictionary<GameLib.Entities.Action, ComboBox> _comboBoxTexByAction = [];

        public WindowAddNpcEntity()
        {
            InitializeComponent();

            this.Loaded += Window_Loaded;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Vector2f tileSize = World.CurrentLevel.TileRenderSize;
            string strSize = $"{tileSize.X};{tileSize.Y}";

            this.TxtBox_Id.Text = Guid.NewGuid().ToString();
            this.TxtBox_GridIndex.Text = "0;0";
            this.TxtBox_RenderSize.Text = strSize;

            _comboBoxTexByAction.Add(GameLib.Entities.Action.Idle, this.ComboBox_TexIdle);
            _comboBoxTexByAction.Add(GameLib.Entities.Action.Walk, this.ComboBox_TexWalk);
            _comboBoxTexByAction.Add(GameLib.Entities.Action.Run, this.ComboBox_TexRun);
            _comboBoxTexByAction.Add(GameLib.Entities.Action.Attack, this.ComboBox_TexAttack);
            _comboBoxTexByAction.Add(GameLib.Entities.Action.Walk_Attack, this.ComboBox_TexWalkAttack);
            _comboBoxTexByAction.Add(GameLib.Entities.Action.Run_Attack, this.ComboBox_TexRunAttack);
            _comboBoxTexByAction.Add(GameLib.Entities.Action.Hurt, this.ComboBox_TexHurt);
            _comboBoxTexByAction.Add(GameLib.Entities.Action.Death, this.ComboBox_TexDeath);

            foreach (GameLib.Entities.Action action in Enum.GetValues<GameLib.Entities.Action>())
            {
                if (!_comboBoxTexByAction.ContainsKey(action))
                    continue;

                NpcEntityTexture[] textures = RessourcesManager.NpcEntityTextures.Where(x => x.Action == action).ToArray();

                foreach (NpcEntityTexture texture in textures)
                {
                    ComboBoxItem item = new()
                    {
                        Content = texture.Name,
                        Tag = texture.Name
                    };

                    _comboBoxTexByAction[action].Items.Add(item);
                }
            }
        }

        private void ShowDialog(string message, MessageBoxButton btns = MessageBoxButton.OK, MessageBoxImage icon = MessageBoxImage.None)
        {
            string caption = "DungeonExplorer - GameEditor - Add Npc Entity";

            _ = MessageBox.Show(message, caption, btns, icon);
        }

        private void Btn_Validate_Click(object sender, RoutedEventArgs e)
        {
            Guid id;
            NpcEntityType type;
            Vector2i gridIndex;
            Vector2i renderSize;
            Dictionary<GameLib.Entities.Action, NpcEntityTexture> texturesByActions;

            List<bool> steps = [];

            steps.Add(GetId(out id));
            steps.Add(GetNpcEntityType(out type));
            steps.Add(GetGridIndex(out gridIndex));
            steps.Add(GetRenderSize(out renderSize));
            steps.Add(GetTexturesByActions(out texturesByActions));

            if (steps.Any(x => x == false))
                return;

            GameLib.World.World.AddNpcEntity(id, type, gridIndex, (Vector2f)renderSize, texturesByActions);

            this.Close();
        }

        private bool GetId(out Guid guid)
        {
            string id = this.TxtBox_Id.Text;

            guid = new Guid(id);

            return true;
        }

        private bool GetNpcEntityType(out NpcEntityType type)
        {
            type = NpcEntityType.None;
            ComboBoxItem? item = (ComboBoxItem?)this.ComboBox_Type.SelectedItem;

            if (item == null)
            {
                ShowDialog("You must select a type for the entity");
                return false;
            }

            if (item.Tag == null)
            {
                ShowDialog("The selected type does not contain a wpf tag");
                return false;
            }

            string strTag = item.Tag.ToString() ?? "";

            int intTag = -1;

            if (!int.TryParse(strTag, out intTag))
            {
                ShowDialog("An error occured when parsing the type tag in int");
                return false;
            }

            try
            {
                type = (NpcEntityType)intTag;
            }
            catch (Exception e)
            {
                Logger.Error("WindowAddNpcEntity.GetNpcEntityType", e.Message, e);
                ShowDialog("An error occured when parsing the type in NpcEntityType");
                return false;
            }

            return true;
        }

        private bool GetGridIndex(out Vector2i gridIndex)
        {
            gridIndex = new(0, 0);

            string strIndex = this.TxtBox_GridIndex.Text;

            if (!ParsingHelper.TryParse(strIndex, out gridIndex))
            {
                ShowDialog($"An error occured when parsing grid index to Vector2i. Correct format : 0;0");
                return false;
            }

            return true;
        }

        private bool GetRenderSize(out Vector2i renderSize)
        {
            renderSize = new(0, 0);

            string strSize = this.TxtBox_RenderSize.Text;

            if (!ParsingHelper.TryParse(strSize, out renderSize))
            {
                ShowDialog("An error occured when parsing render size to Vector2f. Correct format : 0;0");
                return false;
            }

            return true;
        }

        private bool GetTexturesByActions(out Dictionary<GameLib.Entities.Action, NpcEntityTexture> texturesByActions)
        {
            texturesByActions = [];

            foreach (KeyValuePair<GameLib.Entities.Action, ComboBox> item in _comboBoxTexByAction)
            {
                GameLib.Entities.Action action = item.Key;
                ComboBox comboBox = item.Value;

                if (comboBox.SelectedItem == null)
                {
                    ShowDialog($"No texture selected for action : {action}");
                    return false;
                }

                ComboBoxItem comboBoxItem = (ComboBoxItem)comboBox.SelectedItem;

                string strTag = comboBoxItem.Tag.ToString() ?? "";

                NpcEntityTexture texture = RessourcesManager.GetNpcEntityTexture(strTag);

                if (texture.Name == RessourcesManager.NpcEntityTextureNotFound.Name)
                {
                    ShowDialog($"Unable to find the texture with name : {strTag} in RessourcesManager");
                    return false;
                }

                texturesByActions.Add(action, texture);
            }

            return true;
        }
    }
}
