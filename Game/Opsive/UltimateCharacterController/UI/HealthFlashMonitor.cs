// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.UI.HealthFlashMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using UnityEngine;
using UnityEngine.UI;



#nullable disable
namespace Opsive.UltimateCharacterController.UI;

public class HealthFlashMonitor : CharacterMonitor
{
  [Tooltip("The flash when the character is damaged.")]
  [SerializeField]
  protected HealthFlashMonitor.Flash m_DamageFlash = new HealthFlashMonitor.Flash(true, new Color(1f, 0.0f, 0.0f, 0.7f), 1.5f, 1f);
  [Tooltip("The flash when the character is healed.")]
  [SerializeField]
  protected HealthFlashMonitor.Flash m_HealFlash = new HealthFlashMonitor.Flash(true, new Color(1f, 1f, 1f, 0.2f), 0.05f, 0.2f);
  private GameObject m_GameObject;
  private Image m_FlashImage;
  private float m_FlashDisplayTime;
  private HealthFlashMonitor.Flash m_ActiveFlash;

  public HealthFlashMonitor.Flash DamageFlash
  {
    get => this.m_DamageFlash;
    set => this.m_DamageFlash = value;
  }

  public HealthFlashMonitor.Flash HealFlash
  {
    get => this.m_HealFlash;
    set => this.m_HealFlash = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_FlashImage = this.GetComponentInChildren<Image>();
    if ((UnityEngine.Object) this.m_FlashImage == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Error: Unable to find an Image component for the damage flash. Disabling.");
    }
    else
    {
      this.m_FlashImage.color = Color.clear;
      this.m_GameObject = this.gameObject;
      this.m_GameObject.SetActive(false);
    }
  }

  protected override void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<float, Vector3, Vector3, GameObject, Collider>((object) this.m_Character, "OnHealthDamage", new Shared.Events.Action<float, Vector3, Vector3, GameObject, Collider>(this.OnDamage));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this.m_Character, "OnHealthHeal", new Action<float>(this.OnHeal));
    }
    base.OnAttachCharacter(character);
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null || (UnityEngine.Object) this.m_GameObject == (UnityEngine.Object) null)
      return;
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<float, Vector3, Vector3, GameObject, Collider>((object) this.m_Character, "OnHealthDamage", new Shared.Events.Action<float, Vector3, Vector3, GameObject, Collider>(this.OnDamage));
    Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this.m_Character, "OnHealthHeal", new Action<float>(this.OnHeal));
    this.m_GameObject.SetActive(false);
  }

  private void OnDamage(
    float amount,
    Vector3 position,
    Vector3 force,
    GameObject attacker,
    Collider hitCollider)
  {
    if (!this.m_DamageFlash.CanActivate)
      return;
    this.m_ActiveFlash = this.m_DamageFlash;
    this.m_FlashImage.color = this.m_DamageFlash.Color;
    this.m_FlashImage.sprite = this.m_DamageFlash.Sprite;
    this.m_FlashDisplayTime = Time.time;
    this.m_GameObject.SetActive(true);
  }

  private void OnHeal(float amount)
  {
    if (!this.m_HealFlash.CanActivate)
      return;
    this.m_ActiveFlash = this.m_HealFlash;
    this.m_FlashImage.color = this.m_HealFlash.Color;
    this.m_FlashImage.sprite = this.m_HealFlash.Sprite;
    this.m_FlashDisplayTime = Time.time;
    this.m_GameObject.SetActive(true);
  }

  private void Update()
  {
    float num = Mathf.Min((this.m_ActiveFlash.FadeDuration - (Time.time - (this.m_FlashDisplayTime + this.m_ActiveFlash.VisiblityDuration))) / this.m_ActiveFlash.FadeDuration, 1f) * this.m_ActiveFlash.Color.a;
    this.m_FlashImage.color = this.m_FlashImage.color with
    {
      a = num
    };
    if ((double) num > 0.0)
      return;
    this.m_GameObject.SetActive(false);
  }

  protected override bool CanShowUI() => (double) this.m_FlashImage.color.a > 0.0;

  [Serializable]
  public struct Flash(bool canActivate, Color color, float visibilityDuration, float fadeDuration)
  {
    [Tooltip("Can the flash be activated?")]
    [SerializeField]
    private bool m_CanActivate = canActivate;
    [Tooltip("The amount of time the flash should be fully visible for.")]
    [SerializeField]
    private float m_VisiblityDuration = visibilityDuration;
    [Tooltip("The amount of time it takes the flash UI to fade.")]
    [SerializeField]
    private float m_FadeDuration = fadeDuration;
    [Tooltip("The color of the image flash.")]
    [SerializeField]
    private Color m_Color = color;
    [Tooltip("The image of the flash.")]
    [SerializeField]
    private Sprite m_Sprite = (Sprite) null;

    public bool CanActivate => this.m_CanActivate;

    public float VisiblityDuration => this.m_VisiblityDuration;

    public float FadeDuration => this.m_FadeDuration;

    public Color Color => this.m_Color;

    public Sprite Sprite => this.m_Sprite;
  }
}
