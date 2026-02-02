# Parameter Reading Troubleshooting Guide

## 🔍 Common Issues and Solutions

### Issue: "Could not read parameters" Error

**Error Message:**
```
TopSolid.Kernel.DB.Parameters.RealParameterEntity' 형식 개체를
TopSolid.Kernel.DB.Parameters.IntegerParameterEntity' 형식 개체로 캐스팅할 수 없습니다.
```

**Cause:**
Trying to access internal TopSolid API types that are not accessible from external code.

**Solution:**
✅ **Fixed!** The code now uses only public API methods:
- `GetParameterType()` - Check parameter type first
- `GetRealValue()` - For Real parameters
- `GetIntegerValue()` - For Integer parameters
- No internal type casting

---

## 📋 Parameter Reading Process

### **Step 1: Get All Parameters**
```csharp
List<ElementId> docParams = TopSolidHost.Parameters.GetParameters(document);
```

### **Step 2: Check Each Parameter**
```csharp
foreach (ElementId param in docParams)
{
    string name = TopSolidHost.Elements.GetName(param);
    ParameterType type = TopSolidHost.Parameters.GetParameterType(param);
    
    // Only process if it's a gear parameter
    if (name.ToLower() == "m" && type == ParameterType.Real)
    {
        double value = TopSolidHost.Parameters.GetRealValue(param);
        // ...
    }
}
```

### **Step 3: Convert Units**
```csharp
// TopSolid stores in SI units
// Real parameters with Length unit are in meters
Module_mm = value_SI * 1000.0;  // meters to mm

// Real parameters with Angle unit are in radians
Angle_degrees = value_SI * 180.0 / Math.PI;  // radians to degrees
```

---

## ⚠️ Parameter Requirements

### **Your Template Must Have:**

```
Parameter: m
├─ Type: Real
├─ Unit: Length
└─ Name: Exactly "m" (case-insensitive)

Parameter: z
├─ Type: Integer
└─ Name: Exactly "z" (case-insensitive)

Parameter: alpha
├─ Type: Real
├─ Unit: Angle
└─ Name: Exactly "alpha" (case-insensitive)

Parameter: x
├─ Type: Real
└─ Name: Exactly "x" (case-insensitive)
```

---

## 🔧 How to Create Parameters in TopSolid

### **Method 1: Manual Creation**

1. **Open your template Part**
2. **Expand Parameters folder** in document tree
3. **Right-click Parameters** → New Parameter

**For Module (m):**
```
Type: Real
Name: m
Value: 2.0
Unit: Length (mm)
```

**For Number of Teeth (z):**
```
Type: Integer
Name: z
Value: 20
```

**For Pressure Angle (alpha):**
```
Type: Real
Name: alpha
Value: 20.0
Unit: Angle (°)
```

**For Profile Shift (x):**
```
Type: Real
Name: x
Value: 0.0
Unit: None
```

### **Method 2: Through Formulas**

```
In TopSolid sketch or operation:
1. Add dimension
2. Right-click dimension → Create Parameter
3. Name it: m, z, alpha, or x
4. Set initial value
```

---

## 📊 Unit Conversion Reference

### **Length (Module)**
```
TopSolid Internal: meters (SI)
Display: millimeters (mm)
Conversion: mm = meters × 1000
```

**Example:**
```
Template has: m = 0.002 (meters in SI)
App reads: m = 0.002 × 1000 = 2.0mm
User sees: 2.0mm
```

### **Angle (Pressure Angle)**
```
TopSolid Internal: radians (SI)
Display: degrees (°)
Conversion: degrees = radians × 180 / π
```

**Example:**
```
Template has: alpha = 0.349066 (radians in SI)
App reads: alpha = 0.349066 × 180 / π = 20.0°
User sees: 20.0°
```

### **Dimensionless (Profile Shift)**
```
TopSolid Internal: no units
Display: no units
Conversion: direct value
```

**Example:**
```
Template has: x = 0.0
App reads: x = 0.0
User sees: 0.0
```

---

## 🎯 Fallback Behavior

### **If Parameters Can't Be Read:**

```
1. Document is still created from template ✓
2. Warning message shown to user ⚠️
3. User can enter values manually ✓
4. Parameters will be created if missing ✓
```

**User Experience:**
```
┌────────────────────────────────────┐
│ ⚠ Parameter Reading Failed          │
├────────────────────────────────────┤
│ Template selected but could not    │
│ read parameters.                   │
│                                    │
│ The document has been created      │
│ from the template.                 │
│ You can enter parameter values     │
│ manually.                          │
│                                    │
│ Note: Make sure your template      │
│ has parameters named:              │
│ m, z, alpha, x                     │
│                                    │
│             [ OK ]                 │
└────────────────────────────────────┘
```

---

## 🔍 Debugging Parameter Reading

### **Check If Parameters Exist:**

1. **Open template in TopSolid**
2. **Expand Parameters folder**
3. **Verify parameters exist:**
   - m (Real, Length)
   - z (Integer)
   - alpha (Real, Angle)
   - x (Real)

### **Check Parameter Names:**

```csharp
// In code, add debug output:
foreach (ElementId param in docParams)
{
    string name = TopSolidHost.Elements.GetName(param);
    ParameterType type = TopSolidHost.Parameters.GetParameterType(param);
    Debug.WriteLine($"Found parameter: {name}, Type: {type}");
}
```

**Expected Output:**
```
Found parameter: m, Type: Real
Found parameter: z, Type: Integer
Found parameter: alpha, Type: Real
Found parameter: x, Type: Real
```

### **Check Parameter Values:**

```csharp
if (type == ParameterType.Real)
{
    double value = TopSolidHost.Parameters.GetRealValue(param);
    Debug.WriteLine($"  Value (SI): {value}");
}
```

---

## ✅ Validation Checklist

Before using template:

- [ ] Template has parameter named "m"
- [ ] m is Real type with Length unit
- [ ] Template has parameter named "z"
- [ ] z is Integer type
- [ ] Template has parameter named "alpha"
- [ ] alpha is Real type with Angle unit
- [ ] Template has parameter named "x"
- [ ] x is Real type
- [ ] All parameter names use lowercase
- [ ] Parameters have reasonable values
- [ ] Template geometry is linked to parameters

---

## 🎓 Best Practices

### **1. Consistent Naming**
```
Always use: m, z, alpha, x
Not: Module, Teeth, PressureAngle, Shift
```

### **2. Correct Units**
```
m: Length unit (mm preferred)
alpha: Angle unit (° preferred)
z: Integer (no units)
x: Real (no units)
```

### **3. Reasonable Ranges**
```
m: 0.5 - 10.0 mm (typical)
z: 8 - 100 teeth (minimum 8)
alpha: 14.5°, 20°, or 25° (standard)
x: -0.5 to +0.5 (typical range)
```

### **4. Link Geometry**
```
All sketch dimensions should reference parameters:
- Pitch diameter = m × z
- Base radius = (m × z / 2) × cos(alpha)
- etc.
```

---

## 🆘 Common Problems

### **Problem: "No parameters found"**

**Symptoms:**
- Warning message shown
- Manual entry required

**Solutions:**
1. Check parameter names (must be exactly: m, z, alpha, x)
2. Check parameter types (Real or Integer as appropriate)
3. Verify parameters are in main document (not sub-documents)

### **Problem: "Wrong values displayed"**

**Symptoms:**
- Module shows 0.002 instead of 2.0
- Angle shows 0.349 instead of 20.0

**Solutions:**
1. Check unit conversion in code
2. Verify parameter units in template
3. Ensure SI conversion is applied

### **Problem: "Parameters not updating geometry"**

**Symptoms:**
- Values change but gear doesn't update

**Solutions:**
1. Check geometry is linked to parameters in template
2. Verify formulas reference parameter names
3. Test parameter changes manually in TopSolid first

---

## 📝 Summary

**What Works Now:**
✅ Public API methods only (no internal types)  
✅ Proper type checking before reading  
✅ Unit conversion (SI to display units)  
✅ Error handling with fallback  
✅ User-friendly error messages  

**If Parameters Can't Be Read:**
✅ Document still created  
✅ Manual entry available  
✅ Clear guidance provided  

**User Experience:**
- Seamless when template is correct
- Graceful fallback when issues occur
- Always able to proceed with manual entry

---

**The system now handles parameter reading robustly and provides clear feedback when issues occur!** 🔧✅
