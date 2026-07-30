// Decompiled with JetBrains decompiler
// Type: UIQuestIconComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class UIQuestIconComponent : EntityComponentBase
{
  public SharedPInt ResID;
  public SharedPVector3 Scale;
  public SharedPBool Visible;
  public SharedPBool IsArea;
  public SharedPBool IsFollow;

  public override void OnAwake(int uid)
  {
    this.ResID?.SafeSetReferenceID(uid);
    this.Scale?.SafeSetReferenceID(uid);
    this.Visible?.SafeSetReferenceID(uid);
    this.IsArea?.SafeSetReferenceID(uid);
    this.IsFollow?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    UIQuestIconComponent questIconComponent = ReferencePool.Acquire<UIQuestIconComponent>();
    questIconComponent.ResID = this.ResID?.Copy();
    questIconComponent.Scale = this.Scale?.Copy();
    questIconComponent.Visible = this.Visible?.Copy();
    questIconComponent.IsArea = this.IsArea?.Copy();
    questIconComponent.IsFollow = this.IsFollow?.Copy();
    return (IComponent) questIconComponent;
  }

  public override void Clear()
  {
    SharedPInt resId = this.ResID;
    if (resId != null)
      ((IReference) resId).Release();
    SharedPVector3 scale = this.Scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPBool visible = this.Visible;
    if (visible != null)
      ((IReference) visible).Release();
    SharedPBool isArea = this.IsArea;
    if (isArea != null)
      ((IReference) isArea).Release();
    SharedPBool isFollow = this.IsFollow;
    if (isFollow == null)
      return;
    ((IReference) isFollow).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt resId = this.ResID;
    int num = resId != null ? resId.Value : 0;
    SharedPVector3 scale = this.Scale;
    Vector3 vector3 = scale != null ? scale.Value : Vector3.one;
    SharedPBool visible = this.Visible;
    bool flag1 = visible != null && visible.Value;
    SharedPBool isArea = this.IsArea;
    bool flag2 = isArea != null && isArea.Value;
    SharedPBool isFollow = this.IsFollow;
    bool flag3 = isFollow != null && isFollow.Value;
    if ((bool) (Object) this.m_EntityObj)
      this.m_EntityObj.showInMap = flag1;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<EntityUnit, int, Vector3, bool, bool>("UIQuestIcon", this.m_Entity, num, vector3, flag2, flag3);
    return true;
  }

  public override bool OnExit() => true;
}
