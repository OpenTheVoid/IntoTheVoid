// Decompiled with JetBrains decompiler
// Type: EpicToonFX.ETFXRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EpicToonFX;

public class ETFXRotation : MonoBehaviour
{
  [Header("Rotate axises by degrees per second")]
  public Vector3 rotateVector = Vector3.zero;
  public ETFXRotation.spaceEnum rotateSpace;

  private void Start()
  {
  }

  private void Update()
  {
    if (this.rotateSpace == ETFXRotation.spaceEnum.Local)
      this.transform.Rotate(this.rotateVector * Time.deltaTime);
    if (this.rotateSpace != ETFXRotation.spaceEnum.World)
      return;
    this.transform.Rotate(this.rotateVector * Time.deltaTime, Space.World);
  }

  public enum spaceEnum
  {
    Local,
    World,
  }
}
