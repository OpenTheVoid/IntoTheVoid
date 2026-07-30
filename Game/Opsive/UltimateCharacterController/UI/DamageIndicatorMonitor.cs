// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.UI.DamageIndicatorMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Utility;
using System;
using UnityEngine;
using UnityEngine.UI;



#nullable disable
namespace Opsive.UltimateCharacterController.UI;

public class DamageIndicatorMonitor : CharacterMonitor
{
  [Tooltip("Should the indicator be shown even if there isn't a force associated with the damage event?")]
  [SerializeField]
  protected bool m_AlwaysShowIndicator;
  [Tooltip("Should the indicator follow the position changes of the attacker?")]
  [SerializeField]
  protected bool m_FollowAttacker = true;
  [Tooltip("Prevents a new hit indicator from appearing if the angle is less than this threshold compared to an already displayed indicator.")]
  [SerializeField]
  protected float m_IndicatorAngleThreshold = 20f;
  [Tooltip("The offset of the indicator from the center of the screen.")]
  [SerializeField]
  protected float m_IndicatorOffset = 50f;
  [Tooltip("The amount of time that the indicator should be fully visible for.")]
  [SerializeField]
  protected float m_IndicatorVisiblityTime = 2f;
  [Tooltip("The amount of time it takes for the indicator to fade.")]
  [SerializeField]
  protected float m_IndicatorFadeTime = 1f;
  private GameObject m_GameObject;
  private Transform m_CameraTransform;
  private Transform m_CharacterTransform;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private int m_ActiveDamageIndicatorCount;
  private DamageIndicatorMonitor.DamageIndicator[] m_ActiveDamageIndicators;
  private GameObject[] m_StoredIndicators;
  private int m_DamageIndicatorIndex;

  public bool AlwaysShowIndicator
  {
    get => this.m_AlwaysShowIndicator;
    set => this.m_AlwaysShowIndicator = value;
  }

  public bool FollowAttacker
  {
    get => this.m_FollowAttacker;
    set => this.m_FollowAttacker = value;
  }

  public float IndicatorAngleTreshold
  {
    get => this.m_IndicatorAngleThreshold;
    set => this.m_IndicatorAngleThreshold = value;
  }

  public float IndicatorOffset
  {
    get => this.m_IndicatorOffset;
    set => this.m_IndicatorOffset = value;
  }

  public float IndicatorVisiblityTime
  {
    get => this.m_IndicatorVisiblityTime;
    set => this.m_IndicatorVisiblityTime = value;
  }

  public float IndicatorFadeTime
  {
    get => this.m_IndicatorFadeTime;
    set => this.m_IndicatorFadeTime = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    Image[] componentsInChildren = this.GetComponentsInChildren<Image>(true);
    this.m_StoredIndicators = new GameObject[componentsInChildren.Length];
    this.m_ActiveDamageIndicators = new DamageIndicatorMonitor.DamageIndicator[this.m_StoredIndicators.Length];
    for (int index = 0; index < this.m_StoredIndicators.Length; ++index)
    {
      this.m_StoredIndicators[index] = componentsInChildren[index].gameObject;
      this.m_StoredIndicators[index].SetActive(false);
    }
    this.m_GameObject.SetActive(false);
  }

  protected override void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<float, Vector3, Vector3, GameObject, Collider>((object) this.m_Character, "OnHealthDamage", new Shared.Events.Action<float, Vector3, Vector3, GameObject, Collider>(this.OnDamage));
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnRespawn", new Action(this.OnRespawn));
      this.m_CameraTransform = (Transform) null;
    }
    base.OnAttachCharacter(character);
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
      return;
    UnityEngine.Camera camera = UnityEngineUtility.FindCamera(this.m_Character);
    if ((UnityEngine.Object) camera != (UnityEngine.Object) null)
      this.m_CameraTransform = camera.transform;
    if ((UnityEngine.Object) this.m_CameraTransform == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "Error: The Damage Indicator Monitor must have a camera attached to the character.");
    }
    else
    {
      this.m_CharacterTransform = this.m_Character.transform;
      this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character);
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<float, Vector3, Vector3, GameObject, Collider>((object) this.m_Character, "OnHealthDamage", new Shared.Events.Action<float, Vector3, Vector3, GameObject, Collider>(this.OnDamage));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnRespawn", new Action(this.OnRespawn));
    }
  }

  private void OnDamage(
    float amount,
    Vector3 position,
    Vector3 force,
    GameObject attacker,
    Collider hitCollider)
  {
    if (!this.m_AlwaysShowIndicator && (double) force.sqrMagnitude == 0.0 || (UnityEngine.Object) attacker == (UnityEngine.Object) null)
      return;
    Vector3 vector3 = Vector3.ProjectOnPlane(this.m_CharacterTransform.position - (!this.m_FollowAttacker || !((UnityEngine.Object) this.m_Character != (UnityEngine.Object) attacker) ? position : attacker.transform.position), this.m_CharacterLocomotion.Up) with
    {
      y = 0.0f
    };
    vector3.Normalize();
    float angle = Vector3.Angle(vector3, this.m_CameraTransform.forward) * Mathf.Sign(Vector3.Dot(vector3, this.m_CameraTransform.right));
    DamageIndicatorMonitor.DamageIndicator activeDamageIndicator;
    for (int index = 0; index < this.m_ActiveDamageIndicatorCount; ++index)
    {
      activeDamageIndicator = this.m_ActiveDamageIndicators[index];
      if ((double) Mathf.Abs(angle - activeDamageIndicator.Angle) < (double) this.m_IndicatorAngleThreshold)
      {
        activeDamageIndicator.DisplayTime = Time.time;
        this.m_ActiveDamageIndicators[index] = activeDamageIndicator;
        return;
      }
    }
    activeDamageIndicator = GenericObjectPool.Get<DamageIndicatorMonitor.DamageIndicator>();
    activeDamageIndicator.Initialize(attacker.transform, position, angle, this.m_StoredIndicators[this.m_DamageIndicatorIndex]);
    this.m_ActiveDamageIndicators[this.m_ActiveDamageIndicatorCount] = activeDamageIndicator;
    ++this.m_ActiveDamageIndicatorCount;
    this.m_DamageIndicatorIndex = (this.m_DamageIndicatorIndex + 1) % this.m_StoredIndicators.Length;
    this.m_GameObject.SetActive(true);
  }

  private void Update()
  {
    for (int index1 = this.m_ActiveDamageIndicatorCount - 1; index1 > -1; --index1)
    {
      float num1 = (this.m_IndicatorFadeTime - (Time.time - (this.m_ActiveDamageIndicators[index1].DisplayTime + this.m_IndicatorVisiblityTime))) / this.m_IndicatorFadeTime;
      if ((double) num1 <= 0.0)
      {
        this.m_ActiveDamageIndicators[index1].GameObject.SetActive(false);
        GenericObjectPool.Return<DamageIndicatorMonitor.DamageIndicator>(this.m_ActiveDamageIndicators[index1]);
        --this.m_ActiveDamageIndicatorCount;
        for (int index2 = index1; index2 < this.m_ActiveDamageIndicatorCount; ++index2)
          this.m_ActiveDamageIndicators[index2] = this.m_ActiveDamageIndicators[index2 + 1];
      }
      else
      {
        Color color = this.m_ActiveDamageIndicators[index1].Image.color with
        {
          a = num1
        };
        this.m_ActiveDamageIndicators[index1].Image.color = color;
        Vector3 vector3 = Vector3.ProjectOnPlane(this.m_CharacterTransform.position - (!this.m_FollowAttacker || !((UnityEngine.Object) this.m_CharacterTransform != (UnityEngine.Object) this.m_ActiveDamageIndicators[index1].Attacker) ? this.m_ActiveDamageIndicators[index1].Position : this.m_ActiveDamageIndicators[index1].Attacker.position), this.m_CharacterLocomotion.Up) with
        {
          y = 0.0f
        };
        vector3.Normalize();
        float num2 = Vector3.Angle(vector3, this.m_CameraTransform.forward) * Mathf.Sign(Vector3.Dot(vector3, this.m_CameraTransform.right));
        this.m_ActiveDamageIndicators[index1].Angle = num2;
        Vector3 localEulerAngles = this.m_ActiveDamageIndicators[index1].RectTransform.localEulerAngles with
        {
          z = -this.m_ActiveDamageIndicators[index1].Angle
        };
        this.m_ActiveDamageIndicators[index1].RectTransform.localEulerAngles = localEulerAngles;
        Vector3 localPosition = this.m_ActiveDamageIndicators[index1].RectTransform.localPosition with
        {
          x = -Mathf.Sin(this.m_ActiveDamageIndicators[index1].Angle * ((float) Math.PI / 180f)) * this.m_IndicatorOffset,
          y = -Mathf.Cos(this.m_ActiveDamageIndicators[index1].Angle * ((float) Math.PI / 180f)) * this.m_IndicatorOffset
        };
        this.m_ActiveDamageIndicators[index1].RectTransform.localPosition = localPosition;
      }
    }
    if (this.m_ActiveDamageIndicatorCount != 0)
      return;
    this.m_GameObject.SetActive(false);
  }

  private void OnRespawn()
  {
    for (int index = this.m_ActiveDamageIndicatorCount - 1; index > -1; --index)
    {
      this.m_ActiveDamageIndicators[index].GameObject.SetActive(false);
      GenericObjectPool.Return<DamageIndicatorMonitor.DamageIndicator>(this.m_ActiveDamageIndicators[index]);
    }
    this.m_ActiveDamageIndicatorCount = 0;
    this.m_GameObject.SetActive(false);
  }

  protected override bool CanShowUI() => base.CanShowUI() && this.m_ActiveDamageIndicatorCount > 0;

  private struct DamageIndicator
  {
    [Tooltip("The GameObject that did the damage.")]
    private Transform m_Attacker;
    [Tooltip("The position that the character was hit.")]
    private Vector3 m_Position;
    [Tooltip("The angle of the indicator.")]
    private float m_Angle;
    [Tooltip("The time that the indicator was shown.")]
    private float m_DisplayTime;
    [Tooltip("A reference to the indicator's GameObject.")]
    private GameObject m_GameObject;
    [Tooltip("A reference to the indicator's rect transform.")]
    private RectTransform m_RectTransform;
    [Tooltip("A reference to the indicator's image.")]
    private Image m_Image;

    public Transform Attacker => this.m_Attacker;

    public Vector3 Position => this.m_Position;

    public float Angle
    {
      get => this.m_Angle;
      set => this.m_Angle = value;
    }

    public float DisplayTime
    {
      get => this.m_DisplayTime;
      set => this.m_DisplayTime = value;
    }

    public GameObject GameObject => this.m_GameObject;

    public RectTransform RectTransform => this.m_RectTransform;

    public Image Image => this.m_Image;

    public void Initialize(
      Transform attacker,
      Vector3 position,
      float angle,
      GameObject gameObject)
    {
      this.m_Attacker = attacker;
      this.m_Position = position;
      this.m_GameObject = gameObject;
      this.m_RectTransform = gameObject.GetComponent<RectTransform>();
      this.m_Image = gameObject.GetComponent<Image>();
      this.m_DisplayTime = Time.time;
      this.m_GameObject.SetActive(true);
    }
  }
}
