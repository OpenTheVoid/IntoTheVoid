// Decompiled with JetBrains decompiler
// Type: OnceData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;

#nullable disable
public struct OnceData : INumberInterFace, IDynamicReference
{
  public SkillCost eType;
  public SharedPInt cost;

  public void SafeSetReferenceID(int id) => this.cost?.SafeSetReferenceID(id);

  public INumberInterFace Copy()
  {
    return (INumberInterFace) new OnceData()
    {
      eType = this.eType,
      cost = this.cost?.Copy()
    };
  }

  public void Clear()
  {
    SharedPInt cost = this.cost;
    if (cost == null)
      return;
    ((IReference) cost).Release();
  }
}
