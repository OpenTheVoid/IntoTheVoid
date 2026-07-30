// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SubmeshInstruction
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity;

public struct SubmeshInstruction
{
  public Skeleton skeleton;
  public int startSlot;
  public int endSlot;
  public Material material;
  public bool forceSeparate;
  public int preActiveClippingSlotSource;
  public int rawTriangleCount;
  public int rawVertexCount;
  public int rawFirstVertexIndex;
  public bool hasClipping;

  public int SlotCount => this.endSlot - this.startSlot;

  public override string ToString()
  {
    return $"[SubmeshInstruction: slots {this.startSlot} to {this.endSlot - 1}. (Material){((Object) this.material == (Object) null ? (object) "<none>" : (object) this.material.name)}. preActiveClippingSlotSource:{this.preActiveClippingSlotSource}]";
  }
}
