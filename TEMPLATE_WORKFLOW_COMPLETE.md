# Complete Template-Based Gear Workflow

## 🎯 How It Works Now

The system now properly implements the **professional TopSolid template workflow** using `CreateDocumentWithTemplate()`.

## 📋 Complete Process Flow

### **1. Select Template**
```
User clicks "Browse..." 
  → TemplateBrowserDialog opens
  → Shows Library/Working Projects
  → User selects Part file
  → Returns PdmObjectId of template
```

### **2. Create Document from Template**
```csharp
PdmObjectId newDoc = TopSolidHost.Pdm.CreateDocumentWithTemplate(
    owner,      // Current project
    templateDoc // Selected template
);
```

### **3. Open New Document**
```csharp
DocumentId newDocId = TopSolidHost.Documents.GetDocument(newDoc);
TopSolidHost.Documents.Open(ref newDocId);
```

### **4. Update Parameters**
```
ParametricGearGenerator.CreateGearParameters(
    module, teeth, pressureAngle, profileShift
);
```

### **5. Result**
```
✅ New document based on template
✅ Contains template's geometry
✅ Parameters (m, z, α, x) updated
✅ Gear regenerates when parameters change
```

## 🔧 Template Requirements

Your template Part file should have:

### **Required Parameters:**
```
Name: m
Type: Real
Unit: Length (mm)
Purpose: Gear module

Name: z  
Type: Integer
Purpose: Number of teeth

Name: alpha
Type: Real
Unit: Angle (°)
Purpose: Pressure angle

Name: x
Type: Real
Purpose: Profile shift coefficient
```

### **Required Geometry:**
```
✅ Sketch with involute curves
✅ Reference circles (base, pitch, outer, root)
✅ Gear tooth profile
```

### **Required Links:**
```
✅ Sketch dimensions linked to parameters
✅ Formulas using m, z, alpha, x
✅ Calculated parameters (d, db, da, df)
```

## 🎮 Step-by-Step Usage

### **Step 1: Prepare Template in TopSolid**

1. **Create a new Part document**
   ```
   File → New → Part
   Name: "GearTemplate.TopPrt"
   ```

2. **Create parameters**
   ```
   Open Parameters folder
   Right-click → New Real Parameter
   - Name: m, Unit: Length (mm), Value: 2
   - Name: alpha, Unit: Angle (°), Value: 20
   
   Right-click → New Integer Parameter
   - Name: z, Value: 20
   
   Right-click → New Real Parameter
   - Name: x, Value: 0
   ```

3. **Create gear sketch**
   ```
   Use TopSolid's involute function or your method
   Link dimensions to parameters:
   - Pitch diameter = m * z
   - Base diameter = (m * z / 2) * cos(alpha)
   - Etc.
   ```

4. **Save in Library**
   ```
   Save to Library Project
   Location: MyLibrary/Gears/GearTemplate.TopPrt
   ```

### **Step 2: Use Template in Application**

1. **Connect to TopSolid**
   ```
   Click "Connect"
   Select project for new gear
   ```

2. **Create Parametric Gear**
   ```
   Click "🦷 Create Parametric Gear"
   ```

3. **Select Template Option**
   ```
   ☑️ Import from Library Template
   Click "Browse..."
   ```

4. **Browse for Template**
   ```
   TemplateBrowserDialog:
   - Select "MyLibrary" project
   - Find "GearTemplate.TopPrt"
   - Click "Select Template"
   ```

5. **Set Parameters**
   ```
   Module (m): 3.0 mm
   Teeth (z): 25
   Pressure Angle (α): 20°
   Profile Shift (x): 0
   ```

6. **Create**
   ```
   Click "Create Parametric Gear"
   → New document created from template
   → Parameters updated (m=3, z=25, α=20, x=0)
   → Gear regenerates with new values!
   ```

## 🔄 What Happens Behind the Scenes

### **When You Click "Create Parametric Gear":**

```
1. Application calls:
   CreateDocumentWithTemplate(project, templateDoc)
   
2. TopSolid creates new document:
   - Copies all geometry from template
   - Copies all parameters from template
   - Maintains all parameter links
   
3. Application opens new document:
   TopSolidHost.Documents.Open()
   
4. Application updates parameters:
   SetRealValue(m_param, 3.0)
   SetIntegerValue(z_param, 25)
   SetRealValue(alpha_param, 20.0)
   SetRealValue(x_param, 0.0)
   
5. TopSolid regenerates geometry:
   - Parameters changed
   - Linked dimensions update
   - Sketch regenerates
   - Gear profile updates automatically!
```

## 📐 Parameter Linking Examples

### **In Your Template:**

```
Pitch Diameter sketch dimension:
  Formula: m * z
  Links to: parameters 'm' and 'z'

Base Circle radius:
  Formula: (m * z / 2) * cos(alpha)
  Links to: 'm', 'z', 'alpha'

Outer Circle radius:
  Formula: (m * z / 2) + m * (1 + x)
  Links to: 'm', 'z', 'x'

Tooth thickness:
  Formula: (PI * m / 2) + (2 * x * m * tan(alpha))
  Links to: 'm', 'x', 'alpha'
```

### **After Parameter Update:**

```
User changes m from 2 to 3:
  → Pitch Diameter: 2*20=40mm → 3*20=60mm ✓
  → Base Circle: 18.79mm → 28.19mm ✓
  → Outer Circle: 22mm → 33mm ✓
  → Tooth thickness: 3.14mm → 4.71mm ✓
  → Entire gear scales up automatically!
```

## 💡 Advanced Template Features

### **Multiple Gear Types:**

```
Library Structure:
├── GearTemplate_Spur.TopPrt
│   └── Parameters: m, z, alpha, x
├── GearTemplate_Helical.TopPrt
│   └── Parameters: m, z, alpha, x, beta (helix angle)
├── GearTemplate_Internal.TopPrt
│   └── Parameters: m, z, alpha, x
└── GearTemplate_Rack.TopPrt
    └── Parameters: m, length, alpha
```

### **Calculated Parameters in Template:**

```
Create these as formulas:
d = m * z                    (Pitch diameter)
db = d * cos(alpha)         (Base diameter)  
da = d + 2*m*(1+x)          (Outer diameter)
df = d - 2*m*(1.25-x)       (Root diameter)
ha = m*(1+x)                (Addendum)
hf = m*(1.25-x)             (Dedendum)
```

### **Conditional Geometry:**

```
Use parameter conditions:
IF z < 17 THEN
  Show "Undercut Warning"
  Suggest x > 0
```

## 🎯 Benefits of This Approach

### **For Users:**
✅ Select proven template
✅ Enter only 4 values (m, z, α, x)
✅ Get complete parametric gear
✅ Modify anytime
✅ No geometry creation needed

### **For Templates:**
✅ Created once, used many times
✅ Tested and validated
✅ Version controlled
✅ Shared across team
✅ Standardized parameters

### **For Manufacturing:**
✅ Consistent design
✅ Documented parameters
✅ Easy specification changes
✅ Quality control
✅ Rapid prototyping

## 📊 Comparison: Manual vs Template

| Aspect | Manual Creation | Template-Based |
|--------|-----------------|----------------|
| **Time** | 30+ minutes | 30 seconds |
| **Parameters** | Create manually | Already linked |
| **Geometry** | Draw from scratch | Pre-built |
| **Validation** | User responsibility | Pre-validated |
| **Consistency** | Varies | Standardized |
| **Errors** | Possible | Minimized |
| **Updates** | Manual rework | Automatic |

## 🔍 Troubleshooting

### **"No template selected"**
**Solution:** Click "Browse..." and select a Part file

### **"Template has no parameters"**
**Solution:** Open template in TopSolid, add m, z, alpha, x parameters

### **"Gear doesn't update"**
**Solution:** Check that template geometry is linked to parameters

### **"Wrong gear size"**
**Solution:** Verify units (mm for module, degrees for angle)

### **"Template not found"**
**Solution:** 
- Check Library Projects checkbox
- Refresh project list
- Verify template is in accessible project

## ✅ Quality Checklist

Before using a template:
- [ ] Has parameters: m, z, alpha, x
- [ ] Parameters have correct units
- [ ] Geometry linked to parameters
- [ ] Test with different values
- [ ] Saved in Library Project
- [ ] Documented parameter ranges

After creating gear:
- [ ] Check Parameters folder
- [ ] Verify parameter values
- [ ] Test parameter changes
- [ ] Geometry updates correctly
- [ ] No errors in regeneration

## 🎓 Creating Your First Template

### **Quick Start Guide:**

1. **Start Simple**
   ```
   Create basic spur gear
   Add only m, z, alpha
   Test with 2-3 different values
   ```

2. **Add Features**
   ```
   Add profile shift (x)
   Add calculated parameters
   Add construction geometry
   ```

3. **Refine**
   ```
   Test edge cases (small z, large m)
   Add constraints
   Document usage
   ```

4. **Share**
   ```
   Save to Library
   Add to team repository
   Document parameter ranges
   ```

## 🚀 Next Steps

1. **Create your first template** in TopSolid
2. **Save it to Library Project**
3. **Use Browse button** to select it
4. **Test with different parameters**
5. **Refine template based on results**
6. **Create template family** for different applications

---

**You now have a professional, template-based parametric gear system that matches industry-standard TopSolid workflows!** 🦷⚙️⭐
