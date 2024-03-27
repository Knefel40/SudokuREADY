using System;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private SudokuGame sudokuGame;

        public MainWindow()
        {
            InitializeComponent();
            sudokuGame = new SudokuGame();
            DataContext = sudokuGame;
        }

        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (sudokuGame.IsSolved())
            {
                MessageBox.Show("Gratulacje! Sudoku zostało rozwiązane poprawnie.", "Sudoku", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Sudoku jest jeszcze niekompletne lub zawiera błędy.", "Sudoku", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}