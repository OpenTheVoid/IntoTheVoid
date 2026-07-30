// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.Object3DSizeType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UI.ThreeDimensional;

public enum Object3DSizeType
{
  Null,
  [CustomAttribute.UISize(1920, 1080)] DefaultSize,
  [CustomAttribute.UISize(1100, 1800)] RoleSize,
  [CustomAttribute.UISize(1728, 1728)] MainSize,
  [CustomAttribute.UISize(960, 1400)] TeamSize,
  [CustomAttribute.UISize(1140, 1660)] TeamSize2,
  [CustomAttribute.UISize(1104, 2168)] OutDialogue,
  Count,
}
