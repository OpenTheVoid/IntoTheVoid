// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InteractiveObjectRegister
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Opsive.Shared.Events;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.Net;
using TPSData;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
namespace TPS.RunTime;

[RequireComponent(typeof (Entity))]
public class InteractiveObjectRegister : MonoBehaviour
{
  public bool AutoStart;
  public int InteractiveID;
  public bool neverSleep;
  public int InGameInteractionStateID;
  public int Id4BindNetworkedUnit;
  private InteractiveUnit interactiveUnit;
  private InteractiveObject beObject;
  public InteractionRegisterData Data;

  public void Start()
  {
    this.beObject = this.gameObject.GetComponent<InteractiveObject>();
    if ((UnityEngine.Object) this.beObject == (UnityEngine.Object) null)
      return;
    if (this.beObject.beUnit == null)
    {
      if (this.AutoStart)
      {
        this.RegisterOnStart();
      }
      else
      {
        this.RegisterByQuest();
        this.RegisterByEvent();
      }
    }
    else
      this.Init((BeObject) this.beObject);
  }

  private void Send()
  {
    NetworkManager.SendProtoMessage((IMessage) new IngameInteractionChangeRequest()
    {
      InteractionID = this.InGameInteractionStateID
    });
  }

  private void RegisterByQuest()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int>("QuestAwakeInteraction", new Action<int, int, int, int>(this.Register));
  }

  private void RegisterByEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("GameEventInteractionRegisterStart", new Action(this.StartRegister));
  }

  private void RegisterOnStart() => this.Register();

  private void Register()
  {
    if ((UnityEngine.Object) GameEntry.Fsm == (UnityEngine.Object) null)
      return;
    if (this.InGameInteractionStateID > 0)
    {
      this.beObject.LinkEntityIndex = this.GetEntityIndex();
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.beObject, "InGameInteractionChangeRequest", new Action(this.Send));
    }
    Singleton<InteractiveManager>.GetInstance().Register(this.InteractiveID, this.beObject, callBack: new CreateBeObjectSuccessCallback(this.Init));
  }

  public void OnDestroy()
  {
    if (!this.AutoStart)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int>("QuestAwakeInteraction", new Action<int, int, int, int>(this.Register));
      Opsive.Shared.Events.EventHandler.UnregisterEvent("GameEventInteractionRegisterStart", new Action(this.StartRegister));
    }
    if (this.InGameInteractionStateID > 0 && (UnityEngine.Object) this.beObject != (UnityEngine.Object) null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.beObject, "InGameInteractionChangeRequest", new Action(this.Send));
    this.UnInit();
  }

  private void Register(int val1, int val2, int val3, int val4)
  {
    if (this.InteractiveID != val1 && this.InteractiveID != val2 && this.InteractiveID != val3 && this.InteractiveID != val4)
      return;
    this.Register();
  }

  private void StartRegister() => this.RegisterOnStart();

  protected virtual void Init(BeObject beObject)
  {
    if (!(beObject is InteractiveObject interactiveObject))
      return;
    this.interactiveUnit = interactiveObject.beUnit;
    this.interactiveUnit.Id4BindNetworkedUnit = this.Id4BindNetworkedUnit;
    if ((UnityEngine.Object) this.Data != (UnityEngine.Object) null && !LinqExtensions.IsNullOrEmpty<InteractionComponentBase>((IList<InteractionComponentBase>) this.Data.Components))
    {
      foreach (InteractionComponentBase component in this.Data.Components)
        component?.Init((BeUnit) this.interactiveUnit);
    }
    Rigidbody component1 = this.beObject.GetComponent<Rigidbody>();
    if (!((UnityEngine.Object) component1 != (UnityEngine.Object) null) || !this.neverSleep)
      return;
    component1.sleepThreshold = (float) int.MinValue;
  }

  protected virtual void UnInit()
  {
    if ((UnityEngine.Object) this.Data != (UnityEngine.Object) null && !LinqExtensions.IsNullOrEmpty<InteractionComponentBase>((IList<InteractionComponentBase>) this.Data.Components))
    {
      foreach (InteractionComponentBase component in this.Data.Components)
        component?.UnInit((BeUnit) this.interactiveUnit);
    }
    this.interactiveUnit = (InteractiveUnit) null;
  }

  private int GetEntityIndex()
  {
    IngameInteractionStateSht interactionStateSht = Singleton<ExcelDataLoader>.instance.Get<IngameInteractionStateSht>(this.InGameInteractionStateID);
    if (interactionStateSht == null)
    {
      LogManager.LogError($"interactionStateSht == null! 交互物:{this.beObject.name} InGameInteractionStateID:{this.InGameInteractionStateID}");
      return 0;
    }
    RepeatedField<int> nodeInteractionIds = Singleton<LevelManager>.instance.GetNodeInteractionIDs();
    return nodeInteractionIds != null && nodeInteractionIds.Contains(this.InGameInteractionStateID) ? interactionStateSht.CloseStateLinkEntityIndex : interactionStateSht.DefaultStateLinkEntityIndex;
  }
}
