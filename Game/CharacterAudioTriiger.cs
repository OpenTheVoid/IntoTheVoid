// Decompiled with JetBrains decompiler
// Type: CharacterAudioTriiger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CharacterAudioTriiger : MonoBehaviour
{
  private void OnTriggerEnter(Collider other)
  {
    if (!(other.TryGetBeUnitByCollider() is EntityUnit beUnitByCollider))
      return;
    Vector3 position1 = other.transform.position;
    Vector3 position2 = this.gameObject.transform.position;
    Vector3 forward1 = this.gameObject.transform.forward;
    Vector3 right = this.gameObject.transform.right;
    Vector3 rhs = position1 - position2;
    float num1 = Vector3.Dot(forward1, rhs);
    double y = (double) Vector3.Cross(forward1, position1).y;
    Vector3 forward2 = other.transform.forward;
    float num2 = Vector3.Dot(forward2, forward1);
    float num3 = Vector3.Dot(forward2, right);
    string switchState = "D";
    if (y < 0.0)
    {
      if ((double) num3 > 0.0)
        switchState = "D1_2";
      if ((double) num1 > 0.0)
      {
        if ((double) num2 < 0.0)
          switchState = (double) num3 <= 0.0 ? "D1_3" : "D1_4";
      }
      else if ((double) num2 > 0.0)
        switchState = (double) num3 <= 0.0 ? "D3_1" : "D3_2";
    }
    else
    {
      if ((double) num3 < 0.0)
        switchState = "D2_1";
      if ((double) num1 > 0.0)
      {
        if ((double) num2 < 0.0)
          switchState = (double) num3 <= 0.0 ? "D2_3" : "D2_4";
      }
      else if ((double) num2 > 0.0)
        switchState = (double) num3 <= 0.0 ? "D4_1" : "D4_2";
    }
    int audioTriggerId = beUnitByCollider.AudioTriggerID;
    if (audioTriggerId <= 0)
      return;
    Singleton<AudioManager>.GetInstance().SetSwitch("Breakfly", switchState);
    int audioTriggerIndex = beUnitByCollider.AudioTriggerIndex;
    int triggerIndexUnitId = beUnitByCollider.AudioTriggerIndexUnitID;
    Singleton<AudioManager>.instance.PlayBeUnitVoice(audioTriggerId, triggerIndexUnitId, (GameObject) null, audioTriggerIndex, (AudioCtrl.EventCallback) null, (Action<string>) null, 0, (BeUnit) null, false);
  }
}
