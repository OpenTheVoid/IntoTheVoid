// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AttrValues
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public class AttrValues : IReference
{
  public int[] ValueArray;

  protected virtual int Count => 449;

  public AttrValues()
  {
    this.ValueArray = new int[this.Count];
    for (int index = 0; index < this.Count; ++index)
      this.ValueArray[index] = 0;
  }

  public void Clear()
  {
    for (int index = 0; index < this.Count; ++index)
      this.ValueArray[index] = 0;
  }

  public static AttrValues operator +(AttrValues p1, AttrValues p2)
  {
    AttrValues attrValues = ReferencePool.Acquire<AttrValues>();
    for (int index = 0; index < p1.ValueArray.Length; ++index)
      attrValues.ValueArray[index] = p1.ValueArray[index] + p2.ValueArray[index];
    return attrValues;
  }

  public virtual AttrValues Copy()
  {
    AttrValues attrValues = ReferencePool.Acquire<AttrValues>();
    for (int index = 0; index < this.Count; ++index)
      attrValues.ValueArray[index] = this.ValueArray[index];
    return attrValues;
  }
}
