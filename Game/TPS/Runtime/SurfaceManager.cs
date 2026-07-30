// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SurfaceManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SurfaceManager : BattleSingletonBase<SurfaceManager>
{
  private Dictionary<GameObject, SurfaceIdentifierBase> m_ColliderSurfaceIdentifiersMap;
  private Dictionary<GameObject, bool> m_ColliderSurfaceAllowedMap;
  private ScriptableObjectGroup<int, SurfaceAsset> _surfaceGroup = new ScriptableObjectGroup<int, SurfaceAsset>();
  private List<SurfaceEntityData> _surfaceObjects;

  protected override void OnExit()
  {
    base.OnExit();
    this._surfaceGroup?.Unload();
  }

  protected void AddUpdateEvent()
  {
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
  }

  protected void RemoveUpdateEvent()
  {
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
  }

  protected virtual void Update(float timer) => this.UpdateRecycleSurfaceObject();

  public override void Init()
  {
    base.Init();
    this.AddUpdateEvent();
    this.m_ColliderSurfaceIdentifiersMap = new Dictionary<GameObject, SurfaceIdentifierBase>();
    this.m_ColliderSurfaceAllowedMap = new Dictionary<GameObject, bool>();
  }

  public override void UnInit()
  {
    this.RemoveUpdateEvent();
    base.UnInit();
  }

  public void SpawnEffect(
    int surfaceID,
    Vector3 position,
    Vector3 normal,
    GameObject collider,
    GameObject entityObject = null,
    bool playAudio = true,
    bool hitWeak = false,
    MaterialType materialType = MaterialType.Null)
  {
    if (surfaceID == 0 || QualityManager.SceneLevel < GraphicsQualityType.High)
      return;
    SurfaceAsset data = this.GetData(surfaceID);
    if ((UnityEngine.Object) data == (UnityEngine.Object) null)
      ResourceManager.LoadAsset<SurfaceAsset>(AssetPathUtility.GetSurfaceIDFullPath(surfaceID), (CallBack<SurfaceAsset>) (asset =>
      {
        this.AddData(surfaceID, asset);
        this.SpawnEffectInternal(asset, position, normal, collider, entityObject, playAudio, hitWeak, materialType);
      }));
    else
      this.SpawnEffectInternal(data, position, normal, collider, entityObject, playAudio, hitWeak, materialType);
  }

  public SurfaceAsset GetData(int id) => this._surfaceGroup?.GetData(id);

  public void AddData(int id, SurfaceAsset data) => this._surfaceGroup?.AddData(id, data);

  private void SpawnEffectInternal(
    SurfaceAsset asset,
    Vector3 position,
    Vector3 normal,
    GameObject collider,
    GameObject entityObject,
    bool playAudio,
    bool hitWeak,
    MaterialType hitMaterialType)
  {
    SurfaceIdentifierBase surfaceIdentifier = this.GetSurfaceIdentifier(collider);
    if (surfaceIdentifier is SceneSurfaceIdentifier sceneSurfaceIdentifier)
    {
      bool spawnDecals = true;
      SurfaceType surfaceType = this.GetSceneSurfaceType(sceneSurfaceIdentifier).Item1;
      if (playAudio)
        this.PlayAudio(surfaceType, entityObject, asset.id);
      List<SurfaceAsset.SurfaceData> decal = this.GetDecal(asset, collider, surfaceType, ref spawnDecals);
      // ISSUE: explicit non-virtual call
      if (decal != null && (decal.Count) > 0)
      {
        foreach (SurfaceAsset.SurfaceData data in decal)
          this.LoadDecalObject(data, position, normal);
      }
      List<SurfaceAsset.SurfaceData> sceneEffects = this.GetSceneEffects(asset, collider, surfaceType, ref spawnDecals);
      // ISSUE: explicit non-virtual call
      if (sceneEffects != null && (sceneEffects.Count) > 0)
      {
        foreach (SurfaceAsset.SurfaceData data in sceneEffects)
        {
          if (data != null)
            this.SpawnSurfaceEffect(data, position, collider, normal);
        }
      }
    }
    if (!(surfaceIdentifier is UnitSurfaceIdentifier unitSurfaceIdentifier))
      return;
    bool spawnDecals1 = true;
    MaterialType materialType1 = this.GetUnitSurfaceShowType(unitSurfaceIdentifier).Item1;
    MaterialType materialType2 = hitMaterialType != MaterialType.Null ? hitMaterialType : materialType1;
    if (playAudio)
      this.PlayAudio(materialType2, entityObject, asset.id, hitWeak);
    List<SurfaceAsset.SurfaceData> unitEffects = this.GetUnitEffects(asset, collider, materialType2, ref spawnDecals1);
    // ISSUE: explicit non-virtual call
    if (unitEffects == null || (unitEffects.Count) <= 0)
      return;
    foreach (SurfaceAsset.SurfaceData data in unitEffects)
      this.SpawnSurfaceEffect(data, position, collider, normal);
  }

  private void LoadDecalObject(SurfaceAsset.SurfaceData data, Vector3 position, Vector3 normal)
  {
    if (QualityManager.EffectLevel == EffectLevel.Low || normal.IsNaN())
      return;
    Quaternion rotation = Quaternion.AngleAxis(UnityEngine.Random.Range(0.0f, 360f), normal) * Quaternion.FromToRotation(Vector3.up, normal);
    Vector3 scale = data.Scale;
    float num = Vector3.Distance(position, Singleton<CameraManager>.instance.MainCamera.transform.position);
    FormulaCalculate.SurfaceScale.Distance = (double) num;
    FormulaCalculate.SurfaceScale.SurfaceBaseScale = (double) scale.x;
    float x = (float) FormulaCalculate.SurfaceScale.GetValue();
    FormulaCalculate.SurfaceScale.SurfaceBaseScale = (double) scale.y;
    float y = (float) FormulaCalculate.SurfaceScale.GetValue();
    FormulaCalculate.SurfaceScale.SurfaceBaseScale = (double) scale.z;
    float z = (float) FormulaCalculate.SurfaceScale.GetValue();
    scale = new Vector3(x, y, z);
    this.SpawnDecal(data.ResID, position, rotation, scale, data.FadeOut, data.Lifetime / 1000f, data.FadeoutTime / 1000f);
  }

  public SurfaceEntityData SpawnDecal(
    int resID,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    bool fadeOut,
    float lifeTime,
    float fadeoutTime,
    bool emittingTrail = false,
    CreateSurfaceSuccessCallback onShowEntity = null)
  {
    return QualityManager.SceneLevel < GraphicsQualityType.High ? (SurfaceEntityData) null : EntityExtension.ShowSurface(resID, (CreateSurfaceSuccessCallback) (decal =>
    {
      decal.transform.SetPositionAndRotation(position, rotation);
      decal.transform.localScale = scale;
      decal.RefreshDecal(resID, true, lifeTime, fadeoutTime);
      if (emittingTrail)
      {
        ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams();
        (emitParams).position = position;
        (emitParams).rotation3D = rotation.eulerAngles;
        decal.EmitParams(emitParams);
      }
      CreateSurfaceSuccessCallback surfaceSuccessCallback = onShowEntity;
      if (surfaceSuccessCallback == null)
        return;
      surfaceSuccessCallback(decal);
    }));
  }

  public void UnSpawnDecal(SurfaceEntityData decal)
  {
    if (decal == null)
      return;
    ((IReference) decal).Release();
  }

  private void SpawnSurfaceEffect(
    SurfaceAsset.SurfaceData data,
    Vector3 position,
    GameObject collider,
    Vector3 normal)
  {
    if (data == null)
      return;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = data.ResID,
      Position = position,
      Rotation = Quaternion.LookRotation(normal),
      Scale = data.Scale,
      Independent = true,
      ForceFollow = false,
      DurationTime = data.Lifetime / 1000f,
      FollowRotation = false
    };
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  private void PlayAudio(SurfaceType surfaceType, GameObject collider, int magazineIndex)
  {
    Singleton<AudioManager>.instance.PlayBeUnitVoiceSwitchSurfaceType(61250112, 16100038, surfaceType, collider, magazineIndex);
  }

  private void PlayAudio(
    MaterialType materialType,
    GameObject collider,
    int magazineIndex,
    bool hitWeak)
  {
    int hitAudioId = SurfaceManager.GetHitAudioID(collider.TryGetBeUnit(), hitWeak);
    if (hitAudioId == 0)
      return;
    Singleton<AudioManager>.instance.PlayBeUnitVoiceSwitchMaterial(hitAudioId, 16100038, materialType, collider, magazineIndex);
  }

  private static int GetHitAudioID(BeUnit beUnit, bool hitWeak)
  {
    int hitAudioId;
    switch (beUnit)
    {
      case EnemyUnit _:
        hitAudioId = hitWeak ? 61250446 : 61250113;
        break;
      case CharacterUnit _:
        hitAudioId = 61250460;
        break;
      case AlliedUnit _:
        hitAudioId = 61250461;
        break;
      default:
        hitAudioId = 0;
        break;
    }
    return hitAudioId;
  }

  public SurfaceIdentifierBase GetSurfaceIdentifier(GameObject collider)
  {
    if ((UnityEngine.Object) collider == (UnityEngine.Object) null)
      return (SurfaceIdentifierBase) null;
    SurfaceIdentifierBase surfaceIdentifier;
    if (!this.m_ColliderSurfaceIdentifiersMap.TryGetValue(collider, out surfaceIdentifier))
    {
      surfaceIdentifier = collider.GetComponent<SurfaceIdentifierBase>();
      if ((UnityEngine.Object) surfaceIdentifier == (UnityEngine.Object) null)
      {
        surfaceIdentifier = collider.GetComponentInChildren<SurfaceIdentifierBase>();
        if ((UnityEngine.Object) surfaceIdentifier == (UnityEngine.Object) null)
          surfaceIdentifier = collider.GetComponentInParent<SurfaceIdentifierBase>();
      }
      if ((UnityEngine.Object) surfaceIdentifier == (UnityEngine.Object) null)
        return (SurfaceIdentifierBase) null;
      this.m_ColliderSurfaceIdentifiersMap.Add(collider, surfaceIdentifier);
      if ((UnityEngine.Object) surfaceIdentifier != (UnityEngine.Object) null && !this.m_ColliderSurfaceAllowedMap.ContainsKey(collider))
        this.m_ColliderSurfaceAllowedMap.Add(collider, surfaceIdentifier.AllowDecals);
    }
    return surfaceIdentifier;
  }

  public (SurfaceType, Color) GetSceneSurfaceType(SceneSurfaceIdentifier sceneSurfaceIdentifier)
  {
    if (!((UnityEngine.Object) sceneSurfaceIdentifier != (UnityEngine.Object) null))
      return (SurfaceType.Null, Color.black);
    return sceneSurfaceIdentifier.flag != SurfaceType.Null ? (sceneSurfaceIdentifier.flag, sceneSurfaceIdentifier.Color) : (SurfaceType.Metal, Color.black);
  }

  public (MaterialType, Color) GetUnitSurfaceType(UnitSurfaceIdentifier unitSurfaceIdentifier)
  {
    if (!((UnityEngine.Object) unitSurfaceIdentifier != (UnityEngine.Object) null))
      return (MaterialType.Null, Color.black);
    return unitSurfaceIdentifier.flag != MaterialType.Null ? (unitSurfaceIdentifier.flag, unitSurfaceIdentifier.Color) : (MaterialType.Flesh, Color.black);
  }

  public (MaterialType, Color) GetUnitSurfaceShowType(UnitSurfaceIdentifier unitSurfaceIdentifier)
  {
    if (!((UnityEngine.Object) unitSurfaceIdentifier != (UnityEngine.Object) null))
      return (MaterialType.Null, Color.black);
    return unitSurfaceIdentifier.flag != MaterialType.Null ? (unitSurfaceIdentifier.show, unitSurfaceIdentifier.Color) : (MaterialType.Flesh, Color.black);
  }

  private List<SurfaceAsset.SurfaceData> GetUnitEffects(
    SurfaceAsset asset,
    GameObject collider,
    MaterialType materialType,
    ref bool spawnDecals)
  {
    spawnDecals = this.ShouldSpawn(collider);
    return this.GetUnitEffects(asset, materialType, ref spawnDecals);
  }

  private List<SurfaceAsset.SurfaceData> GetSceneEffects(
    SurfaceAsset asset,
    GameObject collider,
    SurfaceType surfaceType,
    ref bool spawnDecals)
  {
    spawnDecals = this.ShouldSpawn(collider);
    return this.GetSceneEffects(asset, surfaceType, ref spawnDecals);
  }

  private List<SurfaceAsset.SurfaceData> GetDecal(
    SurfaceAsset asset,
    GameObject collider,
    SurfaceType surfaceType,
    ref bool spawnDecals)
  {
    spawnDecals = this.ShouldSpawn(collider);
    return this.GetSceneDecal(asset, surfaceType, ref spawnDecals);
  }

  private List<SurfaceAsset.SurfaceData> GetUnitEffects(
    SurfaceAsset asset,
    MaterialType materialType,
    ref bool spawnDecals)
  {
    if ((UnityEngine.Object) asset == (UnityEngine.Object) null)
      return (List<SurfaceAsset.SurfaceData>) null;
    if (!spawnDecals)
      return (List<SurfaceAsset.SurfaceData>) null;
    List<SurfaceAsset.SurfaceData> effectData = (List<SurfaceAsset.SurfaceData>) null;
    return !asset.GetUnitEffect(materialType, ref effectData) ? (List<SurfaceAsset.SurfaceData>) null : effectData;
  }

  private List<SurfaceAsset.SurfaceData> GetSceneEffects(
    SurfaceAsset asset,
    SurfaceType materialType,
    ref bool spawnDecals)
  {
    if ((UnityEngine.Object) asset == (UnityEngine.Object) null)
      return (List<SurfaceAsset.SurfaceData>) null;
    if (!spawnDecals)
      return (List<SurfaceAsset.SurfaceData>) null;
    List<SurfaceAsset.SurfaceData> effectData = (List<SurfaceAsset.SurfaceData>) null;
    return !asset.GetOtherEffect(materialType, ref effectData) ? (List<SurfaceAsset.SurfaceData>) null : effectData;
  }

  private List<SurfaceAsset.SurfaceData> GetSceneDecal(
    SurfaceAsset asset,
    SurfaceType surfaceType,
    ref bool spawnDecals)
  {
    if ((UnityEngine.Object) asset == (UnityEngine.Object) null)
      return (List<SurfaceAsset.SurfaceData>) null;
    if (!spawnDecals)
      return (List<SurfaceAsset.SurfaceData>) null;
    List<SurfaceAsset.SurfaceData> decalData = (List<SurfaceAsset.SurfaceData>) null;
    return !asset.GetDecal(surfaceType, ref decalData) ? (List<SurfaceAsset.SurfaceData>) null : decalData;
  }

  private bool ShouldSpawn(GameObject collider)
  {
    bool flag;
    return !((UnityEngine.Object) collider == (UnityEngine.Object) null) && this.m_ColliderSurfaceAllowedMap.TryGetValue(collider, out flag) && flag;
  }

  public void AddRecycleSurfaceObject(SurfaceEntityData surfaceObject)
  {
    if (this._surfaceObjects == null)
      this._surfaceObjects = new List<SurfaceEntityData>();
    this._surfaceObjects.Add(surfaceObject);
  }

  private void UpdateRecycleSurfaceObject()
  {
    if (this._surfaceObjects == null)
      return;
    for (int index = this._surfaceObjects.Count - 1; index >= 0; --index)
    {
      SurfaceEntityData surfaceObject = this._surfaceObjects[index];
      if (surfaceObject != null)
        ((IReference) surfaceObject).Release();
    }
    this._surfaceObjects.Clear();
  }
}
