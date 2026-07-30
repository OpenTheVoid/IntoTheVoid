// Decompiled with JetBrains decompiler
// Type: SyncMoveAndRotPlatform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Utility;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SyncMoveAndRotPlatform : MonoBehaviour
{
  [SerializeField]
  private bool m_SyncMove;
  [SerializeField]
  private bool m_SyncRot;
  private static readonly int MoveBuffId = 13140304;
  private static readonly int RotBuffId = 13140305;
  private int triggerCnt;

  private void OnEnable() => this.triggerCnt = 0;

  private BeUnit GetBeUnit(Collider other)
  {
    CharacterLayerManager cachedParentComponent = GameObjectExtensions.GetCachedParentComponent<CharacterLayerManager>(other.gameObject);
    if ((Object) cachedParentComponent == (Object) null)
      return (BeUnit) null;
    if (!MathUtility.InLayerMask(other.gameObject.layer, (int) cachedParentComponent.CharacterLayer))
      return (BeUnit) null;
    BeObject beObject = other.gameObject.TryGetBeObject();
    return (Object) beObject == (Object) null ? (BeUnit) null : beObject.beUnit;
  }

  private void OnTriggerEnter(Collider other)
  {
    if (!this.m_SyncMove && !this.m_SyncRot)
      return;
    BeUnit beUnit = this.GetBeUnit(other);
    if (beUnit == null)
      return;
    ++this.triggerCnt;
    if (this.triggerCnt > 1)
      return;
    if (this.m_SyncMove)
      Singleton<BuffManager>.instance.AddBuff((IBuffTarget) beUnit, SyncMoveAndRotPlatform.MoveBuffId);
    if (!this.m_SyncRot)
      return;
    Singleton<BuffManager>.instance.AddBuff((IBuffTarget) beUnit, SyncMoveAndRotPlatform.RotBuffId);
  }

  private void OnTriggerExit(Collider other)
  {
    if (!this.m_SyncMove && !this.m_SyncRot)
      return;
    BeUnit beUnit = this.GetBeUnit(other);
    if (beUnit == null)
      return;
    --this.triggerCnt;
    if (this.triggerCnt > 0)
      return;
    if (this.m_SyncMove)
      Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) beUnit, SyncMoveAndRotPlatform.MoveBuffId);
    if (!this.m_SyncRot)
      return;
    Singleton<BuffManager>.instance.RemoveBuff((IBuffTarget) beUnit, SyncMoveAndRotPlatform.RotBuffId);
  }
}
