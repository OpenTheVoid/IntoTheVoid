// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DamagePerformanceManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DamagePerformanceManager : BattleSingletonBase<DamagePerformanceManager>
{
  private Queue<DamageProcessInfo> m_AllPerformanceInfo;
  private readonly DamagePerformanceFunc[] m_PerformanceFuncArray = new DamagePerformanceFunc[6]
  {
    new DamagePerformanceFunc(DamagePerformanceManager.BeUnitBeHitEffectFunc),
    new DamagePerformanceFunc(DamagePerformanceManager.BeHitEffectFunc),
    new DamagePerformanceFunc(DamagePerformanceManager.DecalFunc),
    new DamagePerformanceFunc(DamagePerformanceManager.WeaknessEffectFunc),
    new DamagePerformanceFunc(DamagePerformanceManager.EnvHitDecalFunc),
    new DamagePerformanceFunc(DamagePerformanceManager.EnvHitEffectFunc)
  };
  private List<GameSettingManager.GameSettingFieldObserver> m_Observers;
  private static bool isHideBeHitEffect;
  private int MaxCountPerFrame = 30;
  private static EffectLevel m_EffectLevel;
  private static readonly List<Material> _batchMaterials = new List<Material>();
  private static readonly List<Color> _batchStartColors = new List<Color>();
  private static readonly List<Color> _batchTargetColors = new List<Color>();
  private static readonly List<float> _batchStartStrengths = new List<float>();
  private static readonly List<float> _batchTargetStrengths = new List<float>();
  private const float hitDuration = 0.1f;
  private const float hitStrength = 1f;
  private const float restoreDuration = 0.1f;

  public override void Init()
  {
    base.Init();
    this.m_AllPerformanceInfo = new Queue<DamageProcessInfo>();
    if (this.m_Observers == null)
      this.m_Observers = IPool<GameSettingManager.GameSettingFieldObserver>.Get();
    this.m_Observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.GamePlay, 7, (Action<object>) (value => DamagePerformanceManager.isHideBeHitEffect = (bool) value)));
    this.m_Observers.Add(Singleton<GameSettingManager>.GetInstance().ObserveSettingField(GameSettingTag.Graphic, 12, (Action<object>) (value =>
    {
      DamagePerformanceManager.m_EffectLevel = (EffectLevel) value;
      switch (DamagePerformanceManager.m_EffectLevel)
      {
        case EffectLevel.Low:
          this.MaxCountPerFrame = 10;
          break;
        case EffectLevel.Middle:
          this.MaxCountPerFrame = 30;
          break;
        case EffectLevel.High:
          this.MaxCountPerFrame = int.MaxValue;
          break;
      }
    })));
  }

  public override void UnInit()
  {
    base.UnInit();
    this.Clear();
    this.m_AllPerformanceInfo = (Queue<DamageProcessInfo>) null;
    MaterialAnimationManager.ClearAllAnimations();
    if (this.m_Observers == null)
      return;
    foreach (GameSettingManager.GameSettingFieldObserver observer in this.m_Observers)
      observer?.Release();
    IPool<GameSettingManager.GameSettingFieldObserver>.Release(this.m_Observers);
    this.m_Observers = (List<GameSettingManager.GameSettingFieldObserver>) null;
  }

  public override void OnEnter()
  {
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
  }

  protected override void OnExit()
  {
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
    this.Clear();
  }

  public void Add(DamageProcessInfo damageInfo)
  {
    if (damageInfo.IsDot)
      return;
    damageInfo.Use();
    this.m_AllPerformanceInfo.Enqueue(damageInfo);
  }

  private void Update(float timer)
  {
    MaterialAnimationManager.UpdateAnimations(timer);
    if (this.m_AllPerformanceInfo == null)
    {
      LogManager.LogError("DamagePerformanceManager异常：m_AllPerformanceInfo为空");
    }
    else
    {
      int count = this.m_AllPerformanceInfo.Count;
      for (int index = 0; index < count; ++index)
      {
        DamageProcessInfo damageInfo = this.m_AllPerformanceInfo.Dequeue();
        if (index < this.MaxCountPerFrame)
        {
          foreach (DamagePerformanceFunc performanceFunc in this.m_PerformanceFuncArray)
            performanceFunc(damageInfo);
        }
        damageInfo.Recycle();
      }
    }
  }

  private void Clear()
  {
    if (this.m_AllPerformanceInfo == null)
      return;
    while (this.m_AllPerformanceInfo.Count > 0)
      this.m_AllPerformanceInfo.Dequeue().Recycle();
    this.m_AllPerformanceInfo.Clear();
  }

  public static void ExecuteHurtBoxHitAnimationWithUnitManagement(
    SkinRendererGroup skinRenderGroup,
    string[] glossPrefabName,
    int[] colorIndexArray)
  {
    List<DamagePerformanceManager.MaterialBatchData> cachedMaterialBatch = IPool<DamagePerformanceManager.MaterialBatchData>.Get();
    if (!DamagePerformanceManager.CollectMaterialsForAnimation(skinRenderGroup, glossPrefabName, colorIndexArray, ref cachedMaterialBatch))
    {
      IPool<DamagePerformanceManager.MaterialBatchData>.Release(cachedMaterialBatch);
    }
    else
    {
      DamagePerformanceManager.ExecuteRimFlashAnimation(cachedMaterialBatch, 1f, 0.1f, 0.1f);
      IPool<DamagePerformanceManager.MaterialBatchData>.Release(cachedMaterialBatch);
    }
  }

  private static void ExecuteRimFlashAnimation(
    List<DamagePerformanceManager.MaterialBatchData> materialBatch,
    float hitStrength,
    float hitDuration,
    float restoreDuration)
  {
    if (materialBatch.Count == 0)
      return;
    List<Material> materialsForCallback = IPool<Material>.Get();
    List<Color> originalColorsForCallback = IPool<Color>.Get();
    List<Material> materialList = IPool<Material>.Get();
    List<Color> list = IPool<Color>.Get();
    materialsForCallback.Clear();
    originalColorsForCallback.Clear();
    materialList.Clear();
    list.Clear();
    foreach (DamagePerformanceManager.MaterialBatchData materialBatchData in materialBatch)
    {
      if ((UnityEngine.Object) materialBatchData.Material != (UnityEngine.Object) null)
      {
        materialsForCallback.Add(materialBatchData.Material);
        originalColorsForCallback.Add(materialBatchData.OriginalColor);
        materialList.Add(materialBatchData.Material);
        list.Add(DamagePerformanceManager.GetGlossColor(materialBatchData.ColorIndex));
      }
    }
    if (materialList.Count == 0)
    {
      IPool<Material>.Release(materialsForCallback);
      IPool<Color>.Release(originalColorsForCallback);
      IPool<Material>.Release(materialList);
      IPool<Color>.Release(list);
    }
    else
    {
      for (int index = 0; index < materialList.Count; ++index)
        materialList[index].SetColor(MaterialDataManager.RimColor, list[index]);
      IPool<Color>.Release(list);
      MaterialAnimationManager.CreateFloatSequenceAnimation((IList<Material>) materialList, MaterialDataManager.RimStrength, 0.0f, hitStrength, hitDuration, restoreDuration, (Action) (() =>
      {
        for (int index = 0; index < materialsForCallback.Count; ++index)
        {
          if ((UnityEngine.Object) materialsForCallback[index] != (UnityEngine.Object) null)
            materialsForCallback[index].SetColor(MaterialDataManager.RimColor, originalColorsForCallback[index]);
        }
        IPool<Material>.Release(materialsForCallback);
        IPool<Color>.Release(originalColorsForCallback);
      }));
      IPool<Material>.Release(materialList);
    }
  }

  public static void CreateHitAnimationsImmediate(
    List<DamagePerformanceManager.MaterialBatchData> materialBatch,
    float hitStrength,
    float hitDuration)
  {
    if (materialBatch.Count == 0)
      return;
    DamagePerformanceManager._batchMaterials.Clear();
    DamagePerformanceManager._batchStartColors.Clear();
    DamagePerformanceManager._batchTargetColors.Clear();
    DamagePerformanceManager._batchStartStrengths.Clear();
    DamagePerformanceManager._batchTargetStrengths.Clear();
    foreach (DamagePerformanceManager.MaterialBatchData materialBatchData in materialBatch)
    {
      DamagePerformanceManager._batchMaterials.Add(materialBatchData.Material);
      DamagePerformanceManager._batchStartColors.Add(materialBatchData.OriginalColor);
      DamagePerformanceManager._batchTargetColors.Add(DamagePerformanceManager.GetGlossColor(materialBatchData.ColorIndex));
      DamagePerformanceManager._batchStartStrengths.Add(materialBatchData.OriginalStrength);
      DamagePerformanceManager._batchTargetStrengths.Add(hitStrength);
    }
    MaterialAnimationManager.CreateColorAnimationBatch((IList<Material>) DamagePerformanceManager._batchMaterials, MaterialDataManager.RimColor, (IList<Color>) DamagePerformanceManager._batchStartColors, (IList<Color>) DamagePerformanceManager._batchTargetColors, hitDuration);
    MaterialAnimationManager.CreateFloatAnimationBatch((IList<Material>) DamagePerformanceManager._batchMaterials, MaterialDataManager.RimStrength, (IList<float>) DamagePerformanceManager._batchStartStrengths, (IList<float>) DamagePerformanceManager._batchTargetStrengths, hitDuration);
  }

  public static void CreateRestoreAnimationsImmediate(
    List<DamagePerformanceManager.MaterialBatchData> materialBatch,
    float restoreDuration)
  {
    if (materialBatch.Count == 0)
      return;
    DamagePerformanceManager._batchMaterials.Clear();
    DamagePerformanceManager._batchStartColors.Clear();
    DamagePerformanceManager._batchTargetColors.Clear();
    DamagePerformanceManager._batchStartStrengths.Clear();
    DamagePerformanceManager._batchTargetStrengths.Clear();
    foreach (DamagePerformanceManager.MaterialBatchData materialBatchData in materialBatch)
    {
      if (!((UnityEngine.Object) materialBatchData.Material == (UnityEngine.Object) null))
      {
        DamagePerformanceManager._batchMaterials.Add(materialBatchData.Material);
        DamagePerformanceManager._batchStartColors.Add(materialBatchData.Material.GetColor(MaterialDataManager.RimColor));
        DamagePerformanceManager._batchTargetColors.Add(materialBatchData.OriginalColor);
        DamagePerformanceManager._batchStartStrengths.Add(materialBatchData.Material.GetFloat(MaterialDataManager.RimStrength));
        DamagePerformanceManager._batchTargetStrengths.Add(materialBatchData.OriginalStrength);
      }
    }
    MaterialAnimationManager.CreateColorAnimationBatch((IList<Material>) DamagePerformanceManager._batchMaterials, MaterialDataManager.RimColor, (IList<Color>) DamagePerformanceManager._batchStartColors, (IList<Color>) DamagePerformanceManager._batchTargetColors, restoreDuration);
    MaterialAnimationManager.CreateFloatAnimationBatch((IList<Material>) DamagePerformanceManager._batchMaterials, MaterialDataManager.RimStrength, (IList<float>) DamagePerformanceManager._batchStartStrengths, (IList<float>) DamagePerformanceManager._batchTargetStrengths, restoreDuration);
  }

  public static void ExecuteHurtBoxHitAnimation(
    SkinRendererGroup skinRenderGroup,
    DamageProcessInfo damageInfo,
    string[] glossPrefabName,
    int[] colorIndexArray)
  {
    DamagePerformanceManager.ExecuteHurtBoxHitAnimationWithUnitManagement(skinRenderGroup, glossPrefabName, colorIndexArray);
  }

  public static bool CollectMaterialsForAnimation(
    SkinRendererGroup skinRenderGroup,
    string[] boneNames,
    int[] colorIndexArray,
    ref List<DamagePerformanceManager.MaterialBatchData> cachedMaterialBatch)
  {
    if (skinRenderGroup?.SkinRenderDic == null || boneNames == null || colorIndexArray == null || boneNames.Length != colorIndexArray.Length)
      return false;
    int count = cachedMaterialBatch.Count;
    for (int index = 0; index < boneNames.Length; ++index)
    {
      string boneName = boneNames[index];
      int colorIndex = colorIndexArray[index];
      List<SkinRender> skinRenderList;
      if (boneName != null && skinRenderGroup.SkinRenderDic.TryGetValue(boneName, out skinRenderList) && skinRenderList != null && skinRenderList.Count != 0)
      {
        foreach (SkinRender skinRender in skinRenderList)
        {
          if (skinRender != null)
          {
            List<MaterialData> matBalls = skinRender.GetMatBalls();
            if (matBalls != null)
            {
              foreach (MaterialData materialData in matBalls)
              {
                if (!((UnityEngine.Object) materialData?.Material == (UnityEngine.Object) null))
                {
                  Material material = materialData.Material;
                  if (material.HasProperty(MaterialDataManager.RimColor) && material.HasProperty(MaterialDataManager.RimStrength))
                    cachedMaterialBatch.Add(new DamagePerformanceManager.MaterialBatchData()
                    {
                      Material = material,
                      OriginalColor = materialData.OriginalRimColor,
                      OriginalStrength = materialData.OriginalStrength,
                      ColorIndex = colorIndex
                    });
                }
              }
            }
          }
        }
      }
    }
    return cachedMaterialBatch.Count > count;
  }

  private static void BatchCreateRestoreAnimations(
    List<DamagePerformanceManager.MaterialBatchData> materialBatch,
    float restoreDuration)
  {
    foreach (DamagePerformanceManager.MaterialBatchData materialBatchData in materialBatch)
    {
      if (!((UnityEngine.Object) materialBatchData.Material == (UnityEngine.Object) null))
      {
        Color color = materialBatchData.Material.GetColor(MaterialDataManager.RimColor);
        float startValue = materialBatchData.Material.GetFloat(MaterialDataManager.RimStrength);
        MaterialAnimationManager.CreateColorAnimation(materialBatchData.Material, MaterialDataManager.RimColor, color, materialBatchData.OriginalColor, restoreDuration);
        MaterialAnimationManager.CreateFloatAnimation(materialBatchData.Material, MaterialDataManager.RimStrength, startValue, materialBatchData.OriginalStrength, restoreDuration);
      }
    }
  }

  private static Color GetGlossColor(int index)
  {
    Color[] attachPointGlossColor = GameConfigUtilities.AttachPointGlossColor;
    float[] pointGlossIntensity = GameConfigUtilities.AttachPointGlossIntensity;
    if (attachPointGlossColor == null || pointGlossIntensity == null || index >= attachPointGlossColor.Length || index >= pointGlossIntensity.Length)
      return Color.red;
    Color color = attachPointGlossColor[index];
    float p = pointGlossIntensity[index];
    return new Color(color.r * Mathf.Pow(2f, p), color.g * Mathf.Pow(2f, p), color.b * Mathf.Pow(2f, p));
  }

  private static void BeUnitBeHitEffectFunc(DamageProcessInfo damageInfo)
  {
    damageInfo.Receiver?.BeHit(damageInfo);
    damageInfo.Receiver?.PerformanceHitAttachPoint(damageInfo);
  }

  private static void BeHitEffectFunc(DamageProcessInfo damageInfo)
  {
    if (!damageInfo.HasFlag(DamagePerformanceFlag.BeHitEffect) || DamagePerformanceManager.isHideBeHitEffect || (UnityEngine.Object) damageInfo.hurtBox == (UnityEngine.Object) null || damageInfo.performanceInfo.EffectData.effectID == 0 || !Util.IsPossiblyVisible(Singleton<CameraManager>.instance.MainCamera, damageInfo.hurtBox.hitPoint, 1.2f))
      return;
    FollowEffectData effectData = damageInfo.performanceInfo.EffectData with
    {
      position = damageInfo.hurtBox.hitPoint
    };
    damageInfo.performanceInfo.EffectData = effectData;
    EffectTools.CreateBeHitEffect(damageInfo);
  }

  private static void DecalFunc(DamageProcessInfo damageInfo)
  {
    if (!damageInfo.HasFlag(DamagePerformanceFlag.Decal) || DamagePerformanceManager.m_EffectLevel == EffectLevel.Low || DamagePerformanceManager.isHideBeHitEffect)
      return;
    EffectTools.CreateDecal(damageInfo);
  }

  private static void WeaknessEffectFunc(DamageProcessInfo damageInfo)
  {
    if (!damageInfo.HasFlag(DamagePerformanceFlag.WeaknessEffect) || DamagePerformanceManager.isHideBeHitEffect || damageInfo.HasFlag(DamageFlag.DontPlayWeaknessEffects) || (UnityEngine.Object) damageInfo.hurtBox == (UnityEngine.Object) null)
      return;
    Vector3 hitPoint = damageInfo.hurtBox.hitPoint;
    if (hitPoint.Equals(Vector3.zero) || hitPoint.Equals(new Vector3()) || !Util.IsPossiblyVisible(Singleton<CameraManager>.instance.MainCamera, hitPoint, 1.2f))
      return;
    float scale = damageInfo.hurtBox.TryGetOwnerBeObject().GetBeHitEffectScale();
    EntityExtension.ShowCommonEntity(GameConfigUtilities.WeaknessHitEffect[0], (TPSFramework.CreateBeObjectSuccessCallback) (beHitEff =>
    {
      beHitEff.transform.position = hitPoint;
      beHitEff.transform.localScale = scale * Vector3.one;
      Timing.CallDelayed(1f, (Action) (() => EntityExtension.HideCommonEntity((BaseObject) beHitEff)));
    }));
  }

  private static void EnvHitEffectFunc(DamageProcessInfo damageInfo)
  {
    if (!damageInfo.HasFlag(DamagePerformanceFlag.EnvHitEffect) || DamagePerformanceManager.isHideBeHitEffect)
      return;
    int effectId = damageInfo.performanceInfo.EffectData.effectID;
    if (effectId == 0)
      return;
    Vector3 position = damageInfo.performanceInfo.EffectData.position;
    if (!Util.IsPossiblyVisible(Singleton<CameraManager>.instance.MainCamera, position, 1.2f))
      return;
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = effectId;
    effectCompose.Position = position;
    ref EffectCompose local1 = ref effectCompose;
    FollowEffectData effectData = damageInfo.performanceInfo.EffectData;
    Quaternion rotation = effectData.rotation;
    local1.Rotation = rotation;
    ref EffectCompose local2 = ref effectCompose;
    effectData = damageInfo.performanceInfo.EffectData;
    Vector3 scale = effectData.scale;
    local2.Scale = scale;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.DurationTime = 1f;
    effectCompose.FollowRotation = false;
    ref EffectCompose local3 = ref effectCompose;
    effectData = damageInfo.performanceInfo.EffectData;
    BeUnit caster = effectData.Caster;
    local3.OriginalCreator = caster;
    EffectCompose compose = effectCompose;
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
  }

  private static void EnvHitDecalFunc(DamageProcessInfo damageInfo)
  {
    if (!damageInfo.HasFlag(DamagePerformanceFlag.EnvHitDecal) || DamagePerformanceManager.isHideBeHitEffect)
      return;
    PerformanceInfo performanceInfo = damageInfo.performanceInfo;
    FollowEffectData effectData = performanceInfo.EffectData;
    Vector3 position1 = effectData.position;
    if (!Util.IsPossiblyVisible(Singleton<CameraManager>.instance.MainCamera, position1, 1.2f))
      return;
    SurfaceManager instance = Singleton<SurfaceManager>.instance;
    int surfaceId = performanceInfo.SurfaceID;
    Vector3 position2 = position1;
    effectData = performanceInfo.EffectData;
    Vector3 normal = effectData.rotation * Vector3.forward;
    effectData = performanceInfo.EffectData;
    GameObject forceFollowObject1 = effectData.forceFollowObject;
    effectData = performanceInfo.EffectData;
    GameObject forceFollowObject2 = effectData.forceFollowObject;
    int num = damageInfo.HasFlag(DamageFlag.PlayDecalAudio) ? 1 : 0;
    instance.SpawnEffect(surfaceId, position2, normal, forceFollowObject1, forceFollowObject2, num != 0);
  }

  public struct MaterialBatchData
  {
    public Material Material;
    public Color OriginalColor;
    public float OriginalStrength;
    public int ColorIndex;
  }
}
