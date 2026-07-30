// Decompiled with JetBrains decompiler
// Type: BF_RotatorDisplay
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class BF_RotatorDisplay : MonoBehaviour
{
  public float RotSpeed = 1f;

  private void Update()
  {
    this.transform.Rotate(new Vector3(0.0f, this.RotSpeed * Time.deltaTime, 0.0f), Space.World);
  }
}
