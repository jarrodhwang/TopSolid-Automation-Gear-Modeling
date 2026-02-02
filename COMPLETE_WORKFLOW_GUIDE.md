# Complete Template Workflow with Live Preview

## 🎯 What This Does

The system now provides a **complete template-based parametric gear workflow**:

1. **Browse** and select template from library
2. **Create** new document from template automatically
3. **Read** existing parameters (m, z, α, x) from template
4. **Preview** current values and calculated dimensions
5. **Modify** parameters with live preview
6. **Update** parameters in document → gear regenerates instantly!

## 📋 Complete Workflow

### **Step 1: Select Template**
```
User clicks "🦷 Create Parametric Gear"
  ↓
Dialog opens
  ↓
User clicks "Browse..."
  ↓
TemplateBrowserDialog shows Library Projects
  ↓
User selects Part file (e.g., "GearTemplate.TopPrt")
  ↓
Click "Select Template"
```

### **Step 2: Automatic Document Creation**
```csharp
// System automatically creates document from template
PdmObjectId newDoc = CreateDocumentWithTemplate(project, template);

// Opens the document
DocumentId docId = GetDocument(newDoc);
Open(ref docId);
```

### **Step 3: Parameter Reading**
```csharp
// System reads existing parameters from template
List<ElementId> params = GetParameters(document);

// Finds and reads: m, z, alpha, x
foreach (param in params)
{
    if (name == "m")
        Module = ConvertFromSI(GetRealValue(param));
    if (name == "z")
        Teeth = GetIntegerValue(param);
    // ... etc
}
```

### **Step 4: Show in Dialog with Preview**
```
Dialog now shows:
┌─────────────────────────────────────┐
│ Gear Parameters                     │
├─────────────────────────────────────┤
│ Module (m):      [2.0    ] mm       │
│ Teeth (z):       [20     ] teeth    │
│ Pressure Angle:  [20°    ] ▼        │
│ Profile Shift:   [0.00   ]          │
├─────────────────────────────────────┤
│ 📊 Preview                          │
│ Template Parameters:                │
│ Module: 2.00mm                      │
│ Teeth: 20                           │
│ Pressure Angle: 20.0°               │
│ Profile Shift: 0.00                 │
│                                     │
│ Calculated:                         │
│ Pitch Ø: 40.00mm                    │
│ Outer Ø: 44.00mm                    │
│ Root Ø: 35.00mm                     │
└─────────────────────────────────────┘
```

### **Step 5: Live Parameter Modification**
```
User changes Module from 2.0 to 3.0
  ↓
TextChanged event fires
  ↓
Preview updates instantly:
  Pitch Ø: 40mm → 60mm
  Outer Ø: 44mm → 66mm
  Root Ø: 35mm → 52.5mm
```

### **Step 6: Apply Changes**
```
User clicks "Create Parametric Gear"
  ↓
System updates parameters in document:
  SetRealValue(m_param, 3.0mm)
  SetIntegerValue(z_param, 20)
  SetRealValue(alpha_param, 20°)
  SetRealValue(x_param, 0.0)
  ↓
TopSolid regenerates geometry automatically
  ↓
Gear appears with new dimensions!
```

## 🔍 Technical Details

### **Parameter Reading Process:**

```csharp
// 1. Get all parameters
List<ElementId> docParams = TopSolidHost.Parameters.GetParameters(document);

// 2. Find gear parameters by name
foreach (ElementId param in docParams)
{
    string name = TopSolidHost.Elements.GetName(param).ToLower();
    
    switch (name)
    {
        case "m":
            // Read module (Length unit)
            double moduleValue = GetRealValue(param);
            UnitType unitType;
            string unitSymbol;
            GetRealUnit(param, out unitType, out unitSymbol);
            Module = ConvertFromSI(UnitType.Length, moduleValue);
            break;
            
        case "z":
            // Read teeth (Integer)
            NumberOfTeeth = GetIntegerValue(param);
            break;
            
        case "alpha":
            // Read pressure angle (Angle unit)
            double alphaValue = GetRealValue(param);
            PressureAngle = ConvertFromSI(UnitType.Angle, alphaValue);
            break;
            
        case "x":
            // Read profile shift (dimensionless)
            ProfileShift = GetRealValue(param);
            break;
    }
}
```

### **Parameter Writing Process:**

```csharp
// Start modification
TopSolidHost.Application.StartModification("Update Gear Parameters", false);

// Update each parameter
if (templateParams.ContainsKey("m"))
{
    // Convert mm to SI (meters)
    int unitIndex = TopSolidHost.Units.SearchUnit(UnitType.Length, "mm");
    double siValue = TopSolidHost.Units.ConvertToSI(UnitType.Length, unitIndex, newModule);
    TopSolidHost.Parameters.SetRealValue(templateParams["m"], siValue);
}

if (templateParams.ContainsKey("z"))
{
    TopSolidHost.Parameters.SetIntegerValue(templateParams["z"], newTeeth);
}

if (templateParams.ContainsKey("alpha"))
{
    int angleUnitIndex = TopSolidHost.Units.SearchUnit(UnitType.Angle, "°");
    double siAngle = TopSolidHost.Units.ConvertToSI(UnitType.Angle, angleUnitIndex, newAngle);
    TopSolidHost.Parameters.SetRealValue(templateParams["alpha"], siAngle);
}

if (templateParams.ContainsKey("x"))
{
    TopSolidHost.Parameters.SetRealValue(templateParams["x"], newShift);
}

// End modification - triggers regeneration
TopSolidHost.Application.EndModification(true, true);
```

## 📊 Preview Calculations

The live preview shows:

### **Direct Parameters:**
- Module (m)
- Number of Teeth (z)
- Pressure Angle (α)
- Profile Shift (x)

### **Calculated Dimensions:**
```
Pitch Diameter:  d = m × z
Base Diameter:   db = d × cos(α)
Outer Diameter:  da = d + 2m(1+x)
Root Diameter:   df = d - 2m(1.25-x)
Addendum:        ha = m(1+x)
Dedendum:        hf = m(1.25-x)
```

### **Example Calculation:**
```
Input:
  m = 2.0mm
  z = 20
  α = 20°
  x = 0.0

Calculated:
  d  = 2.0 × 20 = 40.00mm
  db = 40 × cos(20°) = 37.59mm
  da = 40 + 2×2.0×(1+0) = 44.00mm
  df = 40 - 2×2.0×(1.25-0) = 35.00mm
```

## 🎮 User Experience

### **Flow:**
```
1. Click "Create Parametric Gear"
   ↓
2. Click "Browse..." → Select "GearTemplate.TopPrt"
   ↓
3. [System creates document and reads parameters]
   ↓
4. Dialog shows current values:
   Module: 2.0mm (from template)
   Teeth: 20 (from template)
   ...
   Preview shows calculated dimensions
   ↓
5. User changes Module to 3.0mm
   ↓
6. Preview updates instantly:
   Pitch Ø: 40mm → 60mm ✓
   ↓
7. Click "Create Parametric Gear"
   ↓
8. [System updates parameters]
   ↓
9. Gear regenerates in TopSolid with new size!
```

## 💡 Key Features

### **1. Automatic Document Creation**
✅ Creates document from template  
✅ Opens automatically  
✅ Ready for parameter updates  

### **2. Parameter Detection**
✅ Finds m, z, alpha, x automatically  
✅ Reads current values  
✅ Handles units correctly  

### **3. Live Preview**
✅ Updates as you type  
✅ Shows calculated dimensions  
✅ Immediate feedback  

### **4. Direct Parameter Update**
✅ Updates existing parameters  
✅ No recreation needed  
✅ Geometry regenerates automatically  

## 🔧 Template Requirements

Your template must have:

### **Required Parameters:**
```
Name: m
Type: Real
Unit: Length (mm)
Value: Any (e.g., 2.0)

Name: z
Type: Integer
Value: Any (e.g., 20)

Name: alpha
Type: Real
Unit: Angle (°)
Value: Usually 20.0

Name: x
Type: Real
Value: Usually 0.0
```

### **Required Geometry:**
```
✅ Sketch with gear profile
✅ Dimensions linked to parameters
✅ Formulas using m, z, alpha, x
```

### **Example Links in Template:**
```
Pitch Circle Diameter:
  = m * z

Base Circle Diameter:
  = (m * z / 2) * cos(alpha)

Outer Circle Diameter:
  = m * z + 2 * m * (1 + x)

Root Circle Diameter:
  = m * z - 2 * m * (1.25 - x)
```

## 📐 Workflow Diagram

```
┌─────────────────────────────────────┐
│   User Action: Browse Template     │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  System: Create Document from       │
│  Template (CreateDocumentWithTemplate)│
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  System: Open Document              │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  System: Read Parameters            │
│  - Find m, z, alpha, x              │
│  - Get current values               │
│  - Convert units                    │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  Dialog: Show Values & Preview      │
│  - Display current parameters       │
│  - Calculate dimensions             │
│  - Update preview on change         │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  User Action: Modify Values         │
│  - Change module                    │
│  - Change teeth                     │
│  - See live preview                 │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  User Action: Click Create          │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  System: Update Parameters          │
│  - SetRealValue(m, newValue)        │
│  - SetIntegerValue(z, newValue)     │
│  - SetRealValue(alpha, newValue)    │
│  - SetRealValue(x, newValue)        │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│  TopSolid: Regenerate Geometry      │
│  - Parameters changed               │
│  - Linked dimensions update         │
│  - Gear profile regenerates         │
└──────────────┬──────────────────────┘
               ↓
┌─────────────────────────────────────┐
│   Result: Updated Gear in TopSolid! │
└─────────────────────────────────────┘
```

## ✅ Complete Feature List

**Template Management:**
✅ Browse library/working projects  
✅ Select Part files  
✅ Create document from template  

**Parameter Handling:**
✅ Read existing parameters (m, z, α, x)  
✅ Display current values  
✅ Update parameter values  
✅ Handle units correctly  

**User Interface:**
✅ Live preview of dimensions  
✅ Calculated gear properties  
✅ Instant feedback  
✅ Clear parameter names  

**Integration:**
✅ Works with TopSolid parameters  
✅ Triggers automatic regeneration  
✅ Maintains parameter links  
✅ Professional workflow  

## 🎯 Result

**You now have a complete, professional parametric gear system that:**

1. ✅ **Finds** templates in your library
2. ✅ **Creates** new document automatically
3. ✅ **Reads** existing parameters
4. ✅ **Shows** live preview
5. ✅ **Updates** parameters directly
6. ✅ **Regenerates** gear automatically

**This is exactly how professional TopSolid users work with parametric parts!** 🦷⚙️⭐
