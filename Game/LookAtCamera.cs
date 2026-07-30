// Decompiled with JetBrains decompiler
// Type: LookAtCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class LookAtCamera : MonoBehaviour
{
  private void Update()
  {
    if ((Object) Singleton<CameraManager>.instance.MainCamera == (Object) null)
      return;
    Transform transform = Singleton<CameraManager>.instance.MainCamera.transform;
    this.transform.rotation = Quaternion.LookRotation(transform.forward, transform.up);
  }
}
