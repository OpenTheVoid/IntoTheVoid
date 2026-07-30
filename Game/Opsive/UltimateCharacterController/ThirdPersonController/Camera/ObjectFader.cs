// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.ThirdPersonController.Camera.ObjectFader
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.Shared.Utility;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Identifiers;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.ThirdPersonController.Items;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.ThirdPersonController.Camera;

public class ObjectFader : StateBehavior
{
  [Tooltip("The name of the material property that should be faded.")]
  [SerializeField]
  protected string m_ColorPropertyName = "_Color";
  [Tooltip("Should the character fade out when the camera is near?")]
  [SerializeField]
  protected bool m_CharacterFade = true;
  [Tooltip("Should the character materials be cached at the start? If false the material values will be saved each time the character starts to fade.")]
  [SerializeField]
  protected bool m_CacheCharacterMaterials = true;
  [Tooltip("The distance between the character and camera that the character materials should start to fade.")]
  [SerializeField]
  protected float m_StartFadeDistance = 1.8f;
  [Tooltip("The distance between the character and camera that the character materials should be completely invisible.")]
  [SerializeField]
  protected float m_EndFadeDistance = 1f;
  [Tooltip("Prevents the character change from updating for the specified number of seconds after a state change.")]
  [SerializeField]
  protected float m_CharacterFadeStateChangeCooldown = 0.3f;
  [Tooltip("Should any objects obstructing the camera's view fade out?")]
  [SerializeField]
  protected bool m_ObstructingObjectsFade;
  [Tooltip("The radius of the camera's collision sphere to prevent it from clipping with other objects.")]
  [SerializeField]
  protected float m_CollisionRadius = 0.05f;
  [Tooltip("Specifies the speed at which the obstructing material can fade.")]
  [SerializeField]
  protected float m_FadeSpeed = 0.02f;
  [Tooltip("The color that the obstructed object will fade to.")]
  [SerializeField]
  protected Color m_FadeColor = new Color(1f, 1f, 1f, 0.0f);
  [Tooltip("Should the material mode be set automatically when an object is obstructing the view?")]
  [SerializeField]
  protected bool m_AutoSetMode;
  [Tooltip("Should the obstructing object's collider be disabled when the material is faded?")]
  [SerializeField]
  protected bool m_DisableCollider = true;
  [Tooltip("The maximum number of obstructing colliders that can be faded at one time.")]
  [SerializeField]
  protected int m_MaxObstructingColliderCount = 20;
  [Tooltip("The maximum number of obstricting materials that can be faded at one time. This value should be greater than the collider count.")]
  [SerializeField]
  protected int m_MaxObstructingMaterialCount = 30;
  [Tooltip("The offset to apply to the character when determining if the character should fade/is considered obstructed.")]
  [SerializeField]
  protected Vector3 m_TransformOffset = new Vector3(0.0f, 0.9f, 0.0f);
  private Transform m_Transform;
  private Opsive.UltimateCharacterController.Camera.CameraController m_CameraController;
  private GameObject m_Character;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private CharacterLayerManager m_CharacterLayerManager;
  private Transform m_CharacterTransform;
  private Material[] m_CharacterFadeMaterials;
  private int m_IndependentCharacterFadeCount;
  private int m_CharacterFadeMaterialsCount;
  private HashSet<Material> m_RegisteredMaterial;
  private Vector3 m_FadeOffset;
  private bool m_CharacterFaded;
  private Dictionary<Material, OriginalMaterialValue> m_OriginalMaterialValuesMap = new Dictionary<Material, OriginalMaterialValue>();
  private RaycastHit[] m_RaycastsHit;
  private Material[] m_ObstructingMaterials;
  private int m_ObstructingMaterialsCount;
  private Collider[] m_ObstructingColliders;
  private int m_ObstructingCollidersCount;
  private HashSet<Material> m_ObstructionHitSet;
  private Dictionary<Material, bool> m_CanObstructionFade;
  private HashSet<Material> m_MaterialModeSet;
  private float m_CharacterFadeCooldownElapsedTime;
  private int m_ColorID;

  public bool CharacterFade
  {
    get => this.m_CharacterFade;
    set
    {
      this.m_CharacterFade = value;
      if (value)
        return;
      this.DisableCharacterFade();
    }
  }

  public float StartFadeDistance
  {
    get => this.m_StartFadeDistance;
    set => this.m_StartFadeDistance = value;
  }

  public float EndFadeDistance
  {
    get => this.m_EndFadeDistance;
    set => this.m_EndFadeDistance = value;
  }

  public float CharacterFadeStateChangeCooldown
  {
    get => this.m_CharacterFadeStateChangeCooldown;
    set => this.m_CharacterFadeStateChangeCooldown = value;
  }

  public bool ObstructingObjectsFade
  {
    get => this.m_ObstructingObjectsFade;
    set
    {
      this.m_ObstructingObjectsFade = value;
      if (value)
        return;
      this.DisableObstructingFade();
    }
  }

  public float CollisionRadius
  {
    get => this.m_CollisionRadius;
    set => this.m_CollisionRadius = value;
  }

  public float FadeSpeed
  {
    get => this.m_FadeSpeed;
    set => this.m_FadeSpeed = value;
  }

  public Color FadeColor
  {
    get => this.m_FadeColor;
    set => this.m_FadeColor = value;
  }

  public bool AutoSetMode
  {
    get => this.m_AutoSetMode;
    set => this.m_AutoSetMode = value;
  }

  public bool DisableCollider
  {
    get => this.m_DisableCollider;
    set => this.m_DisableCollider = value;
  }

  public Vector3 TransformOffset
  {
    get => this.m_TransformOffset;
    set => this.m_TransformOffset = value;
  }

  protected override void Awake()
  {
    this.m_ColorID = Shader.PropertyToID(this.m_ColorPropertyName);
    base.Awake();
    this.m_Transform = this.transform;
    this.m_CameraController = GameObjectExtensions.GetCachedComponent<Opsive.UltimateCharacterController.Camera.CameraController>(this.gameObject);
    if (this.m_CharacterFade)
    {
      this.m_RegisteredMaterial = new HashSet<Material>();
      this.m_MaterialModeSet = new HashSet<Material>();
    }
    if (this.m_ObstructingObjectsFade)
    {
      this.m_RaycastsHit = new RaycastHit[this.m_MaxObstructingColliderCount];
      this.m_ObstructingMaterials = new Material[this.m_MaxObstructingMaterialCount];
      this.m_ObstructingColliders = new Collider[this.m_MaxObstructingMaterialCount];
      this.m_ObstructionHitSet = new HashSet<Material>();
      this.m_CanObstructionFade = new Dictionary<Material, bool>();
    }
    this.m_CharacterFadeCooldownElapsedTime = -this.m_CharacterFadeStateChangeCooldown;
    Opsive.Shared.Events.EventHandler.RegisterEvent<GameObject>((object) this.gameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
    this.enabled = false;
  }

  protected virtual void OnAttachCharacter(GameObject character)
  {
    this.enabled = (UnityEngine.Object) character != (UnityEngine.Object) null && !this.m_CameraController.ActiveViewType.FirstPersonPerspective;
    if (this.m_CharacterFade && (UnityEngine.Object) this.m_Character != (UnityEngine.Object) null && (UnityEngine.Object) this.m_Character != (UnityEngine.Object) character)
    {
      this.DisableFades();
      if (this.m_CharacterFadeMaterials != null)
      {
        if (this.m_CacheCharacterMaterials)
        {
          for (int index = 0; index < this.m_CharacterFadeMaterials.Length; ++index)
          {
            GenericObjectPool.Return<OriginalMaterialValue>(this.m_OriginalMaterialValuesMap[this.m_CharacterFadeMaterials[index]]);
            this.m_OriginalMaterialValuesMap.Remove(this.m_CharacterFadeMaterials[index]);
          }
        }
        this.m_CharacterFadeMaterials = (Material[]) null;
      }
      this.m_OriginalMaterialValuesMap.Clear();
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnCameraChangePerspectives", new Action<bool>(this.OnChangePerspectives));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_Character, "OnCharacterIndependentFade", new Action<bool, bool>(this.OnIndependentFade));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item>((object) this.m_Character, "OnInventoryAddItem", new Action<Item>(this.OnAddItem));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<GameObject, bool>((object) this.m_Character, "OnShootableWeaponShowProjectile", new Action<GameObject, bool>(this.OnShowProjectile));
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnRespawn", new Action(this.OnRespawn));
    }
    this.m_Character = character;
    if (!((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null))
      return;
    this.m_CharacterTransform = this.m_Character.transform;
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character);
    this.m_CharacterLayerManager = GameObjectExtensions.GetCachedComponent<CharacterLayerManager>(this.m_Character);
    if (this.m_CharacterFade)
    {
      this.m_RegisteredMaterial.Clear();
      int newSize = 0;
      Renderer[] componentsInChildren = this.m_Character.GetComponentsInChildren<Renderer>(true);
      for (int index = 0; index < componentsInChildren.Length; ++index)
      {
        if (!((UnityEngine.Object) GameObjectExtensions.GetCachedComponent<IgnoreFadeIdentifier>(componentsInChildren[index].gameObject) != (UnityEngine.Object) null))
        {
          foreach (Material material in componentsInChildren[index].materials)
          {
            if (material.HasProperty(this.m_ColorID))
              ++newSize;
          }
        }
      }
      if (newSize > 0)
      {
        if (this.m_CharacterFadeMaterials == null)
          this.m_CharacterFadeMaterials = new Material[newSize];
        else if (this.m_CharacterFadeMaterials.Length != newSize)
        {
          if (this.m_CacheCharacterMaterials)
          {
            for (int index = 0; index < this.m_CharacterFadeMaterials.Length; ++index)
            {
              GenericObjectPool.Return<OriginalMaterialValue>(this.m_OriginalMaterialValuesMap[this.m_CharacterFadeMaterials[index]]);
              this.m_OriginalMaterialValuesMap.Remove(this.m_CharacterFadeMaterials[index]);
            }
          }
          Array.Resize<Material>(ref this.m_CharacterFadeMaterials, newSize);
        }
        this.m_CharacterFadeMaterialsCount = 0;
        for (int index1 = 0; index1 < componentsInChildren.Length; ++index1)
        {
          if (!((UnityEngine.Object) GameObjectExtensions.GetCachedComponent<IgnoreFadeIdentifier>(componentsInChildren[index1].gameObject) != (UnityEngine.Object) null))
          {
            Material[] materials = componentsInChildren[index1].materials;
            for (int index2 = 0; index2 < materials.Length; ++index2)
            {
              if (!this.m_RegisteredMaterial.Contains(materials[index2]) && materials[index2].HasProperty(this.m_ColorID))
              {
                if (materials[index2].HasProperty(OriginalMaterialValue.ModeID))
                  this.m_MaterialModeSet.Add(materials[index2]);
                this.m_CharacterFadeMaterials[this.m_CharacterFadeMaterialsCount] = materials[index2];
                this.m_RegisteredMaterial.Add(materials[index2]);
                ++this.m_CharacterFadeMaterialsCount;
                if (this.m_CacheCharacterMaterials)
                {
                  OriginalMaterialValue originalMaterialValue = GenericObjectPool.Get<OriginalMaterialValue>();
                  originalMaterialValue.Initialize(materials[index2], this.m_ColorID, this.m_MaterialModeSet.Contains(materials[index2]));
                  this.m_OriginalMaterialValuesMap.Add(materials[index2], originalMaterialValue);
                }
              }
            }
          }
        }
      }
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnCameraChangePerspectives", new Action<bool>(this.OnChangePerspectives));
      Opsive.Shared.Events.EventHandler.RegisterEvent<Item>((object) this.m_Character, "OnInventoryAddItem", new Action<Item>(this.OnAddItem));
      Opsive.Shared.Events.EventHandler.RegisterEvent<GameObject, bool>((object) this.m_Character, "OnShootableWeaponShowProjectile", new Action<GameObject, bool>(this.OnShowProjectile));
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool>((object) this.m_Character, "OnCharacterIndependentFade", new Action<bool, bool>(this.OnIndependentFade));
      Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnRespawn", new Action(this.OnRespawn));
    }
    if (!this.m_ObstructingObjectsFade)
      return;
    this.FadeObstructingObjects(true);
  }

  private void Update()
  {
    this.FadeCharacter();
    this.FadeObstructingObjects(false);
  }

  private void FadeCharacter()
  {
    if (!this.m_CharacterFade || (double) Time.time < (double) this.m_CharacterFadeCooldownElapsedTime)
      return;
    this.m_FadeOffset = MathUtility.InverseTransformPoint(this.m_CharacterTransform.TransformPoint(this.m_TransformOffset), this.m_CharacterTransform.rotation, this.m_Transform.position);
    if (this.m_IndependentCharacterFadeCount != 0)
      return;
    if ((double) this.m_FadeOffset.magnitude <= (double) this.m_StartFadeDistance)
    {
      this.EnableCharacterFade(this.m_FadeOffset.magnitude);
    }
    else
    {
      if (!this.m_CharacterFaded)
        return;
      this.DisableCharacterFade();
    }
  }

  public void MultiCameraRender(bool start)
  {
    if (!this.enabled)
      return;
    if (start && (double) this.m_FadeOffset.magnitude <= (double) this.m_StartFadeDistance)
    {
      this.EnableCharacterFade(this.m_FadeOffset.magnitude);
    }
    else
    {
      if (start)
        return;
      this.DisableCharacterFade();
    }
  }

  private void EnableCharacterFade(float distance)
  {
    if (this.m_CharacterFadeMaterials != null)
    {
      float t = Mathf.Clamp01((float) (((double) distance - (double) this.m_EndFadeDistance) / ((double) this.m_StartFadeDistance - (double) this.m_EndFadeDistance)));
      for (int index = 0; index < this.m_CharacterFadeMaterialsCount; ++index)
      {
        if (!this.m_CharacterFaded)
          this.EnableFadeMaterial(this.m_CharacterFadeMaterials[index]);
        Color color = this.m_CharacterFadeMaterials[index].GetColor(this.m_ColorID) with
        {
          a = Mathf.Lerp(0.0f, 1f, t)
        };
        this.m_CharacterFadeMaterials[index].SetColor(this.m_ColorID, color);
      }
    }
    this.m_CharacterFaded = true;
  }

  private void EnableFadeMaterial(Material material)
  {
    if (!this.m_CacheCharacterMaterials && !this.m_OriginalMaterialValuesMap.ContainsKey(material))
    {
      OriginalMaterialValue originalMaterialValue = GenericObjectPool.Get<OriginalMaterialValue>();
      originalMaterialValue.Initialize(material, this.m_ColorID, this.m_MaterialModeSet.Contains(material));
      this.m_OriginalMaterialValuesMap.Add(material, originalMaterialValue);
    }
    if (this.m_MaterialModeSet.Contains(material))
    {
      material.SetFloat(OriginalMaterialValue.ModeID, 2f);
      material.SetInt(OriginalMaterialValue.SrcBlendID, 5);
      material.SetInt(OriginalMaterialValue.DstBlendID, 10);
    }
    material.EnableKeyword(OriginalMaterialValue.AlphaBlendString);
    material.renderQueue = 3000;
  }

  private void DisableCharacterFade()
  {
    if (this.m_CharacterFadeMaterials != null)
    {
      for (int index = 0; index < this.m_CharacterFadeMaterialsCount; ++index)
      {
        OriginalMaterialValue originalMaterialValue;
        if (this.m_OriginalMaterialValuesMap.TryGetValue(this.m_CharacterFadeMaterials[index], out originalMaterialValue))
        {
          this.RevertMaterial(this.m_CharacterFadeMaterials[index], originalMaterialValue);
          if (!this.m_CacheCharacterMaterials)
            this.m_OriginalMaterialValuesMap.Remove(this.m_CharacterFadeMaterials[index]);
        }
      }
    }
    this.m_CharacterFaded = false;
  }

  private void RevertMaterial(Material material, OriginalMaterialValue originalMaterialValue)
  {
    material.SetColor(this.m_ColorID, originalMaterialValue.Color);
    if (originalMaterialValue.ContainsMode)
    {
      material.SetFloat(OriginalMaterialValue.ModeID, originalMaterialValue.Mode);
      material.SetInt(OriginalMaterialValue.SrcBlendID, originalMaterialValue.SrcBlend);
      material.SetInt(OriginalMaterialValue.DstBlendID, originalMaterialValue.DstBlend);
    }
    if (!originalMaterialValue.AlphaBlend)
      material.DisableKeyword(OriginalMaterialValue.AlphaBlendString);
    material.renderQueue = originalMaterialValue.RenderQueue;
  }

  private void FadeObstructingObjects(bool immediateFade)
  {
    if (!this.m_ObstructingObjectsFade)
      return;
    for (int index = 0; index < this.m_ObstructingCollidersCount; ++index)
      this.m_ObstructingColliders[index].enabled = true;
    this.m_ObstructingCollidersCount = 0;
    Vector3 vector3_1 = this.m_CharacterTransform.TransformPoint(this.m_TransformOffset);
    Vector3 vector3_2 = this.m_Transform.position - vector3_1;
    Vector3 origin = vector3_1 - vector3_2.normalized * this.m_CollisionRadius;
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(false);
    double collisionRadius = (double) this.m_CollisionRadius;
    Vector3 normalized = vector3_2.normalized;
    RaycastHit[] raycastsHit = this.m_RaycastsHit;
    double magnitude = (double) vector3_2.magnitude;
    int characterWaterLayers = this.m_CharacterLayerManager.IgnoreInvisibleCharacterWaterLayers;
    int num = Physics.SphereCastNonAlloc(origin, (float) collisionRadius, normalized, raycastsHit, (float) magnitude, characterWaterLayers, QueryTriggerInteraction.Ignore);
    this.m_CharacterLocomotion.EnableColliderCollisionLayer(true);
    this.m_ObstructionHitSet.Clear();
    if (num > 0)
    {
      for (int index1 = 0; index1 < num; ++index1)
      {
        Renderer[] cachedComponents = GameObjectExtensions.GetCachedComponents<Renderer>(this.m_RaycastsHit[index1].transform.gameObject);
        bool flag1 = false;
        for (int index2 = 0; index2 < cachedComponents.Length; ++index2)
        {
          Material[] materials = cachedComponents[index2].materials;
          for (int index3 = 0; index3 < materials.Length; ++index3)
          {
            bool flag2;
            if (!this.m_CanObstructionFade.TryGetValue(materials[index3], out flag2))
            {
              flag2 = materials[index3].HasProperty(this.m_ColorID) && (this.m_AutoSetMode || materials[index3].renderQueue >= 3000);
              this.m_CanObstructionFade.Add(materials[index3], flag2);
            }
            if (flag2)
            {
              Material material = materials[index3];
              this.m_ObstructionHitSet.Add(material);
              if (this.m_DisableCollider && !flag1)
                flag1 = this.CanMaterialFade(material);
              if (!this.m_OriginalMaterialValuesMap.ContainsKey(material))
              {
                if (this.m_AutoSetMode && material.HasProperty(OriginalMaterialValue.ModeID))
                  this.m_MaterialModeSet.Add(material);
                OriginalMaterialValue originalMaterialValue = GenericObjectPool.Get<OriginalMaterialValue>();
                originalMaterialValue.Initialize(material, this.m_ColorID, this.m_MaterialModeSet.Contains(material));
                this.m_OriginalMaterialValuesMap.Add(material, originalMaterialValue);
                this.m_ObstructingMaterials[this.m_ObstructingMaterialsCount] = material;
                ++this.m_ObstructingMaterialsCount;
                this.EnableFadeMaterial(material);
              }
            }
          }
        }
        if (this.m_DisableCollider & flag1)
        {
          this.m_RaycastsHit[index1].collider.enabled = false;
          this.m_ObstructingColliders[this.m_ObstructingCollidersCount] = this.m_RaycastsHit[index1].collider;
          ++this.m_ObstructingCollidersCount;
        }
      }
    }
    for (int index = this.m_ObstructingMaterialsCount - 1; index >= 0; --index)
    {
      if (!this.FadeMaterial(this.m_ObstructingMaterials[index], this.m_ObstructionHitSet.Contains(this.m_ObstructingMaterials[index]), immediateFade))
        this.RemoveObstructingMaterial(index);
    }
  }

  public bool CanMaterialFade(Material material)
  {
    if (!this.m_DisableCollider || !material.HasProperty(OriginalMaterialValue.ModeID))
      return false;
    return this.m_AutoSetMode || material.GetInt(OriginalMaterialValue.ModeID) == 2;
  }

  protected virtual bool FadeMaterial(Material material, bool fade, bool immediateFade)
  {
    Color color1 = material.GetColor(this.m_ColorID);
    Color color2 = fade ? this.m_FadeColor : Color.white;
    if (immediateFade)
    {
      color1 = color2;
    }
    else
    {
      color1.r = Mathf.MoveTowards(color1.r, color2.r, this.m_FadeSpeed);
      color1.g = Mathf.MoveTowards(color1.g, color2.g, this.m_FadeSpeed);
      color1.b = Mathf.MoveTowards(color1.b, color2.b, this.m_FadeSpeed);
      color1.a = Mathf.MoveTowards(color1.a, color2.a, this.m_FadeSpeed);
    }
    material.SetColor(this.m_ColorID, color1);
    return (double) color1.a != 1.0;
  }

  private void RemoveObstructingMaterial(int index)
  {
    OriginalMaterialValue originalMaterialValues = this.m_OriginalMaterialValuesMap[this.m_ObstructingMaterials[index]];
    this.RevertMaterial(this.m_ObstructingMaterials[index], originalMaterialValues);
    GenericObjectPool.Return<OriginalMaterialValue>(originalMaterialValues);
    this.m_OriginalMaterialValuesMap.Remove(this.m_ObstructingMaterials[index]);
    for (int index1 = index; index1 < this.m_ObstructingMaterialsCount - 1; ++index1)
      this.m_ObstructingMaterials[index1] = this.m_ObstructingMaterials[index1 + 1];
    --this.m_ObstructingMaterialsCount;
  }

  private void DisableObstructingFade()
  {
    for (int index = this.m_ObstructingMaterialsCount - 1; index >= 0; --index)
      this.RemoveObstructingMaterial(index);
    for (int index = 0; index < this.m_ObstructingCollidersCount; ++index)
    {
      if ((UnityEngine.Object) this.m_ObstructingColliders[index] != (UnityEngine.Object) null)
        this.m_ObstructingColliders[index].enabled = true;
    }
    this.m_ObstructingCollidersCount = 0;
  }

  private void OnChangePerspectives(bool firstPersonPerspective)
  {
    if (firstPersonPerspective)
      SchedulerBase.Schedule(Time.fixedDeltaTime, new Action(this.DisableFades));
    this.enabled = !firstPersonPerspective;
  }

  private void DisableFades()
  {
    this.DisableCharacterFade();
    this.DisableObstructingFade();
  }

  private void OnAddItem(Item item)
  {
    if (!this.m_CharacterFade)
      return;
    ThirdPersonPerspectiveItem component = item.GetComponent<ThirdPersonPerspectiveItem>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null || (UnityEngine.Object) component.Object == (UnityEngine.Object) null)
      return;
    this.InitializeCharacterFadeRenderers(component.Object.GetComponentsInChildren<Renderer>(true));
  }

  private void OnIndependentFade(bool enable, bool revertFade)
  {
    this.m_IndependentCharacterFadeCount += enable ? 1 : -1;
    if (!(enable & revertFade))
      return;
    this.DisableCharacterFade();
  }

  private void InitializeCharacterFadeRenderers(Renderer[] renderers)
  {
    int num = 0;
    for (int index1 = 0; index1 < renderers.Length; ++index1)
    {
      if (!((UnityEngine.Object) GameObjectExtensions.GetCachedComponent<IgnoreFadeIdentifier>(renderers[index1].gameObject) != (UnityEngine.Object) null))
      {
        Material[] materials = renderers[index1].materials;
        for (int index2 = 0; index2 < materials.Length; ++index2)
        {
          if (!this.m_RegisteredMaterial.Contains(materials[index2]) && materials[index2].HasProperty(this.m_ColorID))
            ++num;
        }
      }
    }
    if (num <= 0)
      return;
    int newSize = this.m_CharacterFadeMaterialsCount + num;
    if (newSize >= this.m_CharacterFadeMaterials.Length)
      Array.Resize<Material>(ref this.m_CharacterFadeMaterials, newSize);
    for (int index3 = 0; index3 < renderers.Length; ++index3)
    {
      if (!((UnityEngine.Object) GameObjectExtensions.GetCachedComponent<IgnoreFadeIdentifier>(renderers[index3].gameObject) != (UnityEngine.Object) null))
      {
        Material[] materials = renderers[index3].materials;
        for (int index4 = 0; index4 < materials.Length; ++index4)
        {
          if (!this.m_RegisteredMaterial.Contains(materials[index4]) && materials[index4].HasProperty(this.m_ColorID))
          {
            if (materials[index4].HasProperty(OriginalMaterialValue.ModeID))
              this.m_MaterialModeSet.Add(materials[index4]);
            this.m_CharacterFadeMaterials[this.m_CharacterFadeMaterialsCount] = materials[index4];
            this.m_RegisteredMaterial.Add(materials[index4]);
            ++this.m_CharacterFadeMaterialsCount;
            if (this.m_CacheCharacterMaterials && !this.m_OriginalMaterialValuesMap.ContainsKey(materials[index4]))
            {
              OriginalMaterialValue originalMaterialValue = GenericObjectPool.Get<OriginalMaterialValue>();
              originalMaterialValue.Initialize(materials[index4], this.m_ColorID, this.m_MaterialModeSet.Contains(materials[index4]));
              this.m_OriginalMaterialValuesMap.Add(materials[index4], originalMaterialValue);
            }
          }
        }
      }
    }
  }

  private void OnShowProjectile(GameObject projectile, bool show)
  {
    Renderer[] cachedComponents = GameObjectExtensions.GetCachedComponents<Renderer>(projectile);
    if (cachedComponents == null || cachedComponents.Length == 0)
      return;
    if (show)
    {
      this.InitializeCharacterFadeRenderers(cachedComponents);
    }
    else
    {
      for (int index1 = cachedComponents.Length - 1; index1 > -1; --index1)
      {
        Material[] materials = cachedComponents[index1].materials;
        for (int index2 = materials.Length - 1; index2 > -1; --index2)
        {
          if (this.m_RegisteredMaterial.Contains(materials[index2]))
          {
            int num = -1;
            for (int index3 = this.m_CharacterFadeMaterialsCount - 1; index3 > -1; --index3)
            {
              if ((UnityEngine.Object) this.m_CharacterFadeMaterials[index3] == (UnityEngine.Object) materials[index2])
              {
                num = index3;
                break;
              }
            }
            for (int index4 = num; index4 < this.m_CharacterFadeMaterialsCount - 1; ++index4)
              this.m_CharacterFadeMaterials[index4] = this.m_CharacterFadeMaterials[index4 + 1];
            --this.m_CharacterFadeMaterialsCount;
            this.m_CharacterFadeMaterials[this.m_CharacterFadeMaterialsCount] = (Material) null;
            this.m_RegisteredMaterial.Remove(materials[index2]);
            OriginalMaterialValue originalMaterialValue;
            if (this.m_OriginalMaterialValuesMap.TryGetValue(materials[index2], out originalMaterialValue))
            {
              this.RevertMaterial(materials[index2], originalMaterialValue);
              if (!this.m_CacheCharacterMaterials)
                this.m_OriginalMaterialValuesMap.Remove(materials[index2]);
            }
          }
        }
      }
    }
  }

  private void OnRespawn() => this.DisableFades();

  public override void StateChange()
  {
    if (this.m_CharacterFade && this.m_RegisteredMaterial == null)
    {
      this.m_RegisteredMaterial = new HashSet<Material>();
      this.m_MaterialModeSet = new HashSet<Material>();
    }
    else if (!this.m_CharacterFade)
      this.DisableCharacterFade();
    if ((double) this.m_CharacterFadeStateChangeCooldown > 0.0)
      this.m_CharacterFadeCooldownElapsedTime = Time.time + this.m_CharacterFadeStateChangeCooldown;
    if (this.m_ObstructingObjectsFade && this.m_ObstructingMaterials == null)
    {
      this.m_RaycastsHit = new RaycastHit[this.m_MaxObstructingColliderCount];
      this.m_ObstructingMaterials = new Material[this.m_MaxObstructingMaterialCount];
      this.m_ObstructingColliders = new Collider[this.m_MaxObstructingMaterialCount];
      this.m_ObstructionHitSet = new HashSet<Material>();
      this.m_CanObstructionFade = new Dictionary<Material, bool>();
    }
    else
    {
      if (this.m_ObstructingObjectsFade)
        return;
      this.DisableObstructingFade();
    }
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GameObject>((object) this.gameObject, "OnCameraAttachCharacter", new Action<GameObject>(this.OnAttachCharacter));
  }
}
