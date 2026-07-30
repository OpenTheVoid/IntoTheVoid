// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EntityFlagPredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class EntityFlagPredit : IBeUnitPredict
{
  public EntityFlag EntityFlag;

  protected override bool _invoke(BeUnit unit)
  {
    return unit is EntityUnit entityUnit && entityUnit.EntitySht != null && entityUnit.HasEntityFlag(this.EntityFlag);
  }

  public override IBeUnitPredict Copy()
  {
    EntityFlagPredit entityFlagPredit = ReferencePool.Acquire<EntityFlagPredit>();
    entityFlagPredit.m_Reverse = this.m_Reverse;
    entityFlagPredit.EntityFlag = this.EntityFlag;
    return (IBeUnitPredict) entityFlagPredit;
  }

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }
}
