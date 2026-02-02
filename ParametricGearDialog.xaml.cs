using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using TopSolid.Kernel.Automating;

namespace InvoluteOfCircle
{
    public partial class ParametricGearDialog : Window
    {
        public double Module { get; private set; }
        public int NumberOfTeeth { get; private set; }
        public double PressureAngle { get; private set; }
        public double ProfileShift { get; private set; }
        public string TemplatePath { get; private set; }
        public PdmObjectId TemplateDocument { get; private set; }
        public DocumentId CreatedDocument { get; private set; }
        public bool UseTemplate { get; private set; }

        private PdmObjectId _selectedProject;
        private Dictionary<string, ElementId> _templateParameters;

        public ParametricGearDialog()
        {
            InitializeComponent();
            
            Module = 2.0;
            NumberOfTeeth = 20;
            PressureAngle = 20.0;
            ProfileShift = 0.0;
            TemplatePath = "GearTemplate";
            TemplateDocument = PdmObjectId.Empty;
            CreatedDocument = DocumentId.Empty;
            UseTemplate = true;
            _templateParameters = new Dictionary<string, ElementId>();
        }

        public void SetSelectedProject(PdmObjectId projectId)
        {
            _selectedProject = projectId;
        }

        private void TemplateOption_Changed(object sender, RoutedEventArgs e)
        {
            if (TemplatePanel != null)
            {
                TemplatePanel.IsEnabled = UseTemplateRadio?.IsChecked == true;
            }
        }

        private void BrowseTemplate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Create template browser dialog
                TemplateBrowserDialog browserDialog = new TemplateBrowserDialog();
                browserDialog.Owner = this;

                if (browserDialog.ShowDialog() == true)
                {
                    // Get selected template
                    TemplateDocument = browserDialog.SelectedDocument;
                    TemplatePath = browserDialog.SelectedDocumentName;
                    
                    // Update text box with selected template name
                    TemplatePathTextBox.Text = TemplatePath;

                    // Try to create document from template and read parameters
                    if (!_selectedProject.IsEmpty)
                    {
                        try
                        {
                            CreateDocumentFromTemplateAndReadParameters();
                            
                            // Show success message
                            MessageBox.Show(
                                $"Template document created: {TemplatePath}\n\n" +
                                (_templateParameters.Count > 0 ? 
                                    $"Found {_templateParameters.Count} parameters:\n" +
                                    string.Join(", ", _templateParameters.Keys) + "\n\n" +
                                    "Values have been loaded from the template.\n" +
                                    "Modify them below as needed." :
                                    "Document created but no parameters found.\n" +
                                    "Enter parameter values manually."),
                                "Template Selected",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                        }
                        catch (Exception ex)
                        {
                            // Error already shown in CreateDocumentFromTemplateAndReadParameters
                            System.Diagnostics.Debug.WriteLine($"Template processing error: {ex.Message}");
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            $"Template selected: {TemplatePath}\n\n" +
                            "Document will be created when you click\n" +
                            "'Create Parametric Gear'",
                            "Template Selected",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error browsing templates:\n\n{ex.Message}\n\n" +
                    "Make sure you are connected to TopSolid.",
                    "Browse Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CreateDocumentFromTemplateAndReadParameters()
        {
            if (TemplateDocument.IsEmpty || _selectedProject.IsEmpty)
                return;

            try
            {
                // Create new document from template
                PdmObjectId newDocPdm = TopSolidHost.Pdm.CreateDocumentWithTemplate(_selectedProject, TemplateDocument);
                
                if (newDocPdm.IsEmpty)
                {
                    throw new Exception("Failed to create document from template");
                }

                // Get and open the document
                CreatedDocument = TopSolidHost.Documents.GetDocument(newDocPdm);
                DocumentId tempDoc = CreatedDocument;
                TopSolidHost.Documents.Open(ref tempDoc);
                CreatedDocument = tempDoc;

                // Try to read parameters from the document
                try
                {
                    ReadParametersFromDocument();
                }
                catch (Exception paramEx)
                {
                    // If parameter reading fails, show warning but continue
                    MessageBox.Show(
                        $"Template selected but could not read parameters:\n\n{paramEx.Message}\n\n" +
                        "The document has been created from the template.\n" +
                        "You can enter parameter values manually.\n\n" +
                        "Note: Make sure your template has parameters named:\n" +
                        "m, z, alpha, x",
                        "Parameter Reading Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    
                    // Keep the created document, but parameters will be entered manually
                }
            }
            catch (Exception ex)
            {
                // Document creation failed
                CreatedDocument = DocumentId.Empty;
                throw new Exception($"Failed to create document from template: {ex.Message}");
            }
        }

        private void ReadParametersFromDocument()
        {
            if (CreatedDocument.IsEmpty)
                return;

            try
            {
                // Get all parameters from the document
                List<ElementId> docParams = TopSolidHost.Parameters.GetParameters(CreatedDocument);
                _templateParameters.Clear();

                // Find gear parameters by name
                foreach (ElementId param in docParams)
                {
                    try
                    {
                        string paramName = TopSolidHost.Elements.GetName(param);
                        ParameterType paramType = TopSolidHost.Parameters.GetParameterType(param);
                        
                        switch (paramName.ToLower())
                        {
                            case "m":
                                if (paramType == ParameterType.Real)
                                {
                                    _templateParameters["m"] = param;
                                    // Get value and convert from SI to mm
                                    double moduleValue = TopSolidHost.Parameters.GetRealValue(param);
                                    // Assume it's in meters (SI), convert to mm
                                    Module = moduleValue * 1000.0; // SI meters to mm
                                    ModuleTextBox.Text = Module.ToString("F1");
                                }
                                break;

                            case "z":
                                if (paramType == ParameterType.Integer)
                                {
                                    _templateParameters["z"] = param;
                                    NumberOfTeeth = TopSolidHost.Parameters.GetIntegerValue(param);
                                    TeethTextBox.Text = NumberOfTeeth.ToString();
                                }
                                break;

                            case "alpha":
                                if (paramType == ParameterType.Real)
                                {
                                    _templateParameters["alpha"] = param;
                                    double alphaValue = TopSolidHost.Parameters.GetRealValue(param);
                                    // Assume it's in radians (SI), convert to degrees
                                    PressureAngle = alphaValue * 180.0 / Math.PI;
                                    // Update combo box selection based on value
                                    UpdatePressureAngleCombo(PressureAngle);
                                }
                                break;

                            case "x":
                                if (paramType == ParameterType.Real)
                                {
                                    _templateParameters["x"] = param;
                                    ProfileShift = TopSolidHost.Parameters.GetRealValue(param);
                                    ProfileShiftTextBox.Text = ProfileShift.ToString("F2");
                                }
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Skip parameters that can't be read
                        System.Diagnostics.Debug.WriteLine($"Could not read parameter: {ex.Message}");
                    }
                }

                // Update calculated dimensions
                UpdateCalculatedDimensions();
                
                // Show success message if parameters were found
                if (_templateParameters.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"Successfully read {_templateParameters.Count} parameters from template");
                }
                else
                {
                    throw new Exception("No gear parameters (m, z, alpha, x) found in template");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error reading parameters: {ex.Message}");
            }
        }

        private void UpdatePressureAngleCombo(double angle)
        {
            // Try to match combo box items
            if (Math.Abs(angle - 14.5) < 0.1)
                PressureAngleCombo.SelectedIndex = 0;
            else if (Math.Abs(angle - 20.0) < 0.1)
                PressureAngleCombo.SelectedIndex = 1;
            else if (Math.Abs(angle - 25.0) < 0.1)
                PressureAngleCombo.SelectedIndex = 2;
        }

        private void Parameter_Changed(object sender, TextChangedEventArgs e)
        {
            // Update preview when any parameter changes
            try
            {
                if (double.TryParse(ModuleTextBox?.Text, out double m) && m > 0 &&
                    int.TryParse(TeethTextBox?.Text, out int z) && z > 0 &&
                    double.TryParse(ProfileShiftTextBox?.Text, out double x))
                {
                    // Get pressure angle from combo
                    double alpha = 20.0;
                    if (PressureAngleCombo?.SelectedItem is ComboBoxItem selectedItem)
                    {
                        double.TryParse(selectedItem.Content.ToString(), out alpha);
                    }
                    
                    Module = m;
                    NumberOfTeeth = z;
                    PressureAngle = alpha;
                    ProfileShift = x;
                    
                    UpdateCalculatedDimensions();
                }
            }
            catch
            {
                // Ignore errors during typing
            }
        }

        private void Parameter_ComboChanged(object sender, SelectionChangedEventArgs e)
        {
            // Trigger same update as text changed
            Parameter_Changed(sender, null);
        }

        private void UpdateCalculatedDimensions()
        {
            // Check if preview control exists
            if (PreviewInfoText == null)
                return;

            double pitchDiameter = Module * NumberOfTeeth;
            double pitchRadius = pitchDiameter / 2.0;
            double addendum = Module * (1.0 + ProfileShift);
            double dedendum = Module * (1.25 - ProfileShift);
            double baseRadius = pitchRadius * Math.Cos(PressureAngle * Math.PI / 180.0);
            double outerDiameter = pitchDiameter + (2 * addendum);
            double rootDiameter = pitchDiameter - (2 * dedendum);

            // Update preview text
            PreviewInfoText.Text = 
                $"Template Parameters:\n" +
                $"Module: {Module:F2}mm\n" +
                $"Teeth: {NumberOfTeeth}\n" +
                $"Pressure Angle: {PressureAngle:F1}°\n" +
                $"Profile Shift: {ProfileShift:F2}\n\n" +
                $"Calculated:\n" +
                $"Pitch Ø: {pitchDiameter:F2}mm\n" +
                $"Outer Ø: {outerDiameter:F2}mm\n" +
                $"Root Ø: {rootDiameter:F2}mm";
        }

        private void CreateGear_Click(object sender, RoutedEventArgs e)
        {
            // Validate inputs
            if (!double.TryParse(ModuleTextBox.Text, out double module) || module <= 0)
            {
                MessageBox.Show("Please enter a valid Module (m)", "Invalid Input",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TeethTextBox.Text, out int teeth) || teeth < 8)
            {
                MessageBox.Show("Please enter a valid Number of Teeth (minimum 8)", "Invalid Input",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(ProfileShiftTextBox.Text, out double profileShift))
            {
                MessageBox.Show("Please enter a valid Profile Shift", "Invalid Input",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Check if template is selected when using template mode
            if (UseTemplateRadio.IsChecked == true && TemplateDocument.IsEmpty)
            {
                var result = MessageBox.Show(
                    "No template document selected.\n\n" +
                    "Do you want to browse for a template now?",
                    "No Template Selected",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    BrowseTemplate_Click(sender, e);
                    return;
                }
            }

            // Get pressure angle
            double pressureAngle = 20.0;
            if (PressureAngleCombo?.SelectedItem is ComboBoxItem selectedItem)
            {
                if (double.TryParse(selectedItem.Content.ToString(), out double angle))
                {
                    pressureAngle = angle;
                }
            }

            // Store values
            Module = module;
            NumberOfTeeth = teeth;
            PressureAngle = pressureAngle;
            ProfileShift = profileShift;
            UseTemplate = UseTemplateRadio.IsChecked == true;

            // Show confirmation
            string method = UseTemplate ? 
                (CreatedDocument.IsEmpty ? "template (will create)" : "template (created)") : 
                "direct creation";
            
            var confirmResult = MessageBox.Show(
                $"Update gear parameters?\n\n" +
                $"Method: {method}\n\n" +
                $"Parameters:\n" +
                $"• m (module) = {Module} mm\n" +
                $"• z (teeth) = {NumberOfTeeth}\n" +
                $"• α (alpha) = {PressureAngle}°\n" +
                $"• x (shift) = {ProfileShift}\n\n" +
                (CreatedDocument.IsEmpty ? 
                 "A new document will be created from the template." :
                 "The parameters in the created document will be updated."),
                "Confirm Gear Creation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmResult == MessageBoxResult.Yes)
            {
                DialogResult = true;
                Close();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            // If we created a document but user cancelled, we might want to close it
            // For now, just close the dialog
            DialogResult = false;
            Close();
        }

        public Dictionary<string, ElementId> GetTemplateParameters()
        {
            return _templateParameters;
        }
    }
}
