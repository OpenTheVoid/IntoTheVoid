// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BeUnitDataRegister
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BeUnitDataRegister : MonoBehaviour
{
  public bool AutoStart;
  private BeUnit beUnit;
  private BeObject beObject;
  public int ExcleID;
  public InteractionRegisterData Data;

  public void Start()
  {
    this.beObject = this.gameObject.GetComponent<BeObject>();
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null)
      return;
    if (this.beObject.beUnit == null)
    {
      if (!this.AutoStart)
        return;
      this.RegisterOnStart();
    }
    else
      this.Init(this.beObject);
  }

  private void RegisterOnStart()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeObject>((object) this.beObject, "LoadBeObjectSucc", new Action<BeObject>(this.Init));
  }

  public void OnDestroy()
  {
    if (!this.AutoStart)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<BeObject>((object) this.beObject, "LoadBeObjectSucc", new Action<BeObject>(this.Init));
    this.UnInit();
  }

  protected virtual void Init(BeObject beObject)
  {
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    this.beUnit = beObject.beUnit;
    if (!((UnityEngine.Object) this.Data != (UnityEngine.Object) null) || LinqExtensions.IsNullOrEmpty<InteractionComponentBase>((IList<InteractionComponentBase>) this.Data.Components))
      return;
    foreach (InteractionComponentBase component in this.Data.Components)
      component?.Init(this.beUnit);
  }

  protected virtual void UnInit()
  {
    if ((UnityEngine.Object) this.Data != (UnityEngine.Object) null && !LinqExtensions.IsNullOrEmpty<InteractionComponentBase>((IList<InteractionComponentBase>) this.Data.Components))
    {
      foreach (InteractionComponentBase component in this.Data.Components)
        component?.UnInit(this.beUnit);
    }
    this.beUnit = (BeUnit) null;
  }
}
