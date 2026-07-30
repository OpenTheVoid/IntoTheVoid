// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.DistanceWithUnitAndRandomFilter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle.Manager;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[Serializable]
public class DistanceWithUnitAndRandomFilter : IPriorityFilter
{
  [NonSerialized]
  private readonly List<BeObject> nonInvincibleTargets = new List<BeObject>();
  [NonSerialized]
  private readonly List<BeObject> invincibleTargets = new List<BeObject>();

  public BeObject GetSelectCharacter(BeAIObject ownerObj, Collider[] hitColliders, int count)
  {
    if (!(bool) (UnityEngine.Object) ownerObj)
      return (BeObject) null;
    if (LinqExtensions.IsNullOrEmpty<Collider>((IList<Collider>) hitColliders))
      return (BeObject) null;
    Vector3 position = ownerObj.transform.position;
    this.nonInvincibleTargets.Clear();
    this.invincibleTargets.Clear();
    for (int index = 0; index < count; ++index)
    {
      Collider hitCollider = hitColliders[index];
      if ((bool) (UnityEngine.Object) hitCollider)
      {
        BeObject beObject = hitCollider.gameObject.TryGetBeObject();
        if ((bool) (UnityEngine.Object) beObject && beObject.beUnit != null && !beObject.beUnit.Invalid() && Singleton<ThreatManager>.instance.CanBeThreatTarget(beObject.beUnit))
        {
          if (beObject.beUnit.HasState(StateFlag.Invincible))
            this.invincibleTargets.Add(beObject);
          else
            this.nonInvincibleTargets.Add(beObject);
        }
      }
    }
    if (this.nonInvincibleTargets.Count > 0)
      return this.nonInvincibleTargets[UnityEngine.Random.Range(0, this.nonInvincibleTargets.Count)];
    return this.invincibleTargets.Count > 0 ? this.invincibleTargets[UnityEngine.Random.Range(0, this.invincibleTargets.Count)] : (BeObject) null;
  }
}
