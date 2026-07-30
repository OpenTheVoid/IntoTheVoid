// Decompiled with JetBrains decompiler
// Type: LODI_Terrain
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FIMSpace.FOptimizing;
using System;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
[Serializable]
public sealed class LODI_Terrain : ILODInstance
{
  internal int index = -1;
  internal string LODName = "";
  [HideInInspector]
  public bool SetDisabled;
  [HideInInspector]
  [SerializeField]
  private bool _Locked;
  [SerializeField]
  [HideInInspector]
  private Terrain cmp;
  [Tooltip("If you have like > 100 terrains you might have to disable / enable just terrain component instead of changing it's parameters to avoid Unity's terrain material update peaks!")]
  public LODI_Terrain.EILODTerrainDisableMode Do;
  public bool DeactivateCollider;
  [Space(3f)]
  [Range(1f, 200f)]
  public float PixelError = 5f;
  [Range(0.0f, 2000f)]
  public float BasemapDistance = 1250f;
  [Space(3f)]
  [Range(0.0f, 250f)]
  public float DetailDistance = 100f;
  [Range(0.0f, 1f)]
  public float DetailDensity = 1f;
  [Space(3f)]
  [Range(0.0f, 2000f)]
  public float TreeDistance = 2000f;
  [Range(1f, 5f)]
  public float TreeLODBias = 1f;
  [Range(5f, 2000f)]
  public float BillboardStart = 50f;
  [Space(3f)]
  public bool DrawFoliage = true;
  public ShadowCastingMode Mode;
  [HideInInspector]
  public bool CastShadows = true;
  public bool DrawHeightmap = true;
  [Tooltip("Dividing resolution of heightmap")]
  [Range(0.0f, 3f)]
  public int ResolutionDivider;
  [Space(3f)]
  [Tooltip("Optional - Replace drawing terrain with target gameObject with mesh renderer for final optimization when terrain is far away (terrain collider will still work)")]
  public GameObject MeshReplacement;

  public int Index
  {
    get => this.index;
    set => this.index = value;
  }

  public string Name
  {
    get => this.LODName;
    set => this.LODName = value;
  }

  public bool CustomEditor => false;

  public bool Disable
  {
    get => this.SetDisabled;
    set => this.SetDisabled = value;
  }

  public bool DrawDisableOption => true;

  public bool SupportingTransitions => true;

  public bool DrawLowererSlider => false;

  public float QualityLowerer
  {
    get => 1f;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public string HeaderText => "Terrain LOD Settings";

  public float ToCullDelay => 0.0f;

  public bool SupportVersions => false;

  public int DrawingVersion
  {
    get => 1;
    set
    {
      NotImplementedException implementedException = new NotImplementedException();
    }
  }

  public bool LockSettings
  {
    get => this._Locked;
    set => this._Locked = value;
  }

  public Texture Icon => (Texture) null;

  public Component TargetComponent => (Component) this.cmp;

  public void SetSameValuesAsComponent(Component component)
  {
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component is null instead of Terrain!");
    Terrain terrain = component as Terrain;
    if (!((UnityEngine.Object) terrain != (UnityEngine.Object) null))
      return;
    this.cmp = terrain;
    this.PixelError = terrain.heightmapPixelError;
    this.BasemapDistance = terrain.basemapDistance;
    this.DetailDistance = terrain.detailObjectDistance;
    this.DetailDensity = terrain.detailObjectDensity;
    this.TreeDistance = terrain.treeDistance;
    this.BillboardStart = terrain.treeBillboardDistance;
    this.DrawFoliage = terrain.drawTreesAndFoliage;
    this.Mode = terrain.shadowCastingMode;
    this.TreeLODBias = terrain.treeLODBiasMultiplier;
    this.ResolutionDivider = terrain.heightmapMaximumLOD;
    this.DrawHeightmap = terrain.drawHeightmap;
    this.MeshReplacement = (GameObject) null;
  }

  public void ApplySettingsToTheComponent(Component component, ILODInstance initialSettingsRef)
  {
    Terrain terrain = component as Terrain;
    if ((UnityEngine.Object) terrain == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "[OPTIMIZERS] Target component is null or is not Terrain!");
    }
    else
    {
      LODI_Terrain lodiTerrain = initialSettingsRef as LODI_Terrain;
      TerrainCollider component1 = ((Component) terrain).GetComponent<TerrainCollider>();
      if ((bool) (UnityEngine.Object) component1)
        ((Collider) component1).enabled = !this.DeactivateCollider;
      if ((UnityEngine.Object) this.MeshReplacement == (UnityEngine.Object) null)
      {
        if (this.Disable)
        {
          ((Behaviour) terrain).enabled = false;
        }
        else
        {
          if (!((Behaviour) terrain).enabled)
            ((Behaviour) terrain).enabled = true;
          if (this.Do != LODI_Terrain.EILODTerrainDisableMode.NotModifyParameters)
          {
            terrain.heightmapPixelError = this.PixelError;
            if (this.Do != LODI_Terrain.EILODTerrainDisableMode.ModifyOnlyDrawParameters)
            {
              if ((double) terrain.detailObjectDistance != (double) this.BasemapDistance)
                terrain.detailObjectDistance = this.BasemapDistance;
              if ((double) terrain.detailObjectDensity != (double) this.DetailDistance)
                terrain.detailObjectDensity = this.DetailDistance;
              if ((double) terrain.detailObjectDensity != (double) this.DetailDensity)
                terrain.detailObjectDensity = this.DetailDensity;
              if ((double) terrain.treeDistance != (double) this.TreeDistance)
                terrain.treeDistance = this.TreeDistance;
              if ((double) terrain.treeBillboardDistance != (double) this.BillboardStart)
                terrain.treeBillboardDistance = this.BillboardStart;
              terrain.treeLODBiasMultiplier = this.TreeLODBias;
              terrain.collectDetailPatches = terrain.drawTreesAndFoliage && terrain.drawHeightmap;
              terrain.heightmapMaximumLOD = this.ResolutionDivider;
            }
            terrain.drawHeightmap = this.DrawHeightmap;
            terrain.drawTreesAndFoliage = this.DrawFoliage;
            terrain.shadowCastingMode = this.Mode;
          }
        }
        if (!(bool) (UnityEngine.Object) lodiTerrain.MeshReplacement)
          return;
        lodiTerrain.MeshReplacement.SetActive(false);
      }
      else
      {
        terrain.shadowCastingMode = ShadowCastingMode.Off;
        terrain.drawHeightmap = false;
        terrain.drawTreesAndFoliage = false;
        terrain.collectDetailPatches = false;
        Transform transform = ((Component) terrain).transform.Find(((UnityEngine.Object) terrain).name);
        if (!(bool) (UnityEngine.Object) transform)
        {
          transform = UnityEngine.Object.Instantiate<GameObject>(this.MeshReplacement).transform;
          transform.name = ((UnityEngine.Object) terrain).name;
          transform.position = ((Component) terrain).transform.position;
          transform.SetParent(((Component) terrain).transform, true);
          lodiTerrain.MeshReplacement = transform.gameObject;
        }
        transform.gameObject.SetActive(true);
      }
    }
  }

  public void AssignAutoSettingsAsForLODLevel(int lodIndex, int lodCount, Component component)
  {
    Terrain terrain = component as Terrain;
    if ((UnityEngine.Object) terrain == (UnityEngine.Object) null)
      Debug.LogError((object) "[OPTIMIZERS] Given component for reference values is null or is not Terrain Component!");
    float valueForLodLevel = FLOD.GetValueForLODLevel(1f, 0.0f, (float) lodIndex, (float) lodCount);
    this.PixelError = (float) (int) Mathf.Lerp(terrain.heightmapPixelError + 22f, terrain.heightmapPixelError, valueForLodLevel);
    this.BasemapDistance = Mathf.Lerp(terrain.basemapDistance / 5f, terrain.basemapDistance / 1f, valueForLodLevel);
    this.DetailDistance = Mathf.Lerp(terrain.detailObjectDistance / 4f, terrain.detailObjectDistance, valueForLodLevel);
    this.DetailDensity = Mathf.Lerp(terrain.detailObjectDensity / 5f, terrain.detailObjectDensity, valueForLodLevel);
    this.TreeDistance = terrain.treeDistance;
    this.BillboardStart = terrain.treeBillboardDistance;
    this.TreeLODBias = 1f;
    this.DrawHeightmap = true;
    this.ResolutionDivider = 0;
    this.Mode = ShadowCastingMode.Off;
    this.DrawFoliage = false;
    if (lodIndex >= 1)
    {
      this.DrawFoliage = false;
      this.TreeLODBias = Mathf.Lerp(2f, 1f, valueForLodLevel);
      if (lodCount <= 3)
        this.PixelError = terrain.heightmapPixelError + 16f;
    }
    if (lodIndex >= 2)
    {
      this.ResolutionDivider = 1;
      this.PixelError = terrain.heightmapPixelError + 18f;
    }
    this.Name = "LOD" + (lodIndex + 2).ToString();
  }

  public void AssignSettingsAsForCulled(Component component)
  {
    FLOD.AssignDefaultCulledParams((ILODInstance) this);
    this.Disable = false;
    this.PixelError = 200f;
    this.BasemapDistance = 500f;
    this.DetailDistance = 0.0f;
    this.DetailDensity = 0.0f;
    this.TreeDistance = 0.0f;
    this.BillboardStart = 5f;
    this.DrawFoliage = false;
    this.Mode = ShadowCastingMode.Off;
    this.TreeLODBias = 1f;
    this.ResolutionDivider = 0;
    this.DrawHeightmap = false;
    this.Do = LODI_Terrain.EILODTerrainDisableMode.ModifyOnlyDrawParameters;
  }

  public void AssignSettingsAsForNearest(Component component)
  {
    FLOD.AssignDefaultNearestParams((ILODInstance) this);
    this.SetSameValuesAsComponent((Component) (component as Terrain));
  }

  public void AssignSettingsAsForHidden(Component component)
  {
    FLOD.AssignDefaultHiddenParams((ILODInstance) this);
    this.DrawFoliage = false;
    this.Mode = ShadowCastingMode.Off;
    this.TreeLODBias = 1f;
    this.ResolutionDivider = 0;
    this.DrawHeightmap = false;
    this.Do = LODI_Terrain.EILODTerrainDisableMode.ModifyOnlyDrawParameters;
  }

  public ILODInstance GetCopy() => this.MemberwiseClone() as ILODInstance;

  public void InterpolateBetween(ILODInstance lodA, ILODInstance lodB, float transitionToB)
  {
    FLOD.DoBaseInterpolation((ILODInstance) this, lodA, lodB, transitionToB);
    LODI_Terrain lodiTerrain1 = lodA as LODI_Terrain;
    LODI_Terrain lodiTerrain2 = lodB as LODI_Terrain;
    this.PixelError = Mathf.Lerp(lodiTerrain1.PixelError, lodiTerrain2.PixelError, transitionToB);
    this.BasemapDistance = Mathf.Lerp(lodiTerrain1.BasemapDistance, lodiTerrain2.BasemapDistance, transitionToB);
    this.DetailDistance = Mathf.Lerp(lodiTerrain1.DetailDistance, lodiTerrain2.DetailDistance, transitionToB);
    this.DetailDensity = Mathf.Lerp(lodiTerrain1.DetailDensity, lodiTerrain2.DetailDensity, transitionToB);
    this.TreeDistance = Mathf.Lerp(lodiTerrain1.TreeDistance, lodiTerrain2.TreeDistance, transitionToB);
    this.BillboardStart = Mathf.Lerp(lodiTerrain1.BillboardStart, lodiTerrain2.BillboardStart, transitionToB);
    this.TreeLODBias = Mathf.Lerp(lodiTerrain1.TreeLODBias, lodiTerrain2.TreeLODBias, transitionToB);
    this.ResolutionDivider = (int) Mathf.Lerp((float) lodiTerrain1.ResolutionDivider, (float) lodiTerrain2.ResolutionDivider, transitionToB);
    this.DrawFoliage = FLOD.BoolTransition(this.DrawFoliage, lodiTerrain1.DrawFoliage, lodiTerrain2.DrawFoliage, transitionToB);
    if ((double) transitionToB > 0.0)
      this.Mode = lodiTerrain2.Mode;
    this.DrawHeightmap = FLOD.BoolTransition(this.DrawHeightmap, lodiTerrain1.DrawHeightmap, lodiTerrain2.DrawHeightmap, transitionToB);
    this.MeshReplacement = (GameObject) FLOD.ObjectTransition((object) this.MeshReplacement, (object) lodiTerrain1.MeshReplacement, (object) lodiTerrain2.MeshReplacement, transitionToB);
  }

  public enum EILODTerrainDisableMode
  {
    [Tooltip("Modifying all parameters visible in the inspector window (beware if you using many terrains, changing all parameters is triggering some terrain reload operations which can be cpu heavy in big numbers)")] ModifyParameters,
    [Tooltip("This option will switch Enable / Disable terrain component and collider and doing mesh replacement")] NotModifyParameters,
    [Tooltip("Modifying just parameters like: Pixel Error, Draw Heightmap, Draw Foliage, Mode (Shadows)")] ModifyOnlyDrawParameters,
  }
}
