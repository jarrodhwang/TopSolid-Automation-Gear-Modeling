# Template Deployment Guide

## Overview
The InvoluteOfCircle application uses a parametric gear template (`test_involute_of_circle.TopPkg`) to create gears in TopSolid. This guide explains how to deploy and use the template.

---

## Installation Directory Structure

When you install the application, the folder structure should look like this:

```
Installation Directory/
├── InvoluteOfCircle.exe          ← Main application
├── InvoluteOfCircle.dll
├── TopSolid DLLs...
└── test_involute_of_circle.TopPkg ← Template file (MUST BE HERE)
```

**Important**: The template file must be in the **same directory as the .exe file**.

---

## Deployment Steps

### 1. Copy Template to Installation Directory

**For End Users:**
```
Copy: test_involute_of_circle.TopPkg
To: [Installation Directory] (where InvoluteOfCircle.exe is located)
```

**For Developers:**
- During development: File is in solution directory
- For release build: Include template in build output
- For installer: Package template with application files

### 2. Import Template into TopSolid (One-Time Setup)

After copying the file, users must import it into TopSolid **once**:

1. **Open TopSolid**
2. **Select a Project** where you want to use the gear generator
3. **Import the Template:**
   - Method 1: Right-click project → Import → Select `test_involute_of_circle.TopPkg`
   - Method 2: File menu → Import Package → Browse to installation directory
   - Method 3: Drag and drop the .TopPkg file into the project

4. **Verify Import:**
   - The template document `test_involute_of_circle` should appear in your project
   - You may see it in the document tree

### 3. Connect Application to TopSolid

1. **Launch TopSolid first**
2. **Launch InvoluteOfCircle.exe**
3. **Click "Connect" button**
4. **Select your project** from the list
5. **Check the log window** - you should see:
   ```
   ✓ Template file found: test_involute_of_circle.TopPkg
   ✓ Template ready: test_involute_of_circle
   Ready to create parametric gears!
   ```

---

## How It Works

### Automatic Template Detection

The application automatically searches for the template in this order:

1. **Primary Location**: Application installation directory (where .exe is)
   ```
   C:\Program Files\InvoluteOfCircle\test_involute_of_circle.TopPkg
   ```

2. **Fallback Locations** (if not found in primary):
   - One level up from executable
   - Solution directory (during development)
   - Current working directory

### Template Usage Flow

```
┌─────────────────────────────────────────────────┐
│ 1. Application Startup                          │
│    └─ Search for .TopPkg file                   │
│       └─ Check installation directory           │
└─────────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────────┐
│ 2. Connect to TopSolid                          │
│    └─ User selects project                      │
│       └─ Search for template in project         │
└─────────────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────────────┐
│ 3. Create Parametric Gear                       │
│    └─ User clicks "Create Parametric Gear"      │
│       └─ Opens gear designer dialog             │
│          └─ User enters parameters (m, z, α, x) │
│             └─ Creates document from template   │
│                └─ Updates parameters            │
└─────────────────────────────────────────────────┘
```

---

## Troubleshooting

### Problem: "Template not found"

**Symptoms:**
```
⚠ Template file not found in installation directory
Expected location: C:\...\InvoluteOfCircle\
```

**Solution:**
1. Verify `test_involute_of_circle.TopPkg` exists in installation directory
2. Check file is not blocked (Right-click → Properties → Unblock)
3. Ensure application has read permissions

### Problem: "Template file found but not imported into project"

**Symptoms:**
```
✓ Template file found: test_involute_of_circle.TopPkg
⚠ Template file found but not imported into project
Action required: Import the template into TopSolid manually
```

**Solution:**
1. The file exists but hasn't been imported to TopSolid project
2. Follow "Import Template into TopSolid" steps above
3. After import, click "Refresh Projects" or reconnect

### Problem: "Default template is not available"

**Symptoms:**
- Message box: "Default template is not available"
- Cannot create parametric gears

**Solution:**
1. Ensure template file is in installation directory
2. Import template into current project in TopSolid
3. Select the project in the application
4. Check log for detailed error messages

---

## For Developers

### Including Template in Build

**Visual Studio Project Settings:**

1. Add template to project:
   ```xml
   <ItemGroup>
     <None Include="test_involute_of_circle.TopPkg">
       <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
     </None>
   </ItemGroup>
   ```

2. Build configuration:
   - Debug: Template copied to `bin\Debug\`
   - Release: Template copied to `bin\Release\`

### Creating Installer

**Using WiX, InstallShield, or similar:**

```xml
<!-- Include template file in installation -->
<File Source="test_involute_of_circle.TopPkg" />
```

**Using ClickOnce:**
- Add file to project
- Set "Copy to Output Directory" = "Copy always"
- Set "Build Action" = "Content"

### Deployment Checklist

- [ ] Template file (`test_involute_of_circle.TopPkg`) included
- [ ] File copied to same directory as .exe
- [ ] File permissions set correctly
- [ ] Installation documentation includes import steps
- [ ] Test on clean machine without development environment

---

## Template File Information

**File Details:**
- **Filename**: `test_involute_of_circle.TopPkg`
- **Type**: TopSolid Package File
- **Contains**: Parametric gear template with 4 parameters
- **Parameters**:
  - `m` - Module (Length, mm)
  - `z` - Number of teeth (Factor, dimensionless)
  - `alpha` - Pressure angle (Angle, degrees)
  - `x` - Profile shift coefficient (Factor, dimensionless)

**Template Features:**
- Fully parametric gear profile
- Involute tooth geometry
- Automatic updates when parameters change
- Ready for 3D extrusion

---

## User Instructions Summary

### Quick Start (End User)

1. **Install Application**
   - Ensure `test_involute_of_circle.TopPkg` is with the .exe

2. **One-Time Setup in TopSolid**
   - Import template into your project
   - Only needs to be done once per project

3. **Daily Use**
   - Open TopSolid
   - Run InvoluteOfCircle application
   - Connect → Select project → Create gears!

---

## Expected Directory Locations

### Development Environment
```
C:\Users\[user]\source\TopSolid\involute_of_circle\InvoluteOfCircle\
├── bin\
│   ├── Debug\
│   │   ├── InvoluteOfCircle.exe
│   │   └── test_involute_of_circle.TopPkg  ← Auto-copied
│   └── Release\
│       ├── InvoluteOfCircle.exe
│       └── test_involute_of_circle.TopPkg  ← Auto-copied
└── test_involute_of_circle.TopPkg  ← Source file
```

### Production Environment
```
C:\Program Files\InvoluteOfCircle\
├── InvoluteOfCircle.exe
├── [All DLL dependencies]
└── test_involute_of_circle.TopPkg  ← Must be here
```

### Portable Installation
```
[Any Directory]\InvoluteOfCircle\
├── InvoluteOfCircle.exe
└── test_involute_of_circle.TopPkg  ← Must be here
```

---

## Support Information

### Getting Help

If you encounter issues:

1. **Check Log Window** in application
   - Shows detailed status of template detection
   - Shows import instructions if needed

2. **Verify File Locations**
   - Run: `DefaultTemplateManager.GetExpectedTemplateDirectory()`
   - Check log for "Expected location" messages

3. **Debug Output**
   - Enable debug output to see detailed search paths
   - Check Visual Studio Output window during development

### Contact

For technical support or questions about template deployment, please refer to the main documentation or contact support.

---

## Version History

- **v1.0**: Initial template system with automatic detection
- Current location: Same directory as executable
- Automatic search in multiple locations
- Clear user feedback and instructions
