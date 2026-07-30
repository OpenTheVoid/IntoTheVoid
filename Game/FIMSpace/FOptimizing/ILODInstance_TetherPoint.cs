// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.ILODInstance_TetherPoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public sealed class ILODInstance_TetherPoint : ILODInstance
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
  private TetherPoint cmp;

  public string HeaderText => "TetherPoint LOD Settings";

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
    int num = (UnityEngine.Object) component == (UnityEngine.Object) null ? 1 : 0;
  }

  public void InterpolateBetween(ILODInstance a, ILODInstance b, float transitionToB)
  {
    FLOD.DoBaseInterpolation((ILODInstance) this, a, b, transitionToB);
  }

  public void ApplySettingsToTheComponent(Component component, ILODInstance initialSettings)
  {
    if (!(component is TetherPoint tetherPoint))
      return;
    tetherPoint.SetDirty(!this.Disable);
  }

  public void AssignAutoSettingsAsForLODLevel(int lodIndex, int lodCount, Component source)
  {
    if ((UnityEngine.Object) (source as TetherPoint) == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component for reference values is null or is not AudioSource Component!");
    double valueForLodLevel = (double) FLOD.GetValueForLODLevel(1f, 0.0f, (float) (lodIndex - 1), (float) lodCount);
  }

  public void AssignSettingsAsForCulled(Component component)
  {
    FLOD.AssignDefaultCulledParams((ILODInstance) this);
  }

  public void AssignSettingsAsForNearest(Component component)
  {
    FLOD.AssignDefaultNearestParams((ILODInstance) this);
  }

  public ILODInstance GetCopy() => this.MemberwiseClone() as ILODInstance;

  public void AssignSettingsAsForHidden(Component component)
  {
    FLOD.AssignDefaultHiddenParams((ILODInstance) this);
  }
}
