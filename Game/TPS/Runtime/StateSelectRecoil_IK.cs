// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.StateSelectRecoil_IK
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class StateSelectRecoil_IK : IKSettingBase
{
  public StateSelectRecoil_IK.Recoil[] Recoils;

  public override void Update(AnimatorMonitor monitor)
  {
    if (this.Recoils == null)
      return;
    foreach (StateSelectRecoil_IK.Recoil recoil in this.Recoils)
    {
      if (recoil.CheckCondition(monitor))
        recoil.Update(monitor);
    }
  }

  [SerializeField]
  public class Recoil
  {
    public StateSelectRecoil_IK.Recoil.MonitorCondition Condition;
    public Recoil_IK IK;

    public void Update(AnimatorMonitor monitor) => this.IK?.Update(monitor);

    public bool CheckCondition(AnimatorMonitor monitor)
    {
      switch (this.Condition)
      {
        case StateSelectRecoil_IK.Recoil.MonitorCondition.None:
          return true;
        case StateSelectRecoil_IK.Recoil.MonitorCondition.InFocus:
          if (!monitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus))
            return false;
          goto case StateSelectRecoil_IK.Recoil.MonitorCondition.None;
        case StateSelectRecoil_IK.Recoil.MonitorCondition.NoInFocus:
          if (monitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus))
            return false;
          goto case StateSelectRecoil_IK.Recoil.MonitorCondition.None;
        case StateSelectRecoil_IK.Recoil.MonitorCondition.Infly:
          if (!monitor.HasFlag(AnimatorMonitor.AnimatorState.InFly))
            return false;
          goto case StateSelectRecoil_IK.Recoil.MonitorCondition.None;
        default:
          LogManager.LogError($"未实现{this.Condition}");
          goto case StateSelectRecoil_IK.Recoil.MonitorCondition.None;
      }
    }

    [SerializeField]
    public enum MonitorCondition
    {
      None,
      InFocus,
      NoInFocus,
      Infly,
    }
  }
}
