// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.CooldownButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Cooldown Button")]
public class CooldownButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
  [SerializeField]
  private float cooldownTimeout;
  [SerializeField]
  private float cooldownSpeed = 1f;
  [SerializeField]
  [ReadOnly]
  private bool cooldownActive;
  [SerializeField]
  [ReadOnly]
  private bool cooldownInEffect;
  [SerializeField]
  [ReadOnly]
  private float cooldownTimeElapsed;
  [SerializeField]
  [ReadOnly]
  private float cooldownTimeRemaining;
  [SerializeField]
  [ReadOnly]
  private int cooldownPercentRemaining;
  [SerializeField]
  [ReadOnly]
  private int cooldownPercentComplete;
  private PointerEventData buttonSource;
  [Tooltip("Event that fires when a button is initially pressed down")]
  public CooldownButton.CooldownButtonEvent OnCooldownStart;
  [Tooltip("Event that fires when a button is released")]
  public CooldownButton.CooldownButtonEvent OnButtonClickDuringCooldown;
  [Tooltip("Event that continually fires while a button is held down")]
  public CooldownButton.CooldownButtonEvent OnCoolDownFinish;

  public float CooldownTimeout
  {
    get => this.cooldownTimeout;
    set => this.cooldownTimeout = value;
  }

  public float CooldownSpeed
  {
    get => this.cooldownSpeed;
    set => this.cooldownSpeed = value;
  }

  public bool CooldownInEffect => this.cooldownInEffect;

  public bool CooldownActive
  {
    get => this.cooldownActive;
    set => this.cooldownActive = value;
  }

  public float CooldownTimeElapsed
  {
    get => this.cooldownTimeElapsed;
    set => this.cooldownTimeElapsed = value;
  }

  public float CooldownTimeRemaining => this.cooldownTimeRemaining;

  public int CooldownPercentRemaining => this.cooldownPercentRemaining;

  public int CooldownPercentComplete => this.cooldownPercentComplete;

  private void Update()
  {
    if (!this.CooldownActive)
      return;
    this.cooldownTimeRemaining -= Time.deltaTime * this.cooldownSpeed;
    this.cooldownTimeElapsed = this.CooldownTimeout - this.CooldownTimeRemaining;
    if ((double) this.cooldownTimeRemaining < 0.0)
    {
      this.StopCooldown();
    }
    else
    {
      this.cooldownPercentRemaining = (int) (100.0 * (double) this.cooldownTimeRemaining * (double) this.CooldownTimeout / 100.0);
      this.cooldownPercentComplete = (int) (((double) this.CooldownTimeout - (double) this.cooldownTimeRemaining) / (double) this.CooldownTimeout * 100.0);
    }
  }

  public void PauseCooldown()
  {
    if (!this.CooldownInEffect)
      return;
    this.CooldownActive = false;
  }

  public void RestartCooldown()
  {
    if (!this.CooldownInEffect)
      return;
    this.CooldownActive = true;
  }

  public void StartCooldown()
  {
    PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
    this.buttonSource = pointerEventData;
    this.OnCooldownStart.Invoke(pointerEventData.button);
    this.cooldownTimeRemaining = this.cooldownTimeout;
    this.CooldownActive = this.cooldownInEffect = true;
  }

  public void StopCooldown()
  {
    this.cooldownTimeElapsed = this.CooldownTimeout;
    this.cooldownTimeRemaining = 0.0f;
    this.cooldownPercentRemaining = 0;
    this.cooldownPercentComplete = 100;
    this.cooldownActive = this.cooldownInEffect = false;
    if (this.OnCoolDownFinish == null)
      return;
    this.OnCoolDownFinish.Invoke(this.buttonSource.button);
  }

  public void CancelCooldown() => this.cooldownActive = this.cooldownInEffect = false;

  void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
  {
    this.buttonSource = eventData;
    if (this.CooldownInEffect && this.OnButtonClickDuringCooldown != null)
      this.OnButtonClickDuringCooldown.Invoke(eventData.button);
    if (this.CooldownInEffect)
      return;
    if (this.OnCooldownStart != null)
      this.OnCooldownStart.Invoke(eventData.button);
    this.cooldownTimeRemaining = this.cooldownTimeout;
    this.cooldownActive = this.cooldownInEffect = true;
  }

  [Serializable]
  public class CooldownButtonEvent : UnityEvent<PointerEventData.InputButton>
  {
  }
}
