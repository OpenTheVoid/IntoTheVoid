// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.SurfaceSystem.DecalManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Opsive.UltimateCharacterController.SurfaceSystem;

public class DecalManager : MonoBehaviour
{
  private static DecalManager s_Instance;
  private static bool s_Initialized;
  [Tooltip("The maximum number of decals.")]
  [SerializeField]
  protected int m_DecalLimit = 100;
  [Tooltip("The number of decals which should slowly fade after the decal limit has been reached.")]
  [SerializeField]
  protected int m_WeatheredDecalLimit = 20;
  [Tooltip("The speed that the decals should fadeout after they have been removed from the weathered array.")]
  [SerializeField]
  protected int m_RemoveFadeoutSpeed = 10;
  private List<GameObject> m_Decals = new List<GameObject>();
  private List<Renderer> m_WeatheredDecals = new List<Renderer>();
  private List<Renderer> m_DecalsToFade = new List<Renderer>();
  private Dictionary<GameObject, Renderer> m_DecalRendererMap = new Dictionary<GameObject, Renderer>();
  private Dictionary<GameObject, Mesh> m_DecalMeshMap = new Dictionary<GameObject, Mesh>();

  private static DecalManager Instance
  {
    get
    {
      if (!DecalManager.s_Initialized)
      {
        DecalManager.s_Instance = new GameObject("Decal Manager").AddComponent<DecalManager>();
        DecalManager.s_Initialized = true;
      }
      return DecalManager.s_Instance;
    }
  }

  public int DecalLimit
  {
    get => this.m_DecalLimit;
    set => this.m_DecalLimit = value;
  }

  public int WeatheredDecalLimit
  {
    get => this.m_WeatheredDecalLimit;
    set => this.m_WeatheredDecalLimit = value;
  }

  public int RemoveFadeoutSpeed
  {
    get => this.m_RemoveFadeoutSpeed;
    set => this.m_RemoveFadeoutSpeed = value;
  }

  private void OnEnable()
  {
    if (!((Object) DecalManager.s_Instance == (Object) null))
      return;
    DecalManager.s_Instance = this;
    DecalManager.s_Initialized = true;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  public static void Spawn(
    GameObject original,
    RaycastHit hit,
    float scale,
    float allowedEdgeOverlap)
  {
    DecalManager.Instance.SpawnInternal(original, hit, scale, allowedEdgeOverlap);
  }

  private void SpawnInternal(
    GameObject original,
    RaycastHit hit,
    float scale,
    float allowedEdgeOverlap)
  {
    this.SpawnDecal(original, hit, Quaternion.LookRotation(hit.normal) * Quaternion.AngleAxis((float) Random.Range(0, 360), Vector3.forward), scale, allowedEdgeOverlap);
  }

  public static void SpawnFootprint(
    GameObject original,
    RaycastHit hit,
    float scale,
    float allowedEdgeOverlap,
    Vector3 footprintDirection,
    bool flipFootprint)
  {
    DecalManager.Instance.SpawnFootprintInternal(original, hit, scale, allowedEdgeOverlap, footprintDirection, flipFootprint);
  }

  private void SpawnFootprintInternal(
    GameObject original,
    RaycastHit hit,
    float scale,
    float allowedEdgeOverlap,
    Vector3 footprintDirection,
    bool flipFootprint)
  {
    GameObject gameObject = this.SpawnDecal(original, hit, Quaternion.LookRotation(hit.normal, footprintDirection), scale, allowedEdgeOverlap);
    if (!((Object) gameObject != (Object) null & flipFootprint))
      return;
    Vector3 localScale = gameObject.transform.localScale;
    localScale.x *= -1f;
    gameObject.transform.localScale = localScale;
  }

  private GameObject SpawnDecal(
    GameObject original,
    RaycastHit hit,
    Quaternion rotation,
    float scale,
    float allowedEdgeOverlap)
  {
    GameObject decal = ObjectPoolBase.Instantiate(original, hit.point + hit.normal * (1f / 1000f), rotation);
    if (MathUtility.IsUniform(hit.transform.localScale))
      decal.transform.parent = hit.transform;
    if ((double) scale != 1.0)
    {
      Vector3 one = Vector3.one;
      one.x = one.y = scale;
      decal.transform.localScale = Vector3.Scale(decal.transform.localScale, one);
    }
    if (!this.CacheMeshAndRenderer(decal))
    {
      ObjectPoolBase.Destroy(decal);
      return (GameObject) null;
    }
    if ((double) allowedEdgeOverlap < 0.5 && !this.DoQuadTest(decal, allowedEdgeOverlap))
    {
      ObjectPoolBase.Destroy(decal);
      return (GameObject) null;
    }
    this.Add(decal);
    return decal;
  }

  private bool CacheMeshAndRenderer(GameObject decal)
  {
    Renderer component1;
    if (!this.m_DecalRendererMap.TryGetValue(decal, out component1))
    {
      MeshFilter component2 = decal.GetComponent<MeshFilter>();
      if ((Object) component2 == (Object) null || (Object) component2.mesh == (Object) null)
        return false;
      component1 = decal.GetComponent<Renderer>();
      if ((Object) component1 == (Object) null || (Object) component1.material == (Object) null)
        return false;
      this.m_DecalRendererMap.Add(decal, component1);
      this.m_DecalMeshMap.Add(decal, component2.mesh);
    }
    Color color = component1.material.color with { a = 1f };
    component1.material.color = color;
    return true;
  }

  private bool DoQuadTest(GameObject decal, float allowedEdgeOverlap)
  {
    Mesh mesh;
    if (!this.m_DecalMeshMap.TryGetValue(decal, out mesh))
      return false;
    for (int index = 0; index < 4; ++index)
    {
      if (!Physics.Raycast(decal.transform.TransformPoint(mesh.vertices[index] * (float) (1.0 - (double) allowedEdgeOverlap * 2.0)) + decal.transform.forward * 0.1f, -decal.transform.forward, out RaycastHit _, 0.2f, ~(1 << LayerManager.TransparentFX | 1 << LayerManager.IgnoreRaycast | 1 << LayerManager.VisualEffect | 1 << LayerManager.Water | 1 << LayerManager.MovingPlatform), QueryTriggerInteraction.Ignore))
        return false;
    }
    return true;
  }

  private void Add(GameObject decal)
  {
    this.m_Decals.Add(decal);
    if (this.m_Decals.Count < this.m_DecalLimit)
      return;
    this.m_WeatheredDecals.Add(this.m_DecalRendererMap[this.m_Decals[0]]);
    this.m_Decals.RemoveAt(0);
    this.WeatherDecals();
  }

  private void WeatherDecals()
  {
    for (int index = 0; index < this.m_WeatheredDecals.Count; ++index)
    {
      if ((Object) this.m_WeatheredDecals[index] != (Object) null)
      {
        Color color = this.m_WeatheredDecals[index].material.color;
        color.a = Mathf.Clamp01(color.a - 1f / (float) this.m_WeatheredDecalLimit);
        this.m_WeatheredDecals[index].material.color = color;
      }
    }
    if (this.m_WeatheredDecals.Count < this.m_WeatheredDecalLimit)
      return;
    this.m_DecalsToFade.Add(this.m_WeatheredDecals[0]);
    this.m_WeatheredDecals.RemoveAt(0);
    this.enabled = true;
  }

  private void Update()
  {
    for (int index = this.m_DecalsToFade.Count - 1; index >= 0; --index)
    {
      if (!((Object) this.m_DecalsToFade[index] == (Object) null))
      {
        Color color = this.m_DecalsToFade[index].material.color;
        color.a = Mathf.Lerp(color.a, 0.0f, Time.deltaTime * (float) this.m_RemoveFadeoutSpeed);
        if ((double) color.a == 0.0)
        {
          ObjectPoolBase.Destroy(this.m_DecalsToFade[index].gameObject);
          this.m_DecalsToFade.RemoveAt(index);
        }
        else
          this.m_DecalsToFade[index].material.color = color;
      }
    }
    if (this.m_DecalsToFade.Count != 0)
      return;
    this.enabled = false;
  }

  private void SceneUnloaded(Scene scene)
  {
    DecalManager.s_Initialized = false;
    DecalManager.s_Instance = (DecalManager) null;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  private void OnDisable()
  {
    SceneManager.sceneUnloaded += new UnityAction<Scene>(this.SceneUnloaded);
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void DomainReset()
  {
    DecalManager.s_Initialized = false;
    DecalManager.s_Instance = (DecalManager) null;
  }
}
