// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.BindingDescriptionList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

public class BindingDescriptionList : List<BindingDescription>
{
  public BindingDescription.BindingType typeMask;
  public bool addUnusedBindings;
  public int axisInputSourceMask;
  public BindingDescriptionList.NameFormatter menuNameFormatter;

  public BindingDescriptionList(
    BindingDescription.BindingType typeMask,
    bool addUnusedBindings,
    int axisInputSourceMask,
    BindingDescriptionList.NameFormatter menuNameFormatter)
    : base(16 /*0x10*/)
  {
    this.Setup(typeMask, addUnusedBindings, axisInputSourceMask, menuNameFormatter);
  }

  public void Setup(
    BindingDescription.BindingType typeMask,
    bool addUnusedBindings,
    int axisInputSourceMask,
    BindingDescriptionList.NameFormatter menuNameFormatter)
  {
    this.typeMask = typeMask;
    this.addUnusedBindings = addUnusedBindings;
    this.menuNameFormatter = menuNameFormatter;
    this.axisInputSourceMask = axisInputSourceMask;
  }

  public void Add(InputBindingBase binding, string name, string menuPath, Object undoObject)
  {
    int num;
    switch (binding)
    {
      case AxisBinding _:
        num = 2;
        break;
      case DigitalBinding _:
        num = 1;
        break;
      case EmuTouchBinding _:
        num = 32 /*0x20*/;
        break;
      case MousePositionBinding _:
        num = 64 /*0x40*/;
        break;
      default:
        num = (int) sbyte.MaxValue;
        break;
    }
    BindingDescription.BindingType bindingType = (BindingDescription.BindingType) num;
    string str = this.menuNameFormatter != null ? this.menuNameFormatter(binding, name) : name;
    if ((bindingType & this.typeMask) == bindingType && bindingType != BindingDescription.BindingType.All)
      this.Add(new BindingDescription()
      {
        type = bindingType,
        name = name,
        nameFormatted = str,
        menuPath = menuPath,
        undoObject = undoObject,
        binding = binding
      });
    menuPath = $"{menuPath}{str}/";
    binding.GetSubBindingDescriptions(this, undoObject, menuPath);
  }

  public void Add(
    AxisBinding binding,
    InputRig.InputSource sourceType,
    string name,
    string menuPath,
    Object undoObject)
  {
    if ((this.typeMask & BindingDescription.BindingType.Axis) == (BindingDescription.BindingType) 0 || (this.axisInputSourceMask & 1 << (int) (sourceType & (InputRig.InputSource) 31 /*0x1F*/)) == 0)
      return;
    string str = this.menuNameFormatter != null ? this.menuNameFormatter((InputBindingBase) binding, name) : name;
    this.Add(new BindingDescription()
    {
      type = BindingDescription.BindingType.Axis,
      axisSource = sourceType,
      name = name,
      nameFormatted = str,
      menuPath = menuPath,
      undoObject = undoObject,
      binding = (InputBindingBase) binding
    });
  }

  public delegate string NameFormatter(InputBindingBase bind, string name);
}
