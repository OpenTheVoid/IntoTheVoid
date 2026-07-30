// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EnmTypePredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class EnmTypePredit : IBeUnitPredict
{
  public EnmType emyType;

  protected override bool _invoke(BeUnit unit)
  {
    return unit is EnemyUnit enemyUnit && enemyUnit.EnemySht != null && enemyUnit.EnemyLevelSht.EnmType != EnmType.Null && this.emyType == enemyUnit.EnemyLevelSht.EnmType;
  }

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }

  public override IBeUnitPredict Copy()
  {
    EnmTypePredit enmTypePredit = ReferencePool.Acquire<EnmTypePredit>();
    enmTypePredit.m_Reverse = this.m_Reverse;
    enmTypePredit.emyType = this.emyType;
    return (IBeUnitPredict) enmTypePredit;
  }
}
