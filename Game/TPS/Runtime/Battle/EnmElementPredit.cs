// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EnmElementPredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class EnmElementPredit : IBeUnitPredict
{
  public ElementFlag emyFlag;

  protected override bool _invoke(BeUnit unit)
  {
    return unit is EnemyUnit enemyUnit && enemyUnit.EnemySht != null && enemyUnit.EnemySht.Element != ElementFlag.Null && (this.emyFlag & enemyUnit.EnemySht.Element) != 0;
  }

  public override void Clear()
  {
  }

  public override void SafeSetReferenceID(int UID)
  {
  }

  public override IBeUnitPredict Copy()
  {
    EnmElementPredit enmElementPredit = ReferencePool.Acquire<EnmElementPredit>();
    enmElementPredit.m_Reverse = this.m_Reverse;
    enmElementPredit.emyFlag = this.emyFlag;
    return (IBeUnitPredict) enmElementPredit;
  }
}
