// Decompiled with JetBrains decompiler
// Type: RoomBaseRTPCTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class RoomBaseRTPCTrigger : MonoBehaviour
{
  public float roomSize;

  private void OnTriggerEnter(Collider other)
  {
    if (!MathUtility.InLayerMask(other.gameObject.layer, 1 << LayerManager.Character))
      return;
    Singleton<AudioManager>.GetInstance().SetRTPC("room_size", this.roomSize);
  }
}
