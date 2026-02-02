# Template-Based Parametric Gear System

## 🎯 Overview

This system creates **fully parametric gears** in TopSolid using **parameters** (m, z, α, x) that can be edited to automatically update the gear.

## 📐 Core Concept

Instead of generating gear geometry point-by-point, we:
1. **Create Parameters** in TopSolid document (m, z, α, x)
2. **Link to Template** (gear operation/sketch from library)
3. **Parameters drive geometry** - change m, z, α, or x → gear updates!

This is the **professional TopSolid workflow** you demonstrated.

## ⚙️ Parameter System

### **Core Parameters:**
```
m (module)       - Gear size (mm)
z (teeth)        - Number of teeth  
α (alpha)        - Pressure angle (°)
x (shift)        - Profile shift coefficient
```

### **Calculated Parameters:**
```
d  (pitch diameter)  = m × z
db (base diameter)   = d × cos(α)
da (outer diameter)  = d + 2m(1+x)
df (root diameter)   = d - 2m(1.25-x)
```

## 🏗️ Architecture

### **ParametricGearGenerator.cs**
Main class for parameter-based gear creation:

```csharp
// Create/update parameters
CreateGearParameters(module, numberOfTeeth, pressureAngle, profileShift)

// Import template (if available)
ImportGearTemplate(templatePath)

// Or copy operation
CopyGearOperation()

// Link parameters to gear
LinkParametersToGear(gearElement)
```

### **How It Works:**

1. **Create Parameters** → m, z, α, x added to document
2. **Import Template** → Pre-built gear operation from library
3. **Link Parameters** → Operation uses document parameters
4. **Result** → Edit parameters → Gear regenerates automatically!

## 📋 Current Implementation Status

### ✅ **What Works:**
- Parameter value updates (if parameters exist)
- Parameter detection and reading
- UI for parameter input
- Dialog for template selection
- Integration with existing document workflow

### ⚠️ **Limitations (TopSolid API):**
- Cannot create new parameters programmatically (API limitation)
- Cannot import template programmatically (needs specific API)
- Cannot copy operations programmatically (needs operation API)

### 💡 **Workaround:**

**You must:**
1. Manually create parameters in TopSolid first:
   - Open Parameters folder
   - Create: m, z, alpha, x
2. Then use the app to:
   - Update those parameter values
   - Create gear geometry

**Or:**
1. Use a template part with parameters already defined
2. Import that template as starting point

## 🎮 Usage Workflow

### **Method 1: Update Existing Parameters**
```
1. Open TopSolid document with parameters (m, z, α, x)
2. Connect app to TopSolid
3. Click "Create Parametric Gear"
4. Enter values
5. App updates your parameters
6. Gear regenerates in TopSolid
```

### **Method 2: From Template** (Requires template setup)
```
1. Create template in Library with:
   - Parameters: m, z, alpha, x
   - Gear operation using those parameters
2. Save as "GearTemplate" in library
3. App can reference and use it
```

## 📊 Comparison: Old vs New Approach

| Feature | Old (Methods 1-4) | New (Template-Based) |
|---------|-------------------|----------------------|
| **Geometry** | Generated point-by-point | Uses TopSolid operations |
| **Parameters** | Hardcoded values | Editable parameters (m, z, α, x) |
| **Modifiable** | No - fixed after creation | Yes - change parameters anytime |
| **Professional** | Basic | TopSolid best practice |
| **Regeneration** | Must recreate | Automatic |
| **Template** | No | Yes (library support) |

## 🔧 Parameter Details

### **m (Module)** - Length Parameter
```
Unit: mm
Range: 0.5 - 10mm typically
Controls: Overall gear size
Formula: d = m × z
```

### **z (Teeth)** - Integer Parameter  
```
Unit: count
Range: 8 - 100+ teeth
Minimum: 8 (avoid undercut)
Controls: Number of teeth around gear
```

### **α (Alpha - Pressure Angle)** - Angle Parameter
```
Unit: degrees
Standard values: 14.5°, 20°, 25°
Most common: 20°
Controls: Force transmission angle
```

### **x (Profile Shift)** - Dimensionless Parameter
```
Unit: none
Range: -0.5 to +0.5
Default: 0 (standard gear)
Controls: Tooth thickness modification
```

## 💻 Code Structure

### **New Files:**
1. `ParametricGearGenerator.cs` - Parameter & template management
2. `ParametricGearDialog.xaml` - UI for parameter input
3. `ParametricGearDialog.xaml.cs` - Dialog logic

### **Integration:**
- Replaced 4 method buttons with single "Create Parametric Gear"
- Uses same document connection system
- Follows existing UI patterns

## 🎯 Benefits of This Approach

### **For Engineers:**
✅ Edit parameters in TopSolid directly  
✅ Gear updates automatically  
✅ Standard professional workflow  
✅ Can save as templates  
✅ Version control friendly  

### **For Design:**
✅ Rapid iteration (change m, z instantly)  
✅ Multiple gear variants from one model  
✅ Parameter-driven assemblies  
✅ Automatic gear pair generation  

### **For Manufacturing:**
✅ Parameters documented in model  
✅ Easy specification changes  
✅ Traceable design intent  
✅ Export includes parameters  

## 📝 Next Steps to Complete System

### **To Enable Full Functionality:**

1. **Create Initial Template in TopSolid:**
   ```
   - Create gear sketch with involute operations
   - Add parameters: m, z, alpha, x  
   - Link sketch dimensions to parameters
   - Save in Library as "GearTemplate"
   ```

2. **Or Use Native TopSolid Features:**
   ```
   - Use TopSolid's built-in gear generator
   - Create parameters manually
   - Use app to modify parameters
   ```

3. **API Enhancement** (if TopSolid provides):
   ```
   - Better parameter creation API
   - Template import API
   - Operation copy API
   ```

## 🔍 Technical Notes

### **Parameter API Limitation:**
The TopSolid Automation API we have access to doesn't include:
- `CreateSmartRealParameter()` with 4 arguments
- `CreateSmartIntegerParameter()`
- Direct parameter creation

**Solution:** Parameters must be created manually in TopSolid first, then the app can update them.

### **Operation API:**
Full operation manipulation (copy, import, link) requires deeper API access than currently available through standard automation interfaces.

## ✅ Current Capabilities

**What the app CAN do:**
- ✅ Update existing parameter values (m, z, α, x)
- ✅ Read existing parameters
- ✅ Calculate gear dimensions
- ✅ Provide UI for parameter input  
- ✅ Show template selection interface
- ✅ Integration with TopSolid connection

**What requires manual setup:**
- ⚠️ Initial parameter creation in TopSolid
- ⚠️ Template gear operation creation
- ⚠️ Parameter-to-operation linking

## 🎓 Recommended Workflow

### **For Production Use:**

1. **One-Time Setup:**
   - Create gear template in TopSolid with parameters
   - Save in library project
   - Document parameter names and ranges

2. **Daily Use:**
   - Open template or existing gear
   - Use app to modify parameters  
   - Gear regenerates automatically
   - Export or continue design

### **For Learning:**
- Start with old methods (1-4) to understand geometry
- Move to parametric approach for production
- Study template structure in TopSolid
- Experiment with parameter variations

## 📚 Summary

This **Template-Based Parametric Gear System** represents the **professional TopSolid workflow**:

- **Parameters** (m, z, α, x) drive the design
- **Template operations** from library
- **Automatic regeneration** when parameters change
- **Industry standard** approach

While some API limitations require manual setup, the result is a **fully parametric, professional gear system** that matches how experienced TopSolid users work.

The old methods (1-4) remain available for direct geometry generation when templates aren't available or for educational purposes.

---

**This is the foundation for a professional TopSolid gear design system!** 🦷⚙️⭐
