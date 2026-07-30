// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityAttrValues
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class EntityAttrValues : AttrValues
{
  protected override int Count => 12;

  public static EntityAttrValues operator +(EntityAttrValues p1, EntityAttrValues p2)
  {
    EntityAttrValues entityAttrValues = ReferencePool.Acquire<EntityAttrValues>();
    for (int index = 0; index < p1.ValueArray.Length; ++index)
      entityAttrValues.ValueArray[index] = p1.ValueArray[index] + p2.ValueArray[index];
    return entityAttrValues;
  }

  public override AttrValues Copy()
  {
    EntityAttrValues entityAttrValues = ReferencePool.Acquire<EntityAttrValues>();
    for (int index = 0; index < this.Count; ++index)
      entityAttrValues.ValueArray[index] = this.ValueArray[index];
    return (AttrValues) entityAttrValues;
  }
}
