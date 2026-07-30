// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.CharacterLayerManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Game;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class CharacterLayerManager : MonoBehaviour
{
  [Tooltip("Layer Mask that specifies the layer that the enemies use.")]
  [SerializeField]
  protected LayerMask m_EnemyLayers = (LayerMask) (1 << LayerManager.Enemy);
  [Tooltip("Layer Mask that specifies any layers that are invisible to the character (such as water or invisible planes placed on top of stairs). ")]
  [SerializeField]
  protected LayerMask m_InvisibleLayers = (LayerMask) (1 << LayerManager.TransparentFX | 1 << LayerManager.IgnoreRaycast | 1 << LayerManager.UI | 1 << LayerManager.VisualEffect | 1 << LayerManager.Overlay | 1 << LayerManager.SubCharacter);
  [Tooltip("Layer mask that specifies any layers that represent a solid object (such as the ground or a moving platform).")]
  [SerializeField]
  protected LayerMask m_SolidObjectLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.Water | 1 << LayerManager.UI | 1 << LayerManager.VisualEffect | 1 << LayerManager.Overlay | 1 << LayerManager.SubCharacter);
  private LayerMask m_CharacterLayer = (LayerMask) (1 << LayerManager.Character);

  public LayerMask EnemyLayers => this.m_EnemyLayers;

  public LayerMask InvisibleLayers => this.m_InvisibleLayers;

  public LayerMask SolidObjectLayers => this.m_SolidObjectLayers;

  public int IgnoreInvisibleLayers => ~(int) this.m_InvisibleLayers;

  public int IgnoreInvisibleCharacterLayers
  {
    get => ~((int) this.m_InvisibleLayers | (int) this.m_CharacterLayer);
  }

  public int IgnoreInvisibleCharacterWaterLayers
  {
    get => ~((int) this.m_InvisibleLayers | (int) this.m_CharacterLayer | 1 << LayerManager.Water);
  }

  public LayerMask CharacterLayer => this.m_CharacterLayer;

  public void AddSolidObjectLayers(LayerMask layerMask)
  {
    this.m_SolidObjectLayers = (LayerMask) ((int) this.m_SolidObjectLayers | (int) layerMask);
  }

  public void RemoveSolidObjectLayers(LayerMask layerMask)
  {
    this.m_SolidObjectLayers = (LayerMask) ((int) this.m_SolidObjectLayers & ~(int) layerMask);
  }

  public void AddInvisibleLayers(LayerMask layerMask)
  {
    this.m_InvisibleLayers = (LayerMask) ((int) this.m_InvisibleLayers | (int) layerMask);
  }

  public void RemoveInvisibleLayers(LayerMask layerMask)
  {
    this.m_InvisibleLayers = (LayerMask) ((int) this.m_InvisibleLayers & ~(int) layerMask);
  }

  public void Awake()
  {
    this.m_CharacterLayer = (LayerMask) (1 << this.gameObject.layer);
    LayerManager.Initialize();
    this.m_InvisibleLayers = (LayerMask) (1 << LayerManager.TransparentFX | 1 << LayerManager.IgnoreRaycast | 1 << LayerManager.UI | 1 << LayerManager.VisualEffect | 1 << LayerManager.Overlay | 1 << LayerManager.InteractiveObject | 1 << LayerManager.SubCharacter | 1 << LayerManager.CameraIgnore);
    this.m_SolidObjectLayers = (LayerMask) ((int) this.m_SolidObjectLayers & ~(1 << LayerManager.CameraIgnore | 1 << LayerManager.FollowArea | 1 << LayerManager.Enemy | 1 << LayerManager.DropLayer));
  }
}
