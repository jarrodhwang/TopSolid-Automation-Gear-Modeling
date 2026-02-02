using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using TopSolid.Kernel.Automating;

namespace InvoluteOfCircle
{
    public partial class GearDesignerDialog : Window
    {
        public double Module { get; private set; }
        public double NumberOfTeeth { get; private set; }
        public double PressureAngle { get; private set; }
        public double ProfileShift { get; private set; }
        public DocumentId TemplateDocument { get; private set; }

        private bool _isUpdatingFromSlider = false;
        private PdmObjectId _defaultTemplate;

        public GearDesignerDialog(PdmObjectId defaultTemplate = default(PdmObjectId))
        {
            InitializeComponent();
            
            Module = 2.0;
            NumberOfTeeth = 20.0;
            PressureAngle = 20.0;
            ProfileShift = 0.0;
            _defaultTemplate = defaultTemplate;
            TemplateDocument = DocumentId.Empty;

            // Initial preview
            UpdatePreview();
        }

        #region Slider Handlers

        private void ModuleSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isUpdatingFromSlider) return;
            _isUpdatingFromSlider = true;
            
            if (ModuleTextBox != null)
            {
                ModuleTextBox.Text = e.NewValue.ToString("F1");
            }
            
            _isUpdatingFromSlider = false;
        }

        private void TeethSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isUpdatingFromSlider) return;
            _isUpdatingFromSlider = true;
            
            if (TeethTextBox != null)
            {
                TeethTextBox.Text = e.NewValue.ToString("F0");
            }
            
            _isUpdatingFromSlider = false;
        }

        private void AlphaSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isUpdatingFromSlider) return;
            _isUpdatingFromSlider = true;
            
            if (AlphaTextBox != null)
            {
                AlphaTextBox.Text = e.NewValue.ToString("F1");
            }
            
            _isUpdatingFromSlider = false;
        }

        private void ProfileShiftSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (_isUpdatingFromSlider) return;
            _isUpdatingFromSlider = true;
            
            if (ProfileShiftTextBox != null)
            {
                ProfileShiftTextBox.Text = e.NewValue.ToString("F2");
            }
            
            _isUpdatingFromSlider = false;
        }

        #endregion

        #region Text Changed Handlers

        private void Parameter_Changed(object sender, TextChangedEventArgs e)
        {
            if (_isUpdatingFromSlider) return;
            
            // Update slider positions from text
            if (sender == ModuleTextBox && ModuleSlider != null && double.TryParse(ModuleTextBox.Text, out double m))
            {
                ModuleSlider.Value = Math.Max(ModuleSlider.Minimum, Math.Min(ModuleSlider.Maximum, m));
            }
            else if (sender == TeethTextBox && TeethSlider != null && double.TryParse(TeethTextBox.Text, out double z))
            {
                TeethSlider.Value = Math.Max(TeethSlider.Minimum, Math.Min(TeethSlider.Maximum, z));
            }
            else if (sender == AlphaTextBox && AlphaSlider != null && double.TryParse(AlphaTextBox.Text, out double alpha))
            {
                AlphaSlider.Value = Math.Max(AlphaSlider.Minimum, Math.Min(AlphaSlider.Maximum, alpha));
            }
            else if (sender == ProfileShiftTextBox && ProfileShiftSlider != null && double.TryParse(ProfileShiftTextBox.Text, out double x))
            {
                ProfileShiftSlider.Value = Math.Max(ProfileShiftSlider.Minimum, Math.Min(ProfileShiftSlider.Maximum, x));
            }

            // Update preview
            UpdatePreview();
        }

        private void AlphaPreset_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag != null)
            {
                string angleStr = button.Tag.ToString();
                if (double.TryParse(angleStr, out double angle))
                {
                    AlphaTextBox.Text = angle.ToString("F1");
                    AlphaSlider.Value = angle;
                }
            }
        }

        #endregion

        #region Preview

        private void UpdatePreview()
        {
            if (PreviewCanvas == null) return;

            try
            {
                // Get current values
                if (!double.TryParse(ModuleTextBox?.Text, out double m) || m <= 0) m = 2.0;
                if (!double.TryParse(TeethTextBox?.Text, out double z) || z < 8) z = 20.0;
                if (!double.TryParse(AlphaTextBox?.Text, out double alpha)) alpha = 20.0;
                if (!double.TryParse(ProfileShiftTextBox?.Text, out double x)) x = 0.0;

                Module = m;
                NumberOfTeeth = z;
                PressureAngle = alpha;
                ProfileShift = x;

                // Calculate dimensions
                double pitchDiameter = m * z;
                double pitchRadius = pitchDiameter / 2.0;
                double addendum = m * (1.0 + x);
                double dedendum = m * (1.25 - x);
                double outerRadius = pitchRadius + addendum;
                double rootRadius = pitchRadius - dedendum;
                double baseRadius = pitchRadius * Math.Cos(alpha * Math.PI / 180.0);

                // Update dimension labels
                if (PitchDiameterText != null)
                    PitchDiameterText.Text = $"{pitchDiameter:F2} mm";
                if (OuterDiameterText != null)
                    OuterDiameterText.Text = $"{outerRadius * 2:F2} mm";
                if (RootDiameterText != null)
                    RootDiameterText.Text = $"{rootRadius * 2:F2} mm";
                if (BaseDiameterText != null)
                    BaseDiameterText.Text = $"{baseRadius * 2:F2} mm";

                // Draw preview (round to integer for visualization)
                DrawGearPreview(pitchRadius, outerRadius, rootRadius, baseRadius, (int)Math.Round(z), alpha, x);
            }
            catch
            {
                // Ignore errors during preview update
            }
        }

        private void DrawGearPreview(double pitchRadius, double outerRadius, double rootRadius, 
                                     double baseRadius, int teeth, double pressureAngle, double profileShift)
        {
            PreviewCanvas.Children.Clear();

            // Calculate scale to fit canvas
            double maxRadius = outerRadius * 1.1; // Add 10% margin
            double scale = 180.0 / maxRadius; // Scale to fit 180 units radius in 400x400 canvas
            double centerX = 200;
            double centerY = 200;

            // Helper function to scale radius
            double ScaleRadius(double r) => r * scale;

            // Draw circles
            // Root circle (lightest)
            AddCircle(centerX, centerY, ScaleRadius(rootRadius), Brushes.LightGray, 1);
            
            // Base circle
            AddCircle(centerX, centerY, ScaleRadius(baseRadius), Brushes.LightBlue, 1);
            
            // Pitch circle (dashed)
            AddCircle(centerX, centerY, ScaleRadius(pitchRadius), Brushes.Blue, 1, true);
            
            // Outer circle
            AddCircle(centerX, centerY, ScaleRadius(outerRadius), Brushes.DarkGray, 1);

            // Draw simplified teeth
            double toothAngle = 360.0 / teeth;
            for (int i = 0; i < teeth; i++)
            {
                double angle = i * toothAngle;
                DrawTooth(centerX, centerY, angle, toothAngle, 
                         ScaleRadius(rootRadius), ScaleRadius(baseRadius), 
                         ScaleRadius(pitchRadius), ScaleRadius(outerRadius),
                         pressureAngle);
            }

            // Draw center point
            AddCircle(centerX, centerY, 3, Brushes.Red, 0);

            // Add labels
            AddLabel("Root", centerX + ScaleRadius(rootRadius) + 10, centerY, Brushes.Gray);
            AddLabel("Base", centerX + ScaleRadius(baseRadius) + 10, centerY, Brushes.DarkBlue);
            AddLabel("Pitch", centerX + ScaleRadius(pitchRadius) + 10, centerY, Brushes.Blue);
            AddLabel("Outer", centerX + ScaleRadius(outerRadius) + 10, centerY, Brushes.Black);
        }

        private void DrawTooth(double centerX, double centerY, double startAngle, double toothSpan,
                              double rootR, double baseR, double pitchR, double outerR, double pressureAngle)
        {
            // Simplified tooth profile as trapezoid
            double halfToothAngle = toothSpan / 4.0; // Approximate tooth thickness
            
            double angle1 = (startAngle - halfToothAngle) * Math.PI / 180.0;
            double angle2 = (startAngle + halfToothAngle) * Math.PI / 180.0;

            // Points at different radii
            Point p1Root = new Point(centerX + rootR * Math.Sin(angle1), centerY - rootR * Math.Cos(angle1));
            Point p2Root = new Point(centerX + rootR * Math.Sin(angle2), centerY - rootR * Math.Cos(angle2));
            Point p1Outer = new Point(centerX + outerR * Math.Sin(angle1), centerY - outerR * Math.Cos(angle1));
            Point p2Outer = new Point(centerX + outerR * Math.Sin(angle2), centerY - outerR * Math.Cos(angle2));

            // Draw tooth profile
            var tooth = new Polygon();
            tooth.Points.Add(p1Root);
            tooth.Points.Add(p1Outer);
            tooth.Points.Add(p2Outer);
            tooth.Points.Add(p2Root);
            tooth.Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(100, 100, 100, 100));
            tooth.Stroke = Brushes.DarkGray;
            tooth.StrokeThickness = 0.5;

            PreviewCanvas.Children.Add(tooth);
        }

        private void AddCircle(double x, double y, double radius, Brush stroke, double thickness, bool dashed = false)
        {
            var circle = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Stroke = stroke,
                StrokeThickness = thickness
            };

            if (dashed)
            {
                circle.StrokeDashArray = new DoubleCollection { 4, 2 };
            }

            Canvas.SetLeft(circle, x - radius);
            Canvas.SetTop(circle, y - radius);

            PreviewCanvas.Children.Add(circle);
        }

        private void AddLabel(string text, double x, double y, Brush color)
        {
            var label = new TextBlock
            {
                Text = text,
                Foreground = color,
                FontSize = 10,
                FontWeight = FontWeights.Bold
            };

            Canvas.SetLeft(label, x);
            Canvas.SetTop(label, y - 7);

            PreviewCanvas.Children.Add(label);
        }

        #endregion

        #region Button Handlers

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate inputs
            if (!double.TryParse(ModuleTextBox.Text, out double module) || module <= 0)
            {
                MessageBox.Show("Please enter a valid Module (m)", "Invalid Input",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(TeethTextBox.Text, out double teeth) || teeth < 8)
            {
                MessageBox.Show("Please enter a valid Number of Teeth (minimum 8)", "Invalid Input",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(AlphaTextBox.Text, out double alpha))
            {
                MessageBox.Show("Please enter a valid Pressure Angle", "Invalid Input",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(ProfileShiftTextBox.Text, out double shift))
            {
                MessageBox.Show("Please enter a valid Profile Shift", "Invalid Input",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Store values
            Module = module;
            NumberOfTeeth = teeth;
            PressureAngle = alpha;
            ProfileShift = shift;

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        #endregion

        public PdmObjectId GetDefaultTemplate()
        {
            return _defaultTemplate;
        }
    }
}
