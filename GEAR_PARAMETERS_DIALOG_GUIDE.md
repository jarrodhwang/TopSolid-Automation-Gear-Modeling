# Gear Parameters Dialog - User Guide

## 🎯 Overview

The **Gear Parameters Dialog** provides a professional interface for engineers to input gear specifications with **real-time preview** before generating the gear in TopSolid.

## 📐 Input Parameters

### 1. **Module (m)**
- **Range**: 0.5 - 10 mm
- **Default**: 2 mm
- **Description**: Basic gear size parameter (tooth size)
- **Controls**: Slider + Text Input

**Common Values:**
- `0.5 - 1 mm`: Small precision gears (watches, instruments)
- `1 - 3 mm`: Small machinery gears
- `3 - 6 mm`: Medium machinery gears  
- `6 - 10 mm`: Large industrial gears

### 2. **Number of Teeth (Z)**
- **Range**: 8 - 100 teeth
- **Default**: 20 teeth
- **Minimum**: 8 teeth (to avoid undercut)
- **Description**: Total teeth around gear circumference
- **Controls**: Slider + Text Input

**Recommendations:**
- `< 15 teeth`: Risk of undercut (use profile shift)
- `15 - 30 teeth`: Common for small gears
- `30 - 60 teeth`: Common for medium gears
- `> 60 teeth`: Large gears

### 3. **Pressure Angle (α)**
- **Options**: 14.5°, 20°, 25° (or custom)
- **Default**: 20° (most common)
- **Description**: Angle of force transmission
- **Controls**: Dropdown + Text Input

**Standards:**
| Angle | Use Case |
|-------|----------|
| **14.5°** | Older standard, smoother/quieter |
| **20°** | Modern standard, stronger teeth |
| **25°** | High load applications |

### 4. **Profile Shift (x)**
- **Range**: -0.5 to +0.5
- **Default**: 0 (standard gear)
- **Description**: Tooth thickness modification
- **Enable**: Checkbox must be checked
- **Controls**: Slider + Text Input

**Effects:**
```
Positive (+):
  → Thicker teeth at pitch circle
  → Increases outer diameter
  → Decreases root diameter
  → Prevents undercut on small gears
  → Higher load capacity

Negative (-):
  → Thinner teeth at pitch circle
  → Decreases outer diameter
  → Increases root diameter
  → Allows smaller center distances
```

**When to use:**
- `x = 0`: Standard gears (most common)
- `x > 0`: Small gears (< 17 teeth) to avoid undercut
- `x > 0`: High load applications
- `x < 0`: Space-constrained applications

## 📊 Calculated Dimensions

The dialog **automatically calculates** and displays:

### **Pitch Diameter (d)**
```
d = m × Z
```
Theoretical circle where gears mesh.

### **Base Diameter (db)**
```
db = d × cos(α)
```
Circle from which involute curve starts.

### **Outer Diameter (da)**
```
da = d + 2m(1 + x)
```
Tip of gear teeth.

### **Root Diameter (df)**
```
df = d - 2m(1.25 - x)
```
Bottom of tooth spaces.

### **Addendum (ha)**
```
ha = m(1 + x)
```
Height above pitch circle.

### **Dedendum (hf)**
```
hf = m(1.25 - x)
```
Depth below pitch circle.

## 👁️ Preview Window

### **Features:**
- ✅ **Real-time update** as parameters change
- ✅ **Visual representation** of gear profile
- ✅ **Reference circles** shown:
  - Root circle (Light Gray, dashed)
  - Pitch circle (Blue, dashed)
  - Outer circle (Red, dashed)
- ✅ **Simplified teeth** representation
- ✅ **Scales automatically** to fit window

### **Preview Info:**
Displays:
- Number of teeth
- Module value
- Pitch diameter

## 🎮 Usage Workflow

### **Step-by-Step:**

1. **Open Dialog**
   - Click "Method 3: Complete Gear Wheel ⭐" button
   - Or use other generation methods

2. **Adjust Parameters**
   - Move sliders OR type values
   - Enable profile shift if needed
   - Watch preview update in real-time

3. **Review Calculations**
   - Check calculated dimensions
   - Verify they meet your requirements

4. **Choose Generation Type**
   - **"Generate Complete Gear"** → Full gear with all teeth
   - **"Generate Single Tooth"** → One tooth with references
   - **"Cancel"** → Close without generating

5. **Confirm**
   - Gear is created in TopSolid
   - Ready for extrusion to 3D

## 💡 Example Workflows

### **Example 1: Standard Small Gear**
```
Module: 2mm
Teeth: 20
Pressure Angle: 20°
Profile Shift: 0

Results:
- Pitch Diameter: 40mm
- Outer Diameter: 44mm
- Perfect for general use
```

### **Example 2: Small Gear (Avoid Undercut)**
```
Module: 2mm
Teeth: 12
Pressure Angle: 20°
Profile Shift: +0.3  ← Important!

Results:
- Pitch Diameter: 24mm
- Thicker teeth, no undercut
- Suitable for 12 teeth
```

### **Example 3: High Load Gear**
```
Module: 5mm
Teeth: 30
Pressure Angle: 25°  ← Higher angle
Profile Shift: +0.2  ← Thicker teeth

Results:
- Pitch Diameter: 150mm
- Very strong teeth
- Industrial application
```

### **Example 4: Space-Constrained**
```
Module: 1.5mm
Teeth: 40
Pressure Angle: 20°
Profile Shift: -0.2  ← Smaller OD

Results:
- Pitch Diameter: 60mm
- Outer Diameter reduced
- Fits tight spaces
```

## 🔧 Advanced Tips

### **Parameter Selection Guide:**

**For Module:**
- Consider: Load, speed, space, manufacturing
- Larger module = Stronger but bulkier
- Smaller module = Compact but weaker

**For Number of Teeth:**
- Consider: Gear ratio, space, smoothness
- More teeth = Smoother operation
- Fewer teeth = More compact

**For Pressure Angle:**
- 14.5°: Quiet, smooth, legacy systems
- 20°: Best all-around choice
- 25°: High strength, noisy

**For Profile Shift:**
- Use when Z < 17 to avoid undercut
- Use for fine-tuning center distance
- Use for optimizing load distribution

### **Avoiding Undercut:**

**Minimum teeth without undercut:**
```
Z_min = 2 / (sin²(α))

For α = 20°: Z_min ≈ 17 teeth
For α = 14.5°: Z_min ≈ 32 teeth
For α = 25°: Z_min ≈ 13 teeth
```

**Solution:** Use positive profile shift when Z < Z_min

### **Gear Pair Design:**

When designing **meshing gears**:

1. **Same Module**: Both gears must have same module
2. **Same Pressure Angle**: Both must match
3. **Center Distance**:
   ```
   C = (Z₁ + Z₂) × m / 2
   ```
4. **Gear Ratio**:
   ```
   i = Z₂ / Z₁
   ```

**Example Pair:**
```
Pinion:
- Module: 2mm
- Teeth: 15
- Profile Shift: +0.3

Gear:
- Module: 2mm
- Teeth: 45
- Profile Shift: -0.3

Gear Ratio: 3:1
Center Distance: 60mm
```

## 🎨 UI Features

### **Interactive Elements:**
- 🎚️ **Sliders**: Quick value adjustment
- ⌨️ **Text Boxes**: Precise value entry
- 📋 **Dropdown**: Standard angle selection
- ✅ **Checkbox**: Enable/disable profile shift
- 🖼️ **Canvas**: Live preview
- 📊 **Display**: Calculated dimensions

### **Validation:**
- Values automatically constrained to valid ranges
- Invalid inputs rejected
- Calculations update immediately

### **Keyboard Support:**
- **Tab**: Navigate between fields
- **Enter**: Apply value
- **Esc**: Cancel dialog

## 📝 Output Options

### **Generate Complete Gear** ⭐
- Creates **all teeth** around circumference
- Ready for **extrusion** to 3D
- **Closed profile** for manufacturing
- **Best for**: Final gear production

### **Generate Single Tooth**
- Creates **one tooth** with references
- Shows **all design circles**
- Good for **understanding** geometry
- **Best for**: Learning, verification

## ✅ Quality Checks

Before generating, verify:

- [ ] Module suits application load/space
- [ ] Teeth count avoids undercut (or uses profile shift)
- [ ] Pressure angle matches mating gear
- [ ] Outer diameter fits available space
- [ ] Root diameter provides enough strength
- [ ] Preview shows expected shape

## 🚀 Next Steps After Generation

1. **In TopSolid:**
   - Sketch created in current document
   - Ready for extrusion operation

2. **For 3D Gear:**
   - Use "Extrude" operation
   - Specify face width
   - Add bore/shaft hole
   - Add keyway if needed

3. **For Manufacturing:**
   - Export to CAM
   - Generate toolpaths
   - Create NC code

## 🎓 Learning Resources

### **Understanding Gear Formulas:**
- Module: Basic size unit (mm)
- Diametral Pitch (DP): Teeth per inch (Imperial)
  ```
  DP = 25.4 / m
  ```
- Circular Pitch: Distance between teeth
  ```
  p = π × m
  ```

### **Gear Design Standards:**
- **ISO 53**: Cylindrical gears for general engineering
- **AGMA 2001**: Fundamental rating factors
- **DIN 3960**: Definitions and parameters

## 💡 Pro Tips

1. **Start with standard values** (m=2, Z=20, α=20°)
2. **Use preview** to visualize before generating
3. **Save parameters** by documenting in project
4. **Test small** before full production
5. **Verify calculations** with gear design software
6. **Consider manufacturing** capabilities

---

**The Gear Parameters Dialog provides professional-grade control over gear design while remaining accessible to engineers at all levels!** 🦷⚙️
