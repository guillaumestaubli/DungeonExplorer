using GameEditor.Helper;
using GameLib.Entities;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace GameEditor.Windows.NpcEntity
{
    /// <summary>
    /// Logique d'interaction pour WindowSetNpcPath.xaml
    /// </summary>
    public partial class WindowSetNpcPath : Window
    {
        private GameLib.Entities.NpcEntity _currentNpc;

        // index | action | descr | details | add before | add after | delete
        //   0   |    1   |   2   |    3    |     4      |     5     |    6
        // => nb cols : 7
        private Grid _grid;
        private int _col_index = 0, _col_action = 1, _col_descr = 2, _col_details = 3, _col_add_b = 4, _col_add_a = 5, _col_del = 6;
        private List<UIElement?[]> _gridControls = [];

        public WindowSetNpcPath(GameLib.Entities.NpcEntity npc)
        {
            InitializeComponent();

            _grid = new();

            _currentNpc = npc;

            Vector2i gridIndex = GameLib.World.World.ConvertWorldCoordsToGridIndex(_currentNpc.RenderPosition);

            this.TxtBox_Id.Text = _currentNpc.ID.ToString();
            this.TxtBox_Type.Text = _currentNpc.Type.ToString();
            this.TxtBox_RenderPosition.Text = $"{_currentNpc.RenderPosition.X};{_currentNpc.RenderPosition.Y}";
            this.TxtBox_GridIndex.Text = $"{gridIndex.X};{gridIndex.Y}";
            this.TxtBox_RenderSize.Text = $"{_currentNpc.RenderSize.X};{_currentNpc.RenderSize.Y}";

            _gridControls.Add(CreateHeaderLine());

            if (npc.PathSteps.Count == 0)
                _gridControls.Add(CreateEmptyGridLine());
            else
                LoadPathStepsFromCurrentNpc();

            RefreshGrid();
        }

        private void LoadPathStepsFromCurrentNpc()
        {
            int index = 0;

            foreach (NpcPathStep step in _currentNpc.PathSteps)
            {
                ++index;

                TextBox txtBoxIndex = CreateTextBoxIndex();
                txtBoxIndex.Text = index.ToString();

                ComboBox comboBoxActions = CreateComboBoxActions();
                comboBoxActions.SelectionChanged -= ComboBox_Action_SelectionChanged;
                comboBoxActions.SelectedIndex = (int)step.Action;
                comboBoxActions.SelectionChanged += ComboBox_Action_SelectionChanged;

                UIElement?[] row =
                {
                    txtBoxIndex,
                    comboBoxActions,
                    CreateLabelDetailsDescriptionFromSelectedAction(step.Action),
                    CreateUIElementDetailsFromSelectedAction(step.Action, step),
                    CreateButtonAddBefore(),
                    CreateButtonAddAfter(),
                    CreateButtonDelete()
                };

                _gridControls.Add(row);
            }
        }

        private void RefreshGrid()
        {
            _grid.Children.Clear();
            this.StackPanel_PathDescriptionLines.Children.Clear();

            _grid = new();
            WpfHelper.AddColumns(ref _grid, 7, GridUnitType.Star, 1);
            WpfHelper.AddRows(ref _grid, _gridControls.Count);

            int row = 0;
            int lineIndex = -1;

            foreach (UIElement?[] line in _gridControls)
            {
                for (int col = 0; col < 7; ++col)
                {
                    UIElement? control = line[col];

                    if (control == null)
                        continue;

                    Grid.SetColumn(control, col);
                    Grid.SetRow(control, row);

                    // update the line index textbox
                    if (col == _col_index && control is TextBox)
                    {
                        ((TextBox)control).Text = lineIndex.ToString();
                    }
                    // update the tag of the delete button
                    else if (col == _col_del && control is Button)
                    {
                        ((Button)control).Tag = row;
                    }

                    _grid.Children.Add(control);
                }

                ++row;
                ++lineIndex;
            }

            this.StackPanel_PathDescriptionLines.Children.Add(_grid);
        }

        private UIElement?[] CreateHeaderLine()
        {
            UIElement?[] controls =
            [
                WpfHelper.CreateLabel("Line Index", 0, _col_index),
                WpfHelper.CreateLabel("Action", 0, _col_action),
                WpfHelper.CreateLabel("Description", 0, _col_descr),
                WpfHelper.CreateLabel("Details", 0, _col_details),
                WpfHelper.CreateLabel("Add Before", 0, _col_add_b),
                WpfHelper.CreateLabel("Add After", 0, _col_add_a),
                WpfHelper.CreateLabel("Delete", 0, _col_del),
            ];

            return controls;
        }

        private UIElement?[] CreateEmptyGridLine()
        {
            UIElement?[] contols =
            {
                CreateTextBoxIndex(),
                CreateComboBoxActions(),
                null,
                null,
                CreateButtonAddBefore(),
                CreateButtonAddAfter(),
                CreateButtonDelete()
            };

            return contols;
        }

        private TextBox CreateTextBoxIndex()
        {
            TextBox textBox = WpfHelper.CreateTextBox(0, 0, true);
            textBox.IsEnabled = false;

            return textBox;
        }

        private ComboBox CreateComboBoxActions()
        {
            ComboBox comboBox = WpfHelper.CreateComboBox(0, 0, true);
            comboBox.SelectionChanged += ComboBox_Action_SelectionChanged;

            foreach (PathAction action in Enum.GetValues<PathAction>())
            {
                ComboBoxItem item = new()
                {
                    Content = action.ToString(),
                    Tag = (int)action
                };

                comboBox.Items.Add(item);
            }

            return comboBox;
        }

        private Button CreateButtonAddBefore()
        {
            Button btn = WpfHelper.CreateButton("Add Before", 0, 0, true);
            btn.Click += Btn_AddLineBefore_Clicked;

            return btn;
        }

        private Button CreateButtonAddAfter()
        {
            Button btn = WpfHelper.CreateButton("Add After", 0, 0, true);
            btn.Click += Btn_AddLineAfter_Clicked;

            return btn;
        }

        private Button CreateButtonDelete()
        {
            Button btn = WpfHelper.CreateButton("Delete", 0, 0, true);
            btn.Background = Brushes.Red;
            btn.Click += Btn_DeleteLine_Clicked;

            return btn;
        }

        private void Btn_AddLineBefore_Clicked(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            Button btn = (Button)sender;

            int row = Grid.GetRow(btn);

            List<UIElement?[]> newGrid = [];

            for (int i = 0; i < _gridControls.Count; ++i)
            {
                if (i == row) // add the new line before the current line
                {
                    newGrid.Add(CreateEmptyGridLine());
                }

                newGrid.Add(_gridControls[i]);
            }

            _gridControls = newGrid;

            RefreshGrid();
        }

        private void Btn_AddLineAfter_Clicked(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            Button btn = (Button)sender;

            int row = Grid.GetRow(btn);

            List<UIElement?[]> newGrid = [];

            for (int i = 0; i < _gridControls.Count; ++i)
            {
                newGrid.Add(_gridControls[i]);

                if (i == row) // add the new line after the current line
                {
                    newGrid.Add(CreateEmptyGridLine());
                }
            }

            _gridControls = newGrid;

            RefreshGrid();
        }

        private void Btn_DeleteLine_Clicked(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            Button btn = (Button)sender;

            int row = 0;

            if (!int.TryParse(btn.Tag.ToString(), out row))
                return;

            List<UIElement?[]> newGrid = [];

            for (int i = 0; i < _gridControls.Count; ++i)
            {
                if (row != i)
                    newGrid.Add(_gridControls[i]);
            }

            _gridControls = newGrid;

            if (_gridControls.Count == 1)
                _gridControls.Add(CreateEmptyGridLine());

            RefreshGrid();
        }

        private void ComboBox_Action_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender == null || sender is not ComboBox)
                return;

            ComboBox comboBox = (ComboBox)sender;

            int row = Grid.GetRow(comboBox);
            int col = Grid.GetColumn(comboBox);

            ComboBoxItem? item = comboBox.SelectedItem as ComboBoxItem;

            WpfHelper.DeleteChildren(ref _grid, row, _col_descr);
            WpfHelper.DeleteChildren(ref _grid, row, _col_details);

            _gridControls[row][_col_descr] = null;
            _gridControls[row][_col_details] = null;

            if (item == null)
                return;

            PathAction action = (PathAction)item.Tag;

            Label lbl = CreateLabelDetailsDescriptionFromSelectedAction(action);
            UIElement? details = CreateUIElementDetailsFromSelectedAction(action, null);

            _gridControls[row][_col_descr] = lbl;
            _gridControls[row][_col_details] = details;

            RefreshGrid();
        }

        private Label CreateLabelDetailsDescriptionFromSelectedAction(PathAction action)
        {
            Label lbl = WpfHelper.CreateLabel("", 0, _col_descr);

            switch (action)
            {
                case PathAction.Wait:
                    lbl.Content = "Wait time [ms] :";
                    break;
                case PathAction.Walk:
                case PathAction.Run:
                    lbl.Content = "Target grid index [x;y] :";
                    break;
                case PathAction.Rotate:
                    lbl.Content = "Target direction : ";
                    break;
                case PathAction.GoTo:
                    lbl.Content = "Line index :";
                    break;
            }

            return lbl;
        }

        private UIElement? CreateUIElementDetailsFromSelectedAction(PathAction action, NpcPathStep? step = null)
        {
            TextBox txtBox = WpfHelper.CreateTextBox(0, _col_details, true);
            ComboBox comboBox = WpfHelper.CreateComboBox(0, _col_details, true);

            switch (action)
            {
                case PathAction.Wait:
                    if (step != null && step.WaitTimeMs != null)
                        txtBox.Text = step.WaitTimeMs.ToString();
                    return txtBox;
                case PathAction.Walk:
                case PathAction.Run:
                    if (step != null && step.TargetGridIndex != null)
                        txtBox.Text = $"{step.TargetGridIndex.Value.X};{step.TargetGridIndex.Value.Y}";
                    return txtBox;
                case PathAction.Rotate:
                    comboBox.Items.Add(new ComboBoxItem()
                    {
                        Content = Direction.North.ToString(),
                        Tag = (int)Direction.North,
                        IsSelected = step != null && step.TargetDirection != null && step.TargetDirection == Direction.North
                    });
                    comboBox.Items.Add(new ComboBoxItem()
                    {
                        Content = Direction.South.ToString(),
                        Tag = (int)Direction.South,
                        IsSelected = step != null && step.TargetDirection != null && step.TargetDirection == Direction.South
                    });
                    comboBox.Items.Add(new ComboBoxItem()
                    {
                        Content = Direction.West.ToString(),
                        Tag = (int)Direction.West,
                        IsSelected = step != null && step.TargetDirection != null && step.TargetDirection == Direction.West
                    });
                    comboBox.Items.Add(new ComboBoxItem()
                    {
                        Content = Direction.East.ToString(),
                        Tag = (int)Direction.East,
                        IsSelected = step != null && step.TargetDirection != null && step.TargetDirection == Direction.East
                    });
                    return comboBox;
                case PathAction.GoTo:
                    if (step != null && step.TargetStepIndex != null)
                        txtBox.Text = step.TargetStepIndex.Value.ToString();
                    return txtBox;
            }

            return null;
        }

        private void Btn_Validate_Click(object sender, RoutedEventArgs e)
        {
            if (sender == null || sender is not Button)
                return;

            List<NpcPathStep> steps;

            if (!GetSteps(out steps))
                return;

            _currentNpc.PathSteps = steps;

            GameLib.World.World.UpdateNpcEntity(_currentNpc.ID, _currentNpc);

            this.Close();
        }

        private bool GetSteps(out List<NpcPathStep> steps)
        {
            steps = [];
            int lineIndex = -1;

            for (int rowIndex = 1; rowIndex < _gridControls.Count; ++rowIndex)
            {
                ++lineIndex;

                UIElement?[] row = _gridControls[rowIndex];

                PathAction action;

                if (!GetStepAction(row, out action))
                    return false;

                NpcPathStep step = new(lineIndex, action);

                long? waitTimeMs = null;
                Vector2i? targetGridIndex = null;
                Direction? targetDirection = null;
                int? targetStepIndex = null;

                switch (action)
                {
                    case PathAction.Idle:
                        break;
                    case PathAction.Wait:
                        if (!GetStepWaitTimeMs(row, out waitTimeMs))
                            return false;
                        break;
                    case PathAction.Walk:
                    case PathAction.Run:
                        if (!GetStepTargetGridIndex(row, out targetGridIndex))
                            return false;
                        break;
                    case PathAction.Rotate:
                        if (!GetStepTargetDirection(row, out targetDirection))
                            return false;
                        break;
                    case PathAction.GoTo:
                        if (!GetStepTargetStepIndex(row, out targetStepIndex))
                            return false;
                        break;
                }

                step.TargetGridIndex = targetGridIndex;
                step.TargetDirection = targetDirection;
                step.WaitTimeMs = waitTimeMs;
                step.TargetStepIndex = targetStepIndex;

                steps.Add(step);
            }

            return true;
        }

        private bool GetStepAction(UIElement?[] row, out PathAction action)
        {
            action = PathAction.Idle;

            ComboBox? comboBoxAction = row[_col_action] as ComboBox;

            if (comboBoxAction == null)
            {
                ShowDialogError("GetStepAction : comboBoxAction is null");
                return false;
            }

            ComboBoxItem? itemAction = comboBoxAction.SelectedItem as ComboBoxItem;

            if (itemAction == null)
            {
                ShowDialogError("GetStepAction : itemAction is null");
                return false;
            }

            action = (PathAction)itemAction.Tag;
            return true;
        }

        private bool GetStepWaitTimeMs(UIElement?[] row, out long? timeMs)
        {
            timeMs = null;

            TextBox? txtBox = row[_col_details] as TextBox;

            if (txtBox == null)
            {
                ShowDialogError("GetStepWaitTimeMs : txtBox is null");
                return false;
            }

            long parsedTime = 0;

            if (!long.TryParse(txtBox.Text, out parsedTime))
            {
                ShowDialogError($"GetStepWaitTimeMs : failed to parse \"{txtBox.Text}\" as long");
            }

            timeMs = parsedTime;
            return true;
        }

        private bool GetStepTargetGridIndex(UIElement?[] row, out Vector2i? targetGridIndex)
        {
            targetGridIndex = null;

            TextBox? txtBox = row[_col_details] as TextBox;

            if (txtBox == null)
            {
                ShowDialogError("GetStepTargetGridIndex : txtBox is null");
                return false;
            }

            Vector2i parsedGridIndex;

            if (!ParsingHelper.TryParse(txtBox.Text, out parsedGridIndex))
            {
                ShowDialogError($"GetStepTargetGridIndex : failed to parse \"{txtBox.Text}\" as Vector2i");
                return false;
            }

            targetGridIndex = parsedGridIndex;
            return true;
        }

        private bool GetStepTargetDirection(UIElement?[] row, out Direction? targetDirection)
        {
            targetDirection = null;

            ComboBox? comboBox = row[_col_details] as ComboBox;

            if (comboBox == null)
            {
                ShowDialogError("GetStepTargetDirection : comboBox is null");
                return false;
            }

            ComboBoxItem? item = comboBox.SelectedItem as ComboBoxItem;

            if (item == null)
            {
                ShowDialogError("GetStepTargetDirection : item is null");
                return false;
            }

            Direction dir = (Direction)item.Tag;

            targetDirection = dir;
            return true;
        }

        private bool GetStepTargetStepIndex(UIElement?[] row, out int? stepIndex)
        {
            stepIndex = null;

            TextBox? txtBox = row[_col_details] as TextBox;

            if (txtBox == null)
            {
                ShowDialogError("GetStepTargetStepIndex : txtBox is null");
                return false;
            }

            int parsedStepIndex;

            if (!int.TryParse(txtBox.Text, out parsedStepIndex))
            {
                ShowDialogError($"GetStepTargetStepIndex : failed to parse \"{txtBox.Text}\" as int");
                return false;
            }

            stepIndex = parsedStepIndex;
            return true;
        }

        private void ShowDialogError(string message)
        {
            string caption = "DungeonExplorer - GameEditor - SetNpcPath";

            _ = MessageBox.Show(message, caption, MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
