using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TopSolid.Kernel.Automating;

namespace InvoluteOfCircle
{
    /// <summary>
    /// Manages the default gear template
    /// Template file should be placed in the same directory as the application executable
    /// </summary>
    public static class DefaultTemplateManager
    {
        private static PdmObjectId _defaultTemplate = PdmObjectId.Empty;
        private static bool _isInitialized = false;
        private const string TEMPLATE_NAME = "test_involute_of_circle";
        private const string TEMPLATE_FILENAME = "test_involute_of_circle.TopPkg";

        /// <summary>
        /// Gets the path to the template package file
        /// Searches in the following order:
        /// 1. Application/Installation directory (where .exe and .dll files are)
        /// 2. One level up from executable (for some deployment scenarios)
        /// 3. Solution directory (during development only)
        /// 4. Current working directory
        /// </summary>
        private static string GetTemplatePackagePath()
        {
            // Primary location: Application/Installation directory (where the .exe is)
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string primaryPath = Path.Combine(appDir, TEMPLATE_FILENAME);
            
            if (File.Exists(primaryPath))
            {
                System.Diagnostics.Debug.WriteLine($"Template found in application directory: {primaryPath}");
                return primaryPath;
            }

            // Try additional locations (fallback)
            string[] additionalPaths = new[]
            {
                // One level up from executable
                Path.Combine(Directory.GetParent(appDir)?.FullName ?? appDir, TEMPLATE_FILENAME),
                
                // Solution directory (for development)
                Path.Combine(Directory.GetParent(appDir)?.Parent?.Parent?.FullName ?? appDir, TEMPLATE_FILENAME),
                
                // Current working directory
                Path.Combine(Environment.CurrentDirectory, TEMPLATE_FILENAME)
            };

            foreach (string path in additionalPaths)
            {
                if (!string.IsNullOrEmpty(path) && File.Exists(path))
                {
                    System.Diagnostics.Debug.WriteLine($"Template found at fallback location: {path}");
                    return path;
                }
            }

            System.Diagnostics.Debug.WriteLine($"Template not found. Primary location: {primaryPath}");
            System.Diagnostics.Debug.WriteLine($"Please place '{TEMPLATE_FILENAME}' in: {appDir}");
            return null;
        }

        /// <summary>
        /// Gets the expected installation directory where the template should be placed
        /// </summary>
        public static string GetExpectedTemplateDirectory()
        {
            return AppDomain.CurrentDomain.BaseDirectory;
        }

        /// <summary>
        /// Imports the default template package into the project
        /// Attempts automatic import using ImportPackageAsDistinctCopy
        /// </summary>
        /// <param name="targetProject">Project to import template into</param>
        /// <param name="packagePath">Path to the .TopPkg file (required)</param>
        /// <returns>True if successful</returns>
        public static bool ImportDefaultTemplate(PdmObjectId targetProject, string packagePath)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(packagePath))
                {
                    System.Diagnostics.Debug.WriteLine($"✗ No package path provided");
                    return false;
                }

                if (!File.Exists(packagePath))
                {
                    System.Diagnostics.Debug.WriteLine($"✗ Package file not found: {packagePath}");
                    return false;
                }

                System.Diagnostics.Debug.WriteLine($"✓ Found template package at: {packagePath}");
                System.Diagnostics.Debug.WriteLine($"   File size: {new FileInfo(packagePath).Length} bytes");
                System.Diagnostics.Debug.WriteLine($"   Target project: {TopSolidHost.Pdm.GetName(targetProject)}");

                // Try to import the package using ImportPackageAsDistinctCopy
                try
                {
                    System.Diagnostics.Debug.WriteLine($"   Attempting to import package using ImportPackageAsDistinctCopy...");
                    
                    // Import the package as a distinct copy
                    // Parameters:
                    // - packagePath: Path to the .TopPkg file
                    // - inAllowsPartNumbering: Allow part numbering (true for templates)
                    // - inForceNewNames: Force new names for imported documents (false to keep original names)
                    List<PdmObjectId> importedDocs = TopSolidHost.Pdm.ImportPackageAsDistinctCopy(packagePath, true, false);
                    
                    // Check if import succeeded
                    if (importedDocs != null && importedDocs.Count > 0)
                    {
                        System.Diagnostics.Debug.WriteLine($"   ✓ Package imported successfully!");
                        System.Diagnostics.Debug.WriteLine($"   Imported {importedDocs.Count} document(s)");
                        
                        // Process each imported document
                        foreach (var importedDoc in importedDocs)
                        {
                            string importedName = TopSolidHost.Pdm.GetName(importedDoc);
                            System.Diagnostics.Debug.WriteLine($"     - {importedName}");
                            
                            // Check if this is our template (case-insensitive match)
                            if (importedName.ToUpper().Contains(TEMPLATE_NAME.ToUpper()) || 
                                TEMPLATE_NAME.ToUpper().Contains(importedName.ToUpper()))
                            {
                                // Verify it's in the target project
                                try
                                {
                                    var docProject = TopSolidHost.Pdm.GetProject(importedDoc);
                                    if (docProject.Equals(targetProject))
                                    {
                                        System.Diagnostics.Debug.WriteLine($"   ✓ Template found in correct project: {importedName}");
                                    }
                                }
                                catch { }
                                
                                _defaultTemplate = importedDoc;
                                _isInitialized = true;
                                System.Diagnostics.Debug.WriteLine($"   ✓ Template identified and initialized: {importedName}");
                                System.Diagnostics.Debug.WriteLine($"   Template is now ready to use!");
                                return true;
                            }
                        }
                        
                        // If we didn't find a match by name, search for it
                        System.Diagnostics.Debug.WriteLine($"   Searching for template '{TEMPLATE_NAME}' in project...");
                        var templates = TopSolidHost.Pdm.SearchDocumentByName(targetProject, TEMPLATE_NAME);
                        if (templates != null && templates.Count > 0)
                        {
                            _defaultTemplate = templates.First();
                            _isInitialized = true;
                            System.Diagnostics.Debug.WriteLine($"   ✓ Template found by search: {TopSolidHost.Pdm.GetName(_defaultTemplate)}");
                            return true;
                        }
                        
                        // If still not found, use the first imported document as fallback
                        System.Diagnostics.Debug.WriteLine($"   Using first imported document as template");
                        _defaultTemplate = importedDocs[0];
                        _isInitialized = true;
                        System.Diagnostics.Debug.WriteLine($"   ✓ Template initialized with: {TopSolidHost.Pdm.GetName(_defaultTemplate)}");
                        return true;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"   ⚠ ImportPackageAsDistinctCopy returned no documents");
                        return false;
                    }
                }
                catch (Exception importEx)
                {
                    System.Diagnostics.Debug.WriteLine($"   ⚠ ImportPackageAsDistinctCopy failed: {importEx.Message}");
                    System.Diagnostics.Debug.WriteLine($"   Exception type: {importEx.GetType().Name}");
                    System.Diagnostics.Debug.WriteLine($"   Stack trace: {importEx.StackTrace}");
                    
                    // After failed import, try searching for the template
                    // It might have been imported but with an error return value
                    System.Diagnostics.Debug.WriteLine($"   Checking if template was imported despite error...");
                    var templates = TopSolidHost.Pdm.SearchDocumentByName(targetProject, TEMPLATE_NAME);
                    if (templates != null && templates.Count > 0)
                    {
                        _defaultTemplate = templates.First();
                        _isInitialized = true;
                        System.Diagnostics.Debug.WriteLine($"   ✓ Template found after error: {TopSolidHost.Pdm.GetName(_defaultTemplate)}");
                        return true;
                    }
                    
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"✗ Error in ImportDefaultTemplate: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"   Stack trace: {ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Gets the importer index for a specific file extension
        /// Based on ProjectManager.getImporterIndex pattern
        /// NOTE: This method is no longer used for .TopPkg import as we use ImportPackageAsDistinctCopy instead
        /// Kept for reference and potential future use with other file types
        /// </summary>
        private static int GetImporterIndex(string wantedFileExtension)
        {
            try
            {
                // Default to invalid index
                int importerIndex = -1;
                
                // Search through all available importers
                for (int i = 0; i < TopSolidHost.Application.ImporterCount; i++)
                {
                    string fileType;
                    string[] fileExtensions;
                    TopSolidHost.Application.GetImporterFileType(i, out fileType, out fileExtensions);

                    // Convert to uppercase to avoid case sensitivity issues
                    foreach (string fileExt in fileExtensions)
                    {
                        if (fileExt.ToUpper() == wantedFileExtension.ToUpper())
                        {
                            importerIndex = i;
                            System.Diagnostics.Debug.WriteLine($"   Found importer: '{fileType}' for extension '{wantedFileExtension}' at index {i}");
                            break;
                        }
                    }
                    
                    if (importerIndex != -1)
                        break;
                }
                
                if (importerIndex == -1)
                {
                    System.Diagnostics.Debug.WriteLine($"   No importer found for extension: {wantedFileExtension}");
                }
                
                return importerIndex;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"   Error in GetImporterIndex: {ex.Message}");
                return -1;
            }
        }

        /// <summary>
        /// Gets the default template PdmObjectId
        /// </summary>
        public static PdmObjectId GetDefaultTemplate()
        {
            return _defaultTemplate;
        }

        /// <summary>
        /// Checks if default template is available
        /// </summary>
        public static bool IsTemplateAvailable()
        {
            return _isInitialized && !_defaultTemplate.IsEmpty;
        }

        /// <summary>
        /// Searches for the template in the project and attempts to locate the template file
        /// If template file exists but is not in project, automatically attempts to import it
        /// </summary>
        public static bool FindTemplateInProject(PdmObjectId project)
        {
            try
            {
                // If already initialized and available, return true
                if (_isInitialized && !_defaultTemplate.IsEmpty)
                {
                    System.Diagnostics.Debug.WriteLine("✓ Template already initialized");
                    return true;
                }

                System.Diagnostics.Debug.WriteLine($"Searching for template in project: {TopSolidHost.Pdm.GetName(project)}");

                // First, try to find existing template in the project
                var templates = TopSolidHost.Pdm.SearchDocumentByName(project, TEMPLATE_NAME);
                if (templates != null && templates.Count > 0)
                {
                    _defaultTemplate = templates.First();
                    _isInitialized = true;
                    System.Diagnostics.Debug.WriteLine($"✓ Template found in project: {TopSolidHost.Pdm.GetName(_defaultTemplate)}");
                    return true;
                }

                // Template not found in project
                System.Diagnostics.Debug.WriteLine("⚠ Template not found in project");
                
                // Check if template file exists on disk
                string packagePath = GetTemplatePackagePath();
                
                if (!string.IsNullOrEmpty(packagePath))
                {
                    System.Diagnostics.Debug.WriteLine($"✓ Template file found at: {packagePath}");
                    System.Diagnostics.Debug.WriteLine($"   Attempting automatic import...");
                    
                    // Attempt to import the template automatically
                    bool importSuccess = ImportDefaultTemplate(project, packagePath);
                    
                    if (importSuccess)
                    {
                        System.Diagnostics.Debug.WriteLine($"   ✓ Template imported successfully!");
                        return true;
                    }
                    else
                    {
                        // Import failed, provide manual instructions
                        System.Diagnostics.Debug.WriteLine($"   ⚠ Automatic import failed");
                        System.Diagnostics.Debug.WriteLine($"   Action required: Import this file into TopSolid project manually");
                        System.Diagnostics.Debug.WriteLine($"   Steps:");
                        System.Diagnostics.Debug.WriteLine($"   1. Open TopSolid");
                        System.Diagnostics.Debug.WriteLine($"   2. Navigate to the project: {TopSolidHost.Pdm.GetName(project)}");
                        System.Diagnostics.Debug.WriteLine($"   3. Right-click and select 'Import Package'");
                        System.Diagnostics.Debug.WriteLine($"   4. Browse to: {packagePath}");
                        System.Diagnostics.Debug.WriteLine($"   5. After import, reconnect this application");
                        return false;
                    }
                }
                else
                {
                    // Template file doesn't exist on disk
                    System.Diagnostics.Debug.WriteLine($"✗ Template file not found on disk");
                    System.Diagnostics.Debug.WriteLine($"   Expected location: {GetExpectedTemplateDirectory()}");
                    System.Diagnostics.Debug.WriteLine($"   Please place '{TEMPLATE_FILENAME}' in the application directory");
                    System.Diagnostics.Debug.WriteLine($"   Then reconnect or restart the application");
                    return false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"✗ Error in FindTemplateInProject: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Creates a new document from the default template
        /// </summary>
        public static PdmObjectId CreateDocumentFromTemplate(PdmObjectId targetProject)
        {
            if (!IsTemplateAvailable())
            {
                throw new InvalidOperationException(
                    $"Default template is not available.\n" +
                    $"Please import '{TEMPLATE_FILENAME}' into your TopSolid project.\n" +
                    $"Template location: {GetTemplatePackagePath() ?? GetExpectedTemplateDirectory()}");
            }

            try
            {
                System.Diagnostics.Debug.WriteLine($"Creating document from template: {GetTemplateName()}");
                PdmObjectId newDoc = TopSolidHost.Pdm.CreateDocumentWithTemplate(targetProject, _defaultTemplate);
                System.Diagnostics.Debug.WriteLine($"✓ Document created from template: {TopSolidHost.Pdm.GetName(newDoc)}");
                return newDoc;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to create document from template: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets the template name
        /// </summary>
        public static string GetTemplateName()
        {
            if (!IsTemplateAvailable())
                return "No template";

            try
            {
                return TopSolidHost.Pdm.GetName(_defaultTemplate);
            }
            catch
            {
                return "Unknown template";
            }
        }

        /// <summary>
        /// Gets the template package file path if it exists
        /// </summary>
        public static string GetTemplatePackageLocation()
        {
            return GetTemplatePackagePath();
        }

        /// <summary>
        /// Checks if the template file exists in the installation directory
        /// </summary>
        public static bool TemplateFileExists()
        {
            string path = GetTemplatePackagePath();
            return !string.IsNullOrEmpty(path) && File.Exists(path);
        }

        /// <summary>
        /// Gets deployment instructions for the template
        /// </summary>
        public static string GetDeploymentInstructions()
        {
            return $"Template Deployment:\n" +
                   $"1. Copy '{TEMPLATE_FILENAME}' to the application directory\n" +
                   $"2. Application directory: {GetExpectedTemplateDirectory()}\n" +
                   $"3. Import the template into your TopSolid project once\n" +
                   $"4. After import, the application will automatically use it";
        }

        /// <summary>
        /// Resets the template cache (useful for debugging or reloading)
        /// </summary>
        public static void Reset()
        {
            _defaultTemplate = PdmObjectId.Empty;
            _isInitialized = false;
            System.Diagnostics.Debug.WriteLine("Template cache reset");
        }
    }
}
