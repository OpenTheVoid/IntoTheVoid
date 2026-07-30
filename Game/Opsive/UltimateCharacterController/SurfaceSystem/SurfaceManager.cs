// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.SurfaceSystem.SurfaceManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace Opsive.UltimateCharacterController.SurfaceSystem;

public class SurfaceManager : MonoBehaviour
{
  private static SurfaceManager s_Instance;
  private static bool s_Initialized;
  private static int s_MaskID;
  private static int s_SecondaryTextureID;
  [Tooltip("An array of SurfaceTypes which are paired to a UV position within a texture.")]
  [SerializeField]
  protected ObjectSurface[] m_ObjectSurfaces;
  [Tooltip("Should the textures from trees on the terrain be detected? Note that this is a CPU-intensive operation.")]
  [SerializeField]
  protected bool m_DetectTerrainTreeTextures;
  [Tooltip("The fallback SurfaceImpact if no SurfaceImpacts can be found.")]
  [SerializeField]
  protected SurfaceImpact m_FallbackSurfaceImpact;
  [Tooltip("The fallback SurfaceType if no SurfaceTypes can be found.")]
  [SerializeField]
  protected SurfaceType m_FallbackSurfaceType;
  [Tooltip("The fallback allow decals if using a fallback SurfaceImpact or SurfaceTYpe.")]
  [SerializeField]
  protected bool m_FallbackAllowDecals = true;
  private bool m_HasTerrain;
  private Rect m_DefaultUV = new Rect(0.0f, 0.0f, 1f, 1f);
  private int[] m_MaterialHitTriangle = new int[3];
  private Dictionary<Texture, ObjectSurface> m_TextureObjectSurfaceMap = new Dictionary<Texture, ObjectSurface>();
  private Dictionary<UVTexture, ObjectSurface> m_UVTextureObjectSurfaceMap = new Dictionary<UVTexture, ObjectSurface>();
  private Dictionary<Texture, List<UVTexture>> m_TextureUVTextureMap = new Dictionary<Texture, List<UVTexture>>();
  private Dictionary<SurfaceType, Dictionary<SurfaceImpact, SurfaceEffect>> m_SurfaceImpactEffectMap = new Dictionary<SurfaceType, Dictionary<SurfaceImpact, SurfaceEffect>>();
  private Dictionary<Texture, SurfaceType> m_TextureSurfaceTypeMap = new Dictionary<Texture, SurfaceType>();
  private Dictionary<Collider, SurfaceIdentifier> m_ColliderSurfaceIdentifiersMap = new Dictionary<Collider, SurfaceIdentifier>();
  private Dictionary<Collider, SurfaceType> m_ColliderSurfacesTypesMap = new Dictionary<Collider, SurfaceType>();
  private Dictionary<Collider, bool> m_ColliderComplexMaterialsMap = new Dictionary<Collider, bool>();
  private Dictionary<Collider, Renderer> m_ColliderRendererMap = new Dictionary<Collider, Renderer>();
  private Dictionary<Collider, Mesh> m_ColliderMeshMap = new Dictionary<Collider, Mesh>();
  private Dictionary<Collider, Texture> m_ColliderMainTextureMap = new Dictionary<Collider, Texture>();
  private Dictionary<Collider, Terrain> m_ColliderTerrainMap = new Dictionary<Collider, Terrain>();
  private Dictionary<Collider, bool> m_ColliderDecalsAllowedMap = new Dictionary<Collider, bool>();

  private static SurfaceManager Instance
  {
    get
    {
      if (!SurfaceManager.s_Initialized)
      {
        SurfaceManager.s_Instance = new GameObject("Surface Manager").AddComponent<SurfaceManager>();
        SurfaceManager.s_Initialized = true;
      }
      return SurfaceManager.s_Instance;
    }
  }

  public ObjectSurface[] ObjectSurfaces => this.m_ObjectSurfaces;

  public bool DetectTerrainTreeTextures => this.m_DetectTerrainTreeTextures;

  public SurfaceImpact FallbackSurfaceImpact => this.m_FallbackSurfaceImpact;

  public SurfaceType FallbackSurfaceType => this.m_FallbackSurfaceType;

  public bool FallbackAllowDecals => this.m_FallbackAllowDecals;

  private void OnEnable()
  {
    if (!((Object) SurfaceManager.s_Instance == (Object) null))
      return;
    SurfaceManager.s_Instance = this;
    SurfaceManager.s_Initialized = true;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  private void Awake()
  {
    this.InitObjectSurfaces();
    SurfaceManager.s_MaskID = Shader.PropertyToID("_Mask");
    SurfaceManager.s_SecondaryTextureID = Shader.PropertyToID("_MainTex2");
    this.m_HasTerrain = Object.FindObjectsOfType<Terrain>() != null;
  }

  protected void InitObjectSurfaces()
  {
    if (this.m_ObjectSurfaces == null)
      return;
    for (int index1 = 0; index1 < this.m_ObjectSurfaces.Length; ++index1)
    {
      for (int index2 = 0; index2 < this.m_ObjectSurfaces[index1].UVTextures.Length; ++index2)
      {
        if (!((Object) this.ObjectSurfaces[index1].UVTextures[index2].Texture == (Object) null) && !this.m_UVTextureObjectSurfaceMap.ContainsKey(this.m_ObjectSurfaces[index1].UVTextures[index2]))
        {
          this.m_TextureSurfaceTypeMap.Add(this.m_ObjectSurfaces[index1].UVTextures[index2].Texture, this.m_ObjectSurfaces[index1].SurfaceType);
          if (this.m_ObjectSurfaces[index1].UVTextures[index2].UV == this.m_DefaultUV && !this.IsDuplicateObjectTexture(this.m_ObjectSurfaces[index1].UVTextures[index2].Texture))
          {
            this.m_TextureObjectSurfaceMap.Add(this.m_ObjectSurfaces[index1].UVTextures[index2].Texture, this.m_ObjectSurfaces[index1]);
          }
          else
          {
            this.m_UVTextureObjectSurfaceMap.Add(this.m_ObjectSurfaces[index1].UVTextures[index2], this.m_ObjectSurfaces[index1]);
            List<UVTexture> uvTextureList;
            if (!this.m_TextureUVTextureMap.TryGetValue(this.m_ObjectSurfaces[index1].UVTextures[index2].Texture, out uvTextureList))
            {
              uvTextureList = new List<UVTexture>();
              uvTextureList.Add(this.m_ObjectSurfaces[index1].UVTextures[index2]);
              this.m_TextureUVTextureMap.Add(this.m_ObjectSurfaces[index1].UVTextures[index2].Texture, uvTextureList);
            }
            else
              uvTextureList.Add(this.ObjectSurfaces[index1].UVTextures[index2]);
          }
        }
      }
    }
  }

  private bool IsDuplicateObjectTexture(Texture texture)
  {
    int num = 0;
    for (int index1 = 0; index1 < this.m_ObjectSurfaces.Length; ++index1)
    {
      for (int index2 = 0; index2 < this.m_ObjectSurfaces[index1].UVTextures.Length; ++index2)
      {
        if (!((Object) this.ObjectSurfaces[index1].UVTextures[index2].Texture == (Object) null) && (Object) this.ObjectSurfaces[index1].UVTextures[index2].Texture == (Object) texture)
          ++num;
      }
    }
    return num > 1;
  }

  public static bool SpawnEffect(
    RaycastHit hit,
    SurfaceImpact surfaceImpact,
    Vector3 gravityDirection,
    float timeScale,
    GameObject originator)
  {
    return SurfaceManager.Instance.SpawnEffectInternal(hit, hit.collider, surfaceImpact, gravityDirection, timeScale, originator);
  }

  public static bool SpawnEffect(
    RaycastHit hit,
    Collider collider,
    SurfaceImpact surfaceImpact,
    Vector3 gravityDirection,
    float timeScale,
    GameObject originator)
  {
    return SurfaceManager.Instance.SpawnEffectInternal(hit, collider, surfaceImpact, gravityDirection, timeScale, originator);
  }

  private bool SpawnEffectInternal(
    RaycastHit hit,
    Collider collider,
    SurfaceImpact surfaceImpact,
    Vector3 gravityDirection,
    float timeScale,
    GameObject originator)
  {
    SurfaceType surfaceType = (SurfaceType) null;
    bool spawnDecals = false;
    SurfaceEffect surfaceEffect = this.GetSurfaceEffect(hit, collider, surfaceImpact, ref surfaceType, ref spawnDecals);
    if ((Object) surfaceEffect == (Object) null)
      return false;
    surfaceEffect.Spawn(hit, gravityDirection, timeScale, originator, spawnDecals);
    return true;
  }

  public static bool SpawnEffect(
    RaycastHit hit,
    SurfaceImpact surfaceImpact,
    Vector3 gravityDirection,
    float timeScale,
    GameObject originator,
    Vector3 footprintDirection,
    bool flipFootprint)
  {
    return SurfaceManager.Instance.SpawnEffectInternal(hit, hit.collider, surfaceImpact, gravityDirection, timeScale, originator, footprintDirection, flipFootprint);
  }

  public static bool SpawnEffect(
    RaycastHit hit,
    Collider collider,
    SurfaceImpact surfaceImpact,
    Vector3 gravityDirection,
    float timeScale,
    GameObject originator,
    Vector3 footprintDirection,
    bool flipFootprint)
  {
    return SurfaceManager.Instance.SpawnEffectInternal(hit, collider, surfaceImpact, gravityDirection, timeScale, originator, footprintDirection, flipFootprint);
  }

  private bool SpawnEffectInternal(
    RaycastHit hit,
    Collider collider,
    SurfaceImpact surfaceImpact,
    Vector3 gravityDirection,
    float timeScale,
    GameObject originator,
    Vector3 footprintDirection,
    bool flipFootprint)
  {
    SurfaceType surfaceType = (SurfaceType) null;
    bool spawnDecals = false;
    SurfaceEffect surfaceEffect = this.GetSurfaceEffect(hit, collider, surfaceImpact, ref surfaceType, ref spawnDecals);
    if ((Object) surfaceType == (Object) null || (Object) surfaceEffect == (Object) null)
      return false;
    if (surfaceType.AllowFootprints)
      surfaceEffect.SpawnFootprint(hit, gravityDirection, timeScale, originator, spawnDecals, footprintDirection, flipFootprint);
    else
      surfaceEffect.Spawn(hit, gravityDirection, timeScale, originator, spawnDecals);
    return true;
  }

  private SurfaceEffect GetSurfaceEffect(
    RaycastHit hit,
    Collider collider,
    SurfaceImpact surfaceImpact,
    ref SurfaceType surfaceType,
    ref bool spawnDecals)
  {
    surfaceType = this.GetSurfaceType(hit, collider);
    spawnDecals = this.ShouldSpawnDecals(collider);
    return this.GetSurfaceEffect(surfaceImpact, ref surfaceType, ref spawnDecals);
  }

  private SurfaceType GetSurfaceType(RaycastHit hit, Collider collider)
  {
    SurfaceIdentifier surfaceIdentifier = this.GetSurfaceIdentifier(collider);
    if ((Object) surfaceIdentifier != (Object) null && (Object) surfaceIdentifier.SurfaceType != (Object) null)
      return surfaceIdentifier.SurfaceType;
    SurfaceType simpleSurfaceType = this.GetSimpleSurfaceType(collider);
    if ((Object) simpleSurfaceType != (Object) null)
      return simpleSurfaceType;
    SurfaceType complexSurfaceType = this.GetComplexSurfaceType(hit, collider);
    if ((Object) complexSurfaceType != (Object) null)
      return complexSurfaceType;
    SurfaceType terrainSurfaceType = this.GetTerrainSurfaceType(hit, collider);
    return (Object) terrainSurfaceType != (Object) null ? terrainSurfaceType : (SurfaceType) null;
  }

  private SurfaceIdentifier GetSurfaceIdentifier(Collider collider)
  {
    if ((Object) collider == (Object) null)
      return (SurfaceIdentifier) null;
    SurfaceIdentifier surfaceIdentifier;
    if (!this.m_ColliderSurfaceIdentifiersMap.TryGetValue(collider, out surfaceIdentifier))
    {
      surfaceIdentifier = collider.GetComponent<SurfaceIdentifier>();
      if ((Object) surfaceIdentifier == (Object) null)
      {
        surfaceIdentifier = collider.GetComponentInChildren<SurfaceIdentifier>();
        if ((Object) surfaceIdentifier == (Object) null)
          surfaceIdentifier = collider.GetComponentInParent<SurfaceIdentifier>();
      }
      this.m_ColliderSurfaceIdentifiersMap.Add(collider, surfaceIdentifier);
      if ((Object) surfaceIdentifier != (Object) null && !this.m_ColliderDecalsAllowedMap.ContainsKey(collider))
        this.m_ColliderDecalsAllowedMap.Add(collider, surfaceIdentifier.AllowDecals);
    }
    return surfaceIdentifier;
  }

  private SurfaceType GetSimpleSurfaceType(Collider collider)
  {
    if ((Object) collider == (Object) null)
      return (SurfaceType) null;
    SurfaceType nonUvSurfaceType;
    if (!this.m_ColliderSurfacesTypesMap.TryGetValue(collider, out nonUvSurfaceType))
    {
      if (!this.HasComplexMaterial(collider))
      {
        Texture mainTexture = this.GetMainTexture(collider);
        if ((Object) mainTexture != (Object) null && !this.m_TextureUVTextureMap.ContainsKey(mainTexture))
          nonUvSurfaceType = this.GetNonUVSurfaceType(mainTexture);
      }
      this.m_ColliderSurfacesTypesMap.Add(collider, nonUvSurfaceType);
    }
    return nonUvSurfaceType;
  }

  private bool HasComplexMaterial(Collider collider)
  {
    if ((Object) collider == (Object) null)
      return false;
    bool flag;
    if (!this.m_ColliderComplexMaterialsMap.TryGetValue(collider, out flag))
    {
      Renderer renderer = this.GetRenderer(collider);
      if ((Object) renderer != (Object) null)
        flag = renderer.sharedMaterials.Length > 1;
      if (!flag && (Object) renderer != (Object) null && renderer.sharedMaterials.Length != 0)
      {
        Material sharedMaterial = renderer.sharedMaterials[0];
        flag = (Object) sharedMaterial != (Object) null && sharedMaterial.HasProperty(SurfaceManager.s_MaskID) && sharedMaterial.HasProperty(SurfaceManager.s_SecondaryTextureID);
      }
      this.m_ColliderComplexMaterialsMap.Add(collider, flag);
    }
    return flag;
  }

  private Renderer GetRenderer(Collider collider)
  {
    if ((Object) collider == (Object) null || collider.isTrigger)
      return (Renderer) null;
    if (collider is TerrainCollider)
      return (Renderer) null;
    Renderer renderer;
    if (!this.m_ColliderRendererMap.TryGetValue(collider, out renderer))
    {
      renderer = collider.GetComponent<Renderer>();
      if ((Object) renderer == (Object) null || !renderer.enabled || renderer is SkinnedMeshRenderer)
      {
        Renderer[] componentsInChildren = collider.GetComponentsInChildren<Renderer>();
        for (int index = 0; index < componentsInChildren.Length; ++index)
        {
          if (!((Object) componentsInChildren[index] == (Object) renderer) && componentsInChildren[index].enabled && !(renderer is SkinnedMeshRenderer))
          {
            renderer = componentsInChildren[index];
            break;
          }
        }
      }
      if ((Object) renderer == (Object) null || !renderer.enabled || renderer is SkinnedMeshRenderer)
      {
        Renderer[] componentsInParent = collider.GetComponentsInParent<Renderer>();
        for (int index = 0; index < componentsInParent.Length; ++index)
        {
          if (!((Object) componentsInParent[index] == (Object) renderer) && componentsInParent[index].enabled && !(renderer is SkinnedMeshRenderer))
          {
            renderer = componentsInParent[index];
            break;
          }
        }
      }
      if ((Object) renderer != (Object) null && (!renderer.enabled || renderer is SkinnedMeshRenderer))
        renderer = (Renderer) null;
      this.m_ColliderRendererMap.Add(collider, renderer);
    }
    return renderer;
  }

  private Texture GetMainTexture(Collider collider)
  {
    int num = (Object) collider == (Object) null ? 1 : 0;
    return (Texture) null;
  }

  private bool ShouldSpawnDecals(Collider collider)
  {
    if ((Object) collider == (Object) null)
      return false;
    bool flag = true;
    return !this.m_ColliderDecalsAllowedMap.TryGetValue(collider, out flag) || flag;
  }

  private SurfaceType GetNonUVSurfaceType(Texture texture)
  {
    if ((Object) texture == (Object) null)
      return (SurfaceType) null;
    SurfaceType surfaceType;
    if (!this.m_TextureSurfaceTypeMap.TryGetValue(texture, out surfaceType))
    {
      ObjectSurface objectSurface;
      if (this.m_TextureObjectSurfaceMap.TryGetValue(texture, out objectSurface))
        surfaceType = objectSurface.SurfaceType;
      this.m_TextureSurfaceTypeMap.Add(texture, surfaceType);
    }
    return surfaceType;
  }

  private SurfaceType GetComplexSurfaceType(RaycastHit hit, Collider collider)
  {
    int num = (Object) this.GetHitMaterial(hit, collider) == (Object) null ? 1 : 0;
    return (SurfaceType) null;
  }

  private Material GetHitMaterial(RaycastHit hit, Collider collider)
  {
    if (hit.triangleIndex < 0)
      return (Material) null;
    Renderer renderer = this.GetRenderer(collider);
    if ((Object) renderer == (Object) null || renderer.sharedMaterials == null)
      return (Material) null;
    if (renderer.sharedMaterials.Length == 1)
      return renderer.sharedMaterials[0];
    Mesh mesh = this.GetMesh(collider);
    if ((Object) mesh == (Object) null || hit.triangleIndex * 3 + 2 >= mesh.triangles.Length)
      return (Material) null;
    this.m_MaterialHitTriangle[0] = mesh.triangles[hit.triangleIndex * 3];
    this.m_MaterialHitTriangle[1] = mesh.triangles[hit.triangleIndex * 3 + 1];
    this.m_MaterialHitTriangle[2] = mesh.triangles[hit.triangleIndex * 3 + 2];
    for (int submesh = 0; submesh < mesh.subMeshCount; ++submesh)
    {
      int[] triangles = mesh.GetTriangles(submesh);
      for (int index = 0; index < triangles.Length; index += 3)
      {
        if (triangles[index] == this.m_MaterialHitTriangle[0] && triangles[index + 1] == this.m_MaterialHitTriangle[1] && triangles[index + 2] == this.m_MaterialHitTriangle[2] && renderer.sharedMaterials.Length >= submesh + 1 && !((Object) renderer.sharedMaterials[submesh] == (Object) null))
          return renderer.sharedMaterials[submesh];
      }
    }
    return (Material) null;
  }

  private Mesh GetMesh(Collider collider)
  {
    if ((Object) collider == (Object) null || collider.isTrigger)
      return (Mesh) null;
    Mesh mesh;
    if (!this.m_ColliderMeshMap.TryGetValue(collider, out mesh))
    {
      MeshFilter meshFilter = collider.GetComponent<MeshFilter>();
      if ((Object) meshFilter == (Object) null)
        meshFilter = collider.GetComponentInChildren<MeshFilter>();
      if ((Object) meshFilter == (Object) null)
        meshFilter = collider.GetComponentInParent<MeshFilter>();
      if ((Object) meshFilter != (Object) null)
      {
        mesh = (Object) meshFilter.sharedMesh != (Object) null ? meshFilter.sharedMesh : meshFilter.mesh;
        if (!mesh.isReadable || mesh.triangles == null)
          mesh = (Mesh) null;
      }
      if ((Object) mesh == (Object) null)
      {
        MeshCollider component = collider.GetComponent<MeshCollider>();
        if ((Object) component != (Object) null)
        {
          mesh = component.sharedMesh;
          if (!mesh.isReadable || mesh.triangles == null)
            mesh = (Mesh) null;
        }
      }
      this.m_ColliderMeshMap.Add(collider, mesh);
    }
    return mesh;
  }

  private SurfaceType GetComplexSurfaceType(Material material, RaycastHit hit, Collider collider)
  {
    if ((Object) material == (Object) null)
      return (SurfaceType) null;
    if (!(collider is MeshCollider))
    {
      Debug.LogWarning((object) $"Warning: Surface UV regions on {collider.name} only support MeshColliders.");
      return (SurfaceType) null;
    }
    Texture texture1 = material.mainTexture;
    if (material.HasProperty(SurfaceManager.s_MaskID) && material.HasProperty(SurfaceManager.s_SecondaryTextureID))
    {
      Texture2D texture2 = material.GetTexture(SurfaceManager.s_MaskID) as Texture2D;
      if ((Object) texture2 != (Object) null && (double) texture2.GetPixel((int) ((double) hit.textureCoord.x * (double) texture2.width), (int) ((double) hit.textureCoord.y * (double) texture2.height)).a > 0.5)
      {
        Texture texture3 = material.GetTexture(SurfaceManager.s_SecondaryTextureID);
        if ((Object) texture3 != (Object) null)
          texture1 = texture3;
      }
    }
    if ((Object) texture1 == (Object) null)
      return (SurfaceType) null;
    List<UVTexture> uvTextureList;
    if (!this.m_TextureUVTextureMap.TryGetValue(texture1, out uvTextureList))
      return this.GetNonUVSurfaceType(texture1);
    for (int index = 0; index < uvTextureList.Count; ++index)
    {
      ObjectSurface objectSurface;
      if (uvTextureList[index].UV.Contains(this.AdjustTextureCoordinate(hit.textureCoord, material)) && this.m_UVTextureObjectSurfaceMap.TryGetValue(uvTextureList[index], out objectSurface))
        return objectSurface.SurfaceType;
    }
    return (SurfaceType) null;
  }

  private Vector2 AdjustTextureCoordinate(Vector2 textureCoordinate, Material material)
  {
    textureCoordinate.x *= material.mainTextureScale.x;
    textureCoordinate.y *= material.mainTextureScale.y;
    textureCoordinate.x += material.mainTextureOffset.x;
    textureCoordinate.y -= material.mainTextureOffset.y;
    textureCoordinate.x %= 1f;
    textureCoordinate.y %= 1f;
    if ((double) textureCoordinate.x < 0.0)
      textureCoordinate.x = 1f - Mathf.Abs(textureCoordinate.x);
    if ((double) textureCoordinate.y < 0.0)
      textureCoordinate.y = 1f - Mathf.Abs(textureCoordinate.y);
    textureCoordinate.y = 1f - textureCoordinate.y;
    return textureCoordinate;
  }

  private SurfaceType GetTerrainSurfaceType(RaycastHit hit, Collider collider)
  {
    if (!this.m_HasTerrain || (Object) collider == (Object) null)
      return (SurfaceType) null;
    Terrain component;
    if (!this.m_ColliderTerrainMap.TryGetValue(collider, out component))
    {
      component = collider.GetComponent<Terrain>();
      this.m_ColliderTerrainMap.Add(collider, component);
    }
    if ((Object) component == (Object) null)
      return (SurfaceType) null;
    Texture key = this.GetTreeTexture(hit, component);
    if ((Object) key == (Object) null)
    {
      key = this.GetTerrainTexture(hit.point, component);
      if ((Object) key == (Object) null)
        return (SurfaceType) null;
    }
    SurfaceType terrainSurfaceType;
    this.m_TextureSurfaceTypeMap.TryGetValue(key, out terrainSurfaceType);
    return terrainSurfaceType;
  }

  private Texture GetTreeTexture(RaycastHit hit, Terrain terrain)
  {
    if (!this.m_DetectTerrainTreeTextures)
      return (Texture) null;
    TerrainData terrainData = terrain.terrainData;
    if (terrainData.treeInstanceCount == 0)
      return (Texture) null;
    Texture treeTexture = (Texture) null;
    for (int index = 0; index < terrainData.treeInstanceCount; ++index)
    {
      TreeInstance treeInstance = terrainData.treeInstances[index];
      Vector3 vector3 = Vector3.Scale(terrainData.size, treeInstance.position) + terrain.GetPosition();
      TreePrototype treePrototype = terrainData.treePrototypes[treeInstance.prototypeIndex];
      if (!((Object) treePrototype.prefab == (Object) null))
      {
        GameObject gameObject = ObjectPoolBase.Instantiate(treePrototype.prefab);
        Collider cachedComponent = GameObjectExtensions.GetCachedComponent<Collider>(gameObject);
        if ((Object) cachedComponent == (Object) null)
        {
          ObjectPoolBase.Destroy(gameObject);
        }
        else
        {
          gameObject.transform.position = vector3;
          if (!Physics.autoSyncTransforms)
            Physics.SyncTransforms();
          if (cachedComponent.Raycast(new Ray(hit.point + hit.normal * hit.distance, -hit.normal), out RaycastHit _, hit.distance + 1f))
            treeTexture = this.GetMainTexture(cachedComponent);
          ObjectPoolBase.Destroy(gameObject);
          if (!((Object) treeTexture == (Object) null))
            return treeTexture;
        }
      }
    }
    return (Texture) null;
  }

  private Texture GetTerrainTexture(Vector3 worldPosition, Terrain terrain)
  {
    int dominantTerrainTexture = this.GetDominantTerrainTexture(worldPosition, terrain);
    return terrain.terrainData.terrainLayers == null || dominantTerrainTexture > terrain.terrainData.terrainLayers.Length - 1 ? (Texture) null : (Texture) terrain.terrainData.terrainLayers[dominantTerrainTexture].diffuseTexture;
  }

  private int GetDominantTerrainTexture(Vector3 worldPosition, Terrain terrain)
  {
    if ((Object) terrain == (Object) null)
      return 0;
    TerrainData terrainData = terrain.terrainData;
    if (terrainData.alphamapTextures == null || terrainData.alphamapTextures.Length == 0)
      return 0;
    Vector3 position = ((Component) terrain).transform.position;
    int num1 = (int) (((double) worldPosition.x - (double) position.x) / (double) terrainData.size.x * (double) terrainData.alphamapWidth);
    int num2 = (int) (((double) worldPosition.z - (double) position.z) / (double) terrainData.size.z * (double) terrainData.alphamapHeight);
    float[,,] alphamaps = terrainData.GetAlphamaps(num1, num2, 1, 1);
    float[] numArray = new float[alphamaps.GetUpperBound(2) + 1];
    for (int index = 0; index < numArray.Length; ++index)
      numArray[index] = alphamaps[0, 0, index];
    float num3 = 0.0f;
    int dominantTerrainTexture = 0;
    for (int index = 0; index < numArray.Length; ++index)
    {
      if ((double) numArray[index] > (double) num3)
      {
        dominantTerrainTexture = index;
        num3 = numArray[index];
      }
    }
    return dominantTerrainTexture;
  }

  private SurfaceEffect GetSurfaceEffect(
    SurfaceImpact surfaceImpact,
    ref SurfaceType surfaceType,
    ref bool spawnDecals)
  {
    bool flag1 = false;
    bool flag2 = false;
    if ((Object) surfaceImpact == (Object) null && (Object) this.m_FallbackSurfaceImpact != (Object) null)
    {
      surfaceImpact = this.m_FallbackSurfaceImpact;
      flag1 = true;
    }
    if ((Object) surfaceImpact == (Object) null)
      return (SurfaceEffect) null;
    if ((Object) surfaceType == (Object) null && (Object) this.m_FallbackSurfaceType != (Object) null)
    {
      surfaceType = this.m_FallbackSurfaceType;
      flag2 = true;
    }
    if ((Object) surfaceType == (Object) null || surfaceType.ImpactEffects == null || surfaceType.ImpactEffects.Length == 0)
      return (SurfaceEffect) null;
    SurfaceEffect primarySurfaceEffect = this.GetPrimarySurfaceEffect(surfaceImpact, surfaceType);
    if ((Object) primarySurfaceEffect == (Object) null && !flag2)
    {
      surfaceType = this.m_FallbackSurfaceType;
      primarySurfaceEffect = this.GetPrimarySurfaceEffect(surfaceImpact, surfaceType);
    }
    if ((Object) primarySurfaceEffect == (Object) null)
    {
      primarySurfaceEffect = this.GetPrimarySurfaceEffect(this.m_FallbackSurfaceImpact, surfaceType);
      if ((Object) primarySurfaceEffect == (Object) null)
        return (SurfaceEffect) null;
    }
    if (spawnDecals && primarySurfaceEffect.Decals.Length != 0)
    {
      if (flag2 | flag1)
        spawnDecals = this.m_FallbackAllowDecals;
    }
    else
      spawnDecals = false;
    return primarySurfaceEffect;
  }

  private SurfaceEffect GetPrimarySurfaceEffect(
    SurfaceImpact surfaceImpact,
    SurfaceType surfaceType)
  {
    if ((Object) surfaceImpact == (Object) null)
      return (SurfaceEffect) null;
    Dictionary<SurfaceImpact, SurfaceEffect> surfaceImpactMap = this.GetSurfaceImpactMap(surfaceType);
    if (surfaceImpactMap == null || surfaceImpactMap.Count == 0)
      return (SurfaceEffect) null;
    SurfaceEffect primarySurfaceEffect;
    surfaceImpactMap.TryGetValue(surfaceImpact, out primarySurfaceEffect);
    return primarySurfaceEffect;
  }

  private Dictionary<SurfaceImpact, SurfaceEffect> GetSurfaceImpactMap(SurfaceType surfaceType)
  {
    if ((Object) surfaceType == (Object) null)
      return (Dictionary<SurfaceImpact, SurfaceEffect>) null;
    Dictionary<SurfaceImpact, SurfaceEffect> surfaceImpactMap;
    if (!this.m_SurfaceImpactEffectMap.TryGetValue(surfaceType, out surfaceImpactMap))
    {
      surfaceImpactMap = new Dictionary<SurfaceImpact, SurfaceEffect>();
      for (int index = 0; index < surfaceType.ImpactEffects.Length; ++index)
      {
        if (!((Object) surfaceType.ImpactEffects[index].SurfaceImpact == (Object) null))
        {
          if (surfaceImpactMap.ContainsKey(surfaceType.ImpactEffects[index].SurfaceImpact))
            Debug.LogWarning((object) $"Warning: Surface Type '{surfaceType?.ToString()}' has more than one '{surfaceType.ImpactEffects[index].SurfaceImpact?.ToString()}' added. Only the first one will be used.");
          else
            surfaceImpactMap.Add(surfaceType.ImpactEffects[index].SurfaceImpact, surfaceType.ImpactEffects[index].SurfaceEffect);
        }
      }
      this.m_SurfaceImpactEffectMap.Add(surfaceType, surfaceImpactMap);
    }
    return surfaceImpactMap;
  }

  private void SceneUnloaded(Scene scene)
  {
    SurfaceManager.s_Initialized = false;
    SurfaceManager.s_Instance = (SurfaceManager) null;
    SceneManager.sceneUnloaded -= new UnityAction<Scene>(this.SceneUnloaded);
  }

  private void OnDisable()
  {
    SceneManager.sceneUnloaded += new UnityAction<Scene>(this.SceneUnloaded);
  }

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void DomainReset()
  {
    SurfaceManager.s_Initialized = false;
    SurfaceManager.s_Instance = (SurfaceManager) null;
  }
}
