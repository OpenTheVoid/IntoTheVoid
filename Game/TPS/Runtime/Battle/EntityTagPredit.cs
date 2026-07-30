// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EntityTagPredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class EntityTagPredit : IBeUnitPredict
{
  public EntityTag EntityTag;

  protected override bool _invoke(BeUnit unit)
  {
    return unit is EntityUnit entityUnit && entityUnit.EntitySht != null && entityUnit.HasEntityTag(this.EntityTag);
  }

  public override IBeUnitPredict Copy()
  {
    EntityTagPredit entityTagPredit = ReferencePool.Acquire<EntityTagPredit>();
    entityTagPredit.m_Reverse = this.m_Reverse;
    entityTagPredit.EntityTag = this.EntityTag;
    return (IBeUnitPredict) entityTagPredit;
  }

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }
}
