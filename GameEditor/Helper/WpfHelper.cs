using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace GameEditor.Helper
{
    internal static class WpfHelper
    {
        #region GRID

        /// <summary>
        /// Add a specified number of rows in the specified grid
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="rows"></param>
        /// <param name="unit"></param>
        /// <param name="height"></param>
        public static void AddRows(ref Grid grid, int rows, GridUnitType unit = GridUnitType.Auto, int height = 1)
        {
            for (int i = 0; i < rows; ++i)
            {
                RowDefinition rowDef = new()
                {
                    Height = new(height, unit)
                };

                grid.RowDefinitions.Add(rowDef);
            }
        }

        public static void DeleteRow(ref Grid grid, int rowIndex)
        {
            if (rowIndex >= grid.RowDefinitions.Count)
                return;

            int nCol = grid.ColumnDefinitions.Count;

            for (int col = 0; col < nCol; ++col)
            {
                DeleteChildren(ref grid, rowIndex, col);
            }

            grid.RowDefinitions.RemoveAt(rowIndex);
        }

        /// <summary>
        /// Add a specified number of columns in the specified grid
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="columns"></param>
        /// <param name="unit"></param>
        /// <param name="width"></param>
        public static void AddColumns(ref Grid grid, int columns, GridUnitType unit = GridUnitType.Auto, int width = 1)
        {
            for (int i = 0; i < columns; ++i)
            {
                ColumnDefinition colDef = new()
                {
                    Width = new(width, unit)
                };

                grid.ColumnDefinitions.Add(colDef);
            }
        }

        public static UIElement? GetChildren(ref Grid grid, int row, int col)
        {
            UIElement? child = grid.Children.Cast<UIElement?>().FirstOrDefault(x => Grid.GetRow(x) == row && Grid.GetColumn(x) == col);

            return child;
        }

        public static void DeleteChildren(ref Grid grid, int row, int col)
        {
            UIElement? child = GetChildren(ref grid, row, col);

            if (child == null)
                return;

            grid.Children.Remove(child);
        }

        #endregion

        /// <summary>
        /// Create a default label with a margin of 5px
        /// </summary>
        /// <param name="content"></param>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <returns></returns>
        public static Label CreateLabel(string content, int row = 0, int col = 0)
        {
            Label lbl = new()
            {
                Content = content,
                Margin = new(5, 5, 5, 5),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Left
            };

            Grid.SetColumn(lbl, col);
            Grid.SetRow(lbl, row);

            return lbl;
        }

        /// <summary>
        /// Create a default button with a margin of 5px
        /// </summary>
        /// <param name="content"></param>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="fitCell"></param>
        /// <returns></returns>
        public static Button CreateButton(string content, int row = 0, int col = 0, bool fitCell = false)
        {
            Button btn = new()
            {
                Content = content,
                Margin = new(5, 5, 5, 5),
                VerticalAlignment = fitCell ? VerticalAlignment.Stretch : VerticalAlignment.Center,
                HorizontalAlignment = fitCell ? HorizontalAlignment.Stretch : HorizontalAlignment.Center
            };

            Grid.SetColumn(btn, col);
            Grid.SetRow(btn, row);

            return btn;
        }

        /// <summary>
        /// Create a default combobox with a margin of 5px
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="fitCell"></param>
        /// <returns></returns>
        public static ComboBox CreateComboBox(int row = 0, int col = 0, bool fitCell = false)
        {
            ComboBox comboBox = new()
            {
                Margin = new(5, 5, 5, 5),
                VerticalAlignment = fitCell ? VerticalAlignment.Stretch : VerticalAlignment.Center,
                HorizontalAlignment = fitCell ? HorizontalAlignment.Stretch : HorizontalAlignment.Left
            };

            Grid.SetColumn(comboBox, col);
            Grid.SetRow(comboBox, row);

            return comboBox;
        }

        /// <summary>
        /// Create a default textbox with a margin of 5px
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="fitCell"></param>
        /// <returns></returns>
        public static TextBox CreateTextBox(int row, int col, bool fitCell = false)
        {
            TextBox textBox = new()
            {
                Margin = new(5, 5, 5, 5),
                VerticalAlignment = fitCell ? VerticalAlignment.Stretch : VerticalAlignment.Center,
                HorizontalAlignment = fitCell ? HorizontalAlignment.Stretch : HorizontalAlignment.Left
            };

            Grid.SetColumn(textBox, col);
            Grid.SetRow(textBox, row);

            return textBox;
        }
    }
}
