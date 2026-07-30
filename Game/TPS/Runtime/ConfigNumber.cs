// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ConfigNumber
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Battle;

#nullable disable
namespace TPS.RunTime;

public class ConfigNumber : EntityArrangementGetCountFunc
{
  public int index;

  public override IEntityGetCount Copy()
  {
    ConfigNumber configNumber = ReferencePool.Acquire<ConfigNumber>();
    configNumber.index = this.index;
    return (IEntityGetCount) configNumber;
  }

  public override int GetCount()
  {
    EntityArrangementData arrangementData = Singleton<EntityManager>.instance.GetArrangementData(this.index);
    return arrangementData != null && arrangementData.Entities != null ? arrangementData.Entities.Length : 0;
  }
}
