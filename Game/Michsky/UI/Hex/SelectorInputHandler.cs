// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.SelectorInputHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

#nullable disable
namespace Michsky.UI.Hex;

public class SelectorInputHandler : MonoBehaviour
{
  [Header("Resources")]
  [SerializeField]
  private HorizontalSelector selectorObject;
  [SerializeField]
  private GameObject indicator;
  [Header("Settings")]
  public float selectorCooldown = 0.4f;
  [SerializeField]
  private bool optimizeUpdates = true;
  public bool requireSelecting = true;
  private bool isInCooldown;

  private void OnEnable()
  {
    if ((Object) ControllerManager.instance == (Object) null || (Object) this.selectorObject == (Object) null)
      Object.Destroy((Object) this);
    if ((Object) this.indicator == (Object) null)
    {
      this.indicator = new GameObject();
      this.indicator.name = "[Generated Indicator]";
      this.indicator.transform.SetParent(this.transform);
    }
    this.indicator.SetActive(false);
  }

  private void Update()
  {
    if (Gamepad.current == null || (Object) ControllerManager.instance == (Object) null)
      this.indicator.SetActive(false);
    else if (this.requireSelecting && (Object) EventSystem.current.currentSelectedGameObject != (Object) this.gameObject)
      this.indicator.SetActive(false);
    else if (this.optimizeUpdates && (Object) ControllerManager.instance != (Object) null && !ControllerManager.instance.gamepadEnabled)
    {
      this.indicator.SetActive(false);
    }
    else
    {
      if (this.isInCooldown)
        return;
      this.indicator.SetActive(true);
      if ((double) ControllerManager.instance.hAxis >= 0.75)
      {
        this.selectorObject.NextItem();
        this.isInCooldown = true;
        this.StopCoroutine("CooldownTimer");
        this.StartCoroutine("CooldownTimer");
      }
      else
      {
        if ((double) ControllerManager.instance.hAxis > -0.75)
          return;
        this.selectorObject.PreviousItem();
        this.isInCooldown = true;
        this.StopCoroutine("CooldownTimer");
        this.StartCoroutine("CooldownTimer");
      }
    }
  }

  private IEnumerator CooldownTimer()
  {
    yield return (object) new WaitForSecondsRealtime(this.selectorCooldown);
    this.isInCooldown = false;
  }
}
