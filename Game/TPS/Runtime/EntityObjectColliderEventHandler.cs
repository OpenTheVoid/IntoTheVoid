// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityObjectColliderEventHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityObjectColliderEventHandler : EntityObjectEventHandlerBase
{
  public void HandleTriggerEnter(Collider other)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnTriggerEnterFunc(other);
  }

  public void HandleTriggerStay(Collider other)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnTriggerStayFunc(other);
  }

  public void HandleTriggerExit(Collider other)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnTriggerExitFunc(other);
  }

  public void HandleCollision(Collider hitCollider, Vector3 position, Vector3 forceDirection)
  {
    if ((UnityEngine.Object) this.Entity == (UnityEngine.Object) null || this.Entity.CheckEntityUnit())
      return;
    this.Entity.beUnit?.OnCollisionFunc(hitCollider, position, forceDirection);
  }

  public override void Unregister()
  {
    string eventName = EntityTools.GetEventName(this.EventType);
    switch (this.EventType)
    {
      case EntityTriggerType.OnEnter:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<Collider>((object) this.gameObject, eventName, new Action<Collider>(this.HandleTriggerEnter));
        break;
      case EntityTriggerType.OnCollision:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<Collider, Vector3, Vector3>((object) this.gameObject, eventName, new Action<Collider, Vector3, Vector3>(this.HandleCollision));
        break;
      case EntityTriggerType.OnLeave:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<Collider>((object) this.gameObject, eventName, new Action<Collider>(this.HandleTriggerExit));
        break;
      case EntityTriggerType.OnStay:
        Opsive.Shared.Events.EventHandler.UnregisterEvent<Collider>((object) this.gameObject, eventName, new Action<Collider>(this.HandleTriggerStay));
        break;
    }
  }

  public override void Register()
  {
    string eventName = EntityTools.GetEventName(this.EventType);
    switch (this.EventType)
    {
      case EntityTriggerType.OnEnter:
        Opsive.Shared.Events.EventHandler.RegisterEvent<Collider>((object) this.gameObject, eventName, new Action<Collider>(this.HandleTriggerEnter));
        break;
      case EntityTriggerType.OnCollision:
        Opsive.Shared.Events.EventHandler.RegisterEvent<Collider, Vector3, Vector3>((object) this.gameObject, eventName, new Action<Collider, Vector3, Vector3>(this.HandleCollision));
        break;
      case EntityTriggerType.OnLeave:
        Opsive.Shared.Events.EventHandler.RegisterEvent<Collider>((object) this.gameObject, eventName, new Action<Collider>(this.HandleTriggerExit));
        break;
      case EntityTriggerType.OnStay:
        Opsive.Shared.Events.EventHandler.RegisterEvent<Collider>((object) this.gameObject, eventName, new Action<Collider>(this.HandleTriggerStay));
        break;
    }
  }
}
