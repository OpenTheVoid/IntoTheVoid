// Decompiled with JetBrains decompiler
// Type: HoriDoorManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class HoriDoorManager : MonoBehaviour
{
  public DoorHori door1;
  public DoorHori door2;

  private void OnTriggerEnter()
  {
    if ((Object) this.door1 != (Object) null)
      this.door1.OpenDoor();
    if (!((Object) this.door2 != (Object) null))
      return;
    this.door2.OpenDoor();
  }
}
