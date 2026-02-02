using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace InvoluteOfCircle
{
    /// <summary>
    /// Interaction logic for GearParametersDialog.xaml
    /// </summary>
    public partial class GearParametersDialog : Window
    {
        public double Module { get; private set; }
        public int NumberOfTeeth { get; private set; }
        public double PressureAngle { get; private set; }
        public double ProfileShift { get; private set; }
        public bool GenerateCompletGear { get; private set; }

        public GearParametersDialog()
        {
            InitializeComponent();
            
            //Initialize with default values
            Module = 2.0;
            NumberOfTeeth = 20;
            PressureAngle = 20.0;
            ProfileShift = 0.0;
            GenerateCompletGear = false;

            //Set initial slider values explicitly
            ModuleSlider.Value = Module;
            TeethSlider.Value = NumberOfTeeth;
            PressureAngleTextBox.Text = PressureAngle.ToString("F1");

            //Update calculations and preview after controls are initialized
            Loaded += (s, e) =>
            {
                UpdateCalculations();
                UpdatePreview();
            };
        }

        /// <summary>
        /// Handles parameter value changes
        /// </summary>
        private void Parameter_Changed(object sender, RoutedEventArgs e)
        {
            UpdateCalculations();
            UpdatePreview();
        }

        /// <summary>
        /// Handles module text box changes
        /// </summary>
        private void ModuleTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (double.TryParse(ModuleTextBox.Text, out double value))
            {
                if (value >= ModuleSlider.Minimum && value <= ModuleSlider.Maximum)
                {
                    ModuleSlider.Value = value;
                }
            }
        }

        /// <summary>
        /// Handles teeth text box changes
        /// </summary>
        private void TeethTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(TeethTextBox.Text, out int value))
            {
                if (value >= TeethSlider.Minimum && value <= TeethSlider.Maximum)
                {
                    TeethSlider.Value = value;
                }
            }
        }

        /// <summary>
        /// Handles pressure angle text box changes
        /// </summary>
        private void PressureAngleTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (double.TryParse(PressureAngleTextBox.Text, out double value))
            {
                UpdateCalculations();
                UpdatePreview();
            }
        }

        /// <summary>
        /// Handles profile shift text box changes
        /// </summary>
        private void ProfileShiftTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (double.TryParse(ProfileShiftTextBox.Text, out double value))
            {
                if (value >= ProfileShiftSlider.Minimum && value <= ProfileShiftSlider.Maximum)
                {
                    ProfileShiftSlider.Value = value;
                }
            }
        }

        /// <summary>
        /// Handles profile shift checkbox changes
        /// </summary>
        private void ProfileShiftCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            if (ProfileShiftPanel != null)
            {
                ProfileShiftPanel.IsEnabled = ProfileShiftCheckBox.IsChecked == true;
                if (ProfileShiftCheckBox.IsChecked == false)
                {
                    ProfileShiftSlider.Value = 0;
                    ProfileShiftTextBox.Text = "0";
                }
                UpdateCalculations();
                UpdatePreview();
            }
        }

        /// <summary>
        /// Updates calculated dimensions
        /// </summary>
        private void UpdateCalculations()
        {
            //Return early if controls not yet initialized
            if (ModuleSlider == null || TeethSlider == null || PressureAngleTextBox == null)
                return;

            //Get current values
            Module = ModuleSlider.Value;
            NumberOfTeeth = (int)TeethSlider.Value;
            
            //Get pressure angle from combo or textbox
            if (double.TryParse(PressureAngleTextBox.Text, out double pressureAngle))
            {
                PressureAngle = pressureAngle;
            }
            
            ProfileShift = ProfileShiftCheckBox?.IsChecked == true ? ProfileShiftSlider.Value : 0.0;

            //Update text boxes
            if (ModuleTextBox != null)
                ModuleTextBox.Text = Module.ToString("F1");
            if (TeethTextBox != null)
                TeethTextBox.Text = NumberOfTeeth.ToString();
            if (PressureAngleTextBox != null)
                PressureAngleTextBox.Text = PressureAngle.ToString("F1");
            if (ProfileShiftTextBox != null)
                ProfileShiftTextBox.Text = ProfileShift.ToString("F2");

            //Calculate gear dimensions
            double pitchDiameter = Module * NumberOfTeeth;
            double pitchRadius = pitchDiameter / 2.0;
            double addendum = Module * (1.0 + ProfileShift);
            double dedendum = Module * (1.25 - ProfileShift);
            double baseRadius = pitchRadius * Math.Cos(PressureAngle * Math.PI / 180.0);
            double outerDiameter = pitchDiameter + (2 * addendum);
            double rootDiameter = pitchDiameter - (2 * dedendum);

            //Update display
            if (PitchDiameterText != null)
            {
                PitchDiameterText.Text = $"{pitchDiameter:F2} mm";
                BaseDiameterText.Text = $"{baseRadius * 2:F2} mm";
                OuterDiameterText.Text = $"{outerDiameter:F2} mm";
                RootDiameterText.Text = $"{rootDiameter:F2} mm";
                AddendumText.Text = $"{addendum:F2} mm";
                DedendumText.Text = $"{dedendum:F2} mm";
            }
        }

        /// <summary>
        /// Updates the preview canvas with gear profile
        /// </summary>
        private void UpdatePreview()
        {
            if (PreviewCanvas == null) return;

            PreviewCanvas.Children.Clear();

            double canvasWidth = PreviewCanvas.ActualWidth > 0 ? PreviewCanvas.ActualWidth : 300;
            double canvasHeight = PreviewCanvas.ActualHeight > 0 ? PreviewCanvas.ActualHeight : 400;
            
            if (canvasWidth < 10 || canvasHeight < 10) return;

            double centerX = canvasWidth / 2;
            double centerY = canvasHeight / 2;

            //Calculate gear dimensions
            double pitchDiameter = Module * NumberOfTeeth;
            double pitchRadius = pitchDiameter / 2.0;
            double addendum = Module * (1.0 + ProfileShift);
            double dedendum = Module * (1.25 - ProfileShift);
            double outerRadius = pitchRadius + addendum;
            double rootRadius = pitchRadius - dedendum;

            //Calculate scale to fit in canvas
            double maxRadius = outerRadius * 1.1;
            double scale = Math.Min(canvasWidth, canvasHeight) / (2 * maxRadius);

            //Draw reference circles
            DrawCircle(PreviewCanvas, centerX, centerY, rootRadius * scale, Brushes.LightGray, 1, true);
            DrawCircle(PreviewCanvas, centerX, centerY, pitchRadius * scale, Brushes.Blue, 1, true);
            DrawCircle(PreviewCanvas, centerX, centerY, outerRadius * scale, Brushes.Red, 1, true);

            //Draw a simplified gear tooth representation
            DrawSimplifiedTeeth(PreviewCanvas, centerX, centerY, rootRadius * scale, 
                               pitchRadius * scale, outerRadius * scale, NumberOfTeeth);

            //Update info text
            PreviewInfoText.Text = $"Preview: {NumberOfTeeth} teeth\nModule: {Module:F1}mm, PD: {pitchDiameter:F1}mm";
        }

        /// <summary>
        /// Draws a circle on the canvas
        /// </summary>
        private void DrawCircle(Canvas canvas, double cx, double cy, double radius, 
                               Brush stroke, double thickness, bool dashed)
        {
            Ellipse circle = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Stroke = stroke,
                StrokeThickness = thickness
            };

            if (dashed)
            {
                circle.StrokeDashArray = new DoubleCollection { 2, 2 };
            }

            Canvas.SetLeft(circle, cx - radius);
            Canvas.SetTop(circle, cy - radius);
            canvas.Children.Add(circle);
        }

        /// <summary>
        /// Draws simplified tooth representation
        /// </summary>
        private void DrawSimplifiedTeeth(Canvas canvas, double cx, double cy, 
                                        double rootRadius, double pitchRadius, 
                                        double outerRadius, int teeth)
        {
            double toothAngle = 360.0 / teeth;
            double toothHalfAngle = toothAngle / 4.0; // Simplified tooth width

            for (int i = 0; i < teeth; i++)
            {
                double angle = i * toothAngle;
                
                //Draw simplified tooth profile
                PathGeometry tooth = new PathGeometry();
                PathFigure figure = new PathFigure();

                //Start at root circle (right side)
                double angleRad1 = (angle + toothHalfAngle) * Math.PI / 180.0;
                Point p1 = new Point(
                    cx + rootRadius * Math.Cos(angleRad1),
                    cy + rootRadius * Math.Sin(angleRad1));
                figure.StartPoint = p1;

                //Line to outer circle (right side)
                double angleRad2 = (angle + toothHalfAngle * 0.7) * Math.PI / 180.0;
                Point p2 = new Point(
                    cx + outerRadius * Math.Cos(angleRad2),
                    cy + outerRadius * Math.Sin(angleRad2));
                figure.Segments.Add(new LineSegment(p2, true));

                //Arc across tooth tip
                double angleRad3 = (angle - toothHalfAngle * 0.7) * Math.PI / 180.0;
                Point p3 = new Point(
                    cx + outerRadius * Math.Cos(angleRad3),
                    cy + outerRadius * Math.Sin(angleRad3));
                figure.Segments.Add(new ArcSegment(p3, new Size(outerRadius, outerRadius), 
                                   0, false, SweepDirection.Counterclockwise, true));

                //Line back to root circle (left side)
                double angleRad4 = (angle - toothHalfAngle) * Math.PI / 180.0;
                Point p4 = new Point(
                    cx + rootRadius * Math.Cos(angleRad4),
                    cy + rootRadius * Math.Sin(angleRad4));
                figure.Segments.Add(new LineSegment(p4, true));

                //Arc along root to next tooth
                double nextAngleRad = ((i + 1) * toothAngle + toothHalfAngle) * Math.PI / 180.0;
                Point p5 = new Point(
                    cx + rootRadius * Math.Cos(nextAngleRad),
                    cy + rootRadius * Math.Sin(nextAngleRad));
                figure.Segments.Add(new ArcSegment(p5, new Size(rootRadius, rootRadius), 
                                   0, false, SweepDirection.Clockwise, true));

                tooth.Figures.Add(figure);

                Path toothPath = new Path
                {
                    Data = tooth,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1.5,
                    Fill = new SolidColorBrush(Color.FromArgb(40, 33, 150, 243))
                };

                canvas.Children.Add(toothPath);
            }
        }

        /// <summary>
        /// Handles window loaded event
        /// </summary>
        protected override void OnContentRendered(EventArgs e)
        {
            base.OnContentRendered(e);
            UpdatePreview(); // Update preview after window is rendered
        }

        /// <summary>
        /// Handles Generate Complete Gear button click
        /// </summary>
        private void GenerateCompleteGear_Click(object sender, RoutedEventArgs e)
        {
            GenerateCompletGear = true;
            DialogResult = true;
            Close();
        }

        /// <summary>
        /// Handles Generate Single Tooth button click
        /// </summary>
        private void GenerateSingleTooth_Click(object sender, RoutedEventArgs e)
        {
            GenerateCompletGear = false;
            DialogResult = true;
            Close();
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
