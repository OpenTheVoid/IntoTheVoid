// Decompiled with JetBrains decompiler
// Type: RPGCharacterAnims.RPGCharacterInputControllerFREE
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace RPGCharacterAnims;

public class RPGCharacterInputControllerFREE : MonoBehaviour
{
  [HideInInspector]
  public bool inputJump;
  [HideInInspector]
  public bool inputLightHit;
  [HideInInspector]
  public bool inputDeath;
  [HideInInspector]
  public bool inputAttackL;
  [HideInInspector]
  public bool inputAttackR;
  [HideInInspector]
  public bool inputSwitchUpDown;
  [HideInInspector]
  public bool inputStrafe;
  [HideInInspector]
  public float inputAimVertical;
  [HideInInspector]
  public float inputAimHorizontal;
  [HideInInspector]
  public float inputHorizontal;
  [HideInInspector]
  public float inputVertical;
  [HideInInspector]
  public bool inputRoll;
  [HideInInspector]
  public bool allowedInput = true;
  [HideInInspector]
  public Vector3 moveInput;
  [HideInInspector]
  public Vector2 aimInput;

  private void Inputs()
  {
    this.inputJump = Input.GetButtonDown("Jump");
    this.inputLightHit = Input.GetButtonDown("LightHit");
    this.inputDeath = Input.GetButtonDown("Death");
    this.inputAttackL = Input.GetButtonDown("AttackL");
    this.inputAttackR = Input.GetButtonDown("AttackR");
    this.inputSwitchUpDown = Input.GetButtonDown("SwitchUpDown");
    this.inputStrafe = Input.GetKey(KeyCode.LeftShift);
    this.inputAimVertical = Input.GetAxisRaw("AimVertical");
    this.inputAimHorizontal = Input.GetAxisRaw("AimHorizontal");
    this.inputHorizontal = Input.GetAxisRaw("Horizontal");
    this.inputVertical = Input.GetAxisRaw("Vertical");
    this.inputRoll = Input.GetButtonDown("L3");
  }

  private void Awake() => this.allowedInput = true;

  private void Update()
  {
    this.Inputs();
    this.moveInput = this.CameraRelativeInput(this.inputHorizontal, this.inputVertical);
    this.aimInput = new Vector2(this.inputAimHorizontal, this.inputAimVertical);
  }

  private Vector3 CameraRelativeInput(float inputX, float inputZ)
  {
    Vector3 vector3_1 = Camera.main.transform.TransformDirection(Vector3.forward) with
    {
      y = 0.0f
    };
    vector3_1 = vector3_1.normalized;
    Vector3 vector3_2 = this.inputHorizontal * new Vector3(vector3_1.z, 0.0f, -vector3_1.x) + this.inputVertical * vector3_1;
    if ((double) vector3_2.magnitude > 1.0)
      vector3_2.Normalize();
    return vector3_2;
  }

  public bool HasAnyInput()
  {
    return this.allowedInput && this.moveInput != Vector3.zero && this.aimInput != Vector2.zero && this.inputJump;
  }

  public bool HasMoveInput() => this.allowedInput && this.moveInput != Vector3.zero;

  public bool HasAimInput()
  {
    return this.allowedInput && ((double) this.aimInput.x < -0.800000011920929 || (double) this.aimInput.x > 0.800000011920929) || (double) this.aimInput.y < -0.800000011920929 || (double) this.aimInput.y > 0.800000011920929;
  }
}
