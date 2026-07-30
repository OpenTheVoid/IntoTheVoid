// Decompiled with JetBrains decompiler
// Type: TriggerEnterHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class TriggerEnterHandler : MonoBehaviour
{
  public bool enable;
  private EntityUnit _entityUnit;

  public void OnAttach(EntityUnit entityUnit) => this._entityUnit = entityUnit;

  public void OnTriggerEnter(Collider other)
  {
    if (!this.enable || this._entityUnit != null && !this._entityUnit.CanTriggerEnter())
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider>((object) this.gameObject, "OnEntityTriggerEnter", other);
  }

  public void OnTriggerExit(Collider other)
  {
    if (!this.enable || this._entityUnit != null && !this._entityUnit.CanTriggerExit())
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider>((object) this.gameObject, "OnEntityTriggerExit", other);
  }

  public void OnCollisionEnter(Collision other)
  {
    if (!this.enable || this._entityUnit != null && !this._entityUnit.CanTriggerEnter())
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider, Vector3, Vector3>((object) this.gameObject, "OnEntityCollision", other.collider, other.collider.transform.position, Vector3.zero);
  }

  private void OnCollisionExit(Collision other)
  {
    if (this._entityUnit != null && !this._entityUnit.CanTriggerExit())
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<Collider>((object) this.gameObject, "OnEntityTriggerExit", other.collider);
  }
}
