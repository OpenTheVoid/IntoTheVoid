// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventSuitsStateUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Component;
using MEC;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventSuitsStateUI : IGameEvent
{
  private CharacterUnit characterUnit;
  private Transform m_Parent;
  private int _resID;
  private CommonEntityData stateUI;
  private IEditorControlChildBase[] m_StateUIControlArray;
  private CoroutineHandle updateEvent;

  public override string GameEventTag => nameof (GameEventSuitsStateUI);

  public override bool AllowMultiple => false;

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this.characterUnit = baseUnit as CharacterUnit;
    if (this.characterUnit == null)
      return;
    Transform canvasRoot = Singleton<SkillUIManager>.instance.GetCanvasRoot();
    if ((UnityEngine.Object) canvasRoot == (UnityEngine.Object) null)
      return;
    this.m_Parent = canvasRoot.Find("PlayerCanvas/AimFocus")?.transform;
    string frameAssetPath = AssetPathUtility.GetFrameAssetPath(this.characterUnit.frameID);
    if (string.IsNullOrEmpty(frameAssetPath))
      return;
    ResourceManager.LoadAsset<FrameAsset>(frameAssetPath, new CallBack<FrameAsset>(this.TryCreateUI));
  }

  public override void UnInit()
  {
    this.DestroyUI();
    if (!LinqExtensions.IsNullOrEmpty<IEditorControlChildBase>((IList<IEditorControlChildBase>) this.m_StateUIControlArray))
    {
      foreach (IEditorControlChildBase stateUiControl in this.m_StateUIControlArray)
        stateUiControl?.UnInit();
      this.m_StateUIControlArray = (IEditorControlChildBase[]) null;
    }
    this._resID = 0;
    this.characterUnit = (CharacterUnit) null;
    this.m_Parent = (Transform) null;
    Timing.KillCoroutines(this.updateEvent);
  }

  private void TryCreateUI(FrameAsset frameAsset)
  {
    int characterFrameSuitId = this.characterUnit.GetCharacterFrameSuitID();
    SuitStateUI data;
    if (frameAsset.SuitStateUIDic == null || !frameAsset.SuitStateUIDic.TryGetValue(characterFrameSuitId, out data))
      return;
    this._resID = data.ResID;
    this.stateUI = EntityExtension.ShowCommonEntity(this._resID, (TPSFramework.CreateBeObjectSuccessCallback) (newStateUI =>
    {
      RectTransform component = newStateUI.gameObject.GetComponent<RectTransform>();
      component.SetParent(this.m_Parent);
      component.offsetMin = Vector2.zero;
      component.offsetMax = Vector2.zero;
      component.localScale = Vector3.one;
      this.InitStateUIControlArray((Transform) component, data.ControlArray);
      this.updateEvent = Timing.CallContinuously((float) int.MaxValue, new Action(this.LateUpdate), MEC.Segment.LateUpdate);
    }));
  }

  private void DestroyUI()
  {
    if (this.stateUI == null)
      return;
    EntityExtension.HideEntityWithLoading(this.stateUI.Id);
    this.stateUI = (CommonEntityData) null;
  }

  private void InitStateUIControlArray(Transform parent, IEditorControlChildBase[] controlArray)
  {
    this.m_StateUIControlArray = controlArray;
    foreach (IEditorControlChildBase stateUiControl in this.m_StateUIControlArray)
      stateUiControl?.Init(parent, this.characterUnit);
  }

  private void LateUpdate()
  {
    bool bActive = Singleton<CharacterManager>.instance.Character == this.characterUnit;
    if ((UnityEngine.Object) this.stateUI.BeObject != (UnityEngine.Object) null)
      this.stateUI.BeObject.gameObject.UICustomActive(bActive);
    if (!bActive)
      return;
    foreach (IEditorControlChildBase stateUiControl in this.m_StateUIControlArray)
    {
      if (stateUiControl.UpdateActive())
        stateUiControl.Invoke();
    }
  }

  public bool IsSame(int resID) => this._resID == resID;
}
