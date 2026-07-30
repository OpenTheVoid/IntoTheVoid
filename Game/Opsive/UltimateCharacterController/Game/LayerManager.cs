// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Game.LayerManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Opsive.UltimateCharacterController.Game;

public class LayerManager : MonoBehaviour
{
  private static LayerManager s_Instance;
  private static bool s_Initialized;
  private const int DefaultLayer = 0;
  private const int TransparentFXLayer = 1;
  private const int IgnoreRaycastLayer = 2;
  private const int TeamViewLayer = 3;
  private const int WaterLayer = 4;
  private const int UILayer = 5;
  private const int D3UILayer = 11;
  private const int WorldMapLayer = 6;
  private const int DialogueLayer = 7;
  private const int UIObject3DLayer = 8;
  private const int MiniMap_DoorLayer = 9;
  private const int FollowAreaLayer = 10;
  private const int CamEffectLayer = 14;
  private const int LightVisualEffectLayer = 15;
  private const int CameraOnlyLayer = 16 /*0x10*/;
  private const int cameraIgnore = 17;
  private const int AirWallLayer = 18;
  private const int ignore = 19;
  private const int NeutralLayer = 20;
  private const int Interaction = 21;
  private const int NeutralHostilityLayer = 22;
  private const int WallLayer = 23;
  private const int SelfBulletLayer = 24;
  private const int Droppingadsorb = 25;
  private const int EnemyLayer = 26;
  private const int MovingPlatformLayer = 27;
  private const int VisualEffectLayer = 28;
  private const int OverlayLayer = 29;
  private const int SubCharacterLayer = 30;
  private const int CharacterLayer = 31 /*0x1F*/;
  private static Dictionary<Collider, List<Collider>> s_IgnoreCollisionMap;

  public static int Default => 0;

  public static int TransparentFX => 1;

  public static int IgnoreRaycast => 2;

  public static int TeamView => 3;

  public static int Water => 4;

  public static int UI => 5;

  public static int D3UI => 11;

  public static int WorldMap => 6;

  public static int Dialogue => 7;

  public static int UIObject3D => 8;

  public static int MiniMap_Door => 9;

  public static int FollowArea => 10;

  public static int CamEffect => 14;

  public static int LightVisualEffect => 15;

  public static int CameraOnly => 16 /*0x10*/;

  public static int CameraIgnore => 17;

  public static int AirWall => 18;

  public static int Ignore => 19;

  public static int Neutral => 20;

  public static int InteractiveObject => 21;

  public static int NeutralHostility => 22;

  public static int Wall => 23;

  public static int SelfBullet => 24;

  public static int DropLayer => 25;

  public static int Enemy => 26;

  public static int MovingPlatform => 27;

  public static int VisualEffect => 28;

  public static int Overlay => 29;

  public static int SubCharacter => 30;

  public static int Character => 31 /*0x1F*/;

  public static void Initialize()
  {
    if (LayerManager.s_Initialized)
      return;
    LayerManager.s_Instance = new GameObject("Layer Manager").AddComponent<LayerManager>();
    LayerManager.s_Initialized = true;
  }

  private void OnEnable()
  {
    if (!((Object) LayerManager.s_Instance == (Object) null))
      return;
    LayerManager.s_Instance = this;
    LayerManager.s_Initialized = true;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  private void Awake()
  {
    Physics.IgnoreLayerCollision(LayerManager.IgnoreRaycast, LayerManager.VisualEffect);
    Physics.IgnoreLayerCollision(LayerManager.SubCharacter, LayerManager.Default);
    Physics.IgnoreLayerCollision(LayerManager.SubCharacter, LayerManager.VisualEffect);
    Physics.IgnoreLayerCollision(LayerManager.VisualEffect, LayerManager.VisualEffect);
    Physics.IgnoreLayerCollision(LayerManager.Overlay, LayerManager.Default);
    Physics.IgnoreLayerCollision(LayerManager.Overlay, LayerManager.VisualEffect);
    Physics.IgnoreLayerCollision(LayerManager.Overlay, LayerManager.Enemy);
    Physics.IgnoreLayerCollision(LayerManager.Overlay, LayerManager.SubCharacter);
    Physics.IgnoreLayerCollision(LayerManager.Overlay, LayerManager.Character);
    Physics.IgnoreLayerCollision(26, 27);
  }

  public static void IgnoreCollision(Collider mainCollider, Collider otherCollider)
  {
    if (LayerManager.s_IgnoreCollisionMap == null)
      LayerManager.s_IgnoreCollisionMap = new Dictionary<Collider, List<Collider>>();
    List<Collider> colliderList;
    if (!LayerManager.s_IgnoreCollisionMap.TryGetValue(mainCollider, out colliderList))
    {
      colliderList = new List<Collider>();
      LayerManager.s_IgnoreCollisionMap.Add(mainCollider, colliderList);
    }
    colliderList.Add(otherCollider);
    if (!LayerManager.s_IgnoreCollisionMap.TryGetValue(otherCollider, out colliderList))
    {
      colliderList = new List<Collider>();
      LayerManager.s_IgnoreCollisionMap.Add(otherCollider, colliderList);
    }
    colliderList.Add(mainCollider);
    Physics.IgnoreCollision(mainCollider, otherCollider);
  }

  public static void RevertCollision(Collider mainCollider)
  {
    List<Collider> colliderList1;
    if (LayerManager.s_IgnoreCollisionMap == null || !LayerManager.s_IgnoreCollisionMap.TryGetValue(mainCollider, out colliderList1))
      return;
    for (int index1 = 0; index1 < colliderList1.Count; ++index1)
    {
      if (mainCollider.enabled && mainCollider.gameObject.activeInHierarchy && colliderList1[index1].enabled && colliderList1[index1].gameObject.activeInHierarchy)
      {
        Physics.IgnoreCollision(mainCollider, colliderList1[index1], false);
        List<Collider> colliderList2;
        if (LayerManager.s_IgnoreCollisionMap.TryGetValue(colliderList1[index1], out colliderList2))
        {
          for (int index2 = 0; index2 < colliderList2.Count; ++index2)
          {
            if (colliderList2[index2].Equals((object) mainCollider))
            {
              colliderList2.RemoveAt(index2);
              break;
            }
          }
        }
      }
    }
    colliderList1.Clear();
  }

  private void SceneUnloaded(Scene scene)
  {
    LayerManager.s_Initialized = false;
    LayerManager.s_Instance = (LayerManager) null;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  private void OnDisable()
  {
    SceneManager.sceneUnloaded += new UnityAction<Scene>(this.SceneUnloaded);
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void DomainReset()
  {
    LayerManager.s_Initialized = false;
    LayerManager.s_Instance = (LayerManager) null;
  }
}
