// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.BindingDescription
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace ControlFreak2.Internal;

public struct BindingDescription
{
  public BindingDescription.BindingType type;
  public string name;
  public string nameFormatted;
  public string menuPath;
  public InputBindingBase binding;
  public InputRig.InputSource axisSource;
  public UnityEngine.Object undoObject;

  [Flags]
  public enum BindingType
  {
    Digital = 1,
    Axis = 2,
    EmuTouch = 32, // 0x00000020
    MousePos = 64, // 0x00000040
    All = 127, // 0x0000007F
  }
}
