// Decompiled with JetBrains decompiler
// Type: RepeatiRregularData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public struct RepeatiRregularData : INumberInterFace, IDynamicReference
{
  public SharedPInt maxCount;
  public SharedPInt[] costArray;
  public SkillCost eType;

  public void SafeSetReferenceID(int id)
  {
    this.maxCount.ReferenceID = id;
    foreach (SharedParams cost in this.costArray)
      cost.ReferenceID = id;
  }

  public INumberInterFace Copy()
  {
    RepeatiRregularData repeatiRregularData = new RepeatiRregularData();
    repeatiRregularData.maxCount = this.maxCount?.Copy();
    repeatiRregularData.eType = this.eType;
    if (this.costArray != null)
    {
      repeatiRregularData.costArray = new SharedPInt[this.costArray.Length];
      for (int index = 0; index < this.costArray.Length; ++index)
        repeatiRregularData.costArray[index] = this.costArray[index]?.Copy();
    }
    return (INumberInterFace) repeatiRregularData;
  }

  public void Clear()
  {
    SharedPInt maxCount = this.maxCount;
    if (maxCount != null)
      ((IReference) maxCount).Release();
    foreach (SharedPInt cost in this.costArray)
    {
      if (cost != null)
        ((IReference) cost).Release();
    }
  }
}
