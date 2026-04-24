using System.Windows;
using System.Windows.Controls;

namespace EZLang;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        FromLang.SelectedIndex = 0; // Auto-detect
        ToLang.SelectedIndex   = 0; // English
        InputBox.Text = "אקדא ןמפוא";
        UpdateOutput();
    }

    private static Layout ToLayout(int index) => index switch
    {
        1 => Layout.English,
        2 => Layout.Hebrew,
        3 => Layout.Russian,
        _ => Layout.English,
    };

    private static Layout ToLayoutExplicit(int index) => index switch
    {
        0 => Layout.English,
        1 => Layout.Hebrew,
        2 => Layout.Russian,
        _ => Layout.English,
    };

    private void UpdateOutput()
    {
        if (OutputBox is null) return;

        var text = InputBox.Text ?? "";
        Layout from;
        if (FromLang.SelectedIndex == 0)
        {
            from = LayoutMaps.Detect(text);
            DetectedLabel.Text = string.IsNullOrEmpty(text) ? "" : $"(detected: {from})";
        }
        else
        {
            from = ToLayout(FromLang.SelectedIndex);
            DetectedLabel.Text = "";
        }

        var to = ToLayoutExplicit(ToLang.SelectedIndex);
        OutputBox.Text = LayoutMaps.Convert(text, from, to);
        Status.Text = "";
    }

    private void Input_Changed(object sender, TextChangedEventArgs e) => UpdateOutput();
    private void Lang_Changed(object sender, SelectionChangedEventArgs e) => UpdateOutput();

    private void Swap_Click(object sender, RoutedEventArgs e)
    {
        // Swap resolves Auto to the currently-detected layout so the direction is well-defined.
        var resolvedFrom = FromLang.SelectedIndex == 0
            ? LayoutMaps.Detect(InputBox.Text ?? "")
            : ToLayout(FromLang.SelectedIndex);

        var newFrom = ToLang.SelectedIndex + 1;            // shift past "Auto"
        var newTo   = (int)resolvedFrom;                   // 0..2 matches ToLang order

        FromLang.SelectedIndex = newFrom;
        ToLang.SelectedIndex   = newTo;
        InputBox.Text = OutputBox.Text;
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        InputBox.Clear();
        InputBox.Focus();
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(OutputBox.Text))
        {
            Clipboard.SetText(OutputBox.Text);
            Status.Text = "Copied!";
        }
    }
}
