// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SpineSlot
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine.Unity;

public class SpineSlot : SpineAttributeBase
{
  public bool containsBoundingBoxes;

  public SpineSlot(
    string startsWith = "",
    string dataField = "",
    bool containsBoundingBoxes = false,
    bool includeNone = true,
    bool fallbackToTextField = false)
  {
    this.startsWith = startsWith;
    this.dataField = dataField;
    this.containsBoundingBoxes = containsBoundingBoxes;
    this.includeNone = includeNone;
    this.fallbackToTextField = fallbackToTextField;
  }
}
