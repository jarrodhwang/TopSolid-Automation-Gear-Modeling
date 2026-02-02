# ✅ New Parametric Gear Designer - User Guide

## 🎉 All Features Working!

The system now includes a **modern gear designer** with:
1. ✅ **Default template support** (test_involute_of_circle.TopPkg)
2. ✅ **Live preview** of gear geometry
3. ✅ **All parameters editable** with sliders and text

---

## 🚀 Quick Start

### **Step 1: Import Template (One Time)**

1. Open TopSolid
2. Select your working project
3. Import the template package:
   - File → Import → Package
   - Select `test_involute_of_circle.TopPkg`
   - Import into your project

### **Step 2: Connect Application**

1. Launch the InvoluteOfCircle application
2. Click **"Connect"**
3. Select your project (the one with the template)

The app will automatically search for the template in your project.

### **Step 3: Create Gear**

1. Click **"🦷 Create Parametric Gear"**
2. The **Gear Designer Dialog** opens

---

## 🎨 Gear Designer Dialog

### **Left Panel: Parameters**

#### **Module (m)**
```
[  2.0  ] mm
├─────────────────────┤
0.5mm              10mm
```
- **Text Box**: Direct input
- **Slider**: Visual adjustment (0.5-10mm)
- Controls overall gear size

#### **Number of Teeth (z)**
```
[  20   ] teeth
├─────────────────────┤
8                  100
```
- **Text Box**: Direct input
- **Slider**: Visual adjustment (8-100)
- Minimum 8 teeth (avoids undercut)

#### **Pressure Angle (α)**
```
[  20.0  ] degrees
├─────────────────────┤
14.5°              25°

[14.5°] [20°] [25°]  ← Quick presets
```
- **Text Box**: Direct input
- **Slider**: Visual adjustment (14.5-25°)
- **Preset Buttons**: Click for standard angles

#### **Profile Shift (x)**
```
[  0.0   ] (coefficient)
├─────────────────────┤
-0.5               +0.5
```
- **Text Box**: Direct input
- **Slider**: Visual adjustment (-0.5 to +0.5)
- 0 = standard gear

#### **Calculated Dimensions** (Auto-updates)
```
📊 Calculated Dimensions
├─ Pitch Diameter (d):   40.00 mm
├─ Outer Diameter (da):  44.00 mm
├─ Root Diameter (df):   35.00 mm
└─ Base Diameter (db):   37.59 mm
```

### **Right Panel: Live Preview**

```
┌─────────────────────────────┐
│  👁️ Gear Preview            │
├─────────────────────────────┤
│                             │
│         ╱───╲              │
│      ╱─────────╲           │
│    ╱             ╲         │
│   │   ┌─────┐   │        │
│   │   │     │   │        │
│   │   └─────┘   │        │
│    ╲             ╱         │
│      ╲─────────╱           │
│         ╲───╱              │
│                             │
│  Root  Base  Pitch  Outer   │
└─────────────────────────────┘
```

**Shows:**
- Root circle (gray)
- Base circle (light blue)
- Pitch circle (blue dashed)
- Outer circle (dark gray)
- Simplified tooth profiles
- Circle labels

**Updates:** Real-time as you adjust parameters!

---

## 🎮 Usage Examples

### **Example 1: Standard Gear**
```
Module (m):         2.0 mm
Teeth (z):          20
Pressure Angle (α): 20°
Profile Shift (x):  0

Result:
├─ Pitch Ø: 40.00 mm
├─ Outer Ø: 44.00 mm
└─ Root Ø:  35.00 mm
```

### **Example 2: Larger Gear**
```
Module (m):         3.0 mm    ← Adjust slider
Teeth (z):          25        ← Adjust slider
Pressure Angle (α): 20°
Profile Shift (x):  0

Result:
├─ Pitch Ø: 75.00 mm
├─ Outer Ø: 81.00 mm
└─ Root Ø:  67.50 mm
```

### **Example 3: With Profile Shift**
```
Module (m):         2.0 mm
Teeth (z):          12        ← Small gear
Pressure Angle (α): 20°
Profile Shift (x):  +0.3      ← Positive shift

Result: Thicker teeth, prevents undercut
```

---

## ⚙️ How Parameters Work

### **Slider ↔ Text Synchronization**

When you:
- **Move slider** → Text updates
- **Type in text** → Slider moves
- **Change any parameter** → Preview updates instantly!

### **Live Preview Updates**

```
Change Module 2.0 → 3.0
  ↓
Preview updates showing:
  ├─ Larger gear
  ├─ Updated circles
  ├─ Recalculated dimensions
  └─ New tooth profiles
  
All in real-time! ✨
```

---

## 💾 Apply to TopSolid

### **When Ready:**

1. Adjust all parameters as desired
2. Watch preview update in real-time
3. Click **"✓ Apply to TopSolid"**

### **What Happens:**

```
Application:
├─ Creates new document from template
├─ Opens document in TopSolid
├─ Updates parameters (m, z, α, x)
└─ Gear regenerates automatically!

Result in TopSolid:
├─ Parametric gear document
├─ Editable parameters
└─ Fully regenerative geometry
```

---

## 🎯 Workflow Tips

### **Tip 1: Use Sliders for Quick Exploration**
```
Scenario: "What size gear do I need?"

Action:
1. Move Module slider: 1.0 → 5.0
2. Watch preview scale
3. See calculated diameters
4. Find the right size visually!
```

### **Tip 2: Use Preset Buttons**
```
Scenario: "Standard pressure angle needed"

Action:
1. Click [20°] button
2. Instantly set to standard
3. No typing needed!
```

### **Tip 3: Fine-Tune with Text**
```
Scenario: "Need exact module 2.75mm"

Action:
1. Click text box
2. Type "2.75"
3. Slider adjusts automatically
4. Preview updates instantly
```

### **Tip 4: Check Calculated Dimensions**
```
Before applying:
├─ Verify pitch diameter fits your design
├─ Check outer diameter clearance
├─ Confirm root diameter doesn't interfere
└─ Use preview for visual verification
```

---

## 📐 Parameter Relationships

### **Module (m) affects:**
- ✓ Pitch diameter: `d = m × z`
- ✓ All diameters scale proportionally
- ✓ Tooth size increases/decreases

### **Teeth (z) affects:**
- ✓ Pitch diameter: `d = m × z`
- ✓ Angular spacing between teeth
- ✓ Gear ratio capabilities

### **Pressure Angle (α) affects:**
- ✓ Base circle size: `db = d × cos(α)`
- ✓ Force transmission angle
- ✓ Tooth strength and efficiency

### **Profile Shift (x) affects:**
- ✓ Tooth thickness
- ✓ Outer diameter: `da = d + 2m(1+x)`
- ✓ Root diameter: `df = d - 2m(1.25-x)`
- ✓ Used to prevent undercut on small gears

---

## 🔍 Visual Indicators

### **In Preview:**

```
Color Coding:
├─ Light Gray:  Root circle
├─ Light Blue:  Base circle
├─ Blue Dashed: Pitch circle (reference)
├─ Dark Gray:   Outer circle
├─ Red Dot:     Center point
└─ Labels:      Circle names
```

### **Dimension Panel:**

```
Real-time calculations:
├─ Bold labels
├─ Formatted values (2 decimals)
├─ "mm" unit indicators
└─ Updates as you type/slide
```

---

## ✅ Success Indicators

### **When Everything is Ready:**

1. ✅ Preview shows complete gear
2. ✅ All dimensions calculated
3. ✅ No red warnings
4. ✅ Template found (logged)
5. ✅ "Apply to TopSolid" button enabled

### **After Applying:**

```
Success Dialog:
┌────────────────────────────┐
│ ✓ Gear created successfully!│
├────────────────────────────┤
│ Parameters:                │
│ • Module: 2.0mm           │
│ • Teeth: 20               │
│ • Pressure Angle: 20°     │
│ • Profile Shift: 0.0      │
│                           │
│ Document: [Name]          │
│                           │
│ You can now modify...     │
└────────────────────────────┘
```

---

## 🆘 Troubleshooting

### **"Template Not Found"**

**Symptoms:** Warning in log, can't create gear

**Solution:**
1. Import `test_involute_of_circle.TopPkg` manually
2. Reconnect application
3. Select project again
4. Template should be found

### **"Preview Not Updating"**

**Symptoms:** Moving sliders doesn't update preview

**Solution:**
1. Click in text box
2. Make a small change
3. Preview should refresh
4. Or close and reopen dialog

### **"Can't Apply to TopSolid"**

**Symptoms:** Apply button grayed out or error

**Solution:**
1. Check TopSolid connection
2. Verify project selected
3. Ensure template exists
4. Check log for specific error

---

## 🎓 Best Practices

### **1. Start with Standard Values**
```
Module: 2.0mm
Teeth: 20
Angle: 20°
Shift: 0
```

### **2. Use Preview Before Applying**
- Visually verify gear looks correct
- Check dimensions match requirements
- Ensure no geometry issues

### **3. Small Increments for Fine-Tuning**
- Use text input for exact values
- Sliders for quick exploration
- Preview updates help confirm changes

### **4. Save Favorite Combinations**
- Note parameter sets that work well
- Create multiple gears from same template
- Build your gear library

---

## 🚀 Advanced Usage

### **Creating Gear Series**

```
Base Design:
Module: 2.0mm, Teeth: 20

Variations:
1. m=2.0, z=15  (smaller)
2. m=2.0, z=20  (standard)
3. m=2.0, z=25  (larger)
4. m=2.0, z=30  (largest)

All with same module = compatible gears!
```

### **Profile Shift for Small Gears**

```
Problem: z=10, undercut risk

Solution:
├─ z: 10
├─ x: +0.3  ← Positive shift
└─ Result: Thicker teeth, no undercut
```

### **Custom Pressure Angles**

```
Standard: 20°
Heavy Duty: 25° (stronger)
Legacy: 14.5° (older designs)

Type exact value: 22.5° for custom
```

---

## 📊 Summary

### **What You Get:**

✅ **Visual gear designer** with real-time preview  
✅ **All parameters** editable (m, z, α, x)  
✅ **Sliders + text** for flexible input  
✅ **Live calculations** of all dimensions  
✅ **Instant feedback** as you design  
✅ **Template-based** for reliability  
✅ **TopSolid integration** for parametric gears  

### **Key Benefits:**

- 🎨 **See before you create**
- ⚡ **Fast iteration**
- 📐 **Accurate dimensions**
- 🔄 **Parametric workflow**
- ✨ **Professional results**

---

**Start designing gears visually with full parameter control!** 🦷⚙️✨
