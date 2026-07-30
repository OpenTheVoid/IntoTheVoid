// Decompiled with JetBrains decompiler
// Type: Gravity
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using RPGCharacterAnims;
using UnityEngine;

#nullable disable
public class Gravity : MonoBehaviour
{
  [SerializeField]
  private Transform planet;

  private void Update()
  {
    Vector3 normalized = (this.transform.position - this.planet.position).normalized;
    this.GetComponent<RPGCharacterMovementControllerFREE>().RotateGravity(normalized);
    this.transform.rotation = Quaternion.FromToRotation(this.transform.up, normalized) * this.transform.rotation;
  }
}
