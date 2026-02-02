using System;
using System.Windows;
using System.Windows.Controls;

namespace InvoluteOfCircle
{
    /// <summary>
    /// Interaction logic for GearDimensionsDialog.xaml
    /// </summary>
    public partial class GearDimensionsDialog : Window
    {
        public double Module { get; private set; }
        public int NumberOfTeeth { get; private set; }
        public double PressureAngle { get; private set; }
        public double TipDiameter { get; private set; }
        public double RootDiameter { get; private set; }

        public GearDimensionsDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles input changes to recalculate parameters
        /// </summary>
        private void InputChanged(object sender, TextChangedEventArgs e)
        {
            CalculateParameters();
        }

        /// <summary>
        /// Calculates gear parameters from measured dimensions
        /// Using formulas from the image:
        /// tau = 12° = 360°/Z
        /// da = 41.25mm = d0 + (2 × 2.5)*m  (Tip Diameter)
        /// d = 48mm = d0 + (2 × x)*m  (Pitch Diameter)
        /// d0 = 45mm = m × Z  (Reference Diameter / Bolum Dairesi)
        /// alpha = 16.25° (Helis Acisi / Helix Angle)
        /// x = 1.5mm (modulus)
        /// </summary>
        private void CalculateParameters()
        {
            try
            {
                //Get input values
                if (!double.TryParse(TipDiameterTextBox.Text, out double tipDiameter) || tipDiameter <= 0)
                {
                    ClearCalculations();
                    return;
                }

                if (!double.TryParse(RootDiameterTextBox.Text, out double rootDiameter) || rootDiameter <= 0)
                {
                    ClearCalculations();
                    return;
                }

                if (!int.TryParse(NumberOfTeethTextBox.Text, out int numberOfTeeth) || numberOfTeeth < 8)
                {
                    ClearCalculations();
                    return;
                }

                //Get pressure angle
                double pressureAngle = 20.0; // Default
                if (PressureAngleCombo.SelectedItem is ComboBoxItem selectedItem)
                {
                    if (double.TryParse(selectedItem.Content.ToString(), out double angle))
                    {
                        pressureAngle = angle;
                    }
                }

                //Calculate module from tip and root diameters
                //Formula: da - df = 2 * (addendum + dedendum) = 2 * m * (1 + 1.25) = 4.5 * m
                double totalHeight = tipDiameter - rootDiameter;
                double calculatedModule = totalHeight / 4.5; // Standard: addendum=1*m, dedendum=1.25*m

                //Calculate pitch diameter
                //Formula: d = m × Z
                double pitchDiameter = calculatedModule * numberOfTeeth;

                //Calculate base diameter
                //Formula: db = d × cos(α)
                double baseDiameter = pitchDiameter * Math.Cos(pressureAngle * Math.PI / 180.0);

                //Calculate addendum and dedendum
                double addendum = calculatedModule * 1.0;
                double dedendum = calculatedModule * 1.25;

                //Verify calculations
                double calculatedTipDiameter = pitchDiameter + (2 * addendum);
                double calculatedRootDiameter = pitchDiameter - (2 * dedendum);

                //Store values
                Module = calculatedModule;
                NumberOfTeeth = numberOfTeeth;
                PressureAngle = pressureAngle;
                TipDiameter = tipDiameter;
                RootDiameter = rootDiameter;

                //Update display
                CalculatedModuleText.Text = $"{calculatedModule:F3} mm";
                CalculatedPitchDiameterText.Text = $"{pitchDiameter:F2} mm (calculated from m × Z)";
                CalculatedBaseDiameterText.Text = $"{baseDiameter:F2} mm (db = d × cos({pressureAngle}°))";
                CalculatedAddendumText.Text = $"{addendum:F3} mm (1.0 × module)";
                CalculatedDedendumText.Text = $"{dedendum:F3} mm (1.25 × module)";

                //Show verification info
                if (Math.Abs(calculatedTipDiameter - tipDiameter) > 0.5)
                {
                    CalculatedModuleText.Text += $"\n⚠️ Verification: Calculated tip = {calculatedTipDiameter:F2}mm";
                }
                if (Math.Abs(calculatedRootDiameter - rootDiameter) > 0.5)
                {
                    CalculatedModuleText.Text += $"\n⚠️ Verification: Calculated root = {calculatedRootDiameter:F2}mm";
                }
            }
            catch (Exception ex)
            {
                ClearCalculations();
                CalculatedModuleText.Text = $"Error: {ex.Message}";
            }
        }

        /// <summary>
        /// Clears calculated values
        /// </summary>
        private void ClearCalculations()
        {
            CalculatedModuleText.Text = "--";
            CalculatedPitchDiameterText.Text = "--";
            CalculatedBaseDiameterText.Text = "--";
            CalculatedAddendumText.Text = "--";
            CalculatedDedendumText.Text = "--";
        }

        /// <summary>
        /// Handles Calculate & Generate button click
        /// </summary>
        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            //Validate inputs
            if (!double.TryParse(TipDiameterTextBox.Text, out double tipDiameter) || tipDiameter <= 0)
            {
                MessageBox.Show("Please enter a valid Tip Diameter (dₐ)", "Invalid Input", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(RootDiameterTextBox.Text, out double rootDiameter) || rootDiameter <= 0)
            {
                MessageBox.Show("Please enter a valid Root Diameter (dᵢ)", "Invalid Input", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(NumberOfTeethTextBox.Text, out int numberOfTeeth) || numberOfTeeth < 8)
            {
                MessageBox.Show("Please enter a valid Number of Teeth (minimum 8)", "Invalid Input", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (tipDiameter <= rootDiameter)
            {
                MessageBox.Show("Tip Diameter must be larger than Root Diameter", "Invalid Input", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            //Calculate final parameters
            CalculateParameters();

            if (Module <= 0)
            {
                MessageBox.Show("Could not calculate valid gear parameters from the given dimensions.", 
                    "Calculation Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            //Show confirmation
            var result = MessageBox.Show(
                $"Calculated Parameters:\n\n" +
                $"Module: {Module:F3} mm\n" +
                $"Number of Teeth: {NumberOfTeeth}\n" +
                $"Pressure Angle: {PressureAngle}°\n\n" +
                $"Generate gear with these parameters?",
                "Confirm Parameters",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                DialogResult = true;
                Close();
            }
        }

        /// <summary>
        /// Handles Cancel button click
        /// </summary>
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
