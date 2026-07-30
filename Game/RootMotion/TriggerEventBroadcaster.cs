// Decompiled with JetBrains decompiler
// Type: RootMotion.TriggerEventBroadcaster
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion;

public class TriggerEventBroadcaster : MonoBehaviour
{
  public GameObject target;

  private void OnTriggerEnter(Collider collider)
  {
    if (!((Object) this.target != (Object) null))
      return;
    this.target.SendMessage(nameof (OnTriggerEnter), (object) collider, SendMessageOptions.DontRequireReceiver);
  }

  private void OnTriggerStay(Collider collider)
  {
    if (!((Object) this.target != (Object) null))
      return;
    this.target.SendMessage(nameof (OnTriggerStay), (object) collider, SendMessageOptions.DontRequireReceiver);
  }

  private void OnTriggerExit(Collider collider)
  {
    if (!((Object) this.target != (Object) null))
      return;
    this.target.SendMessage(nameof (OnTriggerExit), (object) collider, SendMessageOptions.DontRequireReceiver);
  }
}
