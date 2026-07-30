// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.DirtyFlags
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace UI.ThreeDimensional;

[Flags]
public enum DirtyFlags
{
  None = 0,
  ResourcePath = 1,
  Animation = 2,
  Rotation = 4,
  WeaponFrame = 8,
  AnimationMode = 16, // 0x00000010
  All = AnimationMode | WeaponFrame | Rotation | Animation | ResourcePath, // 0x0000001F
}
