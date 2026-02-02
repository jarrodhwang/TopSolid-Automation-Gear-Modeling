# Quick Reference: Template Deployment

## 📦 Installation Structure

```
YourInstallationFolder/
├── InvoluteOfCircle.exe
├── InvoluteOfCircle.dll
├── TopSolid DLLs...
└── test_involute_of_circle.TopPkg  ← REQUIRED
```

## ⚡ Quick Setup (3 Steps)

### 1. Copy Template
Place `test_involute_of_circle.TopPkg` in **same folder** as `InvoluteOfCircle.exe`

### 2. Import in TopSolid (One-Time)
- Open TopSolid
- Right-click project → Import
- Select `test_involute_of_circle.TopPkg`
- Done! (Only need to do this once per project)

### 3. Use Application
- Run `InvoluteOfCircle.exe`
- Click "Connect"
- Select your project
- Check log: Should see "✓ Template ready"

## 🔍 Verification

### ✅ Success Indicators
```
Log Window Shows:
✓ Template file found: test_involute_of_circle.TopPkg
✓ Template ready: test_involute_of_circle
Ready to create parametric gears!
```

### ⚠️ Common Issues

**Template File Not Found**
```
Problem: ✗ Template file not found
Solution: Copy .TopPkg to installation folder
```

**Template Not Imported**
```
Problem: ⚠ Template file found but not imported
Solution: Import .TopPkg in TopSolid (File > Import)
```

## 📋 Deployment Checklist

- [ ] `test_involute_of_circle.TopPkg` with .exe
- [ ] File in same directory as executable
- [ ] Imported into TopSolid project once
- [ ] Application connects successfully
- [ ] Log shows "Template ready"

## 🎯 Key Points

- ✅ Template must be in **installation directory**
- ✅ Import **once per TopSolid project**
- ✅ After import, works automatically
- ✅ No configuration files needed
- ✅ Works in any installation location

## 📞 Troubleshooting

1. **Check log window** - detailed status messages
2. **Verify file location** - must be with .exe
3. **Check import status** - import in TopSolid once
4. **Reconnect** - click Disconnect/Connect if needed

---

**Installation Path Example:**
```
C:\Program Files\InvoluteOfCircle\
├── InvoluteOfCircle.exe
└── test_involute_of_circle.TopPkg  ← Here!
```

**Development Path Example:**
```
C:\Users\sj\source\TopSolid\involute_of_circle\InvoluteOfCircle\bin\Debug\
├── InvoluteOfCircle.exe
└── test_involute_of_circle.TopPkg  ← Auto-copied!
```
