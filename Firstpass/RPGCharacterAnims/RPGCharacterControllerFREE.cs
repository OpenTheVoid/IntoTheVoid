// Decompiled with JetBrains decompiler
// Type: RPGCharacterAnims.RPGCharacterControllerFREE
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace RPGCharacterAnims;

[RequireComponent(typeof (RPGCharacterMovementControllerFREE))]
[RequireComponent(typeof (RPGCharacterWeaponControllerFREE))]
[RequireComponent(typeof (RPGCharacterInputControllerFREE))]
public class RPGCharacterControllerFREE : MonoBehaviour
{
  [HideInInspector]
  public RPGCharacterMovementControllerFREE rpgCharacterMovementController;
  [HideInInspector]
  public RPGCharacterWeaponControllerFREE rpgCharacterWeaponController;
  [HideInInspector]
  public RPGCharacterInputControllerFREE rpgCharacterInputController;
  [HideInInspector]
  public Animator animator;
  [HideInInspector]
  public IKHandsFREE ikHands;
  public Weapon weapon;
  public GameObject target;
  [HideInInspector]
  public bool isDead;
  [HideInInspector]
  public bool isBlocking;
  [HideInInspector]
  public bool isStrafing;
  [HideInInspector]
  public bool canAction = true;
  public float animationSpeed = 1f;

  private void Awake()
  {
    this.rpgCharacterMovementController = this.GetComponent<RPGCharacterMovementControllerFREE>();
    this.rpgCharacterWeaponController = this.GetComponent<RPGCharacterWeaponControllerFREE>();
    this.rpgCharacterInputController = this.GetComponent<RPGCharacterInputControllerFREE>();
    this.animator = this.GetComponentInChildren<Animator>();
    if ((Object) this.animator == (Object) null)
    {
      Debug.LogError((object) "ERROR: There is no animator for character.");
      Object.Destroy((Object) this);
    }
    if ((Object) this.target == (Object) null)
    {
      Debug.LogError((object) "ERROR: There is no target set for character.");
      Object.Destroy((Object) this);
    }
    this.ikHands = this.GetComponent<IKHandsFREE>();
    this.weapon = Weapon.UNARMED;
    this.animator.SetInteger("Weapon", 0);
    this.animator.SetInteger("WeaponSwitch", -1);
  }

  private void Start() => this.rpgCharacterMovementController.SwitchCollisionOn();

  private void Update()
  {
    this.UpdateAnimationSpeed();
    if (this.rpgCharacterMovementController.MaintainingGround())
    {
      if (this.rpgCharacterInputController.inputDeath && this.isDead)
        this.Revive();
      if (this.canAction && !this.isBlocking)
      {
        this.Strafing();
        this.Rolling();
        if (this.rpgCharacterInputController.inputLightHit)
          this.GetHit();
        if (this.rpgCharacterInputController.inputDeath)
        {
          if (!this.isDead)
            this.Death();
          else
            this.Revive();
        }
        if (this.rpgCharacterInputController.inputAttackL)
          this.Attack(1);
        if (this.rpgCharacterInputController.inputAttackR)
          this.Attack(2);
        if (this.rpgCharacterInputController.inputLightHit)
          this.GetHit();
        if (this.rpgCharacterInputController.inputSwitchUpDown && this.rpgCharacterWeaponController.isSwitchingFinished)
        {
          if (this.weapon == Weapon.UNARMED)
            this.rpgCharacterWeaponController.SwitchWeaponTwoHand(1);
          else
            this.rpgCharacterWeaponController.SwitchWeaponTwoHand(0);
        }
        RaycastHit hitInfo;
        if (Input.GetMouseButtonDown(0) && this.rpgCharacterMovementController.useMeshNav && Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hitInfo, 100f))
          this.rpgCharacterMovementController.navMeshAgent.destination = hitInfo.point;
      }
    }
    if (Input.GetKeyDown(KeyCode.T))
      Time.timeScale = (double) Time.timeScale == 1.0 ? 0.005f : 1f;
    if (Input.GetKeyDown(KeyCode.P))
      Time.timeScale = (double) Time.timeScale == 1.0 ? 0.0f : 1f;
    if (this.rpgCharacterInputController.inputStrafe)
      this.animator.SetBool("Strafing", true);
    else
      this.animator.SetBool("Strafing", false);
  }

  private void UpdateAnimationSpeed()
  {
    this.animator.SetFloat("AnimationSpeed", this.animationSpeed);
  }

  public IEnumerator _Turning(int direction)
  {
    if (direction == 1)
    {
      this.Lock(true, true, true, 0.0f, 0.55f);
      this.animator.SetTrigger("TurnLeftTrigger");
    }
    if (direction == 2)
    {
      this.Lock(true, true, true, 0.0f, 0.55f);
      this.animator.SetTrigger("TurnRightTrigger");
    }
    yield return (object) null;
  }

  public void Attack(int attackSide)
  {
    int num1 = 0;
    if (!this.canAction)
      return;
    if (this.rpgCharacterMovementController.MaintainingGround() && !this.rpgCharacterMovementController.isMoving)
    {
      if (this.weapon == Weapon.RELAX)
      {
        this.weapon = Weapon.UNARMED;
        this.animator.SetInteger("Weapon", 0);
      }
      if (this.weapon == Weapon.UNARMED || this.weapon == Weapon.ARMED || this.weapon == Weapon.ARMEDSHIELD)
      {
        int num2 = 3;
        if (attackSide == 1)
        {
          this.animator.SetInteger("AttackSide", 1);
          num1 = Random.Range(1, num2 + 1);
        }
        else if (attackSide == 2)
        {
          this.animator.SetInteger("AttackSide", 2);
          num1 = Random.Range(4, num2 + 4);
        }
        if (attackSide != 3)
          this.Lock(true, true, true, 0.0f, 1.25f);
      }
      else
      {
        num1 = Random.Range(1, 6);
        if (this.weapon == Weapon.TWOHANDSWORD)
          this.Lock(true, true, true, 0.0f, 0.85f);
        else
          this.Lock(true, true, true, 0.0f, 0.75f);
      }
    }
    this.animator.SetInteger("Action", num1);
    if (attackSide == 3)
      this.animator.SetTrigger("AttackDualTrigger");
    else
      this.animator.SetTrigger("AttackTrigger");
  }

  public void AttackKick(int kickSide)
  {
    if (!this.rpgCharacterMovementController.MaintainingGround())
      return;
    if (this.weapon == Weapon.RELAX)
    {
      this.weapon = Weapon.UNARMED;
      this.animator.SetInteger("Weapon", 0);
    }
    this.animator.SetInteger("Action", kickSide);
    this.animator.SetTrigger("AttackKickTrigger");
    this.Lock(true, true, true, 0.0f, 0.9f);
  }

  private void Strafing()
  {
    if (this.rpgCharacterInputController.inputStrafe && this.weapon != Weapon.RIFLE)
    {
      if (this.weapon == Weapon.RELAX)
        return;
      this.animator.SetBool(nameof (Strafing), true);
      this.isStrafing = true;
    }
    else
    {
      this.isStrafing = false;
      this.animator.SetBool(nameof (Strafing), false);
    }
  }

  private void Rolling()
  {
    if (this.rpgCharacterMovementController.isRolling || !this.rpgCharacterInputController.inputRoll)
      return;
    this.rpgCharacterMovementController.DirectionalRoll();
  }

  public void GetHit()
  {
    if (this.weapon == Weapon.RELAX)
    {
      this.weapon = Weapon.UNARMED;
      this.animator.SetInteger("Weapon", 0);
    }
    if (this.weapon == Weapon.RIFLE && this.weapon == Weapon.TWOHANDCROSSBOW)
      return;
    int num1 = 5;
    if (this.isBlocking)
      num1 = 2;
    int num2 = Random.Range(1, num1 + 1);
    this.animator.SetInteger("Action", num2);
    this.animator.SetTrigger("GetHitTrigger");
    this.Lock(true, true, true, 0.1f, 0.4f);
    if (this.isBlocking)
      this.StartCoroutine(this.rpgCharacterMovementController._Knockback(-this.transform.forward, 3, 3));
    else if (num2 <= 1)
      this.StartCoroutine(this.rpgCharacterMovementController._Knockback(-this.transform.forward, 8, 4));
    else if (num2 == 2)
      this.StartCoroutine(this.rpgCharacterMovementController._Knockback(this.transform.forward, 8, 4));
    else if (num2 == 3)
    {
      this.StartCoroutine(this.rpgCharacterMovementController._Knockback(this.transform.right, 8, 4));
    }
    else
    {
      if (num2 != 4)
        return;
      this.StartCoroutine(this.rpgCharacterMovementController._Knockback(-this.transform.right, 8, 4));
    }
  }

  public void Death()
  {
    this.animator.SetTrigger("Death1Trigger");
    this.Lock(true, true, false, 0.1f, 0.0f);
    this.isDead = true;
  }

  public void Revive()
  {
    this.animator.SetTrigger("Revive1Trigger");
    this.Lock(true, true, true, 0.0f, 1f);
    this.isDead = false;
  }

  private void LockAction() => this.canAction = false;

  private void UnLock(bool movement, bool actions)
  {
    if (movement)
      this.rpgCharacterMovementController.UnlockMovement();
    if (!actions)
      return;
    this.canAction = true;
  }

  public void Hit()
  {
  }

  public void Shoot()
  {
  }

  public void FootR()
  {
  }

  public void FootL()
  {
  }

  public void Land()
  {
  }

  private IEnumerator _GetCurrentAnimationLength()
  {
    yield return (object) new WaitForEndOfFrame();
    Debug.Log((object) (float) this.animator.GetCurrentAnimatorClipInfo(0).Length);
  }

  public void Lock(
    bool lockMovement,
    bool lockAction,
    bool timed,
    float delayTime,
    float lockTime)
  {
    this.StopCoroutine("_Lock");
    this.StartCoroutine(this._Lock(lockMovement, lockAction, timed, delayTime, lockTime));
  }

  public IEnumerator _Lock(
    bool lockMovement,
    bool lockAction,
    bool timed,
    float delayTime,
    float lockTime)
  {
    if ((double) delayTime > 0.0)
      yield return (object) new WaitForSeconds(delayTime);
    if (lockMovement)
      this.rpgCharacterMovementController.LockMovement();
    if (lockAction)
      this.LockAction();
    if (timed)
    {
      if ((double) lockTime > 0.0)
        yield return (object) new WaitForSeconds(lockTime);
      this.UnLock(lockMovement, lockAction);
    }
  }

  private void SetAnimator(
    int weapon,
    int weaponSwitch,
    int Lweapon,
    int Rweapon,
    int weaponSide)
  {
    Debug.Log((object) $"SETANIMATOR: Weapon:{weapon.ToString()} Weaponswitch:{weaponSwitch.ToString()} Lweapon:{Lweapon.ToString()} Rweapon:{Rweapon.ToString()} Weaponside:{weaponSide.ToString()}");
    if (weapon != -2)
      this.animator.SetInteger("Weapon", weapon);
    if (weaponSwitch != -2)
      this.animator.SetInteger("WeaponSwitch", weaponSwitch);
    if (Lweapon != -1)
    {
      this.rpgCharacterWeaponController.leftWeapon = Lweapon;
      this.animator.SetInteger("LeftWeapon", Lweapon);
      if (Lweapon == 7)
        this.animator.SetBool("Shield", true);
      else
        this.animator.SetBool("Shield", false);
    }
    if (weaponSide != -1)
      this.animator.SetInteger("LeftRight", weaponSide);
    this.SetWeaponState(weapon);
  }

  public void SetWeaponState(int weaponNumber)
  {
    switch (weaponNumber)
    {
      case -1:
        this.weapon = Weapon.RELAX;
        break;
      case 0:
        this.weapon = Weapon.UNARMED;
        break;
      case 1:
        this.weapon = Weapon.TWOHANDSWORD;
        break;
    }
  }

  public void AnimatorDebug()
  {
    Debug.Log((object) "ANIMATOR SETTINGS---------------------------");
    Debug.Log((object) ("Moving: " + this.animator.GetBool("Moving").ToString()));
    Debug.Log((object) ("Strafing: " + this.animator.GetBool("Strafing").ToString()));
    Debug.Log((object) ("Stunned: " + this.animator.GetBool("Stunned").ToString()));
    Debug.Log((object) ("Weapon: " + this.animator.GetInteger("Weapon").ToString()));
    Debug.Log((object) ("WeaponSwitch: " + this.animator.GetInteger("WeaponSwitch").ToString()));
    Debug.Log((object) ("Jumping: " + this.animator.GetInteger("Jumping").ToString()));
    Debug.Log((object) ("Action: " + this.animator.GetInteger("Action").ToString()));
    Debug.Log((object) ("Velocity X: " + this.animator.GetFloat("Velocity X").ToString()));
    Debug.Log((object) ("Velocity Z: " + this.animator.GetFloat("Velocity Z").ToString()));
  }
}
