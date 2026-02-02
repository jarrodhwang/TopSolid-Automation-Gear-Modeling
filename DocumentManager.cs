using System;
using System.Collections.Generic;
using System.Linq;
using TopSolid.Kernel.Automating;

namespace InvoluteOfCircle
{
    /// <summary>
    /// Document types supported by TopSolid
    /// </summary>
    public enum DocumentType
    {
        None,
        Part,
        Assembly,
        Drafting,
        Material,
        Machine,
        Electrode,
        Mold,
        MillTurn,
        Method,
        Project,
        PartSetup,
        OldPartSetup,
        MachineComponent,
        CustomizedCoolantsAndPressures,
        LinkMovementRules,
        NCFiles,
        Folder,
        Library,
        TemplatesFolder
    }

    /// <summary>
    /// Helper class for TopSolid document management operations
    /// </summary>
    public static class DocumentManager
    {
        /// <summary>
        /// Gets the document type from PDM object identifier.
        /// </summary>
        /// <param name="id">The PDM object identifier.</param>
        /// <returns>Document type</returns>
        public static DocumentType GetDocumentType(PdmObjectId id)
        {
            if (id.IsEmpty)
            {
                return DocumentType.None;
            }

            string outExtension;
            PdmObjectType type = TopSolidHost.Pdm.GetType(id, out outExtension);

            switch (type)
            {
                case PdmObjectType.TopSolidDocument:
                    return GetDocumentTypeFromExtension(outExtension);

                case PdmObjectType.WorkingProject:
                    return DocumentType.Project;

                case PdmObjectType.Folder:
                    return DocumentType.Folder;

                case PdmObjectType.LibraryProject:
                    return DocumentType.Library;

                case PdmObjectType.TemplatesFolder:
                    return DocumentType.TemplatesFolder;

                default:
                    return DocumentType.None;
            }
        }

        /// <summary>
        /// Gets the document type from file extension.
        /// </summary>
        /// <param name="extension">The file extension.</param>
        /// <returns>Document type</returns>
        private static DocumentType GetDocumentTypeFromExtension(string extension)
        {
            switch (extension)
            {
                case ".TopPrt":
                    return DocumentType.Part;
                case ".TopAsm":
                    return DocumentType.Assembly;
                case ".TopDft":
                    return DocumentType.Drafting;
                case ".TopMat":
                    return DocumentType.Material;
                case ".TopMac":
                    return DocumentType.Machine;
                case ".TopEld":
                    return DocumentType.Electrode;
                case ".TopMold":
                    return DocumentType.Mold;
                case ".TopMillTurn":
                    return DocumentType.MillTurn;
                case ".TopMillTurnMethod":
                    return DocumentType.Method;
                case ".TopPrj":
                    return DocumentType.Project;
                case ".TopNewPrtSet":
                    return DocumentType.PartSetup;
                case ".TopPrtSet":
                    return DocumentType.OldPartSetup;
                case ".TopMacComp":
                    return DocumentType.MachineComponent;
                case ".TopCCool":
                    return DocumentType.CustomizedCoolantsAndPressures;
                case ".TopLnk":
                    return DocumentType.LinkMovementRules;
                case ".TopNcf":
                    return DocumentType.NCFiles;
                default:
                    return DocumentType.None;
            }
        }

        /// <summary>
        /// Gets the file extension for a document type.
        /// </summary>
        /// <param name="inType">The document type.</param>
        /// <returns>File extension</returns>
        public static string GetDocumentExtension(DocumentType inType)
        {
            switch (inType)
            {
                case DocumentType.Part:
                    return ".TopPrt";
                case DocumentType.Assembly:
                    return ".TopAsm";
                case DocumentType.Drafting:
                    return ".TopDft";
                case DocumentType.Material:
                    return ".TopMat";
                case DocumentType.Machine:
                    return ".TopMac";
                case DocumentType.Electrode:
                    return ".TopEld";
                case DocumentType.Mold:
                    return ".TopMold";
                case DocumentType.MillTurn:
                    return ".TopMillTurn";
                case DocumentType.Method:
                    return ".TopMillTurnMethod";
                case DocumentType.Project:
                    return ".TopPrj";
                case DocumentType.PartSetup:
                    return ".TopNewPrtSet";
                case DocumentType.OldPartSetup:
                    return ".TopPrtSet";
                case DocumentType.MachineComponent:
                    return ".TopMacComp";
                case DocumentType.CustomizedCoolantsAndPressures:
                    return ".TopCCool";
                case DocumentType.LinkMovementRules:
                    return ".TopLnk";
                case DocumentType.NCFiles:
                    return ".TopNcf";
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Creates a new document in the specified owner.
        /// </summary>
        /// <param name="inOwner">The owner PDM object identifier.</param>
        /// <param name="docType">The document type to create.</param>
        /// <param name="useDefaultTemplate">if set to <c>true</c> use default template.</param>
        /// <returns>Created document PDM object identifier</returns>
        public static PdmObjectId CreateDocument(PdmObjectId inOwner, DocumentType docType, bool useDefaultTemplate)
        {
            PdmObjectId createdDoc = TopSolidHost.Pdm.CreateDocument(inOwner, GetDocumentExtension(docType), useDefaultTemplate);
            return createdDoc;
        }

        /// <summary>
        /// Creates a document with a specific template.
        /// </summary>
        /// <param name="inOwner">The owner PDM object identifier.</param>
        /// <param name="inTemplate">The template PDM object identifier.</param>
        /// <returns>Created document PDM object identifier</returns>
        public static PdmObjectId CreateDocumentWithTemplate(PdmObjectId inOwner, PdmObjectId inTemplate)
        {
            if (inTemplate.IsEmpty)
            {
                return PdmObjectId.Empty;
            }
            else
            {
                return TopSolidHost.Pdm.CreateDocumentWithTemplate(inOwner, inTemplate);
            }
        }

        /// <summary>
        /// Gets all sub documents of a folder recursively.
        /// </summary>
        /// <param name="folderId">The folder identifier.</param>
        /// <returns>List of document PDM object identifiers</returns>
        public static List<PdmObjectId> GetAllSubDocuments(PdmObjectId folderId)
        {
            List<PdmObjectId> allDocuments = new List<PdmObjectId>();

            List<PdmObjectId> outFoldersList;
            List<PdmObjectId> outDocumentList;

            //Get all documents and all folders of the first level
            TopSolidHost.Pdm.GetConstituents(folderId, out outFoldersList, out outDocumentList);

            allDocuments.AddRange(outDocumentList);

            //Recursively get all documents from sub-folders
            foreach (PdmObjectId objectId in outFoldersList)
            {
                allDocuments.AddRange(GetAllSubDocuments(objectId));
            }

            return allDocuments;
        }

        /// <summary>
        /// Gets all sub documents of a specific type from a folder recursively.
        /// </summary>
        /// <param name="folderId">The folder identifier.</param>
        /// <param name="inType">The document type to filter.</param>
        /// <returns>List of document PDM object identifiers</returns>
        public static List<PdmObjectId> GetAllSubDocuments(PdmObjectId folderId, DocumentType inType)
        {
            List<PdmObjectId> allDocuments = new List<PdmObjectId>();

            List<PdmObjectId> outFoldersList;
            List<PdmObjectId> outDocumentList;

            //Get all documents and all folders of the first level
            TopSolidHost.Pdm.GetConstituents(folderId, out outFoldersList, out outDocumentList);

            //Filter by document type
            allDocuments.AddRange(outDocumentList.Where(t => GetDocumentType(t) == inType).ToList());

            //Recursively get all documents from sub-folders
            foreach (PdmObjectId objectId in outFoldersList)
            {
                allDocuments.AddRange(GetAllSubDocuments(objectId, inType));
            }

            return allDocuments;
        }

        /// <summary>
        /// Gets a parameter value from a list of parameters by friendly name.
        /// </summary>
        /// <param name="inParams">The parameter list.</param>
        /// <param name="friendlyName">The friendly name of the parameter.</param>
        /// <returns>Parameter value as object</returns>
        public static object GetParameter(List<ElementId> inParams, string friendlyName)
        {
            try
            {
                ElementId inParam = inParams.Where(p => TopSolidHost.Elements.GetFriendlyName(p) == friendlyName).FirstOrDefault();
                
                switch (TopSolidHost.Parameters.GetParameterType(inParam))
                {
                    case ParameterType.Real:
                        return TopSolidHost.Parameters.GetRealValue(inParam);
                    case ParameterType.Text:
                        return TopSolidHost.Parameters.GetTextValue(inParam);
                    case ParameterType.Integer:
                        return TopSolidHost.Parameters.GetIntegerValue(inParam);
                    case ParameterType.Boolean:
                        return TopSolidHost.Parameters.GetBooleanValue(inParam);
                    case ParameterType.DateTime:
                        return TopSolidHost.Parameters.GetDateTimeValue(inParam);
                    case ParameterType.Code:
                        return TopSolidHost.Parameters.GetCodeValue(inParam);
                    default:
                        throw new InvalidOperationException("Unsupported parameter type");
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Sets the parameter value.
        /// </summary>
        /// <param name="inDoc">The document identifier.</param>
        /// <param name="inParam">The parameter element identifier.</param>
        /// <param name="value">The value to set.</param>
        public static void SetParameterValue(DocumentId inDoc, ElementId inParam, object value)
        {
            if (inDoc.IsEmpty) return;

            if (TopSolidHost.Application.StartModification("Set Parameter Value", false))
            {
                try
                {
                    TopSolidHost.Documents.EnsureIsDirty(ref inDoc);

                    //Perform modification on document
                    switch (TopSolidHost.Parameters.GetParameterType(inParam))
                    {
                        case ParameterType.Real:
                            TopSolidHost.Parameters.SetRealValue(inParam, (double)value);
                            break;
                        case ParameterType.Text:
                            TopSolidHost.Parameters.SetTextValue(inParam, (string)value);
                            break;
                        case ParameterType.Integer:
                            TopSolidHost.Parameters.SetIntegerValue(inParam, (int)value);
                            break;
                        case ParameterType.Boolean:
                            TopSolidHost.Parameters.SetBooleanValue(inParam, (bool)value);
                            break;
                        case ParameterType.DateTime:
                            TopSolidHost.Parameters.SetDateTimeValue(inParam, (DateTime)value);
                            break;
                        case ParameterType.Code:
                            TopSolidHost.Parameters.SetCodeValue(inParam, (string)value);
                            break;
                        case ParameterType.Unclassified:
                        case ParameterType.None:
                        default:
                            break;
                    }

                    TopSolidHost.Application.EndModification(true, true);
                }
                catch
                {
                    TopSolidHost.Application.EndModification(false, false);
                }
            }
        }
    }
}
