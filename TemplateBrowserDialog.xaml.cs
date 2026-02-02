using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TopSolid.Kernel.Automating;

namespace InvoluteOfCircle
{
    public partial class TemplateBrowserDialog : Window
    {
        public PdmObjectId SelectedDocument { get; private set; }
        public string SelectedDocumentName { get; private set; }

        private List<PdmObjectId> _allProjects;
        private List<DocumentInfo> _allDocuments;
        private PdmObjectId _currentProject;

        private class DocumentInfo
        {
            public PdmObjectId Id { get; set; }
            public string Name { get; set; }
            public string ProjectName { get; set; }
            public DocumentType Type { get; set; }

            public override string ToString()
            {
                return $"{Name} ({Type})";
            }
        }

        public TemplateBrowserDialog()
        {
            InitializeComponent();
            
            // Initialize all fields to prevent null reference exceptions
            SelectedDocument = PdmObjectId.Empty;
            SelectedDocumentName = string.Empty;
            _allProjects = new List<PdmObjectId>();
            _allDocuments = new List<DocumentInfo>();
            _currentProject = PdmObjectId.Empty;

            // Use ContentRendered instead of Loaded for better timing
            ContentRendered += TemplateBrowserDialog_ContentRendered;
        }

        private void TemplateBrowserDialog_ContentRendered(object sender, EventArgs e)
        {
            // All controls should be fully initialized now
            try
            {
                LoadProjects();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing template browser:\n\n{ex.Message}", 
                    "Initialization Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProjects()
        {
            try
            {
                // Check if controls are initialized
                if (ProjectsListBox == null)
                {
                    System.Diagnostics.Debug.WriteLine("ProjectsListBox is not initialized yet");
                    return;
                }

                ProjectsListBox.Items.Clear();
                _allProjects.Clear();

                // Get projects based on filter
                bool libraryOnly = LibraryOnlyCheckBox?.IsChecked == true;
                _allProjects = TopSolidHost.Pdm.GetProjects(!libraryOnly, libraryOnly);

                // Add to list
                foreach (PdmObjectId project in _allProjects)
                {
                    string projectName = TopSolidHost.Pdm.GetName(project);
                    ProjectsListBox.Items.Add(projectName);
                }

                if (ProjectCountText != null)
                {
                    ProjectCountText.Text = $"{_allProjects.Count} project(s)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading projects:\n\n{ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadDocuments(PdmObjectId projectId)
        {
            try
            {
                // Check if controls are initialized
                if (DocumentsListBox == null)
                {
                    System.Diagnostics.Debug.WriteLine("DocumentsListBox is not initialized yet");
                    return;
                }

                DocumentsListBox.Items.Clear();
                _allDocuments.Clear();
                _currentProject = projectId;

                // Get all documents in project
                List<PdmObjectId> documents = DocumentManager.GetAllSubDocuments(projectId, DocumentType.Part);

                string projectName = TopSolidHost.Pdm.GetName(projectId);

                // Add part documents only
                foreach (PdmObjectId doc in documents)
                {
                    DocumentType docType = DocumentManager.GetDocumentType(doc);
                    
                    if (docType == DocumentType.Part)
                    {
                        string docName = TopSolidHost.Pdm.GetName(doc);
                        
                        DocumentInfo info = new DocumentInfo
                        {
                            Id = doc,
                            Name = docName,
                            ProjectName = projectName,
                            Type = docType
                        };

                        _allDocuments.Add(info);
                        DocumentsListBox.Items.Add(info);
                    }
                }

                if (DocumentCountText != null)
                {
                    DocumentCountText.Text = $"{_allDocuments.Count} part document(s)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading documents:\n\n{ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterDocuments(string searchText)
        {
            // Check if lists and controls are initialized
            if (_allDocuments == null || _allDocuments.Count == 0 || DocumentsListBox == null) 
                return;

            DocumentsListBox.Items.Clear();

            var filtered = _allDocuments.Where(d => 
                string.IsNullOrWhiteSpace(searchText) || 
                d.Name.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0);

            foreach (var doc in filtered)
            {
                DocumentsListBox.Items.Add(doc);
            }

            if (DocumentCountText != null)
            {
                DocumentCountText.Text = $"{DocumentsListBox.Items.Count} of {_allDocuments.Count} document(s)";
            }
        }

        private void ProjectsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Check if everything is initialized
            if (ProjectsListBox == null || ProjectsListBox.SelectedIndex < 0) 
                return;

            if (_allProjects == null || ProjectsListBox.SelectedIndex >= _allProjects.Count)
                return;

            try
            {
                PdmObjectId selectedProject = _allProjects[ProjectsListBox.SelectedIndex];
                LoadDocuments(selectedProject);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting project:\n\n{ex.Message}", 
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DocumentsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DocumentsListBox.SelectedItem == null)
            {
                SelectButton.IsEnabled = false;
                SelectedDocumentPanel.Visibility = Visibility.Collapsed;
                return;
            }

            DocumentInfo selectedDoc = DocumentsListBox.SelectedItem as DocumentInfo;
            if (selectedDoc != null)
            {
                SelectedDocument = selectedDoc.Id;
                SelectedDocumentName = selectedDoc.Name;
                
                SelectButton.IsEnabled = true;
                SelectedDocumentPanel.Visibility = Visibility.Visible;
                SelectedDocumentText.Text = $"{selectedDoc.Name}\nProject: {selectedDoc.ProjectName}";
            }
        }

        private void DocumentsListBox_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DocumentsListBox.SelectedItem != null)
            {
                SelectButton_Click(sender, e);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // Only filter if search box is initialized
            if (SearchTextBox != null)
            {
                FilterDocuments(SearchTextBox.Text);
            }
        }

        private void LibraryOnlyCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            LoadProjects();
            
            if (DocumentsListBox != null)
            {
                DocumentsListBox.Items.Clear();
            }
            
            // Safely clear documents list
            if (_allDocuments != null)
            {
                _allDocuments.Clear();
            }
            
            if (DocumentCountText != null)
            {
                DocumentCountText.Text = "0 documents";
            }
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadProjects();
            
            if (!_currentProject.IsEmpty)
            {
                // Reload current project's documents
                LoadDocuments(_currentProject);
            }
        }

        private void SelectButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedDocument.IsEmpty)
            {
                MessageBox.Show("Please select a document first.", 
                    "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
