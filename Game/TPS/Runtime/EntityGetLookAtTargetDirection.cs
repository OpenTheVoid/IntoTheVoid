// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetLookAtTargetDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetLookAtTargetDirection : EntityGetStartRotFunc
{
  public SharedPBeUnit Target;
  public SharedPVector3 StartPos;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.Target?.SafeSetReferenceID(uid);
    this.StartPos?.SafeSetReferenceID(uid);
  }

  public override IEntityGetStartRotation Copy()
  {
    EntityGetLookAtTargetDirection atTargetDirection = ReferencePool.Acquire<EntityGetLookAtTargetDirection>();
    atTargetDirection.Target = this.Target?.Copy();
    atTargetDirection.StartPos = this.StartPos?.Copy();
    return (IEntityGetStartRotation) atTargetDirection;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPBeUnit target = this.Target;
    if (target != null)
      ((IReference) target).Release();
    SharedPVector3 startPos = this.StartPos;
    if (startPos == null)
      return;
    ((IReference) startPos).Release();
  }

  public override Quaternion GetRot()
  {
    GameObject gameObject = this.Target?.Value == null || (Object) this.Target.Value.beObject == (Object) null || (Object) this.Target.Value.beObject.gameObject == (Object) null ? this._caster?.beObject?.GetAttackTarget()?.beObject?.gameObject : this.Target.Value.beObject.gameObject;
    if (this.StartPos == null && this._caster == null)
    {
      LogManager.LogError($"EntityGetLookAtTargetDirection  _caster is Null ={this._caster == null}");
      return Quaternion.identity;
    }
    SharedPVector3 startPos = this.StartPos;
    Vector3 vector3_1;
    if (startPos == null)
    {
      BeUnit caster = this._caster;
      vector3_1 = caster != null ? caster.beObject.transform.position : Vector3.zero;
    }
    else
      vector3_1 = startPos.Value;
    Vector3 vector3_2 = vector3_1;
    if (!((Object) gameObject == (Object) null))
      return Quaternion.LookRotation(gameObject.transform.position - vector3_2);
    BeUnit caster1 = this._caster;
    return Quaternion.Euler(caster1 != null ? caster1.beObject.transform.localEulerAngles : Vector3.zero);
  }
}
