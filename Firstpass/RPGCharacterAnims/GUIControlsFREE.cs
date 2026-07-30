// Decompiled with JetBrains decompiler
// Type: RPGCharacterAnims.GUIControlsFREE
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace RPGCharacterAnims;

public class GUIControlsFREE : MonoBehaviour
{
  private RPGCharacterControllerFREE rpgCharacterController;
  private RPGCharacterMovementControllerFREE rpgCharacterMovementController;
  public bool useNavAgent;

  private void Awake()
  {
    this.rpgCharacterController = this.GetComponent<RPGCharacterControllerFREE>();
    this.rpgCharacterMovementController = this.GetComponent<RPGCharacterMovementControllerFREE>();
  }

  private void OnGUI()
  {
    if (!this.rpgCharacterController.isDead)
    {
      if (!this.rpgCharacterController.canAction)
        return;
      if (this.rpgCharacterMovementController.MaintainingGround())
      {
        this.useNavAgent = GUI.Toggle(new Rect(500f, 15f, 100f, 30f), this.useNavAgent, "Use NavAgent");
        if (this.useNavAgent && (UnityEngine.Object) this.rpgCharacterMovementController.navMeshAgent != (UnityEngine.Object) null)
        {
          this.rpgCharacterMovementController.useMeshNav = true;
          ((Behaviour) this.rpgCharacterMovementController.navMeshAgent).enabled = true;
        }
        else
        {
          this.rpgCharacterMovementController.useMeshNav = false;
          ((Behaviour) this.rpgCharacterMovementController.navMeshAgent).enabled = false;
        }
        if (GUI.Button(new Rect(25f, 15f, 100f, 30f), "Roll Forward"))
          this.StartCoroutine(this.rpgCharacterMovementController._Roll(1));
        if (GUI.Button(new Rect(130f, 15f, 100f, 30f), "Roll Backward"))
          this.StartCoroutine(this.rpgCharacterMovementController._Roll(3));
        if (GUI.Button(new Rect(25f, 45f, 100f, 30f), "Roll Left"))
          this.StartCoroutine(this.rpgCharacterMovementController._Roll(4));
        if (GUI.Button(new Rect(130f, 45f, 100f, 30f), "Roll Right"))
          this.StartCoroutine(this.rpgCharacterMovementController._Roll(2));
        if (GUI.Button(new Rect(340f, 15f, 100f, 30f), "Turn Left"))
          this.StartCoroutine(this.rpgCharacterController._Turning(1));
        if (GUI.Button(new Rect(340f, 45f, 100f, 30f), "Turn Right"))
          this.StartCoroutine(this.rpgCharacterController._Turning(2));
        if (GUI.Button(new Rect(25f, 85f, 100f, 30f), "Attack L"))
          this.rpgCharacterController.Attack(1);
        if (GUI.Button(new Rect(130f, 85f, 100f, 30f), "Attack R"))
          this.rpgCharacterController.Attack(2);
        if (GUI.Button(new Rect(25f, 115f, 100f, 30f), "Left Kick"))
          this.rpgCharacterController.AttackKick(1);
        if (GUI.Button(new Rect(130f, 115f, 100f, 30f), "Right Kick"))
          this.rpgCharacterController.AttackKick(3);
        if (GUI.Button(new Rect(30f, 240f, 100f, 30f), "Get Hit"))
          this.rpgCharacterController.GetHit();
      }
      if ((this.rpgCharacterMovementController.canJump || this.rpgCharacterMovementController.canDoubleJump) && this.rpgCharacterController.canAction)
      {
        if (this.rpgCharacterMovementController.MaintainingGround() && GUI.Button(new Rect(25f, 175f, 100f, 30f), "Jump") && this.rpgCharacterMovementController.canJump)
        {
          this.rpgCharacterMovementController.currentState = (Enum) RPGCharacterStateFREE.Jump;
          this.rpgCharacterMovementController.rpgCharacterState = RPGCharacterStateFREE.Jump;
        }
        if (this.rpgCharacterMovementController.canDoubleJump && GUI.Button(new Rect(25f, 175f, 100f, 30f), "Jump Flip"))
        {
          this.rpgCharacterMovementController.currentState = (Enum) RPGCharacterStateFREE.DoubleJump;
          this.rpgCharacterMovementController.rpgCharacterState = RPGCharacterStateFREE.DoubleJump;
        }
      }
      if (!this.rpgCharacterMovementController.MaintainingGround() || !this.rpgCharacterController.canAction || !GUI.Button(new Rect(30f, 270f, 100f, 30f), "Death"))
        return;
      this.rpgCharacterController.Death();
    }
    else
    {
      if (!GUI.Button(new Rect(30f, 270f, 100f, 30f), "Revive"))
        return;
      this.rpgCharacterController.Revive();
    }
  }
}
