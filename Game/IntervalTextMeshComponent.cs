// Decompiled with JetBrains decompiler
// Type: IntervalTextMeshComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TMPro;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;
using UnityGameFramework.Runtime;

#nullable disable
public class IntervalTextMeshComponent : EntityComponentBase
{
  public SharedPInt id;
  public SharedPString resPath;
  public SharedPInt resID;
  public SharedPVector3 pos;
  public IntervalTextMeshComponent.TextDestroyType destroyType = IntervalTextMeshComponent.TextDestroyType.FollowEntity;
  private Dictionary<string, string> pathDic;
  private TextMeshData meshData;
  private bool isEnter;
  private int _comID;
  private int _resID;
  private Vector3 _posValue;
  private string path;

  public override void EditorInit()
  {
    this.id = SharedPInt.Acquire();
    this.resPath = SharedPString.Acquire();
    this.resID = SharedPInt.Acquire();
    this.pos = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.id?.SafeSetReferenceID(uid);
    this.resPath?.SafeSetReferenceID(uid);
    this.resID?.SafeSetReferenceID(uid);
    this.pos?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    IntervalTextMeshComponent textMeshComponent = ReferencePool.Acquire<IntervalTextMeshComponent>();
    textMeshComponent.resID = this.resID?.Copy();
    textMeshComponent.resPath = this.resPath?.Copy();
    textMeshComponent.pos = this.pos?.Copy();
    textMeshComponent.id = this.id?.Copy();
    textMeshComponent.destroyType = this.destroyType;
    return (IComponent) textMeshComponent;
  }

  public override void Clear()
  {
    SharedPInt id = this.id;
    if (id != null)
      ((IReference) id).Release();
    SharedPString resPath = this.resPath;
    if (resPath != null)
      ((IReference) resPath).Release();
    SharedPInt resId = this.resID;
    if (resId != null)
      ((IReference) resId).Release();
    SharedPVector3 pos = this.pos;
    if (pos == null)
      return;
    ((IReference) pos).Release();
  }

  public override bool OnEnter()
  {
    if (this.isEnter)
      return false;
    this.isEnter = true;
    SharedPInt id = this.id;
    this._comID = id != null ? id.Value : 0;
    SharedPInt resId = this.resID;
    this._resID = resId != null ? resId.Value : 0;
    SharedPVector3 pos = this.pos;
    this._posValue = pos != null ? pos.Value : new Vector3(0.0f, 4.5f, 0.0f);
    if (this._resID <= 0)
    {
      LogManager.ECLogError((EntityComponentBase) this, $"TextMeshComponent 数据配置错误，ResID{this._resID}, resName={this.m_EntityObj.name} ");
      return false;
    }
    if (!GameEventManager.HasGameEvents((BaseUnit) this.m_Entity, "GameEventTextMeshShow"))
      GameEventManager.AddGameEvent((BaseUnit) this.m_Entity, (IGameEvent) new GameEventShowTextMesh());
    if (this.meshData == null)
    {
      this.pathDic = new Dictionary<string, string>();
      ResourceSheetMananger.GetPath(this._resID, ref this.path);
      this.pathDic[this.GetResPath()] = this.GetDes();
      this.meshData = new TextMeshData(this._comID, this._resID, this._posValue, this.pathDic);
    }
    Opsive.Shared.Events.EventHandler.ExecuteEvent<TextMeshData>((object) this.m_Entity, "TextMeshComponentOnEnter", this.meshData);
    if ((this.destroyType & IntervalTextMeshComponent.TextDestroyType.OnCharacterEnter) != (IntervalTextMeshComponent.TextDestroyType) 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnter));
    if ((this.destroyType & IntervalTextMeshComponent.TextDestroyType.ExitCollider) != (IntervalTextMeshComponent.TextDestroyType) 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    if ((this.destroyType & IntervalTextMeshComponent.TextDestroyType.OnInteract) != (IntervalTextMeshComponent.TextDestroyType) 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Entity, "OnInteractSuccess", new Action(this.OnInteract));
    if ((this.destroyType & IntervalTextMeshComponent.TextDestroyType.InteractEnd) != (IntervalTextMeshComponent.TextDestroyType) 0)
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Entity, "UIDestroyPriceComponent", new Action(this.InterEnd));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this.m_Entity, "HideEntityUI", (OnEntityHideUI));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("QuestEntityShowOrHide", new Action<bool>(this.OnEntityShowOrHide));
    this.meshData.UpdateFunc += (Action) (() =>
    {
      this.pathDic[this.GetResPath()] = this.GetDes();
      this.meshData.PathDes = this.pathDic;
      Entity res = this.meshData.GetRes();
      if (!(bool) (UnityEngine.Object) res)
        return;
      Dictionary<string, string> pathDes = this.meshData.PathDes;
      if (pathDes == null || pathDes.Count <= 0 || !(bool) (UnityEngine.Object) res)
        return;
      TextMeshPro component = res.GetComponent<TextMeshPro>();
      foreach (KeyValuePair<string, string> keyValuePair in pathDes)
      {
        if (!string.IsNullOrEmpty(keyValuePair.Key))
          component = res.transform.Find(keyValuePair.Key)?.GetComponent<TextMeshPro>();
        if ((bool) (UnityEngine.Object) component)
          component.text = keyValuePair.Value;
      }
    });
    this.isEnter = true;
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    this.RemoveEvent();
    this.isEnter = false;
    return true;
  }

  private string GetResPath() => this.resPath?.Value ?? "";

  private string GetDes()
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    Vector3 b = (UnityEngine.Object) characterObj != (UnityEngine.Object) null ? characterObj.gameObject.transform.position : Vector3.zero;
    return GameFramework.Utility.Text.Format<int>("{0}米", (int) Mathf.Abs(Vector3.Distance((UnityEngine.Object) this.m_EntityObj != (UnityEngine.Object) null ? this.m_EntityObj.transform.position : Vector3.zero, b)));
  }

  private void OnCharacterEnter(CharacterObject characterObject)
  {
    SharedPInt id = this.id;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.m_Entity, "TextMeshDestroyComponent", id != null ? id.Value : 0);
    this.RemoveEvent();
  }

  private void OnCharacterExit(CharacterObject characterObject)
  {
    SharedPInt id = this.id;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.m_Entity, "TextMeshDestroyComponent", id != null ? id.Value : 0);
    this.RemoveEvent();
  }

  private void OnInteract()
  {
    SharedPInt id = this.id;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.m_Entity, "TextMeshDestroyComponent", id != null ? id.Value : 0);
    this.RemoveEvent();
  }

  private void InterEnd()
  {
    SharedPInt id = this.id;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.m_Entity, "TextMeshDestroyComponent", id != null ? id.Value : 0);
    this.RemoveEvent();
  }

  private void OnEntityHideUI(int val1, int val2, int val3, int val4, int val5)
  {
    SharedPInt id = this.id;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) this.m_Entity, "TextMeshDestroyComponent", id != null ? id.Value : 0);
    this.RemoveEvent();
  }

  private void OnEntityShowOrHide(bool bActive)
  {
    TextMeshData meshData = this.meshData;
    if (meshData == null)
      return;
    Entity res = meshData.GetRes();
    if (res == null)
      return;
    res.gameObject.CustomActive(bActive);
  }

  private void RemoveEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterEnter", new Action<CharacterObject>(this.OnCharacterEnter));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>((object) this.m_EntityGO, "OnCharacterExit", new Action<CharacterObject>(this.OnCharacterExit));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Entity, "OnInteractSuccess", new Action(this.OnInteract));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Entity, "UIDestroyPriceComponent", new Action(this.InterEnd));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this.m_Entity, "HideEntityUI", (OnEntityHideUI));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("QuestEntityShowOrHide", new Action<bool>(this.OnEntityShowOrHide));
    this.meshData = (TextMeshData) null;
    this.isEnter = false;
  }

  [Flags]
  public enum TextDestroyType : byte
  {
    FollowEntity = 1,
    InteractEnd = 2,
    ExitCollider = 4,
    OnInteract = 8,
    OnCharacterEnter = 16, // 0x10
  }
}
