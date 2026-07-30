// Decompiled with JetBrains decompiler
// Type: Koenigz.PerfectCulling.Demos.RedCube
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Koenigz.PerfectCulling.Demos;

public class RedCube : MonoBehaviour
{
  private void OnEnable()
  {
    Debug.Log((object) ("I'm the RedCube script and I was just enabled! Camera: " + ((Object) Camera.current == (Object) null ? "null" : Camera.current.name)), (Object) this.gameObject);
  }

  private void OnDisable()
  {
    Debug.Log((object) ("I'm the RedCube script and I was just disabled! Camera: " + ((Object) Camera.current == (Object) null ? "null" : Camera.current.name)), (Object) this.gameObject);
  }
}
