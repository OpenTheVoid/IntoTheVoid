// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Effects.Effect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;
using UnityEngine.Scripting;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Effects;

[Preserve]
[AllowDuplicateTypes]
[Serializable]
public abstract class Effect : StateObject
{
  [Tooltip("Can the ability be activated?")]
  [HideInInspector]
  [SerializeField]
  protected bool m_Enabled = true;
  [Tooltip("Should the effect be started when it is enabled?")]
  [SerializeField]
  protected bool m_StartWhenEnabled;
  [Tooltip("Specifies the name of the state that the effect should activate.")]
  [SerializeField]
  protected string m_State;
  protected GameObject m_GameObject;
  protected Transform m_Transform;
  protected UltimateCharacterLocomotion m_CharacterLocomotion;
  protected Opsive.UltimateCharacterController.Camera.CameraController m_CameraController;
  private int m_ActiveIndex = -1;
  private int m_Index = -1;

  public bool Enabled
  {
    get => this.m_Enabled;
    set
    {
      if (this.m_Enabled == value)
        return;
      this.m_Enabled = value;
      if (!this.m_Enabled && this.IsActive)
      {
        this.StopEffect(false);
      }
      else
      {
        if (!Application.isPlaying || !this.m_Enabled || this.IsActive || !this.m_StartWhenEnabled)
          return;
        this.StartEffect();
      }
    }
  }

  public bool StartWhenEnabled
  {
    get => this.m_StartWhenEnabled;
    set => this.m_StartWhenEnabled = value;
  }

  public bool IsActive => this.m_ActiveIndex != -1;

  [@NonSerialized]
  public int Index
  {
    get => this.m_Index;
    set => this.m_Index = value;
  }

  [@NonSerialized]
  public int ActiveIndex
  {
    get => this.m_ActiveIndex;
    set => this.m_ActiveIndex = value;
  }

  public void Initialize(UltimateCharacterLocomotion characterLocomotion, int index)
  {
    this.m_CharacterLocomotion = characterLocomotion;
    this.m_GameObject = characterLocomotion.gameObject;
    this.m_Transform = characterLocomotion.transform;
    this.m_Index = index;
    this.Initialize(this.m_GameObject);
  }

  public virtual void Awake()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_GameObject, "OnCharacterAttachCamera", new Action<Opsive.UltimateCharacterController.Camera.CameraController>(this.OnAttachCamera));
  }

  public virtual void Start()
  {
  }

  public virtual bool CanStartEffect() => true;

  public bool StartEffect() => this.m_CharacterLocomotion.TryStartEffect(this);

  public void StartEffect(int index)
  {
    this.m_ActiveIndex = index;
    this.EffectStarted();
  }

  protected virtual void EffectStarted()
  {
    if (string.IsNullOrEmpty(this.m_State))
      return;
    StateManager.SetState(this.m_GameObject, this.m_State, true);
  }

  public virtual void Update()
  {
  }

  public void StopEffect() => this.StopEffect(false);

  public void StopEffect(bool fromController)
  {
    if (!fromController)
    {
      this.m_CharacterLocomotion.TryStopEffect(this);
    }
    else
    {
      this.m_ActiveIndex = -1;
      this.EffectStopped();
    }
  }

  protected virtual void EffectStopped()
  {
    if (string.IsNullOrEmpty(this.m_State))
      return;
    StateManager.SetState(this.m_GameObject, this.m_State, false);
  }

  private void OnAttachCamera(Opsive.UltimateCharacterController.Camera.CameraController cameraController)
  {
    this.m_CameraController = cameraController;
  }

  public virtual void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_GameObject, "OnCharacterAttachCamera", new Action<Opsive.UltimateCharacterController.Camera.CameraController>(this.OnAttachCamera));
  }
}
