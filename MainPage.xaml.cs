namespace UnitConverterPro;

public partial class MainPage : ContentPage
{
    private enum ConversionType
    {
        MilesToKilometers,
        FeetToMeters,
        CelsiusToFahrenheit,
        PoundsToKilograms,
        GallonsToLiters
    }

    private ConversionType _currentConversion;
    private bool _isReversed = false;

    public MainPage()
    {
        InitializeComponent();
        UpdateThemeButton();
    }

    private void OnConversionTypeChanged(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        if (picker.SelectedIndex == -1)
            return;

        _currentConversion = (ConversionType)picker.SelectedIndex;
        _isReversed = false;
        UpdateInputLabel();
        
        SwapButton.IsEnabled = true;
        ValidateInput();
        ResultFrame.IsVisible = false;
    }

    private void UpdateInputLabel()
    {
        string unit = GetFromUnit();
        InputLabel.Text = $"Enter value in {unit}";
        InputEntry.Placeholder = $"Value in {unit}";
    }

    private string GetFromUnit()
    {
        return _currentConversion switch
        {
            ConversionType.MilesToKilometers => _isReversed ? "Kilometers" : "Miles",
            ConversionType.FeetToMeters => _isReversed ? "Meters" : "Feet",
            ConversionType.CelsiusToFahrenheit => _isReversed ? "Fahrenheit" : "Celsius",
            ConversionType.PoundsToKilograms => _isReversed ? "Kilograms" : "Pounds",
            ConversionType.GallonsToLiters => _isReversed ? "Liters" : "Gallons",
            _ => ""
        };
    }

    private string GetToUnit()
    {
        return _currentConversion switch
        {
            ConversionType.MilesToKilometers => _isReversed ? "Miles" : "Kilometers",
            ConversionType.FeetToMeters => _isReversed ? "Feet" : "Meters",
            ConversionType.CelsiusToFahrenheit => _isReversed ? "Celsius" : "Fahrenheit",
            ConversionType.PoundsToKilograms => _isReversed ? "Pounds" : "Kilograms",
            ConversionType.GallonsToLiters => _isReversed ? "Gallons" : "Liters",
            _ => ""
        };
    }

    private void OnInputChanged(object sender, TextChangedEventArgs e)
    {
        ValidateInput();
    }

    private void ValidateInput()
    {
        bool isValid = !string.IsNullOrWhiteSpace(InputEntry.Text) &&
                       double.TryParse(InputEntry.Text, out _) &&
                       ConversionTypePicker.SelectedIndex != -1;
        
        ConvertButton.IsEnabled = isValid;
    }

    private void OnConvertClicked(object sender, EventArgs e)
    {
        if (!double.TryParse(InputEntry.Text, out double inputValue))
        {
            DisplayAlert("Invalid Input", "Please enter a valid number.", "OK");
            return;
        }

        double result = PerformConversion(inputValue);
        DisplayResult(inputValue, result);
    }

    private double PerformConversion(double value)
    {
        if (_isReversed)
        {
            return _currentConversion switch
            {
                ConversionType.MilesToKilometers => KilometersToMiles(value),
                ConversionType.FeetToMeters => MetersToFeet(value),
                ConversionType.CelsiusToFahrenheit => FahrenheitToCelsius(value),
                ConversionType.PoundsToKilograms => KilogramsToPounds(value),
                ConversionType.GallonsToLiters => LitersToGallons(value),
                _ => 0
            };
        }
        else
        {
            return _currentConversion switch
            {
                ConversionType.MilesToKilometers => MilesToKilometers(value),
                ConversionType.FeetToMeters => FeetToMeters(value),
                ConversionType.CelsiusToFahrenheit => CelsiusToFahrenheit(value),
                ConversionType.PoundsToKilograms => PoundsToKilograms(value),
                ConversionType.GallonsToLiters => GallonsToLiters(value),
                _ => 0
            };
        }
    }

    // Conversion Functions
    private double MilesToKilometers(double miles) => miles * 1.60934;
    private double KilometersToMiles(double km) => km / 1.60934;
    
    private double FeetToMeters(double feet) => feet * 0.3048;
    private double MetersToFeet(double meters) => meters / 0.3048;
    
    private double CelsiusToFahrenheit(double celsius) => (celsius * 9 / 5) + 32;
    private double FahrenheitToCelsius(double fahrenheit) => (fahrenheit - 32) * 5 / 9;
    
    private double PoundsToKilograms(double pounds) => pounds * 0.453592;
    private double KilogramsToPounds(double kg) => kg / 0.453592;
    
    private double GallonsToLiters(double gallons) => gallons * 3.78541;
    private double LitersToGallons(double liters) => liters / 3.78541;

    private void DisplayResult(double input, double result)
    {
        string fromUnit = GetFromUnit();
        string toUnit = GetToUnit();

        ResultLabel.Text = $"{result:F2} {toUnit}";
        ConversionDetailsLabel.Text = $"{input:F2} {fromUnit} = {result:F2} {toUnit}";
        ResultFrame.IsVisible = true;
    }

    private void OnSwapClicked(object sender, EventArgs e)
    {
        _isReversed = !_isReversed;
        UpdateInputLabel();
        ResultFrame.IsVisible = false;
        InputEntry.Text = string.Empty;
    }

    private void OnThemeToggleClicked(object sender, EventArgs e)
    {
        // Get current theme
        AppTheme currentTheme = Application.Current.RequestedTheme;

        // Toggle theme
        if (currentTheme == AppTheme.Dark)
        {
            Application.Current.UserAppTheme = AppTheme.Light;
        }
        else
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
        }

        // Update button icon
        UpdateThemeButton();
    }

    private void UpdateThemeButton()
    {
        AppTheme currentTheme = Application.Current.RequestedTheme;
        
        if (currentTheme == AppTheme.Dark)
        {
            ThemeToggleButton.Text = "☀️"; // Sun icon for light mode option
        }
        else
        {
            ThemeToggleButton.Text = "🌙"; // Moon icon for dark mode option
        }
	}
}