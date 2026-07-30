// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BubbleTriggerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using RootMotion;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[RequireComponent(typeof (SphereCollider))]
public class BubbleTriggerComponent : MonoBehaviour
{
  private InteractiveUnit _unit;

  private void Start()
  {
    if (this.gameObject.TryGetBeUnit() is InteractiveUnit beUnit)
      this._unit = beUnit;
    else
      LogManager.LogError($"BubbleTriggerComponent没有获取到interactiveUnit, 挂载的父物体Name:{this.transform.parent.name}>>>>>>>>>>>>>>");
    SphereCollider component = this.GetComponent<SphereCollider>();
    if (!(bool) (Object) component)
      return;
    component.isTrigger = true;
  }

  private void OnTriggerEnter(Collider other)
  {
    if (!((Object) other != (Object) null) || !LayerMaskExtensions.Contains((LayerMask) (1 << LayerManager.Character), other.gameObject.layer) || this._unit == null)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this._unit, "EnterInteractiveBubble");
  }

  private void OnTriggerStay(Collider other)
  {
  }

  private void OnTriggerExit(Collider other)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this._unit, "ExitInteractiveBubble");
  }
}
