// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventModifyEntityAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventModifyEntityAttr : IGameEvent
{
  private BaseUnit beEntity;
  private EntityFlag _entityFlag;
  private ElementFlag _elementFlag;
  private float _dmgMult;
  private Dictionary<int, BeObject> allEnterColliderDic;

  public override string GameEventTag => nameof (GameEventModifyEntityAttr);

  public void Create(float dmgMult, EntityFlag entityFlag, ElementFlag elementFlag)
  {
    this.allEnterColliderDic = new Dictionary<int, BeObject>();
    this._dmgMult = dmgMult;
    this._entityFlag = entityFlag;
    this._elementFlag = elementFlag;
  }

  public override void Init(BaseUnit baseUnit)
  {
    if (!(baseUnit is EntityUnit))
      return;
    this.target = baseUnit;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Collider>((object) ((EntityUnit) baseUnit).beObject.gameObject, "OnEntityTriggerEnter", new Action<Collider>(this.EventListenImplement));
  }

  public override void UnInit()
  {
    if (this.target == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Collider>((object) ((EntityUnit) this.target).beObject.gameObject, "OnEntityTriggerEnter", new Action<Collider>(this.EventListenImplement));
  }

  private void EventListenImplement(Collider collider)
  {
    BeObject componentInParent = collider.GetComponentInParent<BeObject>();
    BeObject beObject;
    if ((UnityEngine.Object) componentInParent == (UnityEngine.Object) null || !(componentInParent is EntityObject) || !((EntityObject) componentInParent).beUnit.HasEntityFlag(this._entityFlag) || !((EntityObject) componentInParent).beUnit.HasElementFlag(this._elementFlag) || this.allEnterColliderDic.TryGetValue(((EntityObject) componentInParent).beUnit.UID, out beObject))
      return;
    this.allEnterColliderDic.Add(((EntityObject) componentInParent).beUnit.UID, beObject);
    ((EntityObject) componentInParent).beUnit.ComMult = 1f + this._dmgMult;
  }
}
