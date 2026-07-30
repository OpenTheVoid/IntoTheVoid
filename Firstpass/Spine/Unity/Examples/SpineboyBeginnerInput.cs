// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.SpineboyBeginnerInput
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class SpineboyBeginnerInput : MonoBehaviour
{
  public string horizontalAxis = "Horizontal";
  public string attackButton = "Fire1";
  public string jumpButton = "Jump";
  public SpineboyBeginnerModel model;

  private void OnValidate()
  {
    if (!((Object) this.model == (Object) null))
      return;
    this.model = this.GetComponent<SpineboyBeginnerModel>();
  }

  private void Update()
  {
    if ((Object) this.model == (Object) null)
      return;
    this.model.TryMove(Input.GetAxisRaw(this.horizontalAxis));
    if (Input.GetButton(this.attackButton))
      this.model.TryShoot();
    if (!Input.GetButtonDown(this.jumpButton))
      return;
    this.model.TryJump();
  }
}
