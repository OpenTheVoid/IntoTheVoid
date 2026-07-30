// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BeUnitCampType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class BeUnitCampType : IBeUnitPredict
{
  public CampType campType;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IBeUnitPredict Copy()
  {
    BeUnitCampType beUnitCampType = ReferencePool.Acquire<BeUnitCampType>();
    beUnitCampType.m_Reverse = this.m_Reverse;
    beUnitCampType.campType = this.campType;
    return (IBeUnitPredict) beUnitCampType;
  }

  protected override bool _invoke(BeUnit unit)
  {
    switch (unit)
    {
      case null:
        LogManager.LogError("筛选器 判断单位CampType，筛选器单位为空");
        return false;
      case CharacterUnit characterUnit:
        return this.campType == characterUnit.characterSht.CampType;
      case EnemyUnit enemyUnit:
        return this.campType == enemyUnit.EnemySht.CampType;
      case AlliedUnit alliedUnit:
        return this.campType == alliedUnit.AlliedSht.CampType;
      case InteractiveUnit interactiveUnit:
        return this.campType == interactiveUnit.InteractionSht.CampType;
      default:
        return false;
    }
  }

  public override void Clear()
  {
  }
}
