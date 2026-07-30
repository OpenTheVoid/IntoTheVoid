// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemyIKArray
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class EnemyIKArray : IKSettingBase
{
  public EnemyIKSettingData[] IKArray;

  public EnemyIKSettingData GetIKDataByIndex(int index)
  {
    if (LinqExtensions.IsNullOrEmpty<EnemyIKSettingData>((IList<EnemyIKSettingData>) this.IKArray))
      return (EnemyIKSettingData) null;
    foreach (EnemyIKSettingData ik in this.IKArray)
    {
      if (ik.IkIndex == index)
        return ik;
    }
    return (EnemyIKSettingData) null;
  }

  public override void Update(AnimatorMonitor monitor)
  {
    monitor.inSkillLogicIkTrack = true;
    monitor.skillLogicIKBlendInTime = this.BlendInTime;
    monitor.skillLogicIKBlendOutTime = this.BlendOutTime;
    monitor.PoleTargetWeight = this.PoleTargetWeight;
  }
}
