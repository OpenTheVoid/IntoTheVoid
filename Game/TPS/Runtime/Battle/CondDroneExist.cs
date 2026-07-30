// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondDroneExist
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondDroneExist : ConditionBase
{
  public SharedPBool m_Exist;

  public override bool OnCondition()
  {
    return this.m_Exist.Value == ((IReadOnlyCollection<AlliedUnit>) Singleton<AlliedManager>.GetInstance().GetAllUnit()).Count > 0;
  }

  public override IConditionComponent Copy()
  {
    CondDroneExist condDroneExist = ReferencePool.Acquire<CondDroneExist>();
    condDroneExist.m_Exist = this.m_Exist?.Copy();
    return (IConditionComponent) condDroneExist;
  }
}
