// Decompiled with JetBrains decompiler
// Type: EffectTowardCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
[RequireComponent(typeof (EffectObject))]
public class EffectTowardCamera : MonoBehaviour
{
  private GameObject camera;
  private Transform child;

  private void Update()
  {
    this.camera = Singleton<CameraManager>.instance.MainCamera.gameObject;
    this.transform.LookAt(this.camera.transform);
  }
}
