// Decompiled with JetBrains decompiler
// Type: RPGCharacterAnims.RPGCharacterWeaponControllerFREE
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace RPGCharacterAnims;

public class RPGCharacterWeaponControllerFREE : MonoBehaviour
{
  private RPGCharacterControllerFREE rpgCharacterController;
  private Animator animator;
  [HideInInspector]
  public int leftWeapon;
  [HideInInspector]
  public bool isSwitchingFinished = true;
  [HideInInspector]
  public bool isWeaponSwitching;
  [HideInInspector]
  public bool instantWeaponSwitch;
  public GameObject twoHandSword;

  private void Awake()
  {
    this.rpgCharacterController = this.GetComponent<RPGCharacterControllerFREE>();
    this.animator = this.GetComponentInChildren<Animator>();
    this.StartCoroutine(this._HideAllWeapons(false, false));
  }

  public IEnumerator _SwitchWeapon(int weaponNumber)
  {
    RPGCharacterWeaponControllerFREE weaponControllerFree = this;
    if (weaponControllerFree.instantWeaponSwitch)
    {
      weaponControllerFree.StartCoroutine(weaponControllerFree._InstantWeaponSwitch(weaponNumber));
    }
    else
    {
      weaponControllerFree.isSwitchingFinished = false;
      weaponControllerFree.isWeaponSwitching = true;
      if (weaponControllerFree.IsNoWeapon(weaponControllerFree.animator.GetInteger("Weapon")))
      {
        if (weaponNumber == -1)
          weaponControllerFree.StartCoroutine(weaponControllerFree._SheathWeapon(0, -1));
        else
          weaponControllerFree.StartCoroutine(weaponControllerFree._UnSheathWeapon(weaponNumber));
      }
      else if (weaponControllerFree.Is2HandedWeapon(weaponControllerFree.animator.GetInteger("Weapon")))
      {
        weaponControllerFree.StartCoroutine(weaponControllerFree._SheathWeapon(weaponControllerFree.leftWeapon, weaponNumber));
        yield return (object) new WaitForSeconds(1.2f);
        if (weaponNumber > 0)
          weaponControllerFree.StartCoroutine(weaponControllerFree._UnSheathWeapon(weaponNumber));
      }
      yield return (object) null;
    }
  }

  public IEnumerator _UnSheathWeapon(int weaponNumber)
  {
    if (this.Is2HandedWeapon(weaponNumber))
    {
      if (this.Is2HandedWeapon(this.animator.GetInteger("Weapon")))
      {
        this.DoWeaponSwitch(0, weaponNumber, weaponNumber, -1, false);
        yield return (object) new WaitForSeconds(0.75f);
        this.SetAnimator(weaponNumber, -2, this.animator.GetInteger("Weapon"), -1, -1);
      }
      else
      {
        this.DoWeaponSwitch(this.animator.GetInteger("Weapon"), weaponNumber, weaponNumber, -1, false);
        yield return (object) new WaitForSeconds(0.75f);
        this.SetAnimator(weaponNumber, -2, weaponNumber, -1, -1);
      }
    }
    this.rpgCharacterController.SetWeaponState(weaponNumber);
    yield return (object) null;
  }

  public IEnumerator _SheathWeapon(int weaponNumber, int weaponTo)
  {
    if (weaponTo < 1)
    {
      if (this.leftWeapon != 0)
      {
        this.DoWeaponSwitch(weaponTo, weaponNumber, this.animator.GetInteger("Weapon"), -1, true);
        yield return (object) new WaitForSeconds(0.5f);
        this.SetAnimator(weaponTo, -2, 0, 0, -1);
      }
    }
    else if (this.Is2HandedWeapon(weaponTo))
    {
      if (this.animator.GetInteger("Weapon") == 7)
      {
        this.DoWeaponSwitch(0, weaponNumber, 7, -1, true);
        yield return (object) new WaitForSeconds(0.5f);
      }
      else
      {
        this.DoWeaponSwitch(0, weaponNumber, this.animator.GetInteger("Weapon"), -1, true);
        yield return (object) new WaitForSeconds(0.5f);
        this.SetAnimator(weaponNumber, -2, weaponNumber, 0, -1);
      }
    }
    this.rpgCharacterController.SetWeaponState(weaponTo);
    yield return (object) null;
  }

  private IEnumerator _InstantWeaponSwitch(int weaponNumber)
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    RPGCharacterWeaponControllerFREE weaponControllerFree = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      weaponControllerFree.animator.SetTrigger("InstantSwitchTrigger");
      weaponControllerFree.animator.SetInteger("Weapon", weaponNumber);
      weaponControllerFree.StartCoroutine(weaponControllerFree._HideAllWeapons(false, false));
      weaponControllerFree.StartCoroutine(weaponControllerFree._WeaponVisibility(weaponNumber, true, false));
      weaponControllerFree.rpgCharacterController.SetWeaponState(weaponNumber);
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    weaponControllerFree.animator.SetInteger("Weapon", -2);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForEndOfFrame();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void DoWeaponSwitch(
    int weaponSwitch,
    int weaponVisibility,
    int weaponNumber,
    int leftRight,
    bool sheath)
  {
    this.animator.SetInteger("Weapon", -2);
    do
      ;
    while (this.animator.isActiveAndEnabled && this.animator.GetInteger("Weapon") != -2);
    if (weaponSwitch < 1 && this.Is2HandedWeapon(weaponNumber))
      this.rpgCharacterController.Lock(true, true, true, 0.0f, 1f);
    if (weaponSwitch != -2)
      this.animator.SetInteger("WeaponSwitch", weaponSwitch);
    this.animator.SetInteger("Weapon", weaponNumber);
    if (sheath)
    {
      this.animator.SetTrigger("WeaponSheathTrigger");
      this.StartCoroutine(this._WeaponVisibility(weaponVisibility, false, false));
      if (!((Object) this.rpgCharacterController.ikHands != (Object) null))
        return;
      this.StartCoroutine(this.rpgCharacterController.ikHands._BlendIK(false, 0.0f, 0.2f, weaponVisibility));
    }
    else
    {
      this.animator.SetTrigger("WeaponUnsheathTrigger");
      this.StartCoroutine(this._WeaponVisibility(weaponVisibility, true, false));
      if (!((Object) this.rpgCharacterController.ikHands != (Object) null))
        return;
      this.StartCoroutine(this.rpgCharacterController.ikHands._BlendIK(true, 0.5f, 1f, weaponVisibility));
    }
  }

  public void SwitchWeaponTwoHand(int upDown)
  {
    if (this.instantWeaponSwitch)
      this.StartCoroutine(this._HideAllWeapons(false, false));
    this.isSwitchingFinished = false;
    if (upDown == 0)
      this.StartCoroutine(this._SwitchWeapon(0));
    if (upDown != 1)
      return;
    this.StartCoroutine(this._SwitchWeapon(1));
  }

  public void WeaponSwitch()
  {
    if (!this.isWeaponSwitching)
      return;
    this.isWeaponSwitching = false;
  }

  public IEnumerator _HideAllWeapons(bool timed, bool resetToUnarmed)
  {
    RPGCharacterWeaponControllerFREE weaponControllerFree = this;
    if (timed)
    {
      while (!weaponControllerFree.isWeaponSwitching && weaponControllerFree.instantWeaponSwitch)
        yield return (object) null;
    }
    if (resetToUnarmed)
    {
      weaponControllerFree.animator.SetInteger("Weapon", 0);
      weaponControllerFree.rpgCharacterController.weapon = Weapon.UNARMED;
      weaponControllerFree.StartCoroutine(weaponControllerFree.rpgCharacterController.rpgCharacterWeaponController._WeaponVisibility(weaponControllerFree.rpgCharacterController.rpgCharacterWeaponController.leftWeapon, false, true));
      weaponControllerFree.animator.SetInteger("RightWeapon", 0);
      weaponControllerFree.animator.SetInteger("LeftWeapon", 0);
      weaponControllerFree.animator.SetInteger("LeftRight", 0);
    }
    if ((Object) weaponControllerFree.twoHandSword != (Object) null)
      weaponControllerFree.twoHandSword.SetActive(false);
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
      this.leftWeapon = Lweapon;
      this.animator.SetInteger("LeftWeapon", Lweapon);
    }
    if (weaponSide != -1)
      this.animator.SetInteger("LeftRight", weaponSide);
    this.rpgCharacterController.SetWeaponState(weapon);
  }

  public IEnumerator _WeaponVisibility(int weaponNumber, bool visible, bool dual)
  {
    while (this.isWeaponSwitching)
      yield return (object) null;
    if (weaponNumber == 1)
      this.twoHandSword.SetActive(visible);
    yield return (object) null;
  }

  public bool IsNoWeapon(int weaponNumber) => weaponNumber < 1;

  public bool Is2HandedWeapon(int weaponNumber)
  {
    return weaponNumber > 0 && weaponNumber < 7 || weaponNumber == 18 || weaponNumber == 20;
  }
}
