// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.UI.CrosshairsMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Inventory;
using Opsive.UltimateCharacterController.Items;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



#nullable disable
namespace Opsive.UltimateCharacterController.UI;

public class CrosshairsMonitor : CharacterMonitor
{
  [Tooltip("The radius of the crosshair's collision sphere to detect if it is targetting an enemy.")]
  [SerializeField]
  protected float m_CollisionRadius = 0.05f;
  [Tooltip("The maximum number of colliders that the crosshairs can detect.")]
  [SerializeField]
  protected int m_MaxCollisionCount = 40;
  [Tooltip("Specifies if the crosshairscan detect triggers.")]
  [SerializeField]
  protected QueryTriggerInteraction m_TriggerInteraction = QueryTriggerInteraction.Ignore;
  [Tooltip("The crosshairs used when the item doesn't specify a crosshairs.")]
  [SerializeField]
  protected Sprite m_DefaultSprite;
  [Tooltip("The default color of the crosshairs.")]
  [SerializeField]
  protected Color m_DefaultColor = Color.white;
  [Tooltip("The color of the crosshairs when a target is in sight.")]
  [SerializeField]
  protected Color m_TargetColor = Color.red;
  [Tooltip("A reference to the image used for the center crosshairs.")]
  [SerializeField]
  protected Image m_DefaultCrosshairsImage;
  [SerializeField]
  protected Image m_CenterCrosshairsImage;
  [SerializeField]
  protected Image m_HitCrosshairsImage;
  [SerializeField]
  protected Image m_SkillCrosshairsImage;
  [Tooltip("A reference to the image used for the left crosshairs.")]
  [SerializeField]
  protected Image m_LeftCrosshairsImage;
  [Tooltip("A reference to the image used for the top crosshairs.")]
  [SerializeField]
  protected Image m_TopCrosshairsImage;
  [Tooltip("A reference to the image used for the right crosshairs.")]
  [SerializeField]
  protected Image m_RightCrosshairsImage;
  [Tooltip("A reference to the image used for the bottom crosshairs.")]
  [SerializeField]
  protected Image m_BottomCrosshairsImage;
  [Tooltip("Should the crosshairs be disabled when the character dies?")]
  [SerializeField]
  protected bool m_DisableOnDeath = true;
  private GameObject m_GameObject;
  private UnityEngine.Camera m_Camera;
  private Opsive.UltimateCharacterController.Camera.CameraController m_CameraController;
  private Transform m_CharacterTransform;
  private CharacterLayerManager m_CharacterLayerManager;
  private UltimateCharacterLocomotion m_CharacterLocomotion;
  private RectTransform m_CenterRectTransform;
  private RectTransform m_LeftRectTransform;
  private RectTransform m_TopRectTransform;
  private RectTransform m_RightRectTransform;
  private RectTransform m_BottomRectTransform;
  private RaycastHit[] m_RaycastHits;
  private UnityEngineUtility.RaycastHitComparer m_RaycastHitComparer = new UnityEngineUtility.RaycastHitComparer();
  private Item m_EquippedItem;
  private float m_CurrentCrosshairsSpread;
  private float m_TargetCrosshairsSpread;
  private float m_CrosshairsSpreadVelocity;
  private bool m_Aiming;
  private bool m_EnableImage;
  private int m_EquippedItemCount;
  private Tween mHitTween;
  private RectTransform mHitCrosshairRect;
  private RectTransform mSkillCrosshairRect;

  public float CollisionRadius
  {
    get => this.m_CollisionRadius;
    set => this.m_CollisionRadius = value;
  }

  public QueryTriggerInteraction TriggerInteraction
  {
    get => this.m_TriggerInteraction;
    set => this.m_TriggerInteraction = value;
  }

  public Color DefaultColor
  {
    get => this.m_DefaultColor;
    set => this.m_DefaultColor = value;
  }

  public Color TargetColor
  {
    get => this.m_TargetColor;
    set => this.m_TargetColor = value;
  }

  public bool DisableOnDeath
  {
    get => this.m_DisableOnDeath;
    set => this.m_DisableOnDeath = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_GameObject = this.gameObject;
    if ((UnityEngine.Object) this.m_CenterCrosshairsImage == (UnityEngine.Object) null)
      this.m_CenterCrosshairsImage = this.GetComponent<Image>();
    this.m_CenterCrosshairsImage.sprite = this.m_DefaultSprite;
    this.m_CenterRectTransform = this.m_CenterCrosshairsImage.GetComponent<RectTransform>();
    if (this.m_CenterCrosshairsImage.enabled = (UnityEngine.Object) this.m_DefaultSprite != (UnityEngine.Object) null)
      UnityEngineUtility.SizeSprite(this.m_CenterCrosshairsImage.sprite, this.m_CenterRectTransform);
    if ((UnityEngine.Object) this.m_LeftCrosshairsImage != (UnityEngine.Object) null)
      this.m_LeftRectTransform = this.m_LeftCrosshairsImage.GetComponent<RectTransform>();
    if ((UnityEngine.Object) this.m_TopCrosshairsImage != (UnityEngine.Object) null)
      this.m_TopRectTransform = this.m_TopCrosshairsImage.GetComponent<RectTransform>();
    if ((UnityEngine.Object) this.m_RightCrosshairsImage != (UnityEngine.Object) null)
      this.m_RightRectTransform = this.m_RightCrosshairsImage.GetComponent<RectTransform>();
    if ((UnityEngine.Object) this.m_BottomCrosshairsImage != (UnityEngine.Object) null)
      this.m_BottomRectTransform = this.m_BottomCrosshairsImage.GetComponent<RectTransform>();
    this.m_RaycastHits = new RaycastHit[this.m_MaxCollisionCount];
    this.mHitCrosshairRect = this.m_HitCrosshairsImage.gameObject.GetComponent<RectTransform>();
    this.mSkillCrosshairRect = this.m_SkillCrosshairsImage.gameObject.GetComponent<RectTransform>();
    this.ResetMonitor();
  }

  protected override void OnAttachCharacter(GameObject character)
  {
    if ((UnityEngine.Object) this.m_Character != (UnityEngine.Object) null)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_Character, "OnAbilityWillEquipItem", new Action<Item, int>(this.OnEquipItem));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, bool>((object) this.m_Character, "OnItemUpdateDominantItem", new Action<Item, bool>(this.OnUpdateDominantItem));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_Character, "OnAbilityUnequipItemComplete", new Action<Item, int>(this.OnUnequipItem));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Item, int>((object) this.m_Character, "OnInventoryRemoveItem", new Action<Item, int>(this.OnUnequipItem));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_Character, "OnAddCrosshairsSpread", new Action<bool, bool>(this.CustomSwitchCrossHair));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.m_Character, "OnPressSkill", new Action<bool>(this.PressSkillCrossHair));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<bool, bool, float>((object) this.m_Character, "OnAimLockTarget", new Action<bool, bool, float>(this.OnAimTarget));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.m_Character, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_Character, "OnRespawn", new Action(this.OnRespawn));
      this.ResetMonitor();
    }
    base.OnAttachCharacter(character);
    if ((UnityEngine.Object) this.m_Character == (UnityEngine.Object) null)
      return;
    this.m_Camera = UnityEngineUtility.FindCamera(this.m_Character);
    this.m_CameraController = GameObjectExtensions.GetCachedComponent<Opsive.UltimateCharacterController.Camera.CameraController>(this.m_Camera.gameObject);
    this.m_CameraController.SetCrossHairs(this.m_DefaultCrosshairsImage.transform);
    this.m_CharacterTransform = this.m_Character.transform;
    this.m_CharacterLayerManager = GameObjectExtensions.GetCachedComponent<CharacterLayerManager>(this.m_Character);
    this.m_CharacterLocomotion = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotion>(this.m_Character);
    this.m_EnableImage = false;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_Character, "OnAbilityWillEquipItem", new Action<Item, int>(this.OnEquipItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, bool>((object) this.m_Character, "OnItemUpdateDominantItem", new Action<Item, bool>(this.OnUpdateDominantItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_Character, "OnAbilityUnequipItemComplete", new Action<Item, int>(this.OnUnequipItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Item, int>((object) this.m_Character, "OnInventoryRemoveItem", new Action<Item, int>(this.OnUnequipItem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool>((object) this.m_Character, "OnAddCrosshairsSpread", new Action<bool, bool>(this.CustomSwitchCrossHair));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.m_Character, "OnPressSkill", new Action<bool>(this.PressSkillCrossHair));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool, float>((object) this.m_Character, "OnAimLockTarget", new Action<bool, bool, float>(this.OnAimTarget));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool, bool>((object) this.m_Character, "OnAimAbilityStart", new Action<bool, bool>(this.OnAim));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.m_Character, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_Character, "OnRespawn", new Action(this.OnRespawn));
    InventoryBase cachedComponent = GameObjectExtensions.GetCachedComponent<InventoryBase>(this.m_Character);
    if (!((UnityEngine.Object) cachedComponent != (UnityEngine.Object) null))
      return;
    for (int slotID = 0; slotID < cachedComponent.SlotCount; ++slotID)
    {
      Item activeItem = cachedComponent.GetActiveItem(slotID);
      if ((UnityEngine.Object) activeItem != (UnityEngine.Object) null)
        this.OnEquipItem(activeItem, slotID);
    }
  }

  private void Update()
  {
    Color color = this.m_DefaultColor;
    Ray ray = this.m_Camera.ScreenPointToRay(this.m_CenterRectTransform.position);
    if (!this.m_CharacterLocomotion.FirstPersonPerspective)
    {
      Vector3 vector3 = this.m_CharacterTransform.InverseTransformPoint(ray.origin) with
      {
        y = 0.0f
      };
      ray.origin = ray.GetPoint(vector3.magnitude);
    }
    int arrayCount = UnityEngine.Physics.SphereCastNonAlloc(ray, this.m_CollisionRadius, this.m_RaycastHits, this.m_CameraController.LookDirectionDistance, this.m_CharacterLayerManager.IgnoreInvisibleLayers, this.m_TriggerInteraction);
    if (arrayCount > 0)
    {
      for (int k = 0; k < arrayCount; ++k)
      {
        Transform transform = QuickSelect.SmallestK<RaycastHit>(this.m_RaycastHits, arrayCount, k, (IComparer<RaycastHit>) this.m_RaycastHitComparer).transform;
        if (!transform.IsChildOf(this.m_CharacterTransform))
        {
          if (MathUtility.InLayerMask(transform.gameObject.layer, (int) this.m_CharacterLayerManager.EnemyLayers))
          {
            color = this.m_TargetColor;
            break;
          }
          break;
        }
      }
    }
    if ((UnityEngine.Object) this.m_EquippedItem != (UnityEngine.Object) null)
      this.m_CurrentCrosshairsSpread = Mathf.SmoothDamp(this.m_CurrentCrosshairsSpread, this.m_TargetCrosshairsSpread, ref this.m_CrosshairsSpreadVelocity, this.m_EquippedItem.QuadrantSpreadDamping);
    this.m_CenterCrosshairsImage.color = color;
    if ((UnityEngine.Object) this.m_LeftCrosshairsImage != (UnityEngine.Object) null && this.m_LeftCrosshairsImage.enabled)
    {
      this.m_LeftCrosshairsImage.color = color;
      this.PositionSprite(this.m_LeftRectTransform, -this.m_EquippedItem.QuadrantOffset - this.m_CurrentCrosshairsSpread, 0.0f);
    }
    if ((UnityEngine.Object) this.m_TopCrosshairsImage != (UnityEngine.Object) null && this.m_TopCrosshairsImage.enabled)
    {
      this.m_TopCrosshairsImage.color = color;
      this.PositionSprite(this.m_TopRectTransform, 0.0f, this.m_EquippedItem.QuadrantOffset + this.m_CurrentCrosshairsSpread);
    }
    if ((UnityEngine.Object) this.m_RightCrosshairsImage != (UnityEngine.Object) null && this.m_RightCrosshairsImage.enabled)
    {
      this.m_RightCrosshairsImage.color = color;
      this.PositionSprite(this.m_RightRectTransform, this.m_EquippedItem.QuadrantOffset + this.m_CurrentCrosshairsSpread, 0.0f);
    }
    if ((UnityEngine.Object) this.m_BottomCrosshairsImage != (UnityEngine.Object) null && this.m_BottomCrosshairsImage.enabled)
    {
      this.m_BottomCrosshairsImage.color = color;
      this.PositionSprite(this.m_BottomRectTransform, 0.0f, -this.m_EquippedItem.QuadrantOffset - this.m_CurrentCrosshairsSpread);
    }
    bool enable = !this.m_Aiming || (UnityEngine.Object) this.m_EquippedItem != (UnityEngine.Object) null && this.m_EquippedItem.ShowCrosshairsOnAim;
    if (enable == this.m_EnableImage)
      return;
    this.m_EnableImage = enable;
    this.EnableCrosshairsImage(enable);
  }

  private void OnEquipItem(Item item, int slotID)
  {
    if (!item.DominantItem)
      return;
    this.m_CurrentCrosshairsSpread = this.m_TargetCrosshairsSpread = 0.0f;
    this.m_EquippedItem = item;
    this.m_CenterCrosshairsImage.sprite = (UnityEngine.Object) this.m_EquippedItem.CenterCrosshairs != (UnityEngine.Object) null ? this.m_EquippedItem.CenterCrosshairs : this.m_DefaultSprite;
    if ((UnityEngine.Object) this.m_CenterCrosshairsImage.sprite != (UnityEngine.Object) null)
    {
      this.m_CenterCrosshairsImage.enabled = !this.m_Aiming || this.m_EquippedItem.ShowCrosshairsOnAim;
      UnityEngineUtility.SizeSprite(this.m_CenterCrosshairsImage.sprite, this.m_CenterRectTransform);
    }
    else
      this.m_CenterCrosshairsImage.enabled = false;
    if ((UnityEngine.Object) this.m_LeftCrosshairsImage != (UnityEngine.Object) null)
    {
      this.m_LeftCrosshairsImage.sprite = this.m_EquippedItem.LeftCrosshairs;
      if ((UnityEngine.Object) this.m_LeftCrosshairsImage.sprite != (UnityEngine.Object) null)
      {
        this.m_LeftCrosshairsImage.enabled = !this.m_Aiming || this.m_EquippedItem.ShowCrosshairsOnAim;
        this.PositionSprite(this.m_LeftRectTransform, -this.m_EquippedItem.QuadrantOffset, 0.0f);
        UnityEngineUtility.SizeSprite(this.m_LeftCrosshairsImage.sprite, this.m_LeftRectTransform);
      }
      else
        this.m_LeftCrosshairsImage.enabled = false;
    }
    if ((UnityEngine.Object) this.m_TopCrosshairsImage != (UnityEngine.Object) null)
    {
      this.m_TopCrosshairsImage.sprite = this.m_EquippedItem.TopCrosshairs;
      if ((UnityEngine.Object) this.m_TopCrosshairsImage.sprite != (UnityEngine.Object) null)
      {
        this.m_TopCrosshairsImage.enabled = !this.m_Aiming || this.m_EquippedItem.ShowCrosshairsOnAim;
        this.PositionSprite(this.m_TopRectTransform, 0.0f, this.m_EquippedItem.QuadrantOffset);
        UnityEngineUtility.SizeSprite(this.m_TopCrosshairsImage.sprite, this.m_TopRectTransform);
      }
      else
        this.m_TopCrosshairsImage.enabled = false;
    }
    if ((UnityEngine.Object) this.m_RightCrosshairsImage != (UnityEngine.Object) null)
    {
      this.m_RightCrosshairsImage.sprite = this.m_EquippedItem.RightCrosshairs;
      if ((UnityEngine.Object) this.m_RightCrosshairsImage.sprite != (UnityEngine.Object) null)
      {
        this.m_RightCrosshairsImage.enabled = !this.m_Aiming || this.m_EquippedItem.ShowCrosshairsOnAim;
        this.PositionSprite(this.m_RightRectTransform, this.m_EquippedItem.QuadrantOffset, 0.0f);
        UnityEngineUtility.SizeSprite(this.m_RightCrosshairsImage.sprite, this.m_RightRectTransform);
      }
      else
        this.m_RightCrosshairsImage.enabled = false;
    }
    if ((UnityEngine.Object) this.m_BottomCrosshairsImage != (UnityEngine.Object) null)
    {
      this.m_BottomCrosshairsImage.sprite = this.m_EquippedItem.BottomCrosshairs;
      if ((UnityEngine.Object) this.m_BottomCrosshairsImage.sprite != (UnityEngine.Object) null)
      {
        this.m_BottomCrosshairsImage.enabled = !this.m_Aiming || this.m_EquippedItem.ShowCrosshairsOnAim;
        this.PositionSprite(this.m_BottomRectTransform, 0.0f, -this.m_EquippedItem.QuadrantOffset);
        UnityEngineUtility.SizeSprite(this.m_BottomCrosshairsImage.sprite, this.m_BottomRectTransform);
      }
      else
        this.m_BottomCrosshairsImage.enabled = false;
    }
    ++this.m_EquippedItemCount;
  }

  private void OnUpdateDominantItem(Item item, bool dominantItem)
  {
    if (item.DominantItem && item.IsActive())
    {
      this.OnEquipItem(item, -1);
    }
    else
    {
      if (!((UnityEngine.Object) this.m_EquippedItem == (UnityEngine.Object) item))
        return;
      --this.m_EquippedItemCount;
      if (this.m_EquippedItemCount != 0)
        return;
      this.ResetMonitor();
    }
  }

  private void OnUnequipItem(Item item, int slotID)
  {
    if ((UnityEngine.Object) item != (UnityEngine.Object) this.m_EquippedItem)
      return;
    --this.m_EquippedItemCount;
    if (this.m_EquippedItemCount != 0)
      return;
    this.ResetMonitor();
  }

  private void ResetMonitor()
  {
    this.m_EquippedItem = (Item) null;
    this.m_EquippedItemCount = 0;
    this.m_CenterCrosshairsImage.sprite = this.m_DefaultSprite;
    this.m_CenterCrosshairsImage.enabled = (UnityEngine.Object) this.m_DefaultSprite != (UnityEngine.Object) null;
    if ((UnityEngine.Object) this.m_LeftCrosshairsImage != (UnityEngine.Object) null)
    {
      this.m_LeftCrosshairsImage.sprite = (Sprite) null;
      this.m_LeftCrosshairsImage.enabled = false;
    }
    if ((UnityEngine.Object) this.m_TopCrosshairsImage != (UnityEngine.Object) null)
    {
      this.m_TopCrosshairsImage.sprite = (Sprite) null;
      this.m_TopCrosshairsImage.enabled = false;
    }
    if ((UnityEngine.Object) this.m_RightCrosshairsImage != (UnityEngine.Object) null)
    {
      this.m_RightCrosshairsImage.sprite = (Sprite) null;
      this.m_RightCrosshairsImage.enabled = false;
    }
    if (!((UnityEngine.Object) this.m_BottomCrosshairsImage != (UnityEngine.Object) null))
      return;
    this.m_BottomCrosshairsImage.sprite = (Sprite) null;
    this.m_BottomCrosshairsImage.enabled = false;
  }

  private void PositionSprite(RectTransform spriteRectTransform, float xPosition, float yPosition)
  {
    Vector3 localPosition = spriteRectTransform.localPosition with
    {
      x = xPosition,
      y = yPosition
    };
    spriteRectTransform.localPosition = localPosition;
  }

  private void CustomSwitchCrossHair(bool start, bool fromRecoil)
  {
    if (this.mHitTween != null)
      TweenExtensions.Kill(this.mHitTween);
    this.mHitTween = (Tween) null;
    if (this.m_Aiming)
      return;
    this.mHitCrosshairRect.localScale = Vector3.one;
    this.m_HitCrosshairsImage.enabled = true;
    this.m_CenterCrosshairsImage.enabled = false;
    this.m_SkillCrosshairsImage.enabled = false;
    this.mHitTween = (Tween) TweenSettingsExtensions.OnComplete<Tweener>(ShortcutExtensions.DOShakeScale((Transform) this.mHitCrosshairRect, 1.4f, 0.1f), (TweenCallback) (() =>
    {
      this.m_HitCrosshairsImage.enabled = false;
      this.m_CenterCrosshairsImage.enabled = true;
    }));
  }

  private void PressSkillCrossHair(bool aim)
  {
    if (this.mHitTween != null)
      TweenExtensions.Kill(this.mHitTween);
    this.mHitTween = (Tween) null;
    this.m_Aiming = aim;
    if (!this.m_Aiming)
    {
      this.m_CenterCrosshairsImage.enabled = true;
      this.m_SkillCrosshairsImage.enabled = false;
      this.m_HitCrosshairsImage.enabled = false;
    }
    else
    {
      this.mSkillCrosshairRect.localScale = Vector3.one;
      this.m_SkillCrosshairsImage.enabled = true;
      this.m_CenterCrosshairsImage.enabled = false;
      this.m_HitCrosshairsImage.enabled = false;
    }
  }

  private void OnAddCrosshairsSpread(bool start, bool fromRecoil)
  {
    if ((UnityEngine.Object) this.m_EquippedItem == (UnityEngine.Object) null)
      return;
    if (start)
    {
      this.m_CurrentCrosshairsSpread = fromRecoil ? this.m_EquippedItem.MaxQuadrantSpread : 0.0f;
      this.m_TargetCrosshairsSpread = fromRecoil ? 0.0f : this.m_EquippedItem.MaxQuadrantSpread;
    }
    else
      this.m_TargetCrosshairsSpread = 0.0f;
  }

  private void OnAim(bool aim, bool inputStart)
  {
    if (!inputStart)
      return;
    this.m_Aiming = aim;
  }

  private void OnAimTarget(bool aim, bool inputStart, float radius)
  {
    if (!inputStart)
      return;
    this.m_Aiming = aim;
    this.m_CollisionRadius = radius;
  }

  private void EnableCrosshairsImage(bool enable)
  {
    this.m_CenterCrosshairsImage.enabled = enable && (UnityEngine.Object) this.m_CenterCrosshairsImage.sprite != (UnityEngine.Object) null;
    if ((UnityEngine.Object) this.m_LeftCrosshairsImage != (UnityEngine.Object) null)
      this.m_LeftCrosshairsImage.enabled = enable && (UnityEngine.Object) this.m_LeftCrosshairsImage.sprite != (UnityEngine.Object) null;
    if ((UnityEngine.Object) this.m_TopCrosshairsImage != (UnityEngine.Object) null)
      this.m_TopCrosshairsImage.enabled = enable && (UnityEngine.Object) this.m_TopCrosshairsImage.sprite != (UnityEngine.Object) null;
    if ((UnityEngine.Object) this.m_RightCrosshairsImage != (UnityEngine.Object) null)
      this.m_RightCrosshairsImage.enabled = enable && (UnityEngine.Object) this.m_RightCrosshairsImage.sprite != (UnityEngine.Object) null;
    if (!((UnityEngine.Object) this.m_BottomCrosshairsImage != (UnityEngine.Object) null))
      return;
    this.m_BottomCrosshairsImage.enabled = enable && (UnityEngine.Object) this.m_BottomCrosshairsImage.sprite != (UnityEngine.Object) null;
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    if (!this.m_DisableOnDeath)
      return;
    this.m_GameObject.SetActive(false);
  }

  private void OnRespawn()
  {
    if (this.m_DisableOnDeath && base.CanShowUI())
      this.m_GameObject.SetActive(true);
    this.Update();
  }

  protected override bool CanShowUI()
  {
    if (!base.CanShowUI())
      return false;
    return !this.m_DisableOnDeath || this.m_CharacterLocomotion.Alive;
  }
}
