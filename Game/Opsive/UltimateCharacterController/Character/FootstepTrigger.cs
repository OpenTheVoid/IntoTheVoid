// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.FootstepTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Utility;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class FootstepTrigger : MonoBehaviour
{
  [Tooltip("Should the footprint texture be flipped?")]
  [SerializeField]
  protected bool m_FlipFootprint;
  private Transform m_Transform;
  private CharacterFootEffects m_FootEffects;
  private CharacterLayerManager m_CharacterLayerManager;
  private UltimateCharacterLocomotion m_CharacterLocomotion;

  public bool FlipFootprint
  {
    get => this.m_FlipFootprint;
    set => this.m_FlipFootprint = value;
  }

  private void Awake()
  {
    this.m_Transform = this.transform;
    this.m_FootEffects = this.GetComponentInParent<CharacterFootEffects>();
    this.m_CharacterLayerManager = this.GetComponentInParent<CharacterLayerManager>();
    this.m_CharacterLocomotion = this.GetComponentInParent<UltimateCharacterLocomotion>();
  }

  private void OnTriggerEnter(Collider other)
  {
    if (!MathUtility.InLayerMask(other.gameObject.layer, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers))
      return;
    this.FootStep(this.m_Transform, this.m_FlipFootprint);
  }

  public virtual bool FootStep(Transform foot, bool flipFootprint)
  {
    if (!Physics.Raycast(foot.position + this.m_CharacterLocomotion.Up * 0.1f, -this.m_CharacterLocomotion.Up, out RaycastHit _, 1.11f, this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers, QueryTriggerInteraction.Ignore))
      return false;
    this.PlayFootStep();
    return true;
  }

  private void PlayFootStep()
  {
    Singleton<AudioManager>.instance.SetSwitch("footstep_material", "cloud");
    Singleton<AudioManager>.instance.PlayBeUnitVoice(61250119, 16100038);
  }
}
