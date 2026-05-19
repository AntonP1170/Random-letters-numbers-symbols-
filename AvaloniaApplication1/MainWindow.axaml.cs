using System;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AvaloniaApplication1;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private ThreadPriority numbersPriority = ThreadPriority.Normal;
    private ThreadPriority lettersPriority = ThreadPriority.Normal;
    private ThreadPriority symbolsPriority = ThreadPriority.Normal;

    private ThreadPriority ParsePriority(string? value)
    {
        return value switch
        {
            "High" => ThreadPriority.Highest,
            "Low" => ThreadPriority.Lowest,
            _ => ThreadPriority.Normal
        };
    }

    private void NumbersPriorityChanged(object? sender, RoutedEventArgs e)
    {
        var radio = sender as RadioButton;
        if (radio?.IsChecked == true)
            numbersPriority = ParsePriority(radio.Content?.ToString());
    }

    private void LettersPriorityChanged(object? sender, RoutedEventArgs e)
    {
        var radio = sender as RadioButton;
        if (radio?.IsChecked == true)
            lettersPriority = ParsePriority(radio.Content?.ToString());
    }

    private void SymbolsPriorityChanged(object? sender, RoutedEventArgs e)
    {
        var radio = sender as RadioButton;
        if (radio?.IsChecked == true)
            symbolsPriority = ParsePriority(radio.Content?.ToString());
    }

    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        Thread threadNumbers = new Thread(() =>
        {
            int[] numbers = new int[100];

            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = Random.Shared.Next(1, 1000);

            Dispatcher.Invoke(() =>
                TextBoxNumbers.Text = string.Join(", ", numbers));
        });

        Thread threadLetters = new Thread(() =>
        {
            char[] letters = new char[100];

            for (int i = 0; i < letters.Length; i++)
                letters[i] = (char)Random.Shared.Next('A', 'Z' + 1);

            Dispatcher.Invoke(() =>
                TextBoxletters.Text = new string(letters));
        });

        Thread threadSymbols = new Thread(() =>
        {
            char[] symbols = new char[100];

            for (int i = 0; i < symbols.Length; i++)
                symbols[i] = (char)Random.Shared.Next(33, 126);

            Dispatcher.Invoke(() =>
                TextBoxSymbols.Text = new string(symbols));
        });

        threadNumbers.Priority = numbersPriority;
        threadLetters.Priority = lettersPriority;
        threadSymbols.Priority = symbolsPriority;

        threadNumbers.Start();
        threadLetters.Start();
        threadSymbols.Start();
    }
}