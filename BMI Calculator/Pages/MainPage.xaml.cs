namespace BMI_Calculator.Pages;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (!double.TryParse(HeightEntry.Text, out double height) ||
            !double.TryParse(WeightEntry.Text, out double weight))
        {
            ResultLabel.Text = "Please enter valid numeric values.";
            return;
        }

        if (height <= 0 || weight <= 0)
        {
            ResultLabel.Text = "Height and weight must be greater than 0.";
            return;
        }

        double heightMeters = height / 100;
        double bmi = weight / (heightMeters * heightMeters);

        string category;

        if (bmi < 18.5)
            category = "Underweight";
        else if (bmi < 25)
            category = "Normal";
        else if (bmi < 30)
            category = "Overweight";
        else
            category = "Obese";

        ResultLabel.Text = $"BMI: {Math.Round(bmi, 2)}\nCategory: {category}";
    }
}