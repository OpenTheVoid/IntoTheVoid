// Decompiled with JetBrains decompiler
// Type: DropTriggerEnterHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class DropTriggerEnterHandler : MonoBehaviour
{
  private LayerMask m_DetectLayers = (LayerMask) (1 << LayerManager.VisualEffect);
  private BeObject _beAIObject;
  private BeUnit _beUnit;
  private bool _isCharacter;

  public void OnAttach(BeObject aiObject)
  {
    this._beAIObject = aiObject;
    this._isCharacter = !(aiObject is AlliedObject);
    if (!((Object) this._beAIObject != (Object) null))
      return;
    this._beUnit = this._beAIObject.beUnit;
  }

  private bool IsOnlineTrigger(BeObject beObject)
  {
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return true;
    if (this._isCharacter)
    {
      if ((Object) Singleton<CharacterManager>.instance.CharacterObj != (Object) null && (Object) beObject == (Object) Singleton<CharacterManager>.instance.CharacterObj)
        return true;
    }
    else if ((Object) beObject != (Object) null && beObject.beUnit.OriginalCreator != null && (Object) Singleton<CharacterManager>.instance.CharacterObj != (Object) null && (Object) beObject.beUnit.OriginalCreator.beObject != (Object) null && (Object) beObject.beUnit.OriginalCreator.beObject == (Object) Singleton<CharacterManager>.instance.CharacterObj)
      return true;
    return false;
  }

  private bool IsOtherPlayer() => this._beUnit != null && this._beUnit.IsNetworkedPlayer();

  public void OnTriggerEnter(Collider other)
  {
    if (!this.IsOnlineTrigger(this._beAIObject) || !MathUtility.InLayerMask(other.gameObject.layer, (int) this.m_DetectLayers) || !((Object) this._beAIObject != (Object) null))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit>((object) other.gameObject, "OnDropTriggerEnter", this._beAIObject.beUnit);
  }

  public void OnTriggerExit(Collider other)
  {
    if (!this.IsOnlineTrigger(this._beAIObject) || !MathUtility.InLayerMask(other.gameObject.layer, (int) this.m_DetectLayers) || !((Object) this._beAIObject != (Object) null))
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BeUnit>((object) other.gameObject, "OnDropTriggerExit", this._beAIObject.beUnit);
  }
}
