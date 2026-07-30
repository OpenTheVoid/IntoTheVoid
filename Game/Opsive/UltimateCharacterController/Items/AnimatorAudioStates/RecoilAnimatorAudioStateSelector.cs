// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Items.AnimatorAudioStates.RecoilAnimatorAudioStateSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Objects.ItemAssist;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Items.AnimatorAudioStates;

public abstract class RecoilAnimatorAudioStateSelector : AnimatorAudioStateSelector
{
  [Tooltip("The base index when the melee weapon is blocked. The state's index will be added to this value.")]
  [SerializeField]
  protected int m_BlockedRecoilItemSubstateIndex;
  protected int m_HitColliderCount;
  protected Collider[] m_HitColliders;
  protected int m_UseStateIndex;

  public virtual void NextState(int hitColliderCount, Collider[] hitColliders, int useStateIndex)
  {
    this.m_HitColliderCount = hitColliderCount;
    this.m_HitColliders = hitColliders;
    this.m_UseStateIndex = useStateIndex;
    this.NextState();
  }

  public override int GetAdditionalItemSubstateIndex()
  {
    return this.IsBlocked() ? this.m_BlockedRecoilItemSubstateIndex : base.GetAdditionalItemSubstateIndex();
  }

  private bool IsBlocked()
  {
    for (int index = 0; index < this.m_HitColliderCount; ++index)
    {
      GameObject gameObject = this.m_HitColliders[index].gameObject;
      ShieldCollider cachedComponent;
      if ((Object) (cachedComponent = GameObjectExtensions.GetCachedComponent<ShieldCollider>(gameObject)) != (Object) null)
      {
        if ((double) cachedComponent.Shield.DurabilityValue > 0.0)
          return true;
      }
      else if ((Object) GameObjectExtensions.GetCachedComponent<RecoilObject>(gameObject) != (Object) null)
        return true;
    }
    return false;
  }
}
