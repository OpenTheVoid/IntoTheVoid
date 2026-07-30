// Decompiled with JetBrains decompiler
// Type: RootMotion.Demos.UserControlThirdPerson
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion.Demos;

public class UserControlThirdPerson : MonoBehaviour
{
  public bool walkByDefault;
  public bool canCrouch = true;
  public bool canJump = true;
  public UserControlThirdPerson.State state;
  protected Transform cam;

  protected virtual void Start() => this.cam = Camera.main.transform;

  protected virtual void Update()
  {
    this.state.crouch = this.canCrouch && Input.GetKey(KeyCode.C);
    this.state.jump = this.canJump && Input.GetButton("Jump");
    Vector3 tangent = this.cam.rotation * new Vector3(Input.GetAxisRaw("Horizontal"), 0.0f, Input.GetAxisRaw("Vertical")).normalized;
    if (tangent != Vector3.zero)
    {
      Vector3 up = this.transform.up;
      Vector3.OrthoNormalize(ref up, ref tangent);
      this.state.move = tangent;
    }
    else
      this.state.move = Vector3.zero;
    bool key = Input.GetKey(KeyCode.LeftShift);
    this.state.move *= this.walkByDefault ? (key ? 1f : 0.5f) : (key ? 0.5f : 1f);
    this.state.lookPos = this.transform.position + this.cam.forward * 100f;
  }

  public struct State
  {
    public Vector3 move;
    public Vector3 lookPos;
    public bool crouch;
    public bool jump;
    public int actionIndex;
  }
}
