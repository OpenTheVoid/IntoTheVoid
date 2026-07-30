// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions.StartEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Effects;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.Actions.Magic.CastActions;

[Serializable]
public class StartEffect : CastAction
{
  [Tooltip("The effect that should be started when the ability starts.")]
  [HideInInspector]
  [SerializeField]
  protected string m_EffectName;
  [Tooltip("The index of the effect that should be started when the ability starts.")]
  [HideInInspector]
  [SerializeField]
  protected int m_EffectIndex = -1;
  [Tooltip("Should the effect be stopped when the cast is stopped?")]
  [SerializeField]
  protected bool m_StopEffect;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private Effect m_Effect;

  public string EffectName
  {
    get => this.m_EffectName;
    set => this.m_EffectName = value;
  }

  public int EffectIndex
  {
    get => this.m_EffectIndex;
    set => this.m_EffectIndex = value;
  }

  public bool StopEffect
  {
    get => this.m_StopEffect;
    set => this.m_StopEffect = value;
  }

  public override void Initialize(GameObject character, MagicItem magicItem, int index)
  {
    base.Initialize(character, magicItem, index);
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(character);
  }

  public override void Awake()
  {
    base.Awake();
    if (!string.IsNullOrEmpty(this.m_EffectName))
      this.m_Effect = this.m_CharacterLocomotion.GetEffect(UnityEngineUtility.GetType(this.m_EffectName), this.m_EffectIndex);
    if (this.m_Effect != null)
      return;
    Debug.LogError((object) $"Error: Unable to find effect {this.m_EffectName}.");
  }

  public override void Cast(Transform origin, Vector3 direction, Vector3 targetPosition)
  {
    if (this.m_Effect == null)
      return;
    this.m_CharacterLocomotion.TryStartEffect(this.m_Effect);
  }

  public override void Stop()
  {
    if (this.m_StopEffect && this.m_Effect != null)
      this.m_CharacterLocomotion.TryStopEffect(this.m_Effect);
    base.Stop();
  }
}
