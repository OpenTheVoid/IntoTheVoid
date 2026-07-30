// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.ILODInstance_AnimStateController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public sealed class ILODInstance_AnimStateController : ILODInstance
{
  [HideInInspector]
  [SerializeField]
  private bool _Locked;
  internal int index = -1;
  internal string LODName = "";
  [HideInInspector]
  public bool SetDisabled;
  [SerializeField]
  [HideInInspector]
  private AnimStateController cmp;
  public int UpdateInterval = 1;

  public string HeaderText => "AnimStateController LOD Settings";

  public Texture Icon => (Texture) null;

  public bool LockSettings
  {
    get => this._Locked;
    set => this._Locked = value;
  }

  public bool SupportingTransitions => true;

  public int Index
  {
    get => this.index;
    set => this.index = value;
  }

  public string Name
  {
    get => this.LODName;
    set => this.LODName = value;
  }

  public bool CustomEditor => false;

  public bool Disable
  {
    get => this.SetDisabled;
    set => this.SetDisabled = value;
  }

  public bool DrawDisableOption => true;

  public bool DrawLowererSlider => false;

  public float QualityLowerer
  {
    get => 1f;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public bool SupportVersions => false;

  public int DrawingVersion
  {
    get => 1;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public float ToCullDelay => 0.0f;

  public Component TargetComponent => (Component) this.cmp;

  public void SetSameValuesAsComponent(Component component)
  {
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    AnimStateController animStateController = component as AnimStateController;
    this.cmp = animStateController;
    this.UpdateInterval = animStateController.UpdateIntervalFrame;
  }

  public void InterpolateBetween(ILODInstance a, ILODInstance b, float transitionToB)
  {
    FLOD.DoBaseInterpolation((ILODInstance) this, a, b, transitionToB);
    this.UpdateInterval = (int) Mathf.Lerp((float) (a as ILODInstance_AnimStateController).UpdateInterval, (float) (b as ILODInstance_AnimStateController).UpdateInterval, transitionToB);
  }

  public void ApplySettingsToTheComponent(Component component, ILODInstance initialSettings)
  {
    (component as AnimStateController).UpdateIntervalFrame = this.UpdateInterval;
    FLOD.ApplyEnableDisableState((ILODInstance) this, component);
  }

  public void AssignAutoSettingsAsForLODLevel(int lodIndex, int lodCount, Component source)
  {
    if ((UnityEngine.Object) (source as AnimStateController) == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component for reference values is null or is not AudioSource Component!");
    double valueForLodLevel = (double) FLOD.GetValueForLODLevel(1f, 0.0f, (float) (lodIndex - 1), (float) lodCount);
    if (lodIndex <= 0)
      return;
    this.UpdateInterval = lodIndex * 3;
  }

  public void AssignSettingsAsForCulled(Component component)
  {
    FLOD.AssignDefaultCulledParams((ILODInstance) this);
    this.UpdateInterval = 999999;
  }

  public void AssignSettingsAsForNearest(Component component)
  {
    FLOD.AssignDefaultNearestParams((ILODInstance) this);
    this.UpdateInterval = 1;
  }

  public ILODInstance GetCopy() => this.MemberwiseClone() as ILODInstance;

  public void AssignSettingsAsForHidden(Component component)
  {
    FLOD.AssignDefaultHiddenParams((ILODInstance) this);
    this.UpdateInterval = 999999;
  }
}
