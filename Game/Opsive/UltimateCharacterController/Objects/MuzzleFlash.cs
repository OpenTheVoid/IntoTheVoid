// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Objects.MuzzleFlash
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Items;
using System;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Objects;

public class MuzzleFlash : MonoBehaviour
{
  [Tooltip("The name of the shader tint color property.")]
  [SerializeField]
  protected string m_TintColorPropertyName = "_TintColor";
  [Tooltip("The alpha value to initialize the muzzle flash material to.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_StartAlpha = 0.5f;
  [Tooltip("The minimum fade speed - the larger the value the quicker the muzzle flash will fade.")]
  [SerializeField]
  protected float m_MinFadeSpeed = 3f;
  [Tooltip("The maximum fade speed - the larger the value the quicker the muzzle flash will fade.")]
  [SerializeField]
  protected float m_MaxFadeSpeed = 4f;
  private GameObject m_GameObject;
  private Material m_Material;
  private Light m_Light;
  private ParticleSystem m_Particles;
  private int m_TintColorPropertyID;
  private Color m_Color;
  private float m_StartLightIntensity;
  private float m_FadeSpeed;
  private float m_TimeScale = 1f;
  private GameObject m_Character;
  private bool m_Pooled;
  private int m_StartLayer;

  private void Awake()
  {
    this.m_GameObject = this.gameObject;
    this.m_TintColorPropertyID = Shader.PropertyToID(this.m_TintColorPropertyName);
    Renderer component = this.GetComponent<Renderer>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      this.m_Material = component.sharedMaterial;
    this.m_Light = this.GetComponent<Light>();
    this.m_Particles = this.GetComponent<ParticleSystem>();
    if ((UnityEngine.Object) this.m_Light != (UnityEngine.Object) null)
      this.m_StartLightIntensity = this.m_Light.intensity;
    this.m_StartLayer = this.m_GameObject.layer;
  }

  private void OnEnable()
  {
    this.m_Color.a = 0.0f;
    if ((UnityEngine.Object) this.m_Material != (UnityEngine.Object) null)
      this.m_Material.SetColor(this.m_TintColorPropertyID, this.m_Color);
    if (!((UnityEngine.Object) this.m_Light != (UnityEngine.Object) null))
      return;
    this.m_Light.intensity = 0.0f;
  }

  public void Show(
    Item item,
    int itemActionID,
    bool pooled,
    UltimateCharacterLocomotion characterLocomotion)
  {
    if (!this.m_Pooled)
      this.m_GameObject.SetActive(true);
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null && (UnityEngine.Object) characterLocomotion != (UnityEngine.Object) null)
    {
      this.m_Character = characterLocomotion.gameObject;
      Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this.m_Character, "OnCharacterChangeTimeScale", new Action<float>(this.OnChangeTimeScale));
    }
    this.m_Pooled = pooled;
    if ((UnityEngine.Object) characterLocomotion != (UnityEngine.Object) null)
    {
      this.m_TimeScale = characterLocomotion.TimeScale;
      this.m_GameObject.layer = characterLocomotion.FirstPersonPerspective ? LayerManager.Overlay : this.m_StartLayer;
    }
    else
    {
      this.m_TimeScale = 1f;
      this.m_GameObject.layer = this.m_StartLayer;
    }
    this.m_Color = Color.white;
    this.m_Color.a = this.m_StartAlpha;
    if ((UnityEngine.Object) this.m_Material != (UnityEngine.Object) null)
      this.m_Material.SetColor(this.m_TintColorPropertyID, this.m_Color);
    this.m_FadeSpeed = UnityEngine.Random.Range(this.m_MinFadeSpeed, this.m_MaxFadeSpeed);
    if ((UnityEngine.Object) this.m_Light != (UnityEngine.Object) null)
      this.m_Light.intensity = this.m_StartLightIntensity;
    if ((UnityEngine.Object) this.m_Particles != (UnityEngine.Object) null)
      this.m_Particles.Play(true);
    if (this.m_Pooled)
      return;
    this.m_GameObject.SetActive(true);
  }

  private void Update()
  {
    if ((double) this.m_Color.a > 0.0)
    {
      this.m_Color.a = Mathf.Max(this.m_Color.a - this.m_FadeSpeed * Time.deltaTime * this.m_TimeScale, 0.0f);
      if ((UnityEngine.Object) this.m_Material != (UnityEngine.Object) null)
        this.m_Material.SetColor(this.m_TintColorPropertyID, this.m_Color);
      if (!((UnityEngine.Object) this.m_Light != (UnityEngine.Object) null))
        return;
      this.m_Light.intensity = this.m_StartLightIntensity * (this.m_Color.a / this.m_StartAlpha);
    }
    else if (this.m_Pooled)
      ObjectPoolBase.Destroy(this.m_GameObject);
    else
      this.m_GameObject.SetActive(false);
  }

  private void OnChangeTimeScale(float timeScale) => this.m_TimeScale = timeScale;

  private void OnDisable()
  {
    if (!this.m_Pooled || !((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null))
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this.m_Character, "OnCharacterChangeTimeScale", new Action<float>(this.OnChangeTimeScale));
    this.m_Character = (GameObject) null;
  }
}
