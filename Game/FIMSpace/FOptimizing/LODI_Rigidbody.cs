// Decompiled with JetBrains decompiler
// Type: FIMSpace.FOptimizing.LODI_Rigidbody
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace FIMSpace.FOptimizing;

[Serializable]
public sealed class LODI_Rigidbody : ILODInstance
{
  internal int index = -1;
  internal string LODName = "";
  [HideInInspector]
  public bool SetDisabled;
  [HideInInspector]
  [SerializeField]
  private bool _Locked;
  [SerializeField]
  [HideInInspector]
  private Rigidbody cmp;
  [Space(4f)]
  [Tooltip("Switching collision detection for rigidbody")]
  public bool DetectCollisions;
  [Tooltip("Switching kinemtic to make object freezed")]
  public bool IsKinematic;
  [Space(6f)]
  public RigidbodyInterpolation Interpolation;
  [Tooltip("Continous and ContinousDynamic have big impact on rigidbodies performance, try to not use them when object is far from camera.\nSpeculative have a bit bigger impact on performance than Discrete.\nDiscrete collision is fastest.")]
  public CollisionDetectionMode CollisionMode;
  [Space(4f)]
  [Tooltip("Try forcing rigidbody to Sleep state")]
  public bool TryTriggerSleep;
  [Tooltip("Try forcing rigidbody to go out of Sleep state")]
  public bool TriggerWakeup;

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

  public bool DrawDisableOption => false;

  public bool SupportingTransitions => false;

  public bool DrawLowererSlider => false;

  public float QualityLowerer
  {
    get => 1f;
    set
    {
    }
  }

  public string HeaderText => "Rigidbody LOD Settings";

  public bool SupportVersions => false;

  public int DrawingVersion
  {
    get => 1;
    set
    {
    }
  }

  public float ToCullDelay => 0.0f;

  public bool LockSettings
  {
    get => this._Locked;
    set => this._Locked = value;
  }

  public Texture Icon => (Texture) null;

  public Component TargetComponent => (Component) this.cmp;

  public void SetSameValuesAsComponent(Component component)
  {
    Rigidbody rigidbody = component as Rigidbody;
    if ((UnityEngine.Object) rigidbody == (UnityEngine.Object) null)
      return;
    this.cmp = rigidbody;
    this.IsKinematic = rigidbody.isKinematic;
    this.DetectCollisions = rigidbody.detectCollisions;
    this.Interpolation = rigidbody.interpolation;
    this.CollisionMode = rigidbody.collisionDetectionMode;
  }

  public void ApplySettingsToTheComponent(Component component, ILODInstance initialSettings)
  {
    Rigidbody rigidbody = component as Rigidbody;
    rigidbody.isKinematic = this.IsKinematic;
    rigidbody.detectCollisions = this.DetectCollisions;
    rigidbody.interpolation = this.Interpolation;
    rigidbody.collisionDetectionMode = this.CollisionMode;
    if (this.TriggerWakeup)
    {
      if (!rigidbody.IsSleeping())
        return;
      rigidbody.WakeUp();
    }
    else
    {
      if (!this.TryTriggerSleep || rigidbody.IsSleeping())
        return;
      rigidbody.Sleep();
    }
  }

  public void AssignAutoSettingsAsForLODLevel(int lodIndex, int lodCount, Component source)
  {
    Rigidbody rigidbody = source as Rigidbody;
    if ((UnityEngine.Object) rigidbody == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component for reference values is null or is not AudioSource Component!");
    this.DetectCollisions = rigidbody.detectCollisions;
    this.Interpolation = rigidbody.interpolation;
    this.CollisionMode = rigidbody.collisionDetectionMode;
    if (lodIndex > 0)
    {
      this.TryTriggerSleep = true;
      this.CollisionMode = CollisionDetectionMode.Discrete;
    }
    if (lodIndex != lodCount - 2)
      return;
    this.TryTriggerSleep = true;
    this.CollisionMode = CollisionDetectionMode.Discrete;
  }

  public void AssignSettingsAsForCulled(Component component)
  {
    FLOD.AssignDefaultCulledParams((ILODInstance) this);
    this.DetectCollisions = false;
    this.IsKinematic = true;
    this.CollisionMode = CollisionDetectionMode.Discrete;
    this.TryTriggerSleep = true;
  }

  public void AssignSettingsAsForNearest(Component component)
  {
    FLOD.AssignDefaultNearestParams((ILODInstance) this);
    this.SetSameValuesAsComponent(component);
    this.TriggerWakeup = true;
  }

  public ILODInstance GetCopy() => this.MemberwiseClone() as ILODInstance;

  public void AssignSettingsAsForHidden(Component component)
  {
    this.Name = "Hidden";
    this.TryTriggerSleep = true;
  }

  public void InterpolateBetween(ILODInstance lodA, ILODInstance lodB, float transitionToB)
  {
  }
}
