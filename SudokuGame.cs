using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using WpfApp1;

public class SudokuGame
{
    public ObservableCollection<SudokuCell> Grid { get; private set; }

    public SudokuGame()
    {
        Grid = new ObservableCollection<SudokuCell>();
        InitializeGrid();
    }

    public void InitializeGrid()
    {
        // Initialize the grid with some values.
        // For a 4x4 Sudoku game, you can hard-code the values in the following way.
        // For larger Sudoku grids, you might need to use a more sophisticated algorithm to generate the grid.
        Grid.Add(new SudokuCell { Value = 1, IsEditable = true });
        Grid.Add(new SudokuCell { Value = 2, IsEditable = true });
        Grid.Add(new SudokuCell { Value = 3, IsEditable = true });
        Grid.Add(new SudokuCell { Value = 4, IsEditable = true });

        // Initialize the remaining cells with zero values.
        for (int i = 0; i < 12; i++)
        {
            if (Grid[i] != null)
            {
                Grid.Add(new SudokuCell { Value = 0, IsEditable = true });
            }
        }
    }

    public bool IsSolved()
    {
        // Sprawdź czy wszystkie komórki mają wartości od 1 do 4
        foreach (var cell in Grid)
        {
            if (cell.Value < 1 || cell.Value > 4)
            {
                return false;
            }
        }
        // Sprawdź czy nie ma powtórzeń w wierszach, kolumnach i grupach
        for (int i = 0; i < 4; i++)
        {
            if (!IsRowValid(i) || !IsColumnValid(i) || !IsGroupValid(i))
            {
                return false;
            }
        }
        return true;
    }

    private bool IsRowValid(int rowIndex)
    {
        HashSet<int> set = new HashSet<int>();
        for (int i = 0; i < 4; i++)
        {
            int value = Grid[rowIndex * 4 + i].Value;
            if (value != 0 && !set.Add(value))
            {
                return false;
            }
        }
        return true;
    }

    private bool IsColumnValid(int colIndex)
    {
        HashSet<int> set = new HashSet<int>();
        for (int i = 0; i < 4; i++)
        {
            int value = Grid[colIndex + i * 4].Value;
            if (value != 0 && !set.Add(value))
            {
                return false;
            }
        }
        return true;
    }

    private bool IsGroupValid(int groupIndex)
    {
        HashSet<int> set = new HashSet<int>();
        int startRow = (groupIndex / 2) * 2;
        int startCol = (groupIndex % 2) * 2;
        for (int i = startRow; i < startRow + 2; i++)
        {
            for (int j = startCol; j < startCol + 2; j++)
            {
                int value = Grid[i * 4 + j].Value;
                if (value != 0 && !set.Add(value))
                {
                    return false;
                }
            }
        }
        return true;
    }

    public void SetValue(int index, int value)
    {
        if (Grid[index].IsEditable)
        {
            Grid[index].Value = value;
        }
        else
        {
            throw new InvalidOperationException("Nie możesz zmieniać tej komórki.");
        }
    }
}