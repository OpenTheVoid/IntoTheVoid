// Decompiled with JetBrains decompiler
// Type: RepeatRegularData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public struct RepeatRegularData : INumberInterFace, IDynamicReference
{
  public SharedPInt maxCount;
  public SkillCost eType;
  public SharedPInt cost;
  public SharedPFloat frequency;

  public void SafeSetReferenceID(int id)
  {
    this.maxCount.ReferenceID = id;
    this.cost.ReferenceID = id;
    this.frequency.ReferenceID = id;
  }

  public INumberInterFace Copy()
  {
    return (INumberInterFace) new RepeatRegularData()
    {
      maxCount = this.maxCount?.Copy(),
      cost = this.cost?.Copy(),
      frequency = this.frequency?.Copy(),
      eType = this.eType
    };
  }

  public void Clear()
  {
    SharedPInt maxCount = this.maxCount;
    if (maxCount != null)
      ((IReference) maxCount).Release();
    SharedPInt cost = this.cost;
    if (cost != null)
      ((IReference) cost).Release();
    SharedPFloat frequency = this.frequency;
    if (frequency == null)
      return;
    ((IReference) frequency).Release();
  }
}
