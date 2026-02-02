using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TopSolid.Kernel.Automating;
using TopSolid.Cad.Design.Automating;
using TopSolid.Cad.Drafting.Automating;
using TopSolid.Cad.Electrode.Automating;
using TopSolid.Cam.NC.Kernel.Automating;

namespace InvoluteOfCircle
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TopSolidHostInstance _topSolidHostInstance;
        private IApplication _application;
        private bool _isConnected = false;
        private PdmObjectId _selectedProject;
        private DocumentId _currentDocument;
        private bool _defaultTemplateLoaded = false;

        public MainWindow()
        {
            InitializeComponent();
            LogMessage("Application started.");
            LogMessage("Click 'Connect' to connect to TopSolid.");
        }

        /// <summary>
        /// Logs a message to the log text box with timestamp.
        /// /// </summary>
        /// <param name="message">The message to log.</param>
        private void LogMessage(string message)
        {
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            LogTextBox.AppendText($"[{timestamp}] {message}\n");
            LogTextBox.ScrollToEnd();
        }

        private void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("Attempting to connect to TopSolid...");
            
            try
            {
                // TopSolid 호스트와 연결
                if (!TopSolidHost.IsConnected)
                {
                    LogMessage("Connecting to TopSolid Host...");
                    if (!TopSolidHost.Connect())
                    {
                        throw new Exception("Failed to connect to TopSolid Host");
                    }
                    LogMessage("✓ TopSolid Host connected");
                }

                // 각 호스트 연결
                if (!TopSolidDesignHost.IsConnected)
                {
                    LogMessage("Connecting to Design Host...");
                    TopSolidDesignHost.Connect();
                    LogMessage("✓ Design Host connected");
                }

                if (!TopSolidCamHost.IsConnected)
                {
                    LogMessage("Connecting to CAM Host...");
                    TopSolidCamHost.Connect();
                    LogMessage("✓ CAM Host connected");
                }

                if (!TopSolidDraftingHost.IsConnected)
                {
                    LogMessage("Connecting to Drafting Host...");
                    TopSolidDraftingHost.Connect();
                    LogMessage("✓ Drafting Host connected");
                }

                if (!TopSolidElectrodeHost.IsConnected)
                {
                    LogMessage("Connecting to Electrode Host...");
                    TopSolidElectrodeHost.Connect();
                    LogMessage("✓ Electrode Host connected");
                }

                // Get TopSolid instance
                _topSolidHostInstance = TopSolidHost.HostInstance;
                
                if (_topSolidHostInstance != null)
                {
                    _application = _topSolidHostInstance.Application;
                    
                    if (_application != null)
                    {
                        _isConnected = true;
                        ConnectionIndicator.Fill = new SolidColorBrush(Colors.LimeGreen);
                        ConnectionStatusText.Text = "Connected";
                        ConnectButton.IsEnabled = false;
                        DisconnectButton.IsEnabled = true;
                        RefreshProjectsButton.IsEnabled = true;
                        CreateDocumentButton.IsEnabled = true;
                        UseEditedButton.IsEnabled = true;
                        
                        LogMessage("✓ Successfully connected to TopSolid!");
                        LogMessage($"  Host: {_topSolidHostInstance.HostAddress}:{_topSolidHostInstance.HostPort}");
                        LogMessage($"  Client: {_topSolidHostInstance.ClientAddress}:{_topSolidHostInstance.ClientPort}");
                        VersionInfoText.Text = "Connection established. Click 'Check Version' for details.";
                        
                        //Automatically refresh projects
                        RefreshProjects();
                        
                        // Try to load default template
                        TryLoadDefaultTemplate();
                    }
                    else
                    {
                        throw new Exception("Application interface is null");
                    }
                }
                else
                {
                    throw new Exception("TopSolid host instance not found");
                }
            }
            catch (Exception ex)
            {
                _isConnected = false;
                ConnectionIndicator.Fill = new SolidColorBrush(Colors.Red);
                ConnectionStatusText.Text = "Connection Failed";
                ConnectButton.IsEnabled = true;
                DisconnectButton.IsEnabled = false;
                
                LogMessage($"✗ Connection failed: {ex.Message}");
                LogMessage("  Make sure TopSolid is running before connecting.");
                VersionInfoText.Text = "";
                
                MessageBox.Show(
                    "Could not connect to TopSolid.\n\n" +
                    "Please ensure:\n" +
                    "1. TopSolid is running\n" +
                    "2. You have proper permissions\n" +
                    "3. TopSolid automation is enabled\n\n" +
                    $"Error: {ex.Message}",
                    "Connection Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private void DisconnectButton_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("Disconnecting from TopSolid...");
            
            try
            {
                // Disconnect all hosts
                if (TopSolidHost.IsConnected)
                {
                    TopSolidHost.Disconnect();
                    LogMessage("✓ TopSolid Host disconnected");
                }

                if (TopSolidDesignHost.IsConnected)
                {
                    TopSolidDesignHost.Disconnect();
                    LogMessage("✓ Design Host disconnected");
                }

                if (TopSolidCamHost.IsConnected)
                {
                    TopSolidCamHost.Disconnect();
                    LogMessage("✓ CAM Host disconnected");
                }

                if (TopSolidDraftingHost.IsConnected)
                {
                    TopSolidDraftingHost.Disconnect();
                    LogMessage("✓ Drafting Host disconnected");
                }

                if (TopSolidElectrodeHost.IsConnected)
                {
                    TopSolidElectrodeHost.Disconnect();
                    LogMessage("✓ Electrode Host disconnected");
                }

                // Reset state
                _isConnected = false;
                _application = null;
                _topSolidHostInstance = null;
                _currentDocument = DocumentId.Empty;
                _selectedProject = PdmObjectId.Empty;
                
                // Update UI
                ConnectionIndicator.Fill = new SolidColorBrush(Colors.Gray);
                ConnectionStatusText.Text = "Disconnected";
                ConnectButton.IsEnabled = true;
                DisconnectButton.IsEnabled = false;
                CreateParametricGearButton.IsEnabled = false;
                RefreshProjectsButton.IsEnabled = false;
                CreateDocumentButton.IsEnabled = false;
                OpenDocumentButton.IsEnabled = false;
                UseEditedButton.IsEnabled = false;
                
                ProjectsListBox.Items.Clear();
                DocumentsListBox.Items.Clear();
                CurrentDocumentText.Text = "No document selected";
                
                TopSolidVersionText.Text = "TopSolid Version: --";
                ApiVersionText.Text = "API Version: --";
                BuildNumberText.Text = "Build: --";
                VersionInfoText.Text = "";
                
                LogMessage("✓ Successfully disconnected from TopSolid");
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Error during disconnection: {ex.Message}");
                MessageBox.Show($"Error while disconnecting:\n{ex.Message}", 
                    "Disconnect Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Handles the Click event of the RefreshProjectsButton control.
        /// </summary>
        private void RefreshProjectsButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshProjects();
        }

        /// <summary>
        /// Refreshes the projects list.
        /// /// </summary>
        private void RefreshProjects()
        {
            if (!_isConnected)
                return;

            try
            {
                LogMessage("Refreshing projects list...");
                ProjectsListBox.Items.Clear();
                DocumentsListBox.Items.Clear();

                //Get all projects but not libraries
                List<PdmObjectId> projectList = TopSolidHost.Pdm.GetProjects(true, false);

                //Fill listBoxProject of all projects
                foreach (PdmObjectId pdmObjectId in projectList)
                {
                    string projectName = TopSolidHost.Pdm.GetName(pdmObjectId);
                    ProjectsListBox.Items.Add(projectName);
                }

                LogMessage($"✓ Found {projectList.Count} project(s)");
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Error refreshing projects: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the ProjectsListBox control.
        /// </summary>
        private void ProjectsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProjectsListBox.SelectedItem == null)
                return;

            try
            {
                DocumentsListBox.Items.Clear();

                //Get the selected project
                string selectedProjectName = ProjectsListBox.SelectedItem.ToString();
                List<PdmObjectId> projectList = TopSolidHost.Pdm.SearchProjectByName(selectedProjectName);
                _selectedProject = projectList.First();

                LogMessage($"Selected project: {selectedProjectName}");

                //Get all documents using DocumentManager
                List<PdmObjectId> allDocuments = DocumentManager.GetAllSubDocuments(_selectedProject);

                //Add documents with type information
                foreach (PdmObjectId docId in allDocuments)
                {
                    string documentName = TopSolidHost.Pdm.GetName(docId);
                    DocumentType docType = DocumentManager.GetDocumentType(docId);
                    string displayName = $"{documentName} ({docType})";
                    DocumentsListBox.Items.Add(displayName);
                }

                LogMessage($"  Found {allDocuments.Count} document(s)");
                OpenDocumentButton.IsEnabled = false;
                
                // Try to load default template for this project
                if (!_defaultTemplateLoaded)
                {
                    TryLoadDefaultTemplate();
                }
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Error loading documents: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets all sub documents of a folder recursively.
        /// /// </summary>
        /// <param name="folderId">The folder identifier.</param>
        private void GetAllSubDocuments(PdmObjectId folderId)
        {
            List<PdmObjectId> outFoldersList;
            List<PdmObjectId> outDocumentList;
            
            //Get all documents and all folders of the first level
            TopSolidHost.Pdm.GetConstituents(folderId, out outFoldersList, out outDocumentList);

            //Get all documents of the first level
            foreach (PdmObjectId objectId in outDocumentList)
            {
                string documentName = TopSolidHost.Pdm.GetName(objectId);
                DocumentsListBox.Items.Add(documentName);
            }

            //Redo the method to get all sub sub documents
            foreach (PdmObjectId objectId in outFoldersList)
            {
                GetAllSubDocuments(objectId);
            }
        }

        /// <summary>
        /// Handles the SelectedIndexChanged event of the DocumentsListBox control.
        /// </summary>
        private void DocumentsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DocumentsListBox.SelectedItem != null)
            {
                OpenDocumentButton.IsEnabled = true;
            }
        }

        /// <summary>
        /// Handles the Click event of the CreateDocumentButton control.
        /// </summary>
        private void CreateDocumentButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProject.IsEmpty)
            {
                MessageBox.Show("Please select a project first.", "No Project Selected", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                LogMessage("Creating new Part document...");

                //Create a new part document using DocumentManager
                PdmObjectId createdDocPdm = DocumentManager.CreateDocument(_selectedProject, DocumentType.Part, true);

                if (createdDocPdm.IsEmpty)
                {
                    throw new Exception("Failed to create document");
                }

                //Get the document
                _currentDocument = TopSolidHost.Documents.GetDocument(createdDocPdm);

                //Open the document
                TopSolidHost.Documents.Open(ref _currentDocument);

                string documentName = TopSolidHost.Documents.GetName(_currentDocument);
                CurrentDocumentText.Text = $"Current: {documentName}";
                CreateParametricGearButton.IsEnabled = true;
                OperationHintText.Text = "(Ready to create parametric gear)";

                LogMessage($"✓ Document created and opened: {documentName}");
                LogMessage($"  Type: Part (.TopPrt)");
                
                //Refresh documents list
                if (ProjectsListBox.SelectedItem != null)
                {
                    int previousSelection = ProjectsListBox.SelectedIndex;
                    ProjectsListBox_SelectionChanged(null, null);
                    ProjectsListBox.SelectedIndex = previousSelection;
                }
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Error creating document: {ex.Message}");
                MessageBox.Show($"Error creating document:\n{ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Click event of the OpenDocumentButton control.
        /// </summary>
        private void OpenDocumentButton_Click(object sender, RoutedEventArgs e)
        {
            if (DocumentsListBox.SelectedItem == null)
                return;

            try
            {
                LogMessage("Opening selected document...");

                //Get the selected document name (remove type suffix)
                string selectedDisplay = DocumentsListBox.SelectedItem.ToString();
                string selectedDocName = selectedDisplay.Split('(')[0].Trim();

                //Get the PdmObjectId of the selected document
                PdmObjectId pdmObject = TopSolidHost.Pdm.SearchDocumentByName(_selectedProject, selectedDocName).First();

                //Get document type
                DocumentType docType = DocumentManager.GetDocumentType(pdmObject);

                //Get the document
                _currentDocument = TopSolidHost.Documents.GetDocument(pdmObject);

                //Open the document
                TopSolidHost.Documents.Open(ref _currentDocument);

                string documentName = TopSolidHost.Documents.GetName(_currentDocument);
                CurrentDocumentText.Text = $"Current: {documentName} ({docType})";
                CreateParametricGearButton.IsEnabled = true;
                OperationHintText.Text = "(Ready to create parametric gear)";

                LogMessage($"✓ Document opened: {documentName}");
                LogMessage($"  Type: {docType}");
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Error opening document: {ex.Message}");
                MessageBox.Show($"Error opening document:\n{ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Click event of the UseEditedButton control.
        /// </summary>
        private void UseEditedButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //Get the edited document
                _currentDocument = TopSolidHost.Documents.EditedDocument;

                //Return if no document open
                if (_currentDocument.IsEmpty)
                {
                    LogMessage("✗ No document currently edited in TopSolid");
                    MessageBox.Show("No document is currently being edited in TopSolid.\n\nPlease open a document in TopSolid first.", 
                        "No Document", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                string documentName = TopSolidHost.Documents.GetName(_currentDocument);
                CurrentDocumentText.Text = $"Current: {documentName}";
                CreateParametricGearButton.IsEnabled = true;
                OperationHintText.Text = "(Ready to create parametric gear)";

                LogMessage($"✓ Using edited document: {documentName}");
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Error getting edited document: {ex.Message}");
                MessageBox.Show($"Error getting edited document:\n{ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Tries to load the default gear template at startup
        /// </summary>
        private void TryLoadDefaultTemplate()
        {
            try
            {
                LogMessage("Looking for default gear template...");

                // If we have a selected project, try to find template there
                if (!_selectedProject.IsEmpty)
                {
                    LogMessage($"  Searching in project: {TopSolidHost.Pdm.GetName(_selectedProject)}");
                    
                    // Check if template package file exists in installation directory
                    string packagePath = DefaultTemplateManager.GetTemplatePackageLocation();
                    bool fileExists = DefaultTemplateManager.TemplateFileExists();
                    
                    if (fileExists && !string.IsNullOrEmpty(packagePath))
                    {
                        LogMessage($"  ✓ Template file found: {System.IO.Path.GetFileName(packagePath)}");
                        LogMessage($"  Location: {System.IO.Path.GetDirectoryName(packagePath)}");
                    }
                    else
                    {
                        LogMessage($"  ⚠ Template file not found in installation directory");
                        LogMessage($"  Expected location: {DefaultTemplateManager.GetExpectedTemplateDirectory()}");
                        LogMessage($"  Please place '{System.IO.Path.GetFileName(packagePath ?? "test_involute_of_circle.TopPkg")}' in the application folder");
                    }
                    
                    bool success = DefaultTemplateManager.FindTemplateInProject(_selectedProject);
                    
                    if (success)
                    {
                        _defaultTemplateLoaded = true;
                        LogMessage($"  ✓ Template ready: {DefaultTemplateManager.GetTemplateName()}");
                        LogMessage("  Ready to create parametric gears!");
                    }
                    else
                    {
                        if (fileExists)
                        {
                            LogMessage("  ⚠ Template file found but not imported into project");
                            LogMessage("  Action required: Import the template into TopSolid manually");
                            LogMessage("  Steps:");
                            LogMessage("    1. In TopSolid, go to File > Import");
                            LogMessage($"    2. Select: {packagePath}");
                            LogMessage($"    3. Import into project: {TopSolidHost.Pdm.GetName(_selectedProject)}");
                        }
                        else
                        {
                            LogMessage("  ⚠ Template setup required:");
                            LogMessage($"    1. Copy 'test_involute_of_circle.TopPkg' to: {DefaultTemplateManager.GetExpectedTemplateDirectory()}");
                            LogMessage("    2. Import it into TopSolid project");
                            LogMessage("    3. Reconnect to TopSolid");
                        }
                    }
                }
                else
                {
                    LogMessage("  ⚠ No project selected");
                    LogMessage("  Template search will run when a project is selected");
                }
            }
            catch (Exception ex)
            {
                LogMessage($"  ⚠ Error loading default template: {ex.Message}");
            }
        }

        private void CheckVersionButton_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("Checking version information...");
            
            if (!_isConnected || _application == null)
            {
                LogMessage("✗ Not connected to TopSolid. Please connect first.");
                MessageBox.Show("Please connect to TopSolid first.", "Not Connected", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                // Get version information using IApplication.Version
                int versionCode = _application.Version;
                
                if (versionCode == 0)
                {
                    LogMessage("⚠ TopSolid is starting, version not ready yet. Please try again.");
                    MessageBox.Show("TopSolid is still starting up.\nPlease wait a moment and try again.", 
                        "Version Not Ready", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                
                // Parse version: Major * 100000000 + Minor * 1000000 + Build * 1000 + Revision
                // Example: 705200100 = v7.5.200.100
                int major = versionCode / 100000000;
                int minor = (versionCode % 100000000) / 1000000;
                int build = (versionCode % 1000000) / 1000;
                int revision = versionCode % 1000;
                
                string versionString = $"v{major}.{minor}.{build}.{revision}";
                string versionInfo = $"TopSolid Version: {versionString} (Code: {versionCode})";
                string apiVersion = "API: TopSolid.Kernel.Automating";
                string buildInfo = "";
                
                try
                {
                    buildInfo = $"Host: {_topSolidHostInstance.HostAddress}:{_topSolidHostInstance.HostPort}, " +
                                $"Client: {_topSolidHostInstance.ClientAddress}:{_topSolidHostInstance.ClientPort}, " +
                                $"Pipe: {_topSolidHostInstance.PipeName}";
                }
                catch { }

                TopSolidVersionText.Text = versionInfo;
                ApiVersionText.Text = apiVersion;
                BuildNumberText.Text = buildInfo;
                
                LogMessage("✓ Version information retrieved:");
                LogMessage($"  Version: {versionString} (Code: {versionCode})");
                LogMessage($"  Major: {major}, Minor: {minor}, Build: {build}, Revision: {revision}");
                LogMessage($"  {apiVersion}");
                if (!string.IsNullOrEmpty(buildInfo))
                {
                    LogMessage($"  {buildInfo}");
                }
            }
            catch (Exception ex)
            {
                LogMessage($"✗ Failed to retrieve version: {ex.Message}");
                MessageBox.Show($"Could not retrieve version information:\n{ex.Message}", 
                    "Version Check Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Click event of the CreateInvoluteBSplineButton control.
        /// Method 1: Creates involute using BSpline curve
        /// </summary>
        private void CreateInvoluteBSplineButton_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("Creating involute of circle (Method 1: BSpline)...");
            
            if (!_isConnected || _application == null)
            {
                LogMessage("✗ Not connected to TopSolid.");
                return;
            }

            if (_currentDocument.IsEmpty)
            {
                LogMessage("✗ No document selected.");
                MessageBox.Show("Please select or create a document first.", 
                    "No Document", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                LogMessage($"  Working on document: {TopSolidHost.Documents.GetName(_currentDocument)}");

                //Start modification
                TopSolidHost.Application.StartModification("Create Involute Curve (BSpline)", false);
                TopSolidHost.Documents.EnsureIsDirty(ref _currentDocument);

                //Create involute generator instance
                InvoluteGenerator generator = new InvoluteGenerator();

                //Create simple involute curve (base radius = 50mm, angle from 0° to 360°)
                LogMessage("  Generating involute curve using BSpline...");
                ElementId sketchId = generator.CreateInvoluteCurve(_currentDocument, 0.05, 0, 360, 0, 0);

                //End modification
                TopSolidHost.Application.EndModification(true, true);

                LogMessage("✓ Involute curve created successfully using BSpline!");
                LogMessage($"  Sketch ID: {sketchId}");
                LogMessage("  - Base circle: 50mm (construction)");
                LogMessage("  - Involute curve: BSpline with 100 points");
                
                MessageBox.Show(
                    "Involute curve has been created using BSpline method!\n\n" +
                    "Features:\n" +
                    "• Base circle (50mm) as reference\n" +
                    "• Smooth involute curve (BSpline)\n" +
                    "• 100 interpolation points\n\n" +
                    "Check your TopSolid document to see the result.", 
                    "Success - Method 1", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                //End modification without saving on error
                try
                {
                    TopSolidHost.Application.EndModification(false, false);
                }
                catch { }

                LogMessage($"✗ Error creating involute: {ex.Message}");
                MessageBox.Show($"Error creating involute curve:\n\n{ex.Message}", 
                    "Error", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Click event of the CreateInvoluteOperationButton control.
        /// Method 2: Creates involute using parametric operation for gear design
        /// </summary>
        private void CreateInvoluteOperationButton_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("Creating involute gear profile (Method 2: Parametric Operation)...");
            
            if (!_isConnected || _application == null)
            {
                LogMessage("✗ Not connected to TopSolid.");
                return;
            }

            if (_currentDocument.IsEmpty)
            {
                LogMessage("✗ No document selected.");
                MessageBox.Show("Please select or create a document first.", 
                    "No Document", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                LogMessage($"  Working on document: {TopSolidHost.Documents.GetName(_currentDocument)}");

                //Start modification
                TopSolidHost.Application.StartModification("Create Gear Tooth Profile", false);
                TopSolidHost.Documents.EnsureIsDirty(ref _currentDocument);

                //Create involute generator instance
                InvoluteGenerator generator = new InvoluteGenerator();

                //Create gear tooth profile with parameters
                // Module = 2mm, NumberOfTeeth = 20, PressureAngle = 20°
                double module = 0.002; // 2mm in meters
                int numberOfTeeth = 20;
                double pressureAngle = 20.0;

                LogMessage("  Generating gear tooth profile...");
                LogMessage($"  Module: {module * 1000}mm");
                LogMessage($"  Number of teeth: {numberOfTeeth}");
                LogMessage($"  Pressure angle: {pressureAngle}°");
                
                ElementId sketchId = generator.CreateGearToothProfile(_currentDocument, module, numberOfTeeth, pressureAngle);

                //End modification
                TopSolidHost.Application.EndModification(true, true);

                //Calculate gear parameters for display
                double pitchDiameter = module * numberOfTeeth * 1000; // Convert to mm
                double baseRadius = (pitchDiameter / 2.0) * Math.Cos(pressureAngle * Math.PI / 180.0);
                
                LogMessage("✓ Gear tooth profile created successfully!");
                LogMessage($"  Sketch ID: {sketchId}");
                LogMessage($"  Pitch diameter: {pitchDiameter:F2}mm");
                LogMessage($"  Base radius: {baseRadius:F2}mm");
                LogMessage("  - 4 Reference circles (construction)");
                LogMessage("  - 2 Involute curves (left & right)");
                
                MessageBox.Show(
                    "Gear tooth profile has been created!\n\n" +
                    "Parameters:\n" +
                    $"• Module: {module * 1000}mm\n" +
                    $"• Teeth: {numberOfTeeth}\n" +
                    $"• Pressure Angle: {pressureAngle}°\n" +
                    $"• Pitch Diameter: {pitchDiameter:F2}mm\n\n" +
                    "Features:\n" +
                    "• Base circle (construction)\n" +
                    "• Pitch circle (construction)\n" +
                    "• Outer circle (construction)\n" +
                    "• Root circle (construction)\n" +
                    "• Left & Right involute curves\n\n" +
                    "This profile can be used for gear design and manufacturing.\n" +
                    "Check your TopSolid document to see the result.", 
                    "Success - Method 2", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                //End modification without saving on error
                try
                {
                    TopSolidHost.Application.EndModification(false, false);
                }
                catch { }

                LogMessage($"✗ Error creating gear profile: {ex.Message}");
                MessageBox.Show($"Error creating gear profile:\n\n{ex.Message}", 
                    "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Click event of the CreateCompleteGearButton control.
        /// Method 3: Creates complete gear wheel with all teeth
        /// </summary>
        private void CreateCompleteGearButton_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("Opening gear parameters dialog...");
            
            if (!_isConnected || _application == null)
            {
                LogMessage("✗ Not connected to TopSolid.");
                return;
            }

            if (_currentDocument.IsEmpty)
            {
                LogMessage("✗ No document selected.");
                MessageBox.Show("Please select or create a document first.", 
                    "No Document", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                //Show parameters dialog
                GearParametersDialog dialog = new GearParametersDialog();
                dialog.Owner = this;

                if (dialog.ShowDialog() == true)
                {
                    //Get parameters from dialog
                    double module = dialog.Module / 1000.0; // Convert mm to meters
                    int numberOfTeeth = dialog.NumberOfTeeth;
                    double pressureAngle = dialog.PressureAngle;
                    bool generateComplete = dialog.GenerateCompletGear;

                    LogMessage($"  User selected:");
                    LogMessage($"  Module: {dialog.Module}mm");
                    LogMessage($"  Number of teeth: {numberOfTeeth}");
                    LogMessage($"  Pressure angle: {pressureAngle}°");
                    LogMessage($"  Profile shift: {dialog.ProfileShift}");
                    LogMessage($"  Type: {(generateComplete ? "Complete Gear" : "Single Tooth")}");
                    
                    LogMessage($"  Working on document: {TopSolidHost.Documents.GetName(_currentDocument)}");

                    //Start modification
                    TopSolidHost.Application.StartModification(
                        generateComplete ? "Create Complete Gear Wheel" : "Create Gear Tooth Profile", 
                        false);
                    TopSolidHost.Documents.EnsureIsDirty(ref _currentDocument);

                    //Create involute generator instance
                    InvoluteGenerator generator = new InvoluteGenerator();
                    ElementId sketchId;

                    if (generateComplete)
                    {
                        LogMessage("  Generating complete gear wheel...");
                        LogMessage($"  Generating {numberOfTeeth} teeth around circumference...");
                        sketchId = generator.CreateCompleteGearWheel(_currentDocument, module, numberOfTeeth, pressureAngle);
                    }
                    else
                    {
                        LogMessage("  Generating single tooth profile...");
                        sketchId = generator.CreateGearToothProfile(_currentDocument, module, numberOfTeeth, pressureAngle);
                    }

                    //End modification
                    TopSolidHost.Application.EndModification(true, true);

                    //Calculate gear parameters for display
                    double pitchDiameter = module * numberOfTeeth * 1000; // Convert to mm
                    double baseRadius = (pitchDiameter / 2.0) * Math.Cos(pressureAngle * Math.PI / 180.0);
                    double outerDiameter = pitchDiameter + (2 * dialog.Module);
                    double rootDiameter = pitchDiameter - (2 * 1.25 * dialog.Module);
                    
                    LogMessage("✓ Gear created successfully!");
                    LogMessage($"  Sketch ID: {sketchId}");
                    LogMessage($"  Pitch diameter: {pitchDiameter:F2}mm");
                    LogMessage($"  Outer diameter: {outerDiameter:F2}mm");
                    LogMessage($"  Root diameter: {rootDiameter:F2}mm");
                    
                    if (generateComplete)
                    {
                        LogMessage($"  Total teeth generated: {numberOfTeeth}");
                        LogMessage("  - 4 Reference circles (construction)");
                        LogMessage($"  - {numberOfTeeth * 2} Involute curves ({numberOfTeeth} teeth × 2 sides)");
                        LogMessage($"  - {numberOfTeeth} Tooth tip arcs");
                    }
                    
                    string gearType = generateComplete ? "Complete gear wheel" : "Single tooth profile";
                    MessageBox.Show(
                        $"{gearType} has been created!\n\n" +
                        "Parameters:\n" +
                        $"• Module: {dialog.Module}mm\n" +
                        $"• Teeth: {numberOfTeeth}\n" +
                        $"• Pressure Angle: {pressureAngle}°\n" +
                        $"• Profile Shift: {dialog.ProfileShift}\n\n" +
                        "Dimensions:\n" +
                        $"• Pitch Diameter: {pitchDiameter:F2}mm\n" +
                        $"• Outer Diameter: {outerDiameter:F2}mm\n" +
                        $"• Root Diameter: {rootDiameter:F2}mm\n\n" +
                        (generateComplete ? "This complete gear can be extruded to create a 3D model.\n" :
                                            "This tooth profile shows one gear tooth with all reference circles.\n") +
                        "Check your TopSolid document to see the result!", 
                        "Success", 
                        MessageBoxButton.OK, 
                        MessageBoxImage.Information);
                }
                else
                {
                    LogMessage("  User cancelled gear creation");
                }
            }
            catch (Exception ex)
            {
                //End modification without saving on error
                try
                {
                    TopSolidHost.Application.EndModification(false, false);
                }
                catch { }

                LogMessage($"✗ Error creating gear: {ex.Message}");
                MessageBox.Show($"Error creating gear:\n\n{ex.Message}", 
                    "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Click event of the CreateGearFromDimensionsButton control.
        /// Method 4: Creates gear from measured dimensions
        /// </summary>
        private void CreateGearFromDimensionsButton_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("Opening gear dimensions dialog (Method 4)...");
            
            if (!_isConnected || _application == null)
            {
                LogMessage("✗ Not connected to TopSolid.");
                return;
            }

            if (_currentDocument.IsEmpty)
            {
                LogMessage("✗ No document selected.");
                MessageBox.Show("Please select or create a document first.", 
                    "No Document", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                //Show dimensions dialog
                GearDimensionsDialog dialog = new GearDimensionsDialog();
                dialog.Owner = this;

                if (dialog.ShowDialog() == true)
                {
                    //Get calculated parameters from dialog
                    double module = dialog.Module / 1000.0; // Convert mm to meters
                    int numberOfTeeth = dialog.NumberOfTeeth;
                    double pressureAngle = dialog.PressureAngle;

                    LogMessage($"  Calculated from measurements:");
                    LogMessage($"  Tip Diameter (measured): {dialog.TipDiameter:F2}mm");
                    LogMessage($"  Root Diameter (measured): {dialog.RootDiameter:F2}mm");
                    LogMessage($"  Number of Teeth: {numberOfTeeth}");
                    LogMessage($"  → Calculated Module: {dialog.Module:F3}mm");
                    LogMessage($"  → Pressure Angle: {pressureAngle}°");
                    
                    LogMessage($"  Working on document: {TopSolidHost.Documents.GetName(_currentDocument)}");

                    //Start modification
                    TopSolidHost.Application.StartModification("Create Gear from Dimensions", false);
                    TopSolidHost.Documents.EnsureIsDirty(ref _currentDocument);

                    //Create involute generator instance
                    InvoluteGenerator generator = new InvoluteGenerator();

                    LogMessage("  Generating complete gear wheel from measurements...");
                    ElementId sketchId = generator.CreateCompleteGearWheel(_currentDocument, module, numberOfTeeth, pressureAngle);

                    //End modification
                    TopSolidHost.Application.EndModification(true, true);

                    //Calculate final parameters for display
                    double pitchDiameter = module * numberOfTeeth * 1000; // Convert to mm
                    double baseRadius = (pitchDiameter / 2.0) * Math.Cos(pressureAngle * Math.PI / 180.0);
                    double outerDiameter = pitchDiameter + (2 * dialog.Module);
                    double rootDiameter = pitchDiameter - (2 * 1.25 * dialog.Module);
                    
                    LogMessage("✓ Gear created from dimensions successfully!");
                    LogMessage($"  Sketch ID: {sketchId}");
                    LogMessage($"  Final Pitch Diameter: {pitchDiameter:F2}mm");
                    LogMessage($"  Final Outer Diameter: {outerDiameter:F2}mm");
                    LogMessage($"  Final Root Diameter: {rootDiameter:F2}mm");
                    LogMessage($"  Total teeth generated: {numberOfTeeth}");
                    
                    MessageBox.Show(
                        "Gear created from measured dimensions!\n\n" +
                        "Input Measurements:\n" +
                        $"• Tip Diameter: {dialog.TipDiameter:F2}mm\n" +
                        $"• Root Diameter: {dialog.RootDiameter:F2}mm\n" +
                        $"• Number of Teeth: {numberOfTeeth}\n\n" +
                        "Calculated Parameters:\n" +
                        $"• Module: {dialog.Module:F3}mm\n" +
                        $"• Pressure Angle: {pressureAngle}°\n" +
                        $"• Pitch Diameter: {pitchDiameter:F2}mm\n\n" +
                        "The complete gear wheel has been generated!\n" +
                        "Check your TopSolid document to see the result.", 
                        "Success - Method 4", 
                        MessageBoxButton.OK, 
                        MessageBoxImage.Information);
                }
                else
                {
                    LogMessage("  User cancelled gear creation from dimensions");
                }
            }
            catch (Exception ex)
            {
                //End modification without saving on error
                try
                {
                    TopSolidHost.Application.EndModification(false, false);
                }
                catch { }

                LogMessage($"✗ Error creating gear from dimensions: {ex.Message}");
                MessageBox.Show($"Error creating gear:\n\n{ex.Message}", 
                    "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Handles the Click event of the CreateParametricGearButton control.
        /// Unified method for template-based parametric gear creation
        /// </summary>
        private void CreateParametricGearButton_Click(object sender, RoutedEventArgs e)
        {
            LogMessage("Opening gear designer...");
            
            if (!_isConnected || _application == null)
            {
                LogMessage("✗ Not connected to TopSolid.");
                return;
            }

            if (_selectedProject.IsEmpty)
            {
                LogMessage("✗ No project selected.");
                MessageBox.Show("Please select a project first.", 
                    "No Project", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Try to find/load default template if not already loaded
                if (!_defaultTemplateLoaded)
                {
                    DefaultTemplateManager.FindTemplateInProject(_selectedProject);
                    _defaultTemplateLoaded = DefaultTemplateManager.IsTemplateAvailable();
                }

                // Show gear designer dialog
                GearDesignerDialog dialog = new GearDesignerDialog(DefaultTemplateManager.GetDefaultTemplate());
                dialog.Owner = this;

                if (dialog.ShowDialog() == true)
                {
                    // Get parameters from dialog
                    double module = dialog.Module / 1000.0; // Convert mm to meters
                    double numberOfTeeth = dialog.NumberOfTeeth;
                    double pressureAngle = dialog.PressureAngle;
                    double profileShift = dialog.ProfileShift;

                    LogMessage($"  Creating gear with parameters:");
                    LogMessage($"  Module (m): {dialog.Module}mm");
                    LogMessage($"  Teeth (z): {numberOfTeeth}");
                    LogMessage($"  Pressure Angle (α): {pressureAngle}°");
                    LogMessage($"  Profile Shift (x): {profileShift}");

                    // Create document from default template
                    if (DefaultTemplateManager.IsTemplateAvailable())
                    {
                        LogMessage($"  Using default template: {DefaultTemplateManager.GetTemplateName()}");
                        
                        // Create new document from template
                        PdmObjectId newDocPdm = DefaultTemplateManager.CreateDocumentFromTemplate(_selectedProject);
                        
                        if (!newDocPdm.IsEmpty)
                        {
                            _currentDocument = TopSolidHost.Documents.GetDocument(newDocPdm);
                            DocumentId tempDoc = _currentDocument;
                            TopSolidHost.Documents.Open(ref tempDoc);
                            _currentDocument = tempDoc;
                            
                            string newDocName = TopSolidHost.Pdm.GetName(newDocPdm);
                            LogMessage($"  ✓ Document created: {newDocName}");
                            CurrentDocumentText.Text = $"Current: {newDocName}";

                            // Start modification
                            TopSolidHost.Application.StartModification("Update Gear Parameters", false);
                            TopSolidHost.Documents.EnsureIsDirty(ref _currentDocument);

                            // Get and update parameters
                            UpdateGearParameters(module, numberOfTeeth, pressureAngle, profileShift);

                            // End modification
                            TopSolidHost.Application.EndModification(true, true);

                            LogMessage("✓ Gear created successfully!");
                            LogMessage("  The gear has been created and is ready in TopSolid!");
                            
                            MessageBox.Show(
                                $"Gear created successfully!\n\n" +
                                $"Parameters:\n" +
                                $"• Module: {dialog.Module}mm\n" +
                                $"• Teeth: {numberOfTeeth}\n" +
                                $"• Pressure Angle: {pressureAngle}°\n" +
                                $"• Profile Shift: {profileShift}\n\n" +
                                $"Document: {newDocName}\n\n" +
                                "You can now modify the parameters in TopSolid\n" +
                                "and the gear will update automatically!",
                                "Success",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                        }
                    }
                    else
                    {
                        LogMessage("  ⚠ No default template available");
                        MessageBox.Show(
                            "Default template is not available.\n\n" +
                            "Please ensure 'test_involute_of_circle.TopPkg' is in the solution directory.",
                            "Template Not Found",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                    }
                }
                else
                {
                    LogMessage("  User cancelled gear creation");
                }
            }
            catch (Exception ex)
            {
                // End modification without saving on error
                try
                {
                    TopSolidHost.Application.EndModification(false, false);
                }
                catch { }

                LogMessage($"✗ Error creating gear: {ex.Message}");
                MessageBox.Show($"Error creating gear:\n\n{ex.Message}", 
                    "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Updates gear parameters in the current document
        /// /// </summary>
        private void UpdateGearParameters(double  module, double teeth, double pressureAngle, double profileShift)
        {
            try
            {
                // Get all parameters from document
                var docParams = TopSolidHost.Parameters.GetParameters(_currentDocument);
                var templateParams = new System.Collections.Generic.Dictionary<string, ElementId>();

                // Find gear parameters
                foreach (ElementId param in docParams)
                {
                    try
                    {
                        string paramName = TopSolidHost.Elements.GetName(param).ToLower();
                        if (paramName == "m" || paramName == "z" || 
                            paramName == "alpha" || paramName == "x")
                        {
                            templateParams[paramName] = param;
                        }
                    }
                    catch { }
                }

                LogMessage($"  Found {templateParams.Count} parameters in template");

                // Update parameters
                if (templateParams.ContainsKey("m"))
                {
                    int unitIndex = TopSolidHost.Units.SearchUnit(UnitType.Length, "mm");
                    double siValue = TopSolidHost.Units.ConvertToSI(UnitType.Length, unitIndex, module * 1000); // Convert back to mm first
                    TopSolidHost.Parameters.SetRealValue(templateParams["m"], siValue);
                    LogMessage($"    • m = {module * 1000}mm");
                }

                if (templateParams.ContainsKey("z"))
                {
                    TopSolidHost.Parameters.SetRealValue(templateParams["z"], teeth);
                    LogMessage($"    • z = {teeth}");
                }

                if (templateParams.ContainsKey("alpha"))
                {
                    int angleUnitIndex = TopSolidHost.Units.SearchUnit(UnitType.Angle, "°");
                    double siAngle = TopSolidHost.Units.ConvertToSI(UnitType.Angle, angleUnitIndex, pressureAngle);
                    TopSolidHost.Parameters.SetRealValue(templateParams["alpha"], siAngle);
                    LogMessage($"    • α = {pressureAngle}°");
                }

                if (templateParams.ContainsKey("x"))
                {
                    TopSolidHost.Parameters.SetRealValue(templateParams["x"], profileShift);
                    LogMessage($"    • x = {profileShift}");
                }
            }
            catch (Exception ex)
            {
                LogMessage($"  ⚠ Error updating parameters: {ex.Message}");
                throw;
            }
        }
    }
}
