// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions.TargetImpact
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions;

[Serializable]
public class TargetImpact : CastAction
{
  public override void Cast(Transform origin, Vector3 direction, Vector3 targetPosition)
  {
    RaycastHit hitInfo;
    if (!Physics.Raycast(targetPosition - direction.normalized * 0.1f, direction.normalized, out hitInfo, direction.magnitude + 0.1f, (int) this.m_MagicItem.DetectLayers))
      return;
    this.m_MagicItem.PerformImpact(this.m_CastID, this.m_GameObject, hitInfo.transform.gameObject, hitInfo);
  }

  public override void Stop()
  {
    if ((UnityEngine.Object) this.m_MagicItem != (UnityEngine.Object) null && this.m_MagicItem.ImpactActions != null)
    {
      for (int index = 0; index < this.m_MagicItem.ImpactActions.Length; ++index)
        this.m_MagicItem.ImpactActions[index].Reset(this.m_CastID);
    }
    base.Stop();
  }
}
