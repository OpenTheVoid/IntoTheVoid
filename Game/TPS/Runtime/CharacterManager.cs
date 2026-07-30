// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CharacterManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR;
using CODEROR.Scripts.Manager;
using GameFramework;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using TPS.Lua;
using TPS.RunTime.Battle;
using TPS.UI;
using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace TPS.RunTime;

public class CharacterManager : BeUnitManager<CharacterUnit, CharacterManager>
{
  private const string AccessoryConfigHidePath = "Assets/ABResources/Data/Scriptables/CommonAccessoryData/CommonAccessoryHideConfig.asset";
  private AccessoryConfig m_AccessoryHideConfig;
  private const string CLOAK_LOAD_MATERIAL = "CloakLoadMaterial";
  private const float DEFAULT_TIMEOUT_SECONDS = 5f;
  private readonly Dictionary<Transform, Material> cloak2MatDict = new Dictionary<Transform, Material>();
  private static readonly int[] CommonAccessoryIndexArray = new int[5]
  {
    10,
    9,
    11,
    12,
    13
  };
  public const int HelmetIndex = 10;
  public const int CircletIndex = 11;
  public const int AfterimageIndex = 12;
  public const int SuspensionIndex = 13;
  public const int PhantomIndex = 14;
  public const int WingIndex = 15;
  public const int CloakIndex = 9;
  public const int TailIndex = 9;
  private const string CommonAccessoryConfigPath = "Assets/ABResources/Data/Scriptables/CommonAccessoryData/CommonAccessoryConfig.asset";
  private CommonAccessoryConfigAsset m_commonAccConfigAsset;
  public int code_version = 1;
  private readonly ScriptableObjectGroup<string, CharacterAsset> _characterAssetGroup = new ScriptableObjectGroup<string, CharacterAsset>();
  private bool hasDefeat;
  protected Dictionary<int, WeaponAsset> WeaponAssetGroup;
  private static int MaxAccessoryCount = 7;
  private LoadCtrl accessoryLoadCtrl;
  private static readonly string PET_LIGHT_NAME = "PetLightEffectObj";
  private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");
  private LoadCtrl weaponLoadCtrl;
  public static int MaxWeaponCount = 5;
  public readonly List<string> ClearParticalNodeNameList = new List<string>()
  {
    "WeaponFX",
    "WeaponFX2",
    "WeaponFX3",
    "WeaponFX4",
    "WeaponFX5",
    "WeaponFX6",
    "WeaponFX7",
    "WeaponFX8"
  };

  private AccessoryConfig accessoryHideConfig
  {
    get
    {
      if ((bool) (UnityEngine.Object) this.m_AccessoryHideConfig)
        return this.m_AccessoryHideConfig;
      this.m_AccessoryHideConfig = ResourceManager.LoadAssetSync<AccessoryConfig>("Assets/ABResources/Data/Scriptables/CommonAccessoryData/CommonAccessoryHideConfig.asset");
      return this.m_AccessoryHideConfig;
    }
  }

  private static string GetAccessoryLodPath(int resID, LODGroup lodGroup, out bool isLodPath)
  {
    isLodPath = false;
    if (resID == 0)
    {
      LogManager.LogError("@策划 [RESLoad] error id == 0");
      return "";
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(resID, ref path))
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] not find @id:{0}", resID));
    if (string.IsNullOrEmpty(path))
    {
      LogManager.LogError (GameFramework.Utility.Text.Format<int>("@策划 [RESLoad] path is empty  @id:{0}", resID));
      return "";
    }
    string resFullPath = AssetPathUtility.GetResFullPath(path);
    if (!(bool) (UnityEngine.Object) lodGroup)
      return resFullPath;
    string stringPath = CharacterManager.EnsureLODPath(resFullPath);
    bool flag = ResourceManager.HasAsset(stringPath);
    isLodPath = flag;
    return !flag ? resFullPath : stringPath;
  }

  private static string EnsureLODPath(string originalPath)
  {
    if (string.IsNullOrEmpty(originalPath))
    {
      Debug.LogWarning((object) "原始路径为空或null");
      return originalPath;
    }
    if (originalPath.EndsWith("LOD.prefab", StringComparison.OrdinalIgnoreCase) || !originalPath.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
      return originalPath;
    string withoutExtension = Path.GetFileNameWithoutExtension(originalPath);
    string directoryName = Path.GetDirectoryName(originalPath);
    string path2 = withoutExtension + "_LOD.prefab";
    return string.IsNullOrEmpty(directoryName) ? path2 : Path.Combine(directoryName, path2).Replace('\\', '/');
  }

  private static void SkinnedMeshAdd2LodGroup(LODGroup lodGroup, Transform loadObj)
  {
    if (!(bool) (UnityEngine.Object) lodGroup || !(bool) (UnityEngine.Object) loadObj)
      return;
    int childCount = loadObj.childCount;
    if (childCount <= 1)
      return;
    LOD[] loDs = lodGroup.GetLODs();
    if (loDs == null || loDs.Length == 0)
      return;
    for (int index1 = 0; index1 < childCount; ++index1)
    {
      Transform child = loadObj.GetChild(index1);
      SkinnedMeshRenderer component = child.GetComponent<SkinnedMeshRenderer>();
      if ((bool) (UnityEngine.Object) component)
      {
        int index2 = !child.name.EndsWith("LOD2") ? (!child.name.EndsWith("LOD3") ? 0 : 2) : 1;
        if (index2 < loDs.Length)
        {
          LOD lod = loDs[index2];
          List<Renderer> rendererList = new List<Renderer>((IEnumerable<Renderer>) (lod.renderers ?? new Renderer[0]));
          if (!rendererList.Contains((Renderer) component))
          {
            rendererList.Add((Renderer) component);
            lod.renderers = rendererList.ToArray();
            loDs[index2] = lod;
          }
        }
      }
    }
    lodGroup.SetLODs(loDs);
    lodGroup.RecalculateBounds();
  }

  private bool ValidateAccessoryChangeParameters(
    Transform charaObj,
    int suitID,
    int accShtID,
    bool isCommonAcc,
    Action<Transform> callBack)
  {
    if (!(bool) (UnityEngine.Object) charaObj)
    {
      LogManager.LogError("error:[替换饰品失败] 角色不存在");
      if (callBack != null)
        callBack((Transform) null);
      return false;
    }
    if (suitID <= 0)
    {
      LogManager.LogError($"error:[替换饰品失败] suitID <= 0 {suitID}");
      if (callBack != null)
        callBack((Transform) null);
      return false;
    }
    if (accShtID <= 0)
    {
      LogManager.LogError($"error:[替换饰品失败] AccessoryResID <= 0 {accShtID}");
      if (callBack != null)
        callBack((Transform) null);
      return false;
    }
    if (!isCommonAcc)
    {
      if (Singleton<ExcelDataLoader>.instance.Get<FrameSuitSht>(suitID) != null)
        return true;
      LogManager.LogError($"error:[替换饰品失败] Cant Get FrameAccessorySht By ID： {accShtID}");
      if (callBack != null)
        callBack((Transform) null);
      return false;
    }
    FrameCommonAccessorySht commonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(accShtID);
    if (commonAccessorySht == null)
    {
      LogManager.LogError($"error:[替换饰品失败] Cant Get FrameCommonAccessorySht By ID： {accShtID}");
      if (callBack != null)
        callBack((Transform) null);
      return false;
    }
    if (commonAccessorySht.ResID > 0)
      return true;
    if (callBack != null)
      callBack((Transform) null);
    return false;
  }

  private CommonAccessoryType? ResolveCommonAccessorySubType(int accessoryType)
  {
    if (accessoryType <= 0)
      return new CommonAccessoryType?();
    CommonAccessoryType commonAccessoryType = this.AccessoryType2CommonAccessoryType((AccessoryType) accessoryType);
    switch (commonAccessoryType)
    {
      case CommonAccessoryType.Null:
      case CommonAccessoryType.MaxCount:
        return new CommonAccessoryType?();
      default:
        return new CommonAccessoryType?(commonAccessoryType);
    }
  }

  private AccessorySlotConfig GetCommonAccessorySlotConfig(
    int suitID,
    int accessoryIndex,
    int accessoryType)
  {
    CommonAccessoryType? nullable = this.ResolveCommonAccessorySubType(accessoryType);
    return nullable.HasValue ? this.accessoryHideConfig.GetConfig(suitID, accessoryIndex, new CommonAccessoryType?(nullable.Value)) ?? this.accessoryHideConfig.GetSlotConfigBySkinAndSlot(suitID, accessoryIndex) : this.accessoryHideConfig.GetSlotConfigBySkinAndSlot(suitID, accessoryIndex);
  }

  private void OpenOrCloseConflictForAccessory(
    Transform root,
    CommonEntityObject accessoryEntity,
    bool isShow)
  {
    if (!(bool) (UnityEngine.Object) root || (UnityEngine.Object) this.accessoryHideConfig == (UnityEngine.Object) null)
      return;
    switch (accessoryEntity)
    {
      case CommonAccessoryEntityObject accessoryEntityObject1:
        int suitId1 = accessoryEntityObject1.suitID;
        int commonAccessoryIndex = accessoryEntityObject1.commonAccessoryIndex;
        if (suitId1 <= 0 || commonAccessoryIndex <= 0)
          break;
        AccessorySlotConfig accessorySlotConfig = this.GetCommonAccessorySlotConfig(suitId1, commonAccessoryIndex, accessoryEntityObject1.accessoryType);
        if (accessorySlotConfig == null || accessorySlotConfig.IsEmpty())
          break;
        this.ProcessConflictConfiguration(root, (object) accessorySlotConfig, isShow, accessoryEntityObject1.resourceID);
        break;
      case ExclusiveAccessoryEntityObject accessoryEntityObject2:
        int suitId2 = accessoryEntityObject2.suitID;
        int accessoryIndex = accessoryEntityObject2.accessoryIndex;
        int frameAccShtId = accessoryEntityObject2.frameAccShtID;
        if (suitId2 <= 0 || accessoryIndex <= 0 || frameAccShtId <= 0)
          break;
        ExclusiveSlotConfig configBySkinAndSlot = this.accessoryHideConfig.GetExclusiveSlotConfigBySkinAndSlot(suitId2, accessoryIndex);
        if (configBySkinAndSlot == null || configBySkinAndSlot.resourceConfigs == null)
          break;
        ExclusiveResourceConfig resourceConfig = configBySkinAndSlot.GetResourceConfig(frameAccShtId);
        if (resourceConfig == null || resourceConfig.IsEmpty())
          break;
        this.ProcessConflictConfiguration(root, (object) resourceConfig, isShow);
        break;
    }
  }

  private void ProcessConflictConfiguration(
    Transform root,
    object conflictConfig,
    bool isShow,
    int delResID = 0)
  {
    if (conflictConfig == null)
      return;
    Transform modelSlot = root.transform.Find("ModelSlot");
    if (!(bool) (UnityEngine.Object) modelSlot)
    {
      LogManager.LogError("error:[替换饰品失败] ModelSlot 角色模型不存在");
    }
    else
    {
      IEnumerable<int> ints = (IEnumerable<int>) null;
      IEnumerable<string> strings = (IEnumerable<string>) null;
      List<int> conflictIndexArray = IPool<int>.Get();
      List<string> conflictStrArray = IPool<string>.Get();
      if (conflictConfig is AccessorySlotConfig accessorySlotConfig)
      {
        this.GetExclusiveAccObjConflicts(modelSlot, ref conflictIndexArray, ref conflictStrArray);
        ints = accessorySlotConfig.GetConflictIndex(delResID);
        strings = accessorySlotConfig.GetConflictNodeName(delResID);
      }
      else if (conflictConfig is ExclusiveResourceConfig exclusiveResourceConfig)
      {
        this.GetCommonAccObjConflicts(modelSlot, ref conflictIndexArray, ref conflictStrArray);
        ints = exclusiveResourceConfig.GetConflictIndex();
        strings = exclusiveResourceConfig.GetConflictNodeName();
      }
      if (ints != null)
      {
        foreach (int accessoryIndex in ints)
        {
          Transform characterAccessoryObj = this.GetCharacterAccessoryObj(root, out Transform _, out string _, accessoryIndex);
          if ((UnityEngine.Object) characterAccessoryObj != (UnityEngine.Object) null && (!isShow || !conflictIndexArray.Contains(accessoryIndex)))
            characterAccessoryObj.gameObject.CustomActive(isShow);
        }
      }
      if (strings != null)
      {
        foreach (string n in strings)
        {
          if ((bool) (UnityEngine.Object) modelSlot && !string.IsNullOrEmpty(n))
          {
            Transform transform = modelSlot.Find(n);
            if ((bool) (UnityEngine.Object) transform && (!isShow || !conflictStrArray.Contains(n)))
              transform.gameObject.CustomActive(isShow);
          }
        }
      }
      IPool<int>.Release(conflictIndexArray);
      IPool<string>.Release(conflictStrArray);
    }
  }

  public void GetCommonAccConflictConfigs(
    int suitID,
    int accessoryIndex,
    ref List<int> hideSlots,
    ref List<string> hideNames)
  {
    AccessorySlotConfig configBySkinAndSlot = this.accessoryHideConfig.GetSlotConfigBySkinAndSlot(suitID, accessoryIndex);
    if (configBySkinAndSlot == null || configBySkinAndSlot.IsEmpty())
      return;
    foreach (int num in configBySkinAndSlot.GetConflictIndex())
    {
      if (hideSlots == null)
        hideSlots = new List<int>();
      hideSlots.Add(num);
    }
    foreach (string str in configBySkinAndSlot.GetConflictNodeName())
    {
      if (!string.IsNullOrEmpty(str))
      {
        if (hideNames == null)
          hideNames = new List<string>();
        hideNames.Add(str);
      }
    }
  }

  private bool IsConflictWithCommonAcc(Transform modelSlot, int accessoryIndex)
  {
    CommonAccessoryEntityObject[] componentsInChildren = modelSlot.transform.GetComponentsInChildren<CommonAccessoryEntityObject>();
    if (LinqExtensions.IsNullOrEmpty<CommonAccessoryEntityObject>((IList<CommonAccessoryEntityObject>) componentsInChildren))
      return false;
    foreach (CommonAccessoryEntityObject accessoryEntityObject in componentsInChildren)
    {
      int suitId = accessoryEntityObject.suitID;
      int commonAccessoryIndex = accessoryEntityObject.commonAccessoryIndex;
      if (suitId > 0 && accessoryIndex > 0)
      {
        AccessorySlotConfig accessorySlotConfig = this.GetCommonAccessorySlotConfig(suitId, commonAccessoryIndex, accessoryEntityObject.accessoryType);
        if (accessorySlotConfig != null && !accessorySlotConfig.IsEmpty())
        {
          foreach (int num in accessorySlotConfig.GetConflictIndex())
          {
            if (num == accessoryIndex)
              return true;
          }
        }
      }
    }
    return false;
  }

  private bool IsConflictWithExclusiveAcc(Transform modelSlot, int accessoryIndex)
  {
    ExclusiveAccessoryEntityObject[] componentsInChildren = modelSlot.transform.GetComponentsInChildren<ExclusiveAccessoryEntityObject>();
    if (LinqExtensions.IsNullOrEmpty<ExclusiveAccessoryEntityObject>((IList<ExclusiveAccessoryEntityObject>) componentsInChildren))
      return false;
    foreach (ExclusiveAccessoryEntityObject accessoryEntityObject in componentsInChildren)
    {
      int suitId = accessoryEntityObject.suitID;
      int accessoryIndex1 = accessoryEntityObject.accessoryIndex;
      int frameAccShtId = accessoryEntityObject.frameAccShtID;
      if (suitId > 0 && accessoryIndex > 0)
      {
        ExclusiveSlotConfig configBySkinAndSlot = this.accessoryHideConfig.GetExclusiveSlotConfigBySkinAndSlot(suitId, accessoryIndex1);
        if (configBySkinAndSlot != null && !configBySkinAndSlot.IsEmpty())
        {
          ExclusiveResourceConfig resourceConfig = configBySkinAndSlot.GetResourceConfig(frameAccShtId);
          if (resourceConfig != null)
          {
            foreach (int num in resourceConfig.GetConflictIndex())
            {
              if (num == accessoryIndex)
                return true;
            }
          }
        }
      }
    }
    return false;
  }

  private void GetExclusiveAccObjConflicts(
    Transform modelSlot,
    ref List<int> conflictIndexArray,
    ref List<string> conflictStrArray)
  {
    ExclusiveAccessoryEntityObject[] componentsInChildren = modelSlot.transform.GetComponentsInChildren<ExclusiveAccessoryEntityObject>();
    if (LinqExtensions.IsNullOrEmpty<ExclusiveAccessoryEntityObject>((IList<ExclusiveAccessoryEntityObject>) componentsInChildren))
      return;
    if (conflictIndexArray == null)
      conflictIndexArray = new List<int>();
    if (conflictStrArray == null)
      conflictStrArray = new List<string>();
    foreach (ExclusiveAccessoryEntityObject accessoryEntityObject in componentsInChildren)
    {
      int suitId = accessoryEntityObject.suitID;
      int accessoryIndex = accessoryEntityObject.accessoryIndex;
      int frameAccShtId = accessoryEntityObject.frameAccShtID;
      if (suitId > 0 && accessoryIndex > 0)
      {
        ExclusiveSlotConfig configBySkinAndSlot = this.accessoryHideConfig.GetExclusiveSlotConfigBySkinAndSlot(suitId, accessoryIndex);
        if (configBySkinAndSlot != null && !configBySkinAndSlot.IsEmpty())
        {
          ExclusiveResourceConfig resourceConfig = configBySkinAndSlot.GetResourceConfig(frameAccShtId);
          if (resourceConfig != null)
          {
            foreach (int num in resourceConfig.GetConflictIndex())
              conflictIndexArray.Add(num);
            foreach (string str in resourceConfig.GetConflictNodeName())
              conflictStrArray.Add(str);
          }
        }
      }
    }
  }

  private void GetCommonAccObjConflicts(
    Transform modelSlot,
    ref List<int> conflictIndexArray,
    ref List<string> conflictStrArray)
  {
    CommonAccessoryEntityObject[] componentsInChildren = modelSlot.transform.GetComponentsInChildren<CommonAccessoryEntityObject>();
    if (LinqExtensions.IsNullOrEmpty<CommonAccessoryEntityObject>((IList<CommonAccessoryEntityObject>) componentsInChildren))
      return;
    foreach (CommonAccessoryEntityObject accessoryEntityObject in componentsInChildren)
    {
      int suitId = accessoryEntityObject.suitID;
      int commonAccessoryIndex = accessoryEntityObject.commonAccessoryIndex;
      int resourceId = accessoryEntityObject.resourceID;
      if (suitId > 0 && commonAccessoryIndex > 0)
      {
        AccessorySlotConfig accessorySlotConfig = this.GetCommonAccessorySlotConfig(suitId, commonAccessoryIndex, accessoryEntityObject.accessoryType);
        if (accessorySlotConfig != null)
        {
          foreach (int num in accessorySlotConfig.GetConflictIndex(resourceId))
            conflictIndexArray.Add(num);
          foreach (string str in accessorySlotConfig.GetConflictNodeName(resourceId))
            conflictStrArray.Add(str);
        }
      }
    }
  }

  private static void SetBlendShapes(CommonEntityObject entityObj)
  {
    if (!(bool) (UnityEngine.Object) entityObj)
      return;
    MeshExtractor componentInChildren = entityObj.GetComponentInChildren<MeshExtractor>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return;
    componentInChildren.SetBlendShapes(0.0f);
  }

  private Transform GetCharacterAccessoryObj(
    Transform charaObj,
    out Transform accessoryParent,
    out string accessoryName,
    int accessoryIndex,
    bool checkOriginal = true)
  {
    accessoryName = $"{"Accessory"}{accessoryIndex}";
    accessoryParent = (Transform) null;
    if (!(bool) (UnityEngine.Object) charaObj)
      return (Transform) null;
    accessoryParent = charaObj.Find("ModelSlot");
    if (!(bool) (UnityEngine.Object) accessoryParent)
      return (Transform) null;
    Transform characterAccessoryObj = accessoryParent.FindChildActiveByFullName(accessoryName);
    if ((UnityEngine.Object) characterAccessoryObj == (UnityEngine.Object) null & checkOriginal)
    {
      characterAccessoryObj = accessoryParent.FindChildActiveByContinueName($"Item_0{accessoryIndex}");
      if ((bool) (UnityEngine.Object) characterAccessoryObj)
        characterAccessoryObj.gameObject.name = accessoryName;
    }
    return characterAccessoryObj;
  }

  public void SetAccModelShowCompState(Transform accessory, bool isShow)
  {
    if ((UnityEngine.Object) accessory == (UnityEngine.Object) null)
      return;
    List<IOnlyShowModelComp> onlyShowModelCompList = IPool<IOnlyShowModelComp>.Get();
    accessory.GetComponentsInChildren<IOnlyShowModelComp>(true, onlyShowModelCompList);
    foreach (IOnlyShowModelComp onlyShowModelComp in onlyShowModelCompList)
      onlyShowModelComp?.SetEnable(isShow);
    IPool<IOnlyShowModelComp>.Release(onlyShowModelCompList);
  }

  public Transform GetRenderObjParent(Transform petObject)
  {
    Transform transform = petObject.transform.Find("ModelSlot");
    return !((UnityEngine.Object) transform != (UnityEngine.Object) null) ? petObject.transform : transform;
  }

  private Transform GetFixedCloakObject(Transform characterRoot)
  {
    if (!(bool) (UnityEngine.Object) characterRoot)
    {
      LogManager.LogError("Character root is null");
      return (Transform) null;
    }
    Transform transform = characterRoot.Find("ModelSlot");
    if (!(bool) (UnityEngine.Object) transform)
    {
      LogManager.LogError("Cannot find ModelSlot in " + characterRoot.name);
      return (Transform) null;
    }
    Transform fixedCloakObject = transform.Find("Cloak");
    if ((bool) (UnityEngine.Object) fixedCloakObject)
      return fixedCloakObject;
    LogManager.LogError("Cannot find Cloak in " + transform.name);
    return (Transform) null;
  }

  private void OnMaterialLoaded(
    Transform charaRoot,
    int suitID,
    Material material,
    Transform cloakObj,
    CharacterFrameComponent frameColorComp,
    int commonAccessoryID)
  {
    try
    {
      if ((UnityEngine.Object) cloakObj == (UnityEngine.Object) null)
        return;
      if ((UnityEngine.Object) material == (UnityEngine.Object) null)
      {
        LogManager.LogError("Failed to load cloak material");
      }
      else
      {
        SkinnedMeshRenderer component = cloakObj.GetComponent<SkinnedMeshRenderer>();
        if ((UnityEngine.Object) component == (UnityEngine.Object) null)
        {
          LogManager.LogError("Cloak SkinnedMeshRenderer not found in " + cloakObj.name);
          ResourceManager.UnloadAsset((object) material);
        }
        else
        {
          this.RemoveCloak(charaRoot);
          this.OpenOrCloseFixedConflictForCloakAccessory(charaRoot, true);
          this.SetCloakObjectCompData(charaRoot, suitID, commonAccessoryID);
          this.OpenOrCloseFixedConflictForCloakAccessory(charaRoot, false);
          component.material = material;
          Material material1 = component.material;
          this.cloak2MatDict[cloakObj] = material1;
          if ((bool) (UnityEngine.Object) frameColorComp)
            frameColorComp.ChangeCloakMat(commonAccessoryID, material1);
          ResourceManager.UnloadAsset((object) material);
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("Error in OnMaterialLoaded: " + ex.Message);
      if (!((UnityEngine.Object) material != (UnityEngine.Object) null))
        return;
      ResourceManager.UnloadAsset((object) material);
    }
  }

  private void CleanupOldMaterial(Transform cloakObj)
  {
    Material material;
    if (!this.cloak2MatDict.TryGetValue(cloakObj, out material) || !((UnityEngine.Object) material != (UnityEngine.Object) null))
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) material);
  }

  public async UniTask SetCloakCommonAcc(
    Transform characterRoot,
    int commonAccessoryID,
    int suitID,
    AccessoryLoadGroupFlag groupFlag,
    Action<ResourceType, UnityEngine.Object> cbFun = null,
    float timeoutSeconds = 5f)
  {
    string resPath;
    ResourceType resType;
    if (!this.ChangeCloakPrepare(characterRoot, commonAccessoryID, out resPath, out resType))
    {
      Action<ResourceType, UnityEngine.Object> action = cbFun;
      if (action == null)
        return;
      action(ResourceType.Null, (UnityEngine.Object) null);
    }
    else if (resType == ResourceType.Material)
    {
      await this.SetCloakMat(characterRoot, suitID, commonAccessoryID, resPath, (Action<Material>) (material =>
      {
        Action<ResourceType, UnityEngine.Object> action = cbFun;
        if (action == null)
          return;
        action(ResourceType.Material, (UnityEngine.Object) material);
      }));
    }
    else
    {
      bool loadEnd = false;
      this.OpenOrCloseFixedConflictForCloakAccessory(characterRoot, true);
      this.ChangeCharacterCommonAccessoryByShtID(characterRoot, suitID, commonAccessoryID, 9, groupFlag, (Action<Transform>) (trans =>
      {
        this.SetCloakObjectCompData(characterRoot, 0, 0);
        Action<ResourceType, UnityEngine.Object> action = cbFun;
        if (action != null)
          action(ResourceType.Model, (UnityEngine.Object) trans);
        loadEnd = true;
      }));
      if (!await UniTaskExtensions.WaitUntilTimeout((Func<bool>) (() => loadEnd), timeoutSeconds))
      {
        Action<ResourceType, UnityEngine.Object> action = cbFun;
        if (action != null)
          action(ResourceType.Model, (UnityEngine.Object) null);
      }
    }
  }

  private async UniTask SetCloakMat(
    Transform characterRoot,
    int suitID,
    int commonAccessoryID,
    string assetPath,
    Action<Material> cbFun = null,
    float timeoutSeconds = 5f)
  {
    Transform cloakObj = this.GetFixedCloakObject(characterRoot);
    SkinnedMeshRenderer skinnedMeshRenderer;
    if (!(bool) (UnityEngine.Object) cloakObj)
    {
      Action<Material> action = cbFun;
      if (action == null)
      {
        skinnedMeshRenderer = (SkinnedMeshRenderer) null;
      }
      else
      {
        action((Material) null);
        skinnedMeshRenderer = (SkinnedMeshRenderer) null;
      }
    }
    else
    {
      Transform transform = characterRoot.Find("ModelSlot");
      this.SetCloakState(characterRoot, cloakObj, false);
      string path = AssetPathUtility.GetMaterialAsset(assetPath);
      string withoutExtension = Path.GetFileNameWithoutExtension(path);
      skinnedMeshRenderer = cloakObj.GetComponent<SkinnedMeshRenderer>();
      if ((UnityEngine.Object) skinnedMeshRenderer != (UnityEngine.Object) null && skinnedMeshRenderer.material.name.StartsWith(withoutExtension))
      {
        this.SetCloakState(characterRoot, cloakObj, true);
        Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(characterRoot.transform, 9, AccessoryType.Cloak);
        this.SetCloakObjectCompData(characterRoot, suitID, commonAccessoryID);
        this.OpenOrCloseFixedConflictForCloakAccessory(characterRoot, false);
        Action<Material> action = cbFun;
        if (action == null)
        {
          skinnedMeshRenderer = (SkinnedMeshRenderer) null;
        }
        else
        {
          action(skinnedMeshRenderer.material);
          skinnedMeshRenderer = (SkinnedMeshRenderer) null;
        }
      }
      else
      {
        CharacterFrameComponent frameColorComp = transform.GetComponent<CharacterFrameComponent>();
        bool loadEnd = false;
        ResourceManager.LoadAsset<Material>(path, (CallBack<Material>) (material =>
        {
          this.OnMaterialLoaded(characterRoot, suitID, material, cloakObj, frameColorComp, commonAccessoryID);
          loadEnd = true;
        }), (CallBack) (() => LogManager.LogError("加载披风失败 ResPath=" + path)));
        if (!await UniTaskExtensions.WaitUntilTimeout((Func<bool>) (() => loadEnd), timeoutSeconds))
        {
          Action<Material> action = cbFun;
          if (action == null)
          {
            skinnedMeshRenderer = (SkinnedMeshRenderer) null;
          }
          else
          {
            action((Material) null);
            skinnedMeshRenderer = (SkinnedMeshRenderer) null;
          }
        }
        else
        {
          this.SetCloakState(characterRoot, cloakObj, true);
          Action<Material> action = cbFun;
          if (action == null)
          {
            skinnedMeshRenderer = (SkinnedMeshRenderer) null;
          }
          else
          {
            action((bool) (UnityEngine.Object) skinnedMeshRenderer ? skinnedMeshRenderer.material : (Material) null);
            skinnedMeshRenderer = (SkinnedMeshRenderer) null;
          }
        }
      }
    }
  }

  private void SetCloakObjectCompData(Transform root, int suitID, int commonAccID)
  {
    Transform fixedCloakObject = this.GetFixedCloakObject(root);
    if (!(bool) (UnityEngine.Object) fixedCloakObject)
      return;
    fixedCloakObject.gameObject.SafeAddComponent<CharaCloakObjectComp>().SetData(suitID, commonAccID);
  }

  private void OpenOrCloseFixedConflictForCloakAccessory(Transform root, bool isShow)
  {
    if (!(bool) (UnityEngine.Object) root)
      return;
    Transform fixedCloakObject = this.GetFixedCloakObject(root);
    if (!(bool) (UnityEngine.Object) fixedCloakObject)
      return;
    CharaCloakObjectComp charaCloakObjectComp = fixedCloakObject.gameObject.SafeAddComponent<CharaCloakObjectComp>();
    if (charaCloakObjectComp.Invalid)
      return;
    int num = 9;
    AccessorySlotConfig conflictConfig = this.accessoryHideConfig.GetConfig(charaCloakObjectComp.suitID, num, new CommonAccessoryType?(CommonAccessoryType.Cloak)) ?? this.accessoryHideConfig.GetSlotConfigBySkinAndSlot(charaCloakObjectComp.suitID, num);
    if (conflictConfig == null || conflictConfig.IsEmpty())
      return;
    this.ProcessConflictConfiguration(root, (object) conflictConfig, isShow);
  }

  private bool ChangeCloakPrepare(
    Transform characterRoot,
    int commonAccessoryID,
    out string resPath,
    out ResourceType resType)
  {
    resPath = "";
    resType = ResourceType.Null;
    if (!(bool) (UnityEngine.Object) characterRoot.Find("ModelSlot"))
      return false;
    FrameCommonAccessorySht commonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(commonAccessoryID);
    if (commonAccessorySht == null)
    {
      LogManager.LogError($"Cannot find FrameCommonAccessorySht itemID={commonAccessoryID}");
      return false;
    }
    string path = "";
    if (!ResourceSheetMananger.GetPath(commonAccessorySht.ResID, ref path))
    {
      LogManager.LogError($"Cannot get asset path for ResID={commonAccessorySht.ResID}");
      return false;
    }
    resPath = path;
    resType = ResourceSheetMananger.GetResourceType(commonAccessorySht.ResID);
    Transform fixedCloakObject = this.GetFixedCloakObject(characterRoot);
    if ((bool) (UnityEngine.Object) fixedCloakObject)
      this.SetCloakState(characterRoot, fixedCloakObject, false);
    else if (resType == ResourceType.Material)
      return false;
    return true;
  }

  private void SetCloakState(Transform charaRoot, Transform cloak, bool isActive)
  {
    if (!(bool) (UnityEngine.Object) charaRoot || !(bool) (UnityEngine.Object) cloak)
      return;
    int childCount = charaRoot.transform.childCount;
    if (childCount > 0)
    {
      for (int index = 0; index < childCount; ++index)
      {
        Transform child = charaRoot.transform.GetChild(index);
        if (child.gameObject.name.EndsWith("Cloak"))
          child.gameObject.CustomActive(isActive);
      }
    }
    cloak.gameObject.CustomActive(isActive);
  }

  public void RemoveCloak(Transform characterRoot)
  {
    Singleton<CharacterManager>.instance.RecycleSingleCommonAccessory(characterRoot.transform, 9, AccessoryType.Cloak);
    this.OpenOrCloseFixedConflictForCloakAccessory(characterRoot, true);
    Transform fixedCloakObject = this.GetFixedCloakObject(characterRoot);
    if (!(bool) (UnityEngine.Object) fixedCloakObject)
      return;
    this.SetCloakState(characterRoot, fixedCloakObject, false);
    this.ReleaseCloakMat(fixedCloakObject);
  }

  public void ReleaseCloakMat(Transform cloak)
  {
    Material material;
    if ((UnityEngine.Object) cloak == (UnityEngine.Object) null || this.cloak2MatDict == null || !this.cloak2MatDict.TryGetValue(cloak, out material))
      return;
    if ((bool) (UnityEngine.Object) material)
      UnityEngine.Object.Destroy((UnityEngine.Object) material);
    this.cloak2MatDict.Remove(cloak);
  }

  public void ReleaseMat()
  {
    foreach (KeyValuePair<Transform, Material> keyValuePair in this.cloak2MatDict)
    {
      if ((UnityEngine.Object) keyValuePair.Value != (UnityEngine.Object) null)
        UnityEngine.Object.Destroy((UnityEngine.Object) keyValuePair.Value);
    }
    this.cloak2MatDict.Clear();
  }

  public CommonAccessoryConfigAsset commonAccConfigAsset
  {
    get
    {
      if ((bool) (UnityEngine.Object) this.m_commonAccConfigAsset)
        return this.m_commonAccConfigAsset;
      this.m_commonAccConfigAsset = ResourceManager.LoadAssetSync<CommonAccessoryConfigAsset>("Assets/ABResources/Data/Scriptables/CommonAccessoryData/CommonAccessoryConfig.asset");
      return this.m_commonAccConfigAsset;
    }
  }

  public bool ChangeCharacterCommonAccessoryByOrder(
    Transform charaObj,
    int suitID,
    int accessoryID,
    int index,
    Action<Transform> successCallback)
  {
    if (!(bool) (UnityEngine.Object) charaObj || accessoryID <= 0)
    {
      if (successCallback != null)
        successCallback((Transform) null);
      return false;
    }
    if (this.weaponLoadCtrl == null)
      this.weaponLoadCtrl = new LoadCtrl();
    this.weaponLoadCtrl.AddLoadData(charaObj, accessoryID, LoadEntityType.CommonAccessory, successCallback, index, suitID);
    return true;
  }

  public async UniTask<CommonEntityData> ChangeCharacterCommonAccessory(
    Transform charaObj,
    int accessoryID,
    int suitID,
    int index,
    AccessoryLoadGroupFlag groupFlag,
    Action<Transform> successCallback = null,
    List<CommonEntityData> commonEntities = null)
  {
    if (accessoryID <= 0)
      return (CommonEntityData) null;
    if (!(bool) (UnityEngine.Object) charaObj)
    {
      Action<Transform> action = successCallback;
      if (action != null)
        action((Transform) null);
      return (CommonEntityData) null;
    }
    FrameCommonAccessorySht commonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(accessoryID);
    if (commonAccessorySht == null)
    {
      LogManager.LogError($"Dont Find FrameCommonAccessorySht ID={accessoryID}");
      Action<Transform> action = successCallback;
      if (action != null)
        action((Transform) null);
      return (CommonEntityData) null;
    }
    Transform loadEntity = (Transform) null;
    bool modelLoadEnd = false;
    CommonEntityData commonData = this.ChangeCharacterCommonAccessoryByShtID(charaObj, suitID, commonAccessorySht.ID, index, groupFlag, (Action<Transform>) (trans =>
    {
      modelLoadEnd = true;
      loadEntity = trans;
    }));
    if (commonData == null)
    {
      Action<Transform> action = successCallback;
      if (action != null)
        action((Transform) null);
      return (CommonEntityData) null;
    }
    commonEntities?.Add(commonData);
    await UniTask.WaitUntil((Func<bool>) (() => modelLoadEnd));
    Action<Transform> action1 = successCallback;
    if (action1 != null)
      action1(loadEntity);
    return commonData;
  }

  public CommonEntityData ChangeCharacterCommonAccessoryByShtID(
    Transform charaObj,
    int suitID,
    int commonAccShtID,
    int accessoryIndex,
    AccessoryLoadGroupFlag groupFlag,
    Action<Transform> callBack)
  {
    if (!this.ValidateAccessoryChangeParameters(charaObj, suitID, commonAccShtID, true, callBack))
      return (CommonEntityData) null;
    CharacterManager.CommonAccessoryChangeContext context = this.PrepareCommonAccessoryChangeContext(charaObj, suitID, commonAccShtID, accessoryIndex, groupFlag, callBack);
    return context == null ? (CommonEntityData) null : this.LoadNewCommonAccessory(charaObj, context.ResID, suitID, accessoryIndex, context, callBack);
  }

  private CharacterManager.CommonAccessoryChangeContext PrepareCommonAccessoryChangeContext(
    Transform charaObj,
    int suitID,
    int commonAccessoryShtID,
    int accessoryIndex,
    AccessoryLoadGroupFlag groupFlag,
    Action<Transform> callBack)
  {
    FrameSuitSht frameSuitSht = Singleton<ExcelDataLoader>.instance.Get<FrameSuitSht>(suitID);
    if (frameSuitSht == null)
    {
      LogManager.LogError($"error:[替换饰品失败] 角色={charaObj} 没有找到suitID={suitID}的FrameSuitSht");
      return (CharacterManager.CommonAccessoryChangeContext) null;
    }
    Transform accessoryParent;
    string accessoryName;
    Transform characterAccessoryObj = this.GetCharacterAccessoryObj(charaObj, out accessoryParent, out accessoryName, accessoryIndex, false);
    if (!(bool) (UnityEngine.Object) accessoryParent)
    {
      LogManager.LogError($"error:[替换饰品失败] 角色={charaObj} 没有找到装饰品ModelSlot节点");
      if (callBack != null)
        callBack((Transform) null);
      return (CharacterManager.CommonAccessoryChangeContext) null;
    }
    CharacterFrameComponent component1 = accessoryParent.GetComponent<CharacterFrameComponent>();
    CommonEntityObject commonEntityObject = (CommonEntityObject) null;
    if ((bool) (UnityEngine.Object) characterAccessoryObj)
      commonEntityObject = (CommonEntityObject) GameObjectExtensions.GetCachedComponent<CommonAccessoryEntityObject>(characterAccessoryObj.gameObject);
    AccessoryType accType = this.CommonAccessoryType2AccessoryType(Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(commonAccessoryShtID).CommonAccessoryType);
    LODGroup component2 = charaObj.GetComponent<LODGroup>();
    string followBoneName = this.GetFollowBoneName(accType);
    Transform boneFromRecordComp = !followBoneName.StringIsNull() ? this.FindBoneFromRecordComp(charaObj, followBoneName) : (Transform) null;
    if (!followBoneName.StringIsNull() && !(bool) (UnityEngine.Object) boneFromRecordComp)
    {
      LogManager.LogError($"error:[替换饰品失败] 角色={charaObj.name} 没有找到装饰品骨骼节点 BoneName={followBoneName}");
      if (callBack != null)
        callBack((Transform) null);
      return (CharacterManager.CommonAccessoryChangeContext) null;
    }
    CharacterManager.CommonAccessoryChangeContext accessoryChangeContext = new CharacterManager.CommonAccessoryChangeContext();
    accessoryChangeContext.SlotIndex = accessoryIndex;
    accessoryChangeContext.OldAccessory = characterAccessoryObj;
    accessoryChangeContext.ModelSlot = accessoryParent;
    accessoryChangeContext.AccessoryName = accessoryName;
    accessoryChangeContext.FrameColorComponent = component1;
    accessoryChangeContext.OldAccessoryEntity = commonEntityObject;
    accessoryChangeContext.LodGroup = component2;
    accessoryChangeContext.AccessoryType = accType;
    accessoryChangeContext.FollowBone = boneFromRecordComp;
    accessoryChangeContext.FrameSuitSht = frameSuitSht;
    accessoryChangeContext.AccShtID = commonAccessoryShtID;
    accessoryChangeContext.GroupFlag = groupFlag;
    accessoryChangeContext.CommonAccessoryShtID = commonAccessoryShtID;
    accessoryChangeContext.ResID = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(commonAccessoryShtID).ResID;
    return accessoryChangeContext;
  }

  private string GetFollowBoneName(AccessoryType accType)
  {
    switch (accType)
    {
      case AccessoryType.Tail:
        return "Bip001 Pelvis";
      case AccessoryType.Helmet:
        return "Bip001 Head";
      case AccessoryType.Circlet:
        return "Bip001 Head";
      case AccessoryType.Afterimage:
        return "Bip001 Pelvis";
      case AccessoryType.Suspension:
        return "Bip001 Pelvis";
      case AccessoryType.Phantom:
        return "Bip001";
      case AccessoryType.Wing:
        return "Bip001 Spine2";
      default:
        return "";
    }
  }

  private CommonEntityData LoadNewCommonAccessory(
    Transform charaObj,
    int resID,
    int suitID,
    int accessoryIndex,
    CharacterManager.CommonAccessoryChangeContext context,
    Action<Transform> callBack)
  {
    bool isLodPath;
    string assetPath = CharacterManager.GetAccessoryLodPath(resID, context.LodGroup, out isLodPath);
    return (CommonEntityData) EntityExtension.ShowCommonAccessoryByFullPath(assetPath, resID, suitID, (int) context.AccessoryType, context.AccShtID, accessoryIndex, context.GroupFlag.ToString(), (TPSFramework.CreateBeObjectSuccessCallback) (obj => this.ProcessNewCommonAccessory(charaObj, resID, accessoryIndex, assetPath, obj, context, isLodPath, callBack)));
  }

  private void ProcessNewCommonAccessory(
    Transform charaObj,
    int resID,
    int accessoryIndex,
    string assetPath,
    CommonEntityObject newAccessoryObj,
    CharacterManager.CommonAccessoryChangeContext context,
    bool isLodPath,
    Action<Transform> callBack)
  {
    try
    {
      this.CleanupOldAccessory(context.OldAccessory, context.OldAccessoryEntity);
      this.ClearCommonAccessoryFollowData(context.OldAccessoryEntity);
      this.OpenOrCloseConflictForAccessory(charaObj, context.OldAccessoryEntity, true);
      this.OpenOrCloseConflictForAccessory(charaObj, newAccessoryObj, false);
      this.SetupNewAccessoryBasicProperties(newAccessoryObj.transform, (CharacterManager.AccessoryChangeContext) context, assetPath);
      this.FinalizeCommonAccessorySetup(charaObj, newAccessoryObj, context, accessoryIndex, resID);
      if (callBack == null)
        return;
      callBack(newAccessoryObj.transform);
    }
    catch (Exception ex)
    {
      LogManager.LogError("error:[替换饰品失败] 处理新配件时发生异常: " + ex.Message);
      if (callBack == null)
        return;
      callBack((Transform) null);
    }
  }

  private void SetCommonWearData(
    Transform root,
    CommonEntityObject accessoryEntity,
    int resID,
    List<FixedUpdateFollow> followComps)
  {
    if (!(bool) (UnityEngine.Object) root)
      return;
    if ((UnityEngine.Object) this.commonAccConfigAsset == (UnityEngine.Object) null)
    {
      LogManager.LogError("error:[替换饰品失败] CommonAccessoryConfigAsset 配置文件不存在");
    }
    else
    {
      if (!(accessoryEntity is CommonAccessoryEntityObject accessoryEntityObject))
        return;
      int suitId = accessoryEntityObject.suitID;
      int commonAccessoryIndex = accessoryEntityObject.commonAccessoryIndex;
      FrameSuitSht frameSuitSht = Singleton<ExcelDataLoader>.instance.Get<FrameSuitSht>(suitId);
      if (frameSuitSht.FrameID.IntArrayIsEmpty())
      {
        LogManager.LogError($"FrameSuitSht.FrameID Is Null SuitID:{suitId}");
      }
      else
      {
        int key = frameSuitSht.FrameID[0];
        FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(key);
        if (frameSht == null)
        {
          LogManager.LogError($"Cant FInd frameSht By FrameID:{key},SuitID{suitId}");
        }
        else
        {
          if (suitId <= 0 || commonAccessoryIndex <= 0)
            return;
          CommonAccessoryConfigAsset.WearData wearDataFast = this.commonAccConfigAsset.GetWearDataFast((AccessoryType) accessoryEntityObject.accessoryType, resID, frameSht.Character);
          Transform transform = accessoryEntityObject.transform;
          transform.localScale = wearDataFast != null ? wearDataFast.scale : Vector3.one;
          if (commonAccessoryIndex == 13)
            transform.rotation = Quaternion.Euler(0.0f, 270f, 260f);
          else
            transform.localRotation = Quaternion.Euler(wearDataFast != null ? wearDataFast.rotOffset : Vector3.zero);
          transform.localPosition = wearDataFast != null ? wearDataFast.posOffset : Vector3.zero;
          if (LinqExtensions.IsNullOrEmpty<FixedUpdateFollow>((IList<FixedUpdateFollow>) followComps))
            return;
          foreach (FixedUpdateFollow followComp in followComps)
          {
            followComp.positionOffset = wearDataFast != null ? wearDataFast.GetPosOffset(followComp.gameObject.name) : Vector3.zero;
            followComp.rotationOffset = wearDataFast != null ? wearDataFast.GetRotOffset(followComp.gameObject.name) : Vector3.zero;
            followComp.useReferenceRotation = wearDataFast != null && wearDataFast.lockConfigRotation;
            followComp.referenceRotation = wearDataFast != null ? wearDataFast.lockRotation : Quaternion.identity;
            followComp.useGlobalRot = commonAccessoryIndex == 13;
            followComp.globalRot = commonAccessoryIndex == 13 ? new Vector3(0.0f, 270f, 260f) : Vector3.zero;
            followComp.isMirror = false;
          }
        }
      }
    }
  }

  private void ClearCommonAccessoryFollowData(CommonEntityObject oldAccessoryEntity)
  {
    if (!(bool) (UnityEngine.Object) oldAccessoryEntity || !(oldAccessoryEntity is CommonAccessoryEntityObject))
      return;
    FixedUpdateFollow[] componentsInChildren = oldAccessoryEntity.GetComponentsInChildren<FixedUpdateFollow>();
    if (componentsInChildren != null)
      LinqExtensions.ForEach<FixedUpdateFollow>((IEnumerable<FixedUpdateFollow>) componentsInChildren, (Action<FixedUpdateFollow>) (x =>
      {
        if (!(bool) (UnityEngine.Object) x)
          return;
        x.Clear();
      }));
    oldAccessoryEntity.HideOn();
  }

  private void FinalizeCommonAccessorySetup(
    Transform charaObj,
    CommonEntityObject newAccessoryObj,
    CharacterManager.CommonAccessoryChangeContext context,
    int accessoryIndex,
    int resID)
  {
    List<FixedUpdateFollow> fixedUpdateFollowList = IPool<FixedUpdateFollow>.Get();
    try
    {
      this.SetFixedUpdateFollow(charaObj, newAccessoryObj.transform, context, accessoryIndex, fixedUpdateFollowList);
      this.SetCommonWearData(charaObj, newAccessoryObj, resID, fixedUpdateFollowList);
      this.SetNewAccessoryOnlyShowCompState(charaObj, newAccessoryObj.transform);
      this.SetNewAccessoryActiveState(context, accessoryIndex, newAccessoryObj.transform);
      this.SetNewAccessoryFrameColorComp(context, newAccessoryObj.transform);
      CharacterManager.SkinnedMeshAdd2LodGroup(context.LodGroup, newAccessoryObj.transform);
    }
    catch (Exception ex)
    {
      LogManager.LogError("[FinalizeCommonAccessorySetup]" + ex.Message);
    }
    finally
    {
      IPool<FixedUpdateFollow>.Release(fixedUpdateFollowList);
    }
  }

  private void SetNewAccessoryOnlyShowCompState(Transform rootObj, Transform newCommonAccObj)
  {
    bool component = rootObj.TryGetComponent<UIObject3DCharacterObject>(out UIObject3DCharacterObject _);
    this.SetAccModelShowCompState(newCommonAccObj, component);
  }

  private void SetNewAccessoryActiveState(
    CharacterManager.CommonAccessoryChangeContext context,
    int accessoryIndex,
    Transform newAccessoryObj)
  {
    newAccessoryObj.gameObject.SetLayer(context.ModelSlot.gameObject.layer);
    bool flag = this.IsConflictWithExclusiveAcc(context.ModelSlot, accessoryIndex);
    newAccessoryObj.gameObject.CustomActive(!flag);
  }

  private void SetNewAccessoryFrameColorComp(
    CharacterManager.CommonAccessoryChangeContext context,
    Transform newAccessoryObj)
  {
    if (!(bool) (UnityEngine.Object) context.FrameColorComponent)
      return;
    if ((bool) (UnityEngine.Object) context.OldAccessoryEntity)
      context.FrameColorComponent.RmvInvalidRendererData(context.AccessoryType, context.OldAccessoryEntity.gameObject);
    context.FrameColorComponent.AddCommonAccTransform(context.AccessoryType, context.AccShtID, newAccessoryObj.gameObject);
  }

  private void SetFixedUpdateFollow(
    Transform rootObj,
    Transform newCommonAccObj,
    CharacterManager.CommonAccessoryChangeContext context,
    int accessoryIndex,
    List<FixedUpdateFollow> follows)
  {
    bool followRot = true;
    NamePointConfig cachedComponent = GameObjectExtensions.GetCachedComponent<NamePointConfig>(rootObj.gameObject);
    if (!(bool) (UnityEngine.Object) context.FollowBone)
    {
      Transform transform = newCommonAccObj.transform;
      transform.position = Vector3.zero;
      transform.localEulerAngles = Vector3.zero;
      if (context.AccessoryType != AccessoryType.Cloak)
        return;
      this.SetCloakFollowBone(rootObj, newCommonAccObj, context, cachedComponent, follows);
    }
    else
    {
      if (accessoryIndex == 12 || accessoryIndex == 13)
        followRot = false;
      this.SetCommonFollowBone(rootObj, newCommonAccObj, context, cachedComponent, context.FollowBone, followRot, follows);
    }
  }

  private void SetCloakFollowBone(
    Transform rootObj,
    Transform newCommonAccObj,
    CharacterManager.CommonAccessoryChangeContext context,
    NamePointConfig namePointConfig,
    List<FixedUpdateFollow> follows)
  {
    Transform transform = newCommonAccObj.transform.Find("CloakParent");
    if (!(bool) (UnityEngine.Object) transform)
    {
      LogManager.LogError($"Log:[设置披风预制体挂件] 角色={rootObj.name} 挂件={newCommonAccObj.name} 找不到挂件挂点 FollowRoot");
    }
    else
    {
      for (int index = 0; index < transform.childCount; ++index)
      {
        Transform child = transform.GetChild(index);
        Transform boneFromRecordComp = this.FindBoneFromRecordComp(rootObj, child.name);
        if ((bool) (UnityEngine.Object) boneFromRecordComp)
          this.SetCommonFollowBone(rootObj, child, context, namePointConfig, boneFromRecordComp, true, follows);
      }
    }
  }

  private void SetCommonFollowBone(
    Transform rootObj,
    Transform fixedFollowObj,
    CharacterManager.CommonAccessoryChangeContext context,
    NamePointConfig namePointConfig,
    Transform followBone,
    bool followRot,
    List<FixedUpdateFollow> fixedUpdateFollows)
  {
    namePointConfig.ResetPointObj(followBone.name, followBone);
    FixedUpdateFollow.UpdateType updateType = (bool) (UnityEngine.Object) context.FrameColorComponent ? FixedUpdateFollow.UpdateType.LateUpdate : FixedUpdateFollow.UpdateType.BodyIKUpdate;
    string name = followBone.name;
    CharacterManager.OpenFollowBone(rootObj, fixedFollowObj, updateType, name, fixedUpdateFollows, followRot: followRot);
  }

  private static void OpenFollowBone(
    Transform followTarget,
    Transform obj,
    FixedUpdateFollow.UpdateType updateType,
    string boneName,
    List<FixedUpdateFollow> follows,
    bool setScaleOne = true,
    bool followRot = true)
  {
    FixedUpdateFollow fixedUpdateFollow = obj.gameObject.SafeAddComponent<FixedUpdateFollow>();
    fixedUpdateFollow.PointName = boneName;
    fixedUpdateFollow.SetFollowData(followTarget.gameObject, updateType, setScaleOne, followRot);
    follows.Add(fixedUpdateFollow);
  }

  private Transform FindBoneFromRecordComp(Transform root, string boneName)
  {
    SkeletonBoneRecordCompoonent recordCompoonent = root.GetComponentInChildren<SkeletonBoneRecordCompoonent>();
    if ((UnityEngine.Object) recordCompoonent == (UnityEngine.Object) null)
    {
      recordCompoonent = root.gameObject.AddComponent<SkeletonBoneRecordCompoonent>();
      recordCompoonent.BondRecord();
    }
    Transform bond = recordCompoonent.GetBond(boneName);
    int num = (UnityEngine.Object) bond == (UnityEngine.Object) null ? 1 : 0;
    return bond;
  }

  public void RecycleShowCharacterCommonAccessories(Transform beObject)
  {
    for (int index = 0; index < CharacterManager.CommonAccessoryIndexArray.Length; ++index)
      this.RecycleSingleCommonAccessory(beObject, CharacterManager.CommonAccessoryIndexArray[index]);
  }

  public void RecycleSingleCommonAccessory(
    Transform beObject,
    int areaID,
    AccessoryType accessoryType = AccessoryType.Frame)
  {
    if (!(bool) (UnityEngine.Object) beObject)
      return;
    Transform characterAccessoryObj = this.GetCharacterAccessoryObj(beObject.transform, out Transform _, out string _, areaID, false);
    if (!(bool) (UnityEngine.Object) characterAccessoryObj)
      return;
    CommonEntityObject cachedComponent = GameObjectExtensions.GetCachedComponent<CommonEntityObject>(characterAccessoryObj.gameObject);
    if ((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null || accessoryType != AccessoryType.Frame && cachedComponent is CommonAccessoryEntityObject accessoryEntityObject && (AccessoryType) accessoryEntityObject.accessoryType != accessoryType)
      return;
    this.RemoveInvalidMaterialDataFromFrameComponent(beObject, cachedComponent);
    this.OpenOrCloseConflictForAccessory(beObject, cachedComponent, true);
    this.ClearCommonAccessoryFollowData(cachedComponent);
  }

  private void RemoveInvalidMaterialDataFromFrameComponent(
    Transform beObject,
    CommonEntityObject entityObj)
  {
    if (!(entityObj is CommonAccessoryEntityObject accessoryEntityObject))
      return;
    Transform transform = beObject.Find("ModelSlot");
    if ((UnityEngine.Object) transform == (UnityEngine.Object) null)
      return;
    CharacterFrameComponent cachedComponent = GameObjectExtensions.GetCachedComponent<CharacterFrameComponent>(transform.gameObject);
    if ((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null)
      return;
    AccessoryType accessoryType = (AccessoryType) accessoryEntityObject.accessoryType;
    cachedComponent.RmvInvalidRendererData(accessoryType, accessoryEntityObject.gameObject);
  }

  public void CloseConflictForTargetAcc(Transform root, CommonAccessoryType targetSetType)
  {
    if (targetSetType == CommonAccessoryType.Cloak)
    {
      this.RecycleSingleCommonAccessory(root, 9, AccessoryType.Tail);
    }
    else
    {
      if (targetSetType != CommonAccessoryType.Tail)
        return;
      this.RemoveCloak(root);
    }
  }

  public AccessoryType CommonAccessoryType2AccessoryType(CommonAccessoryType commonAccessoryType)
  {
    switch (commonAccessoryType)
    {
      case CommonAccessoryType.Cloak:
        return AccessoryType.Cloak;
      case CommonAccessoryType.Tail:
        return AccessoryType.Tail;
      case CommonAccessoryType.Helmet:
        return AccessoryType.Helmet;
      case CommonAccessoryType.Circlet:
        return AccessoryType.Circlet;
      case CommonAccessoryType.Afterimage:
        return AccessoryType.Afterimage;
      case CommonAccessoryType.Suspension:
        return AccessoryType.Suspension;
      case CommonAccessoryType.Phantom:
        return AccessoryType.Phantom;
      case CommonAccessoryType.Wing:
        return AccessoryType.Wing;
      default:
        return AccessoryType.Frame;
    }
  }

  public CommonAccessoryType AccessoryType2CommonAccessoryType(AccessoryType commonAccessoryType)
  {
    switch (commonAccessoryType)
    {
      case AccessoryType.Tail:
        return CommonAccessoryType.Tail;
      case AccessoryType.Helmet:
        return CommonAccessoryType.Helmet;
      case AccessoryType.Cloak:
        return CommonAccessoryType.Cloak;
      case AccessoryType.Circlet:
        return CommonAccessoryType.Circlet;
      case AccessoryType.Afterimage:
        return CommonAccessoryType.Afterimage;
      case AccessoryType.Suspension:
        return CommonAccessoryType.Suspension;
      case AccessoryType.Phantom:
        return CommonAccessoryType.Phantom;
      case AccessoryType.Wing:
        return CommonAccessoryType.Wing;
      default:
        return CommonAccessoryType.Null;
    }
  }

  public Dictionary<int, (string, Color, int)> GetCommonAccessoryAreaColor(
    AccessoryType accessoryType,
    int frameID,
    int frameSeqID,
    int suitID,
    int commonAccID = 0,
    Dictionary<int, string> netColorData = null,
    Dictionary<int, int> netAdvanceColorData = null,
    bool lockCommonAccID = false)
  {
    CommonAccessoryType commonAccessoryType = this.AccessoryType2CommonAccessoryType(accessoryType);
    if (Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameID) == null)
      return (Dictionary<int, (string, Color, int)>) null;
    if (frameSeqID > 0 && suitID > 0 && !lockCommonAccID)
    {
      FrameCommonAccessorySht commonAccessorySht = GameEntry.Lua.GetCommonAccessorySht(commonAccessoryType, frameSeqID, suitID);
      if (commonAccessorySht != null)
        commonAccID = commonAccessorySht.ID;
    }
    if (commonAccID <= 0)
      return (Dictionary<int, (string, Color, int)>) null;
    if (frameSeqID > 0)
      GameEntry.Lua.GetCommonAccColorMap(commonAccessoryType, frameSeqID, suitID, commonAccID);
    if (frameSeqID > 0 && netColorData == null)
      netColorData = GameEntry.Lua.GetCommonAccColorMap(commonAccessoryType, frameSeqID, suitID, commonAccID);
    if (frameSeqID > 0 && netAdvanceColorData == null)
      netAdvanceColorData = GameEntry.Lua.GetCommonAccAdvanceColorMap(commonAccessoryType, frameSeqID, suitID, commonAccID);
    if (Singleton<ExcelDataLoader>.instance.Get<FrameSuitSht>(suitID) == null)
    {
      LogManager.LogError($"cant find frameSuitSht frameID={frameID}");
      netColorData?.Clear();
      netAdvanceColorData?.Clear();
      return (Dictionary<int, (string, Color, int)>) null;
    }
    Dictionary<int, (string, Color, int)> accessoryAreaColor = IDictionaryPool<int, (string, Color, int)>.Get();
    for (int index = 1; index <= 7; ++index)
    {
      string proName;
      if (Singleton<CharacterFrameColorMgr>.instance.Area2Property(index, out proName))
      {
        Color color = Singleton<CharacterFrameColorMgr>.instance.GetCommonAccessoryDefaultColor(accessoryType, commonAccID, proName);
        string empty = string.Empty;
        // ISSUE: explicit non-virtual call
        if ((netColorData != null ? ((netColorData.TryGetValue(index, out empty)) ? 1 : 0) : 0) != 0 && !empty.StringIsNull())
          ColorUtility.TryParseHtmlString(empty, out color);
        int num1 = 0;
        int num2;
        if (netAdvanceColorData != null && netAdvanceColorData.TryGetValue(index, out num2))
          num1 = num2;
        if (color != Color.clear || num1 > 0)
          accessoryAreaColor[index] = (proName, color, num1);
      }
    }
    netColorData?.Clear();
    return accessoryAreaColor;
  }

  public bool AreaIsCommonAccessory(int areaID)
  {
    return areaID == 10 || areaID == 9 || areaID == 11 || areaID == 12 || areaID == 13 || areaID == 14 || areaID == 15;
  }

  public CharacterAsset GetData(string id) => this._characterAssetGroup?.GetData(id);

  public void AddData(string id, CharacterAsset data)
  {
    this._characterAssetGroup?.AddData(id, data);
  }

  public int characterID { get; set; }

  public CharacterManager.AccountData accountData { get; private set; }

  public CharacterLockTargetDataJobs lockTargetData { get; private set; }

  public int mainPosFrameSeqID { get; set; }

  public int mainPosPetSeqID { get; set; }

  public SelfObject CharacterObj => this.Character?.beObject;

  public SelfUnit Character { get; set; }

  public override void OnEnter()
  {
    this.hasDefeat = false;
    base.OnEnter();
  }

  protected override void OnExit()
  {
    this.DataBaseGroup?.Unload();
    this.lockTargetData?.UnInit();
    this.lockTargetData = (CharacterLockTargetDataJobs) null;
    base.OnExit();
  }

  public WeaponAsset GetWeaponData(int excelID)
  {
    if (this.WeaponAssetGroup == null)
      this.WeaponAssetGroup = new Dictionary<int, WeaponAsset>();
    WeaponAsset weaponData1;
    if (this.WeaponAssetGroup.TryGetValue(excelID, out weaponData1))
      return weaponData1;
    string weaponAssetPath = AssetPathUtility.GetWeaponAssetPath(excelID);
    WeaponAsset weaponData2 = ResourceManager.LoadAssetSync<WeaponAsset>(weaponAssetPath);
    if ((UnityEngine.Object) weaponData2 == (UnityEngine.Object) null)
    {
      LogManager.LogError($"【获取武器配置】 失败！！！ id:{excelID} path:{weaponAssetPath}");
      return (WeaponAsset) null;
    }
    this.WeaponAssetGroup[excelID] = weaponData2;
    return weaponData2;
  }

  public void ClearWeaponAsset()
  {
    if (this.WeaponAssetGroup == null)
      return;
    foreach (KeyValuePair<int, WeaponAsset> keyValuePair in this.WeaponAssetGroup)
    {
      if ((UnityEngine.Object) keyValuePair.Value != (UnityEngine.Object) null)
        ResourceManager.UnloadAsset((object) keyValuePair.Value);
    }
    this.WeaponAssetGroup.Clear();
  }

  public override CharacterUnit GetUnitByExcelID(int excelID, bool reverse = true)
  {
    List<CharacterUnit> characterUnitList;
    if (!this.BeUnitDicByExcelID.TryGetValue(excelID, out characterUnitList))
      return (CharacterUnit) null;
    if (characterUnitList.Count > 0)
    {
      if (reverse)
      {
        int index = characterUnitList.Count - 1;
        if (index >= 0)
          return characterUnitList[index];
      }
      else
      {
        int index = 0;
        if (index < characterUnitList.Count)
          return characterUnitList[index];
      }
    }
    return (CharacterUnit) null;
  }

  public T GetUnitByExcelIDAndFrameID<T>(int excelID, int frameID, bool reverse = true) where T : CharacterUnit
  {
    List<CharacterUnit> characterUnitList;
    if (!this.BeUnitDicByExcelID.TryGetValue(excelID, out characterUnitList))
      return default (T);
    if (characterUnitList.Count > 0)
    {
      if (reverse)
      {
        for (int index = characterUnitList.Count - 1; index >= 0; --index)
        {
          CharacterUnit excelIdAndFrameId = characterUnitList[index];
          if ((frameID == -1 || excelIdAndFrameId.frameID == frameID) && excelIdAndFrameId.GetType() == typeof (T))
            return (T) excelIdAndFrameId;
        }
      }
      else
      {
        for (int index = 0; index < characterUnitList.Count; ++index)
        {
          CharacterUnit excelIdAndFrameId = characterUnitList[index];
          if ((frameID == -1 || excelIdAndFrameId.frameID == frameID) && excelIdAndFrameId.GetType() == typeof (T))
            return (T) excelIdAndFrameId;
        }
      }
    }
    return default (T);
  }

  public bool SetAccountData(string uid, string token, string name, string secret, string sign)
  {
    if (string.IsNullOrEmpty(uid) || string.IsNullOrEmpty(token) || string.IsNullOrEmpty(secret) || string.IsNullOrEmpty(sign))
      return false;
    CharacterManager.AccountData accountData = this.accountData;
    this.accountData = new CharacterManager.AccountData(uid, token, name, secret, sign);
    return true;
  }

  public void ClearAccountData() => this.accountData = (CharacterManager.AccountData) null;

  public void ReLoginToLaunch()
  {
    switch (GameEntry.Procedure.CurrentProcedure)
    {
      case ProcedureBattle _:
      case ProcedureCity _:
        FightDataManager.ClearBattleData((Action) (() =>
        {
          LuaCSharpBridgeUtil.CloseLoading();
          Opsive.Shared.Events.EventHandler.ExecuteEvent<string>("LuaProcedure", "ProcedureRelogin");
        }));
        break;
      case ProcedureLaunch _:
        GlobalEvent.DispatchEvent("SdkSwitchAccountEvent");
        break;
      default:
        LuaCSharpBridgeUtil.CloseLoading();
        Opsive.Shared.Events.EventHandler.ExecuteEvent<string>("LuaProcedure", "ProcedureRelogin");
        break;
    }
  }

  public new void AddUnit(CharacterUnit unit)
  {
    if (!LevelManager.InCity)
      LogManager.LogError("非城镇关卡不支持外部添加Unit");
    else
      base.AddUnit(unit);
  }

  public T CreatCharacterUnit<T>(int excelID, int frameID = -1) where T : CharacterUnit, new()
  {
    if (this.lockTargetData == null)
    {
      this.lockTargetData = new CharacterLockTargetDataJobs();
      this.lockTargetData.Init();
    }
    return Singleton<CharacterManager>.GetInstance().GetUnitByExcelIDAndFrameID<T>(excelID, frameID) ?? this.Create<T>(excelID);
  }

  public void ChangeCharacterFrameColor(
    CharacterObject charaObj,
    int frameID,
    int frameSeqID,
    int suitID,
    Dictionary<int, string> netColorData = null,
    Dictionary<int, int> netAdvanceColorData = null)
  {
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle || !(bool) (UnityEngine.Object) charaObj)
      return;
    Dictionary<int, (string, Color, int)> frameAreaColor = this.GetFrameAreaColor(frameID, frameSeqID, suitID, netColorData, netAdvanceColorData);
    if (frameAreaColor == null)
      return;
    foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in frameAreaColor)
    {
      string proName = keyValuePair.Value.Item1;
      Color color = keyValuePair.Value.Item2;
      charaObj.skinRenderGroup.ChangeFrameColor(proName, color);
      if (keyValuePair.Value.Item3 > 0)
      {
        ColorPartConfig advanceColorPartConfig = CharacterFrameColorMgr.GetAdvanceColorPartConfig(keyValuePair.Value.Item3);
        if (advanceColorPartConfig == null)
          LogManager.LogError($" cant find ColorPartConfig itemID={keyValuePair.Value.Item3}");
        else
          charaObj.skinRenderGroup.ChangeAdvanceFrameColor(keyValuePair.Key, advanceColorPartConfig);
      }
      else
        charaObj.skinRenderGroup.CloseAdvanceFrameColor(keyValuePair.Key);
    }
    IDictionaryPool<int, (string, Color, int)>.Release(frameAreaColor);
  }

  public void ChangeCharacterCommonAccAreaColor(
    CharacterObject charaObj,
    AccessoryType accessoryType,
    int frameID,
    int frameSeqID,
    int suitID,
    Dictionary<int, string> netColorData = null,
    Dictionary<int, int> netAdvanceColorData = null,
    int commonAccID = 0)
  {
    if (Singleton<LevelManager>.instance.battleModeType == BattleModeType.InTestBattle)
      return;
    CommonAccessoryType commonAccessoryType = Singleton<CharacterManager>.instance.AccessoryType2CommonAccessoryType(accessoryType);
    FrameCommonAccessorySht commonAccessorySht = commonAccID != 0 ? Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(commonAccID) : GameEntry.Lua.GetCommonAccessorySht(commonAccessoryType, frameSeqID, suitID);
    if (commonAccessorySht == null)
    {
      LogManager.LogError($"Cant Get FrameCommonAccessorySht By SeqID={frameSeqID},suitID={suitID}");
    }
    else
    {
      Dictionary<int, (string, Color, int)> accessoryAreaColor = this.GetCommonAccessoryAreaColor(accessoryType, frameID, frameSeqID, suitID, commonAccessorySht.ID, netColorData, netAdvanceColorData);
      if (accessoryAreaColor == null)
        return;
      foreach (KeyValuePair<int, (string, Color, int)> keyValuePair in accessoryAreaColor)
      {
        string proName = keyValuePair.Value.Item1;
        Color color = keyValuePair.Value.Item2;
        if (accessoryType == AccessoryType.Frame)
          charaObj.skinRenderGroup.ChangeFrameColor(proName, color);
        else
          charaObj.skinRenderGroup.ChangeCommonAccColor(accessoryType, proName, color);
        if (keyValuePair.Value.Item3 > 0)
        {
          ColorPartConfig advanceColorPartConfig = CharacterFrameColorMgr.GetAdvanceColorPartConfig(keyValuePair.Value.Item3);
          if (advanceColorPartConfig == null)
            LogManager.LogError($" cant find ColorPartConfig itemID={keyValuePair.Value.Item3}");
          else
            charaObj.skinRenderGroup.ChangeCommonAccAdvanceColor(accessoryType, keyValuePair.Key, advanceColorPartConfig);
        }
        else
          charaObj.skinRenderGroup.CloseCommonAccAdvanceColor(accessoryType, keyValuePair.Key);
      }
      IDictionaryPool<int, (string, Color, int)>.Release(accessoryAreaColor);
    }
  }

  public Dictionary<int, (string, Color, int)> GetFrameAreaColor(
    int frameID,
    int frameSeqID,
    int suitID,
    Dictionary<int, string> netColorData = null,
    Dictionary<int, int> netAdvanceColorData = null)
  {
    if (Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameID) == null)
      return (Dictionary<int, (string, Color, int)>) null;
    if (frameSeqID > 0 && netColorData == null)
      netColorData = GameEntry.Lua.GetFrameMapColor(frameSeqID, suitID);
    if (frameSeqID > 0 && netAdvanceColorData == null)
      netAdvanceColorData = GameEntry.Lua.GetFrameAdvanceMapColor(frameSeqID, suitID);
    FrameSuitSht frameSuitSht = Singleton<ExcelDataLoader>.instance.Get<FrameSuitSht>(suitID);
    if (frameSuitSht == null)
    {
      LogManager.LogError($"cant find frameSuitSht frameID={frameID}");
      netColorData?.Clear();
      netAdvanceColorData?.Clear();
      return (Dictionary<int, (string, Color, int)>) null;
    }
    Dictionary<int, (string, Color, int)> frameAreaColor = IDictionaryPool<int, (string, Color, int)>.Get();
    for (int index = 1; index <= 7; ++index)
    {
      string proName;
      if (Singleton<CharacterFrameColorMgr>.instance.Area2Property(index, out proName))
      {
        Color color = Singleton<CharacterFrameColorMgr>.instance.GetSKinDefaultColor(frameSuitSht.ID, proName);
        string empty = string.Empty;
        // ISSUE: explicit non-virtual call
        if ((netColorData != null ? ((netColorData.TryGetValue(index, out empty)) ? 1 : 0) : 0) != 0 && !empty.StringIsNull())
          ColorUtility.TryParseHtmlString(empty, out color);
        if (color != Color.clear)
        {
          int num = 0;
          netAdvanceColorData?.TryGetValue(index, out num);
          frameAreaColor[index] = (proName, color, num);
        }
      }
    }
    netColorData?.Clear();
    return frameAreaColor;
  }

  public Dictionary<int, int> GetFrameAreaAdvanceColor(int frameID, int frameSeqID, int suitID)
  {
    if (Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameID) == null)
      return (Dictionary<int, int>) null;
    return frameSeqID <= 0 ? (Dictionary<int, int>) null : GameEntry.Lua.GetFrameAdvanceMapColor(frameSeqID, suitID);
  }

  public Dictionary<int, (string, Color)> GetFrameExcelAreaColor(int frameID)
  {
    FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(frameID);
    if (frameSht == null)
      return (Dictionary<int, (string, Color)>) null;
    FrameSuitSht shtByItemLinkId = ExcelUtility.GetShtByItemLinkID<FrameSuitSht>(frameSht.DefaultSuit);
    if (shtByItemLinkId == null)
    {
      LogManager.LogError($"cant find frameSuitSht frameID={frameID}");
      return (Dictionary<int, (string, Color)>) null;
    }
    Dictionary<int, (string, Color)> frameExcelAreaColor = DictionaryPool<int, (string, Color)>.Get();
    for (int index = 1; index <= 7; ++index)
    {
      string proName;
      if (Singleton<CharacterFrameColorMgr>.instance.Area2Property(index, out proName))
      {
        Color skinDefaultColor = Singleton<CharacterFrameColorMgr>.instance.GetSKinDefaultColor(shtByItemLinkId.ID, proName);
        if (skinDefaultColor != Color.clear)
          frameExcelAreaColor[index] = (proName, skinDefaultColor);
      }
    }
    return frameExcelAreaColor;
  }

  public Transform GetCharacterYZQObj(Transform charaObj, out Transform yzqParent)
  {
    yzqParent = (Transform) null;
    if (!(bool) (UnityEngine.Object) charaObj)
      return (Transform) null;
    NamePointConfig componentInChildren = charaObj.GetComponentInChildren<NamePointConfig>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return (Transform) null;
    return !componentInChildren.TryGetOrAddPointObj("YizhiqiParent", out yzqParent) ? (Transform) null : yzqParent.Find("Yizhiqi");
  }

  public CharacterUnit GetMechaUnit()
  {
    int mechaId = Singleton<TeamManager>.GetInstance().MechaID;
    return mechaId > 0 ? this.GetUnitByExcelID(mechaId, true) : (CharacterUnit) null;
  }

  protected override void LateUpdate(float timer)
  {
    this.Clean();
    base.LateUpdate(timer);
    this._characterAssetGroup?.Update();
  }

  private void Clean()
  {
    List<int> deadUnit = this.GetDeadUnit();
    IReadOnlyList<CharacterUnit> allUnit = this.GetAllUnit();
    int count = ((IReadOnlyCollection<CharacterUnit>) allUnit).Count;
    List<float> deadUnitTimer = this.GetDeadUnitTimer();
    for (int index = 0; index < count; ++index)
    {
      CharacterUnit characterUnit = allUnit[index];
      if (characterUnit != null && characterUnit.IsDead && !characterUnit.IsDemiDead && !deadUnit.Contains(characterUnit.UID))
      {
        characterUnit.DeadProgress();
        deadUnit.Add(characterUnit.UID);
        deadUnitTimer.Add(characterUnit.GetDestroyTimer());
      }
    }
    for (int index = 0; index < count; ++index)
    {
      CharacterUnit characterUnit = allUnit[index];
      if (characterUnit != null && deadUnit.Contains(characterUnit.UID) && !characterUnit.IsDead)
        deadUnit.Remove(characterUnit.UID);
    }
  }

  public bool TryGetAimAssistTarget(
    CharacterUnit charaUnit,
    Vector3 cameraPos,
    ref Vector3 dir,
    GameObject target)
  {
    if (target == null)
      target = this.lockTargetData?.GetFollowTarget();
    if (!((UnityEngine.Object) target != (UnityEngine.Object) null) || this.Character.HasState(StateFlag.BlockAccuracy))
      return false;
    float attrValue1 = charaUnit.GetAttrValue(AttributeType.AimAssistAngle, AttributeStateType.Final, false);
    float attrValue2 = charaUnit.GetAttrValue(AttributeType.MaxAimAssistAngle, AttributeStateType.Final, false);
    Vector3 vector3 = target.transform.position - cameraPos;
    float num = Mathf.Acos(Vector3.Dot(vector3, dir) / (vector3.magnitude * dir.magnitude)) * 57.29578f;
    float angle = Mathf.Min(new float[3]
    {
      attrValue1,
      attrValue2,
      num
    });
    dir = Quaternion.AngleAxis(angle, Vector3.Cross(dir, vector3)) * dir;
    return true;
  }

  public bool ChangeCharacterAccessoryByOrder(
    Transform charaObj,
    int suitID,
    int accessoryID,
    int index,
    Action<Transform> successCallback)
  {
    if (!(bool) (UnityEngine.Object) charaObj || accessoryID <= 0)
    {
      if (successCallback != null)
        successCallback((Transform) null);
      return false;
    }
    if (this.weaponLoadCtrl == null)
      this.weaponLoadCtrl = new LoadCtrl();
    this.weaponLoadCtrl.AddLoadData(charaObj, accessoryID, LoadEntityType.Accessory, successCallback, index, suitID);
    return true;
  }

  public async UniTask ChangeCharacterAccessoryArray(
    Transform charaObj,
    int suitID,
    AccessoryLoadGroupFlag groupFlag,
    Dictionary<int, FrameAccessorySht> accessoryDict,
    Action<List<Transform>> successCallback,
    List<CommonEntityData> list = null)
  {
    if (accessoryDict == null || accessoryDict.Count <= 0)
    {
      Action<List<Transform>> action = successCallback;
      if (action == null)
        ;
      else
        action((List<Transform>) null);
    }
    else
    {
      List<Transform> entityObjArray = new List<Transform>();
      foreach (KeyValuePair<int, FrameAccessorySht> keyValuePair in accessoryDict)
        UniRx.Async.UniTaskExtensions.Forget<CommonEntityData>(this.ChangeCharacterAccessory(charaObj, keyValuePair.Value.ID, suitID, keyValuePair.Key, groupFlag, (Action<Transform>) (trans => entityObjArray.Add(trans)), list));
      await UniTask.WaitUntil((Func<bool>) (() => entityObjArray.Count == accessoryDict.Count));
      Action<List<Transform>> action = successCallback;
      if (action == null)
        ;
      else
        action(entityObjArray);
    }
  }

  public async UniTask ChangeCharacterAccessoryArray(
    Transform charaObj,
    int suitID,
    AccessoryLoadGroupFlag groupFlag,
    List<int> accessoryArray,
    List<int> indexArray,
    Action<List<Transform>> successCallback)
  {
    if (!(bool) (UnityEngine.Object) charaObj)
    {
      Action<List<Transform>> action = successCallback;
      if (action == null)
        ;
      else
        action((List<Transform>) null);
    }
    else if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) accessoryArray) || LinqExtensions.IsNullOrEmpty<int>((IList<int>) indexArray))
    {
      Action<List<Transform>> action = successCallback;
      if (action == null)
        ;
      else
        action((List<Transform>) null);
    }
    else if (accessoryArray.Count != indexArray.Count)
    {
      Action<List<Transform>> action = successCallback;
      if (action == null)
        ;
      else
        action((List<Transform>) null);
    }
    else
    {
      List<Transform> entityObjArray = (List<Transform>) null;
      try
      {
        entityObjArray = IPool<Transform>.Get();
        for (int index = 0; index < accessoryArray.Count; ++index)
          UniRx.Async.UniTaskExtensions.Forget<CommonEntityData>(this.ChangeCharacterAccessory(charaObj, accessoryArray[index], suitID, indexArray[index], groupFlag, (Action<Transform>) (trans => entityObjArray.Add(trans))));
        await UniTask.WaitUntil((Func<bool>) (() => entityObjArray.Count == accessoryArray.Count));
        Action<List<Transform>> action = successCallback;
        if (action == null)
          ;
        else
          action(entityObjArray);
      }
      finally
      {
        IPool<Transform>.Release(entityObjArray);
      }
    }
  }

  public async UniTask<CommonEntityData> ChangeCharacterAccessory(
    Transform charaObj,
    int accessoryID,
    int suitID,
    int index,
    AccessoryLoadGroupFlag groupFlag,
    Action<Transform> successCallback = null,
    List<CommonEntityData> commonEntities = null)
  {
    if (accessoryID <= 0)
      return (CommonEntityData) null;
    FrameAccessorySht frameAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameAccessorySht>(accessoryID);
    if (frameAccessorySht == null)
    {
      LogManager.LogError($"Dont Find FrameAccessorySht ID={accessoryID}");
      Action<Transform> action = successCallback;
      if (action != null)
        action((Transform) null);
      return (CommonEntityData) null;
    }
    Transform loadEntity = (Transform) null;
    bool modelLoadEnd = false;
    CommonEntityData commonData = this.ChangeCharacterAccessoryByShtID(charaObj, suitID, frameAccessorySht.ID, index, groupFlag, (Action<Transform>) (trans =>
    {
      modelLoadEnd = true;
      loadEntity = trans;
    }));
    if (commonData == null)
    {
      Action<Transform> action = successCallback;
      if (action != null)
        action((Transform) null);
      return (CommonEntityData) null;
    }
    commonEntities?.Add(commonData);
    await UniTask.WaitUntil((Func<bool>) (() => modelLoadEnd));
    Action<Transform> action1 = successCallback;
    if (action1 != null)
      action1(loadEntity);
    return commonData;
  }

  public CommonEntityData ChangeCharacterAccessoryByShtID(
    Transform charaObj,
    int suitID,
    int accShtID,
    int accessoryIndex,
    AccessoryLoadGroupFlag loadStage,
    Action<Transform> callBack)
  {
    if (!this.ValidateAccessoryChangeParameters(charaObj, suitID, accShtID, false, callBack))
      return (CommonEntityData) null;
    CharacterManager.AccessoryChangeContext context = this.PrepareAccessoryChangeContext(charaObj, suitID, accShtID, accessoryIndex, callBack, loadStage);
    return context == null ? (CommonEntityData) null : this.LoadNewAccessory(charaObj, context.ResID, suitID, accessoryIndex, context, callBack);
  }

  private CharacterManager.AccessoryChangeContext PrepareAccessoryChangeContext(
    Transform charaObj,
    int suitID,
    int accessoryShtID,
    int accessoryIndex,
    Action<Transform> callBack,
    AccessoryLoadGroupFlag loadStage)
  {
    FrameSuitSht frameSuitSht = Singleton<ExcelDataLoader>.instance.Get<FrameSuitSht>(suitID);
    if (frameSuitSht == null)
    {
      LogManager.LogError($"error:[替换饰品失败] 角色={charaObj} 没有找到suitID={suitID}的FrameSuitSht");
      return (CharacterManager.AccessoryChangeContext) null;
    }
    Transform accessoryParent;
    string accessoryName;
    Transform characterAccessoryObj = this.GetCharacterAccessoryObj(charaObj, out accessoryParent, out accessoryName, accessoryIndex);
    if (!(bool) (UnityEngine.Object) accessoryParent)
    {
      LogManager.LogError($"error:[替换饰品失败] 角色={charaObj} 没有找到装饰品ModelSlot节点");
      if (callBack != null)
        callBack((Transform) null);
      return (CharacterManager.AccessoryChangeContext) null;
    }
    CharacterFrameComponent component1 = accessoryParent.GetComponent<CharacterFrameComponent>();
    CommonEntityObject commonEntityObject = (CommonEntityObject) null;
    if ((bool) (UnityEngine.Object) characterAccessoryObj)
      commonEntityObject = GameObjectExtensions.GetCachedComponent<CommonEntityObject>(characterAccessoryObj.gameObject);
    LODGroup component2 = charaObj.GetComponent<LODGroup>();
    return new CharacterManager.AccessoryChangeContext()
    {
      OldAccessory = characterAccessoryObj,
      ModelSlot = accessoryParent,
      AccessoryName = accessoryName,
      FrameColorComponent = component1,
      OldAccessoryEntity = commonEntityObject,
      LodGroup = component2,
      SlotIndex = accessoryIndex,
      FrameSuitSht = frameSuitSht,
      AccShtID = accessoryShtID,
      GroupFlag = loadStage,
      ResID = Singleton<ExcelDataLoader>.instance.Get<FrameAccessorySht>(accessoryShtID).ResID
    };
  }

  private CommonEntityData LoadNewAccessory(
    Transform charaObj,
    int resID,
    int suitID,
    int accessoryIndex,
    CharacterManager.AccessoryChangeContext context,
    Action<Transform> callBack)
  {
    bool isLodPath;
    string assetPath = CharacterManager.GetAccessoryLodPath(resID, context.LodGroup, out isLodPath);
    return (CommonEntityData) EntityExtension.ShowExclusiveAccessoryByFullPath(assetPath, suitID, context.AccShtID, accessoryIndex, context.GroupFlag.ToString(), (TPSFramework.CreateBeObjectSuccessCallback) (obj => this.ProcessNewAccessory(charaObj, resID, accessoryIndex, assetPath, obj, context, isLodPath, callBack)));
  }

  private void ProcessNewAccessory(
    Transform charaObj,
    int resID,
    int accessoryIndex,
    string assetPath,
    CommonEntityObject newAccessoryObj,
    CharacterManager.AccessoryChangeContext context,
    bool isLodPath,
    Action<Transform> callBack)
  {
    try
    {
      if (!(bool) (UnityEngine.Object) charaObj)
      {
        EntityExtension.HideCommonEntity((BaseObject) newAccessoryObj);
        if (callBack == null)
          return;
        callBack((Transform) null);
      }
      else
      {
        this.CleanupOldAccessory(context.OldAccessory, context.OldAccessoryEntity);
        this.OpenOrCloseConflictForAccessory(charaObj, context.OldAccessoryEntity, true);
        this.OpenOrCloseConflictForAccessory(charaObj, newAccessoryObj, false);
        this.SetupNewAccessoryBasicProperties(newAccessoryObj.transform, context, assetPath);
        if (!this.ProcessAccessoryExtractor(charaObj, context.OldAccessoryEntity, newAccessoryObj.transform, isLodPath, resID, callBack))
          return;
        this.FinalizeAccessorySetup(charaObj, newAccessoryObj, context, accessoryIndex);
        if (callBack == null)
          return;
        callBack(newAccessoryObj.transform);
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("error:[替换饰品失败] 处理新配件时发生异常: " + ex.Message);
      if (callBack == null)
        return;
      callBack((Transform) null);
    }
  }

  private void CleanupOldAccessory(Transform oldAccessory, CommonEntityObject oldAccessoryEntity)
  {
    if (!(bool) (UnityEngine.Object) oldAccessory || (bool) (UnityEngine.Object) oldAccessoryEntity)
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) oldAccessory.gameObject);
  }

  private void SetupNewAccessoryBasicProperties(
    Transform newAccessoryObj,
    CharacterManager.AccessoryChangeContext context,
    string assetPath)
  {
    newAccessoryObj.gameObject.name = context.AccessoryName;
    Transform transform = newAccessoryObj.transform;
    transform.SetParent(context.ModelSlot);
    transform.localPosition = Vector3.zero;
    transform.localRotation = Quaternion.identity;
  }

  private bool ProcessAccessoryExtractor(
    Transform charaObj,
    CommonEntityObject oldAccessoryEntity,
    Transform newAccessoryObj,
    bool isLodPath,
    int resID,
    Action<Transform> callBack)
  {
    if (CharacterManager.ChangeAccessoryExtractor(charaObj.transform, oldAccessoryEntity, newAccessoryObj, isLodPath))
      return true;
    LogManager.LogError($"武器 name={newAccessoryObj.name} resID={resID} ChangeAccessoryExtractor Error");
    if (callBack != null)
      callBack((Transform) null);
    return false;
  }

  private void FinalizeAccessorySetup(
    Transform charaObj,
    CommonEntityObject newAccessoryObj,
    CharacterManager.AccessoryChangeContext context,
    int accessoryIndex)
  {
    if ((UnityEngine.Object) newAccessoryObj == (UnityEngine.Object) null)
      return;
    if (newAccessoryObj is ShowModelObjectBase showModelObjectBase)
      showModelObjectBase.SetFXToTargetChild(charaObj, true);
    newAccessoryObj.gameObject.SetLayer(context.ModelSlot.gameObject.layer);
    bool flag = this.IsConflictWithCommonAcc(context.ModelSlot, accessoryIndex);
    newAccessoryObj.gameObject.CustomActive(!flag);
    if ((bool) (UnityEngine.Object) context.FrameColorComponent)
    {
      if ((bool) (UnityEngine.Object) context.OldAccessoryEntity)
        context.FrameColorComponent.RmvInvalidRendererData(AccessoryType.Frame, context.OldAccessoryEntity.gameObject);
      context.FrameColorComponent.AddNewTransform(newAccessoryObj.gameObject);
    }
    CharacterManager.SkinnedMeshAdd2LodGroup(context.LodGroup, newAccessoryObj.transform);
  }

  private static bool ChangeAccessoryExtractor(
    Transform root,
    CommonEntityObject oldAccessory,
    Transform newAccessory,
    bool isLodPrefab)
  {
    if (!(bool) (UnityEngine.Object) newAccessory)
      return false;
    return !isLodPrefab ? CharacterManager.ChangeAccessoryForNotLod(root, oldAccessory, newAccessory) : CharacterManager.ChangeAccessoryForLod(root, oldAccessory, newAccessory);
  }

  private static bool ChangeAccessoryForNotLod(
    Transform root,
    CommonEntityObject oldAccessory,
    Transform newAccessory)
  {
    MeshExtractor component = newAccessory.GetComponent<MeshExtractor>();
    if (!(bool) (UnityEngine.Object) component)
    {
      LogManager.LogError($"武器 name={newAccessory.name} resID 没有找到 MeshExtractor");
      return false;
    }
    component.SetMeshBonds(root.transform);
    if (newAccessory.childCount > 0)
    {
      MeshExtractor[] componentsInChildren = newAccessory.GetComponentsInChildren<MeshExtractor>();
      if (!LinqExtensions.IsNullOrEmpty<MeshExtractor>((IList<MeshExtractor>) componentsInChildren))
        LinqExtensions.ForEach<MeshExtractor>((IEnumerable<MeshExtractor>) componentsInChildren, (Action<MeshExtractor>) (x => x.SetMeshBonds(root.transform)));
    }
    if (!(bool) (UnityEngine.Object) oldAccessory)
      return true;
    CharacterManager.SetAccessoryBlendShapes(oldAccessory.transform, component);
    oldAccessory.HideOn();
    return true;
  }

  private static bool ChangeAccessoryForLod(
    Transform root,
    CommonEntityObject oldAccessory,
    Transform newAccessory)
  {
    MeshExtractor[] componentsInChildren = newAccessory.transform.GetComponentsInChildren<MeshExtractor>();
    if (LinqExtensions.IsNullOrEmpty<MeshExtractor>((IList<MeshExtractor>) componentsInChildren))
      return false;
    LinqExtensions.ForEach<MeshExtractor>((IEnumerable<MeshExtractor>) componentsInChildren, (Action<MeshExtractor>) (x => x.SetMeshBonds(root)));
    if ((bool) (UnityEngine.Object) oldAccessory)
    {
      int childCount1 = oldAccessory.transform.childCount;
      int childCount2 = newAccessory.childCount;
      if (childCount1 > 0 && childCount1 == childCount2)
      {
        for (int index = 0; index < childCount1; ++index)
        {
          MeshExtractor component1 = oldAccessory.transform.GetChild(index).GetComponent<MeshExtractor>();
          MeshExtractor component2 = newAccessory.GetChild(index).GetComponent<MeshExtractor>();
          if ((bool) (UnityEngine.Object) component1 && (bool) (UnityEngine.Object) component2)
            CharacterManager.SetAccessoryBlendShapes(component1.transform, component2);
        }
      }
      oldAccessory.HideOn();
    }
    return true;
  }

  private static void SetAccessoryBlendShapes(
    Transform oldWeaponEntity,
    MeshExtractor meshExtractor)
  {
    MeshExtractor componentInChildren = oldWeaponEntity.GetComponentInChildren<MeshExtractor>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return;
    float shape1;
    componentInChildren.GetCurrentShapeNum(out shape1);
    meshExtractor.SetBlendShapes(shape1);
    int childCount1 = componentInChildren.transform.childCount;
    int childCount2 = meshExtractor.transform.childCount;
    if (childCount1 > 0 && childCount1 == childCount2)
    {
      for (int index = 0; index < childCount1; ++index)
      {
        MeshExtractor component1 = componentInChildren.transform.GetChild(index).GetComponent<MeshExtractor>();
        MeshExtractor component2 = meshExtractor.transform.GetChild(index).GetComponent<MeshExtractor>();
        if ((bool) (UnityEngine.Object) component1 && (bool) (UnityEngine.Object) component2)
        {
          float shape2;
          component1.GetCurrentShapeNum(out shape2);
          component2.SetBlendShapes(shape2);
          component1.RmvBonesRef();
        }
      }
    }
    componentInChildren.RmvBonesRef();
  }

  public void RecycleShowCharacterAccessories(BaseObject beObject)
  {
    if (!(bool) (UnityEngine.Object) beObject)
      return;
    this.RmvAccCacheFromFrameComp(beObject);
    for (int accessoryIndex = 0; accessoryIndex < CharacterManager.MaxAccessoryCount + 1; ++accessoryIndex)
    {
      Transform accessoryParent;
      Transform characterAccessoryObj = this.GetCharacterAccessoryObj(beObject.transform, out accessoryParent, out string _, accessoryIndex, false);
      if (!((UnityEngine.Object) characterAccessoryObj == (UnityEngine.Object) null))
      {
        CommonEntityObject cachedComponent = GameObjectExtensions.GetCachedComponent<CommonEntityObject>(characterAccessoryObj.gameObject);
        if (!((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null))
        {
          this.OpenOrCloseConflictForAccessory(beObject.transform, cachedComponent, true);
          GameObjectExtensions.GetCachedComponent<CharacterFrameComponent>(accessoryParent.gameObject);
          CharacterManager.SetBlendShapes(cachedComponent);
          EntityExtension.HideCommonEntity((BaseObject) cachedComponent);
        }
      }
    }
  }

  private void RmvAccCacheFromFrameComp(BaseObject beObject)
  {
    Transform transform = beObject.transform.Find("ModelSlot");
    if (!(bool) (UnityEngine.Object) transform)
      return;
    CharacterFrameComponent component = transform.GetComponent<CharacterFrameComponent>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.RmvInvalidDynamicAccTypeData(AccessoryType.Frame);
  }

  public bool ExistsOriAccessory(Transform charaObj, int accessoryIndex)
  {
    Transform t = charaObj.Find("ModelSlot");
    return !((UnityEngine.Object) t == (UnityEngine.Object) null) && (bool) (UnityEngine.Object) t.FindChildActiveByContinueName($"Item_0{accessoryIndex}");
  }

  public async UniTask ChangePetAppearanceArray(
    Transform petObj,
    int petID,
    List<int> petAppearanceArray,
    Action<List<Transform>> successCallback)
  {
    if (!this.ValidatePetAppearanceChangeParameters(petObj, petID, petAppearanceArray))
    {
      Action<List<Transform>> action = successCallback;
      if (action != null)
        action((List<Transform>) null);
    }
    List<Transform> entityObjArray = (List<Transform>) null;
    try
    {
      entityObjArray = IPool<Transform>.Get();
      for (int index = 0; index < petAppearanceArray.Count; ++index)
        UniRx.Async.UniTaskExtensions.Forget<CommonEntityData>(this.ChangePetAppearance(petObj, petID, petAppearanceArray[index], (Action<Transform>) (trans =>
        {
          if (!(bool) (UnityEngine.Object) trans)
            return;
          entityObjArray.Add(trans);
        })));
      if (!await UniTaskExtensions.WaitUntilTimeout((Func<bool>) (() => entityObjArray.Count == petAppearanceArray.Count), 6f))
      {
        LogManager.LogError($"PetAppearance loading timeout after 6 seconds for ResID={petAppearanceArray}");
        Action<List<Transform>> action = successCallback;
        if (action == null)
          ;
        else
          action((List<Transform>) null);
      }
      else
      {
        if (!(bool) (UnityEngine.Object) petObj)
        {
          for (int index = entityObjArray.Count - 1; index >= 0; --index)
          {
            Transform transform = entityObjArray[index];
            if ((bool) (UnityEngine.Object) transform)
              EntityExtension.HideCommonEntity(transform.GetComponent<BaseObject>());
          }
          entityObjArray.Clear();
        }
        Action<List<Transform>> action = successCallback;
        if (action == null)
          ;
        else
          action(entityObjArray);
      }
    }
    finally
    {
      IPool<Transform>.Release(entityObjArray);
    }
  }

  private bool ValidatePetAppearanceChangeParameters(
    Transform petObj,
    int petID,
    List<int> petAppearanceArray)
  {
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) petAppearanceArray) || (UnityEngine.Object) petObj == (UnityEngine.Object) null)
      return false;
    for (int index = petAppearanceArray.Count - 1; index >= 0; --index)
    {
      PetAppearanceSht petAppearanceSht = Singleton<ExcelDataLoader>.instance.Get<PetAppearanceSht>(petAppearanceArray[index]);
      if (petAppearanceSht == null)
      {
        LogManager.LogError($"Dont Find petAppearanceSht ID={petAppearanceArray[index]}");
        petAppearanceArray.RemoveAt(index);
      }
      else if (petAppearanceSht.ResID <= 0)
        petAppearanceArray.RemoveAt(index);
    }
    return petAppearanceArray.Count > 0;
  }

  private async UniTask<CommonEntityData> ChangePetAppearance(
    Transform petObj,
    int petID,
    int petAppearanceID,
    Action<Transform> successCallback = null,
    List<CommonEntityData> commonEntities = null)
  {
    if (petID <= 0)
      return (CommonEntityData) null;
    Transform loadEntity = (Transform) null;
    bool modelLoadEnd = false;
    CommonEntityData commonData = this.ChangePetAppearanceByShtID(petObj, petID, petAppearanceID, (Action<Transform>) (trans =>
    {
      modelLoadEnd = true;
      loadEntity = trans;
    }));
    if (commonData == null)
    {
      Action<Transform> action = successCallback;
      if (action != null)
        action((Transform) null);
      return (CommonEntityData) null;
    }
    commonEntities?.Add(commonData);
    await UniTask.WaitUntil((Func<bool>) (() => modelLoadEnd));
    Action<Transform> action1 = successCallback;
    if (action1 != null)
      action1(loadEntity);
    return commonData;
  }

  private CommonEntityData ChangePetAppearanceByShtID(
    Transform petObj,
    int petShtID,
    int petAppearanceShtID,
    Action<Transform> callBack)
  {
    CharacterManager.PetChangeContext context = this.PreparePetAppearanceChangeContext(petObj, petShtID, petAppearanceShtID, callBack);
    return context == null ? (CommonEntityData) null : this.LoadNewPetAppearance(context, callBack);
  }

  private CharacterManager.PetChangeContext PreparePetAppearanceChangeContext(
    Transform petObj,
    int petID,
    int petAppearanceShtID,
    Action<Transform> callBack)
  {
    PetSht petSht = Singleton<ExcelDataLoader>.instance.Get<PetSht>(petID);
    Transform transform = petObj.Find("ModelSlot");
    if (!(bool) (UnityEngine.Object) transform)
      return (CharacterManager.PetChangeContext) null;
    LODGroup component = petObj.GetComponent<LODGroup>();
    PetAppearanceSht petAppearanceSht = Singleton<ExcelDataLoader>.instance.Get<PetAppearanceSht>(petAppearanceShtID);
    return new CharacterManager.PetChangeContext()
    {
      PetObj = petObj,
      PetSht = petSht,
      ModelSlot = transform,
      LODGroup = component,
      PetAppearanceSht = petAppearanceSht,
      ResID = petAppearanceSht.ResID
    };
  }

  private CommonEntityData LoadNewPetAppearance(
    CharacterManager.PetChangeContext context,
    Action<Transform> callBack)
  {
    bool isLodPath;
    return (CommonEntityData) EntityExtension.ShowPetAppearanceByFullPath(CharacterManager.GetAccessoryLodPath(context.ResID, context.LODGroup, out isLodPath), context.PetSht.ID, context.PetAppearanceSht.ID, (TPSFramework.CreateBeObjectSuccessCallback) (obj => this.ProcessNewPetAppearance(obj, context, isLodPath, callBack)));
  }

  private void ProcessNewPetAppearance(
    CommonEntityObject newPetAppearanceObj,
    CharacterManager.PetChangeContext context,
    bool isLodPath,
    Action<Transform> callBack)
  {
    try
    {
      if (!(bool) (UnityEngine.Object) context.PetObj)
      {
        EntityExtension.HideCommonEntity((BaseObject) newPetAppearanceObj);
        if (callBack == null)
          return;
        callBack((Transform) null);
      }
      else
      {
        this.SetupNewPetAppearanceBasicProperties(newPetAppearanceObj.transform, context);
        if (!this.ProcessAccessoryExtractor(context.PetObj, (CommonEntityObject) null, newPetAppearanceObj.transform, isLodPath, context.ResID, callBack))
          return;
        this.FinalizePetAppearanceSetup(newPetAppearanceObj, context);
        if (callBack == null)
          return;
        callBack(newPetAppearanceObj.transform);
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("error:[宠物] 创建部位实体 处理新配件时发生异常: " + ex.Message);
      if (callBack == null)
        return;
      callBack((Transform) null);
    }
  }

  private void SetupNewPetAppearanceBasicProperties(
    Transform newObj,
    CharacterManager.PetChangeContext context)
  {
    newObj.gameObject.name = context.PetAppearanceSht.Name;
    Transform p = (UnityEngine.Object) context.ModelSlot != (UnityEngine.Object) null ? context.ModelSlot : context.PetObj;
    Transform transform = newObj.transform;
    transform.SetParent(p);
    transform.localPosition = Vector3.zero;
    transform.localRotation = Quaternion.identity;
  }

  private void FinalizePetAppearanceSetup(
    CommonEntityObject newObj,
    CharacterManager.PetChangeContext context)
  {
    if (!(bool) (UnityEngine.Object) newObj)
      return;
    if (newObj is ShowModelObjectBase showModelObjectBase)
      showModelObjectBase.SetFXToTargetChild(context.PetObj, (bool) (UnityEngine.Object) newObj);
    int layer = (UnityEngine.Object) context.ModelSlot != (UnityEngine.Object) null ? context.ModelSlot.gameObject.layer : context.PetObj.gameObject.layer;
    if ((bool) (UnityEngine.Object) context.ModelSlot)
      context.ModelSlot.gameObject.SetLayer(layer);
    else
      context.PetObj.gameObject.SetLayer(layer);
    CharacterManager.SkinnedMeshAdd2LodGroup(context.LODGroup, newObj.transform);
  }

  public void RecycleShowPetAppearance(Transform petObject)
  {
    if (!(bool) (UnityEngine.Object) petObject)
      return;
    this.RecyclePetObjLightObj(petObject);
    PetAppearanceEntityObject[] objAllEntityComps = this.GetPetObjAllEntityComps(petObject);
    if (objAllEntityComps == null)
      return;
    foreach (PetAppearanceEntityObject appearanceEntityObject in objAllEntityComps)
    {
      if ((bool) (UnityEngine.Object) appearanceEntityObject)
      {
        CharacterManager.SetBlendShapes((CommonEntityObject) appearanceEntityObject);
        EntityExtension.HideCommonEntity((BaseObject) appearanceEntityObject);
      }
    }
  }

  public void RecycleSinglePetAppearance(Transform petObject)
  {
    if (!(bool) (UnityEngine.Object) petObject)
      return;
    PetAppearanceEntityObject component = petObject.GetComponent<PetAppearanceEntityObject>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    CharacterManager.SetBlendShapes((CommonEntityObject) component);
    EntityExtension.HideCommonEntity((BaseObject) component);
  }

  public void RecyclePetObjLightObj(Transform petObject)
  {
    if (!(bool) (UnityEngine.Object) petObject)
      return;
    Transform renderObjParent = this.GetRenderObjParent(petObject);
    if (!(bool) (UnityEngine.Object) renderObjParent)
      return;
    Transform lightObject = renderObjParent.Find(CharacterManager.PET_LIGHT_NAME);
    if ((UnityEngine.Object) lightObject == (UnityEngine.Object) null)
      return;
    this.RecycleLightObj(lightObject);
  }

  public void RecycleLightObj(Transform lightObject)
  {
    if (!(bool) (UnityEngine.Object) lightObject)
      return;
    CommonEntityObject component = lightObject.GetComponent<CommonEntityObject>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      return;
    ParticleSystem[] componentsInChildren = component.GetComponentsInChildren<ParticleSystem>();
    if (!LinqExtensions.IsNullOrEmpty<ParticleSystem>((IList<ParticleSystem>) componentsInChildren))
    {
      foreach (ParticleSystem particleSystem in componentsInChildren)
      {
        ParticleSystem.ShapeModule shape = particleSystem.shape;
        (shape).skinnedMeshRenderer = (SkinnedMeshRenderer) null;
      }
    }
    EntityExtension.HideCommonEntity((BaseObject) component);
  }

  private PetAppearanceEntityObject[] GetPetObjAllEntityComps(Transform petObject)
  {
    return this.GetRenderObjParent(petObject).GetComponentsInChildren<PetAppearanceEntityObject>();
  }

  public void SetPetColor(Transform petObject, int colorIndex, bool SetLightColor)
  {
    if (colorIndex < 0 || (UnityEngine.Object) petObject == (UnityEngine.Object) null)
      return;
    Transform renderObjParent = Singleton<CharacterManager>.instance.GetRenderObjParent(petObject.transform);
    if (!(bool) (UnityEngine.Object) renderObjParent)
      return;
    Renderer[] componentsInChildren1 = renderObjParent.GetComponentsInChildren<Renderer>(true);
    MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
    foreach (Renderer renderer in componentsInChildren1)
    {
      renderer.SetPropertyBlock((MaterialPropertyBlock) null);
      renderer.GetPropertyBlock(materialPropertyBlock);
      Singleton<CharacterFrameColorMgr>.instance.SetPetColor(colorIndex, materialPropertyBlock);
      if (SetLightColor)
        Singleton<CharacterFrameColorMgr>.instance.SetPetEmissionColor(colorIndex, materialPropertyBlock);
      this.SetSpecialMatProperty(petObject, materialPropertyBlock);
      renderer.SetPropertyBlock(materialPropertyBlock);
    }
    if (!SetLightColor)
      return;
    Color petParticleColor = Singleton<CharacterFrameColorMgr>.instance.GetPetParticleColor(colorIndex);
    if (petParticleColor == Color.clear)
      return;
    Transform transform = renderObjParent.transform.Find(CharacterManager.PET_LIGHT_NAME);
    if (!(bool) (UnityEngine.Object) transform)
      return;
    ParticleSystem[] componentsInChildren2 = transform.GetComponentsInChildren<ParticleSystem>();
    if (LinqExtensions.IsNullOrEmpty<ParticleSystem>((IList<ParticleSystem>) componentsInChildren2))
      return;
    foreach (ParticleSystem particleSystem in componentsInChildren2)
    {
      ParticleSystem.MainModule main = particleSystem.main;
      (main).startColor = (petParticleColor);
    }
  }

  private void SetSpecialMatProperty(Transform root, MaterialPropertyBlock bloak)
  {
    if (!(bool) (UnityEngine.Object) root)
      return;
    UIObject3DObjectBase component = root.transform.GetComponent<UIObject3DObjectBase>();
    bloak?.SetFloat(TeamCharacterManager.TeamLightShaderProperty, component is TeamPetObj ? 1f : 0.0f);
  }

  public async UniTask SetPetLightEffect(
    Transform petObject,
    bool light,
    Action<Transform> callBack = null)
  {
    Transform parent;
    if (!light)
      parent = (Transform) null;
    else if (!(bool) (UnityEngine.Object) petObject)
    {
      parent = (Transform) null;
    }
    else
    {
      parent = Singleton<CharacterManager>.instance.GetRenderObjParent(petObject.transform);
      if (!(bool) (UnityEngine.Object) parent)
      {
        parent = (Transform) null;
      }
      else
      {
        CommonEntityObject commonEntityObject = (CommonEntityObject) null;
        EntityExtension.ShowCommonEntity(61233708, (TPSFramework.CreateBeObjectSuccessCallback) (entity => commonEntityObject = entity));
        if (!await UniTaskExtensions.WaitUntilTimeout((Func<bool>) (() => (UnityEngine.Object) commonEntityObject != (UnityEngine.Object) null), 5f))
        {
          LogManager.LogError($"PetLight loading timeout after 5 seconds for ResID={61233708}. " + "This may be caused by breakpoints in Editor mode.");
          Action<Transform> action = callBack;
          if (action == null)
          {
            parent = (Transform) null;
          }
          else
          {
            action((Transform) null);
            parent = (Transform) null;
          }
        }
        else
        {
          if ((bool) (UnityEngine.Object) commonEntityObject)
          {
            if (!(bool) (UnityEngine.Object) parent)
            {
              EntityExtension.HideCommonEntity((BaseObject) commonEntityObject);
              Action<Transform> action = callBack;
              if (action == null)
              {
                parent = (Transform) null;
                return;
              }
              action((Transform) null);
              parent = (Transform) null;
              return;
            }
            Transform transform = commonEntityObject.transform;
            transform.SetParent(parent);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            GameObject gameObject = transform.gameObject;
            gameObject.name = CharacterManager.PET_LIGHT_NAME;
            gameObject.SetLayer(parent.gameObject.layer);
            SkinnedMeshRenderer component = parent.GetChild(0).GetComponent<SkinnedMeshRenderer>();
            if ((bool) (UnityEngine.Object) component)
            {
              ParticleSystem[] componentsInChildren = commonEntityObject.transform.GetComponentsInChildren<ParticleSystem>();
              if (!LinqExtensions.IsNullOrEmpty<ParticleSystem>((IList<ParticleSystem>) componentsInChildren))
              {
                foreach (ParticleSystem particleSystem in componentsInChildren)
                {
                  ParticleSystem.ShapeModule shape = particleSystem.shape;
                  (shape).skinnedMeshRenderer = component;
                  (shape).enabled = true;
                }
              }
            }
            this.PrewarmAndPlayParticles(commonEntityObject.transform);
          }
          Action<Transform> action1 = callBack;
          if (action1 == null)
          {
            parent = (Transform) null;
          }
          else
          {
            action1(commonEntityObject.transform);
            parent = (Transform) null;
          }
        }
      }
    }
  }

  private void PrewarmAndPlayParticles(Transform root)
  {
    if ((UnityEngine.Object) root == (UnityEngine.Object) null)
      return;
    ParticleSystem[] componentsInChildren = root.GetComponentsInChildren<ParticleSystem>(true);
    if (componentsInChildren == null || componentsInChildren.Length == 0)
      return;
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      ParticleSystem particleSystem = componentsInChildren[index];
      particleSystem.Clear(true);
      particleSystem.Simulate(0.0f, true, true);
      particleSystem.Play(true);
    }
  }

  public void ChangeCharacterWeaponID(int index)
  {
    if (this.Character == null || this.Character.characterSht == null || index >= this.Character.characterSht.WeaponList.Length)
      return;
    this.Character.ReplaceWeaponByItemID(this.Character.characterSht.WeaponList[index]);
  }

  public bool ChangeCharacterWeaponByOrder(
    Transform charaObj,
    int weaponID,
    Action<Transform> sucessCbFun)
  {
    if (!(bool) (UnityEngine.Object) charaObj || weaponID <= 0)
    {
      if (sucessCbFun != null)
        sucessCbFun((Transform) null);
      return false;
    }
    if (this.weaponLoadCtrl == null)
      this.weaponLoadCtrl = new LoadCtrl();
    this.weaponLoadCtrl.AddLoadData(charaObj, weaponID, LoadEntityType.Weapon, sucessCbFun);
    return true;
  }

  public Transform GetCharacterWeaponObj(
    Transform charaObj,
    out Transform weaponParent,
    out string weaponName,
    int weaponIndex = 0)
  {
    weaponName = weaponIndex == 0 ? "Weapon" : $"{"Weapon"}{weaponIndex}";
    weaponParent = (Transform) null;
    if (!(bool) (UnityEngine.Object) charaObj)
      return (Transform) null;
    weaponParent = charaObj.transform.Find("ModelSlot");
    return !(bool) (UnityEngine.Object) weaponParent ? (Transform) null : weaponParent.FindChildActive(weaponName);
  }

  public List<CommonEntityData> ChangeCharacterWeapon(
    Transform charaObj,
    int weaponID,
    Action<List<Transform>> successCbFun,
    bool active = true)
  {
    try
    {
      if (weaponID <= 0)
        return (List<CommonEntityData>) null;
      if (!(bool) (UnityEngine.Object) charaObj)
      {
        if (successCbFun != null)
          successCbFun((List<Transform>) null);
        return (List<CommonEntityData>) null;
      }
      WeaponSht weaponSht = Singleton<ExcelDataLoader>.instance.Get<WeaponSht>(weaponID);
      if (weaponSht == null)
      {
        LogManager.LogError($"Dont Find WeaponSht ID={weaponID}");
        if (successCbFun != null)
          successCbFun((List<Transform>) null);
        return (List<CommonEntityData>) null;
      }
      List<CommonEntityData> commonDataList = new List<CommonEntityData>();
      UniRx.Async.UniTaskExtensions.Forget(this.AwaitWeaponLoadEnd(commonDataList, charaObj, weaponSht, successCbFun, active));
      return commonDataList;
    }
    catch (Exception ex)
    {
      LogManager.LogError("ChangeCharacterWeapon Fail" + ex.Message);
      return (List<CommonEntityData>) null;
    }
  }

  private async UniTask AwaitWeaponLoadEnd(
    List<CommonEntityData> commonDataList,
    Transform charaObj,
    WeaponSht weaponSht,
    Action<List<Transform>> successCbFun,
    bool active = true)
  {
    List<Transform> weapons = new List<Transform>();
    bool modelLoadEnd = false;
    CommonEntityData commonData = this.ChangeCharacterWeaponByResID(charaObj, weaponSht.Model, 0, (Action<Transform>) (trans =>
    {
      modelLoadEnd = true;
      weapons.Add(trans);
    }), active);
    if (commonData == null)
    {
      Action<List<Transform>> action = successCbFun;
      if (action == null)
      {
        commonData = (CommonEntityData) null;
      }
      else
      {
        action((List<Transform>) null);
        commonData = (CommonEntityData) null;
      }
    }
    else
    {
      commonDataList.Add(commonData);
      int[] modelGroup = weaponSht.ModelGroup;
      int weaponIndex = 0;
      int allCount = 0;
      int loadedCount = 0;
      if (!modelGroup.IntArrayIsEmpty())
      {
        foreach (int weaponResID in modelGroup)
        {
          ++weaponIndex;
          if (weaponResID != 0)
          {
            ++allCount;
            CommonEntityData commonEntityData = this.ChangeCharacterWeaponByResID(charaObj, weaponResID, weaponIndex, (Action<Transform>) (trans =>
            {
              ++loadedCount;
              weapons.Add(trans);
            }));
            if (commonEntityData != null)
              commonDataList.Add(commonEntityData);
          }
        }
      }
      if (!await UniTaskExtensions.WaitUntilTimeout((Func<bool>) (() => modelLoadEnd && allCount == loadedCount), 8f))
      {
        Action<List<Transform>> action = successCbFun;
        if (action == null)
        {
          commonData = (CommonEntityData) null;
        }
        else
        {
          action(weapons);
          commonData = (CommonEntityData) null;
        }
      }
      else
      {
        int num = await UniTask.DelayFrame(0);
        if (!active && (bool) (UnityEngine.Object) commonData.BeObject)
          commonData.BeObject.gameObject.SetActive(true);
        Action<List<Transform>> action = successCbFun;
        if (action == null)
        {
          commonData = (CommonEntityData) null;
        }
        else
        {
          action(weapons);
          commonData = (CommonEntityData) null;
        }
      }
    }
  }

  public CommonEntityData ChangeCharacterWeaponByResID(
    Transform charaObj,
    int weaponResID,
    int weaponIndex,
    Action<Transform> callBack,
    bool active = true)
  {
    if (!(bool) (UnityEngine.Object) charaObj)
    {
      LogManager.LogError("error:[替换武器失败] 角色不存在");
      Action<Transform> action = callBack;
      if (action != null)
        action((Transform) null);
      return (CommonEntityData) null;
    }
    if (weaponResID <= 0)
    {
      Action<Transform> action = callBack;
      if (action != null)
        action((Transform) null);
      return (CommonEntityData) null;
    }
    string weaponName;
    Transform modelSlot;
    Transform oldWeapon = this.GetCharacterWeaponObj(charaObj, out modelSlot, out weaponName, weaponIndex);
    if (!(bool) (UnityEngine.Object) modelSlot)
    {
      LogManager.LogError($"error:[替换武器失败] 角色={charaObj} 没有找到武器{weaponName}节点");
      Action<Transform> action = callBack;
      if (action != null)
        action((Transform) null);
      return (CommonEntityData) null;
    }
    CommonEntityObject oldWeaponEntity = (CommonEntityObject) null;
    if ((bool) (UnityEngine.Object) oldWeapon)
    {
      oldWeaponEntity = GameObjectExtensions.GetCachedComponent<CommonEntityObject>(oldWeapon.gameObject);
      if ((UnityEngine.Object) oldWeaponEntity == (UnityEngine.Object) null)
        oldWeapon.gameObject.CustomActive(false);
    }
    string path = "";
    ResourceSheetMananger.GetPath(weaponResID, ref path);
    return EntityExtension.ShowCommonEntity(weaponResID, (TPSFramework.CreateBeObjectSuccessCallback) (obj =>
    {
      if ((bool) (UnityEngine.Object) oldWeapon && !(bool) (UnityEngine.Object) oldWeaponEntity)
      {
        UnityEngine.Object.Destroy((UnityEngine.Object) oldWeapon.gameObject);
        oldWeapon = (Transform) null;
      }
      if (!(bool) (UnityEngine.Object) charaObj)
      {
        EntityExtension.HideCommonEntity((BaseObject) obj);
        Action<Transform> action = callBack;
        if (action == null)
          return;
        action((Transform) null);
      }
      else
      {
        obj.gameObject.name = weaponName;
        MeshExtractor componentInChildren = obj.GetComponentInChildren<MeshExtractor>();
        if (!(bool) (UnityEngine.Object) componentInChildren)
        {
          LogManager.LogError($"武器 name={obj.name} resID={weaponResID} 没有找到 MeshExtractor");
          Action<Transform> action = callBack;
          if (action == null)
            return;
          action((Transform) null);
        }
        else
        {
          componentInChildren.transform.SetParent(modelSlot);
          componentInChildren.SetMeshBonds(charaObj.transform);
          NamePointConfig cachedComponent = GameObjectExtensions.GetCachedComponent<NamePointConfig>(charaObj.gameObject);
          if ((bool) (UnityEngine.Object) oldWeaponEntity)
          {
            CharacterManager.SetBlendShapes(oldWeaponEntity, componentInChildren);
            this.CloseFXFollow(cachedComponent, oldWeaponEntity);
            oldWeaponEntity.HideOn();
          }
          cachedComponent.ResetPointObj("Weapon", obj.transform);
          obj.gameObject.SetLayer(modelSlot.gameObject.layer);
          obj.gameObject.CustomActive(active);
          CharacterManager.OpenFxFollow(charaObj, obj.transform);
          BeObject beObject = charaObj.gameObject.TryGetBeObject();
          if ((UnityEngine.Object) beObject != (UnityEngine.Object) null)
          {
            SkinRendererGroup skinRenderGroup = beObject.skinRenderGroup;
            if (skinRenderGroup != null)
            {
              string weaponName1 = weaponName;
              skinRenderGroup.AddWeaponRenderer(obj.transform, weaponName1, true);
            }
          }
          Action<Transform> action = callBack;
          if (action == null)
            return;
          action(obj.transform);
        }
      }
    }));
  }

  private static void OpenFxFollow(Transform charaObj, Transform obj, bool includeSelf = true)
  {
    List<FixedUpdateFollow> fixedUpdateFollowList = IPool<FixedUpdateFollow>.Get();
    obj.FindComponentsInChildren<FixedUpdateFollow>(fixedUpdateFollowList, includeSelf);
    foreach (FixedUpdateFollow fixedUpdateFollow in fixedUpdateFollowList)
    {
      if ((UnityEngine.Object) fixedUpdateFollow != (UnityEngine.Object) null)
        fixedUpdateFollow.SetFollowData(charaObj.gameObject, FixedUpdateFollow.UpdateType.ByParent);
    }
    IPool<FixedUpdateFollow>.Release(fixedUpdateFollowList);
  }

  public static void ShowOrHideOnFxFollow(Transform charaObj, bool show, bool includeSelf = true)
  {
    List<FixedUpdateFollow> results = IPool<FixedUpdateFollow>.Get();
    charaObj.FindComponentsInChildren<FixedUpdateFollow>(results, includeSelf);
    foreach (FixedUpdateFollow fixedUpdateFollow in results)
    {
      if ((UnityEngine.Object) fixedUpdateFollow != (UnityEngine.Object) null)
        fixedUpdateFollow.ShowOrHide(show);
    }
  }

  private static void SetBlendShapes(
    CommonEntityObject oldWeaponEntity,
    MeshExtractor meshExtractor)
  {
    MeshExtractor componentInChildren = oldWeaponEntity.GetComponentInChildren<MeshExtractor>();
    if ((bool) (UnityEngine.Object) componentInChildren)
    {
      float shape;
      componentInChildren.GetCurrentShapeNum(out shape);
      meshExtractor.SetBlendShapes(shape);
    }
    componentInChildren.RmvBonesRef();
  }

  public void ShowOrHideCharacterWeapon(bool isShow)
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (UnityEngine.Object) characterObj)
      return;
    Transform transform = characterObj.transform.Find("ModelSlot");
    if (!(bool) (UnityEngine.Object) transform)
      return;
    int childCount = transform.childCount;
    for (int index = 0; index < childCount; ++index)
    {
      Transform child = transform.GetChild(index);
      if (child.name.Contains("WeaponFX"))
        child.gameObject.CustomActive(isShow);
    }
  }

  public void RecycleShowCharacterWeapons(BaseObject beObject)
  {
    for (int weaponIndex = 0; weaponIndex < CharacterManager.MaxWeaponCount; ++weaponIndex)
    {
      Transform characterWeaponObj = this.GetCharacterWeaponObj(beObject.transform, out Transform _, out string _, weaponIndex);
      if (!((UnityEngine.Object) characterWeaponObj == (UnityEngine.Object) null))
      {
        CommonEntityObject cachedComponent = GameObjectExtensions.GetCachedComponent<CommonEntityObject>(characterWeaponObj.gameObject);
        if (!((UnityEngine.Object) cachedComponent == (UnityEngine.Object) null) && !((UnityEngine.Object) cachedComponent.Entity == (UnityEngine.Object) null))
        {
          CharacterManager.DebugLog(beObject, cachedComponent);
          CharacterManager.SetBlendShapes(cachedComponent);
          this.CloseFXFollow(GameObjectExtensions.GetCachedComponent<NamePointConfig>(beObject.gameObject), cachedComponent);
          EntityExtension.HideCommonEntity((BaseObject) cachedComponent);
        }
      }
    }
  }

  private static void DebugLog(BaseObject beObject, CommonEntityObject weaponObj)
  {
  }

  private void CloseFXFollow(NamePointConfig namePointConfig, CommonEntityObject weaponObj)
  {
    foreach (string particalNodeName in this.ClearParticalNodeNameList)
    {
      Transform trans;
      if (namePointConfig.TryGetOrAddPointObj(particalNodeName, out trans))
      {
        if (!(bool) (UnityEngine.Object) trans)
          break;
        foreach (FixedUpdateFollow componentsInChild in trans.GetComponentsInChildren<FixedUpdateFollow>())
        {
          if ((UnityEngine.Object) componentsInChild.originParent != (UnityEngine.Object) null && (UnityEngine.Object) componentsInChild.originParent == (UnityEngine.Object) weaponObj.transform)
          {
            componentsInChild.Clear();
            componentsInChild.transform.SetParent(weaponObj.transform);
          }
        }
      }
    }
  }

  public void VisibleFX(NamePointConfig namePointConfig, bool visible)
  {
    foreach (string particalNodeName in this.ClearParticalNodeNameList)
    {
      Transform trans;
      if (namePointConfig.TryGetOrAddPointObj(particalNodeName, out trans))
      {
        if (!(bool) (UnityEngine.Object) trans)
          break;
        trans.gameObject.SetActive(visible);
      }
    }
  }

  private class CommonAccessoryChangeContext : CharacterManager.AccessoryChangeContext
  {
    public AccessoryType AccessoryType { get; set; }

    public Transform FollowBone { get; set; }

    public int CommonAccessoryShtID { get; set; }
  }

  public class AccountData
  {
    public string account;
    public string secret;
    public string sign;
    public string token;
    public string uid;

    public AccountData(string _uid, string _token, string _account, string _secret = "", string _sign = "")
    {
      this.uid = _uid;
      this.token = _token;
      this.secret = _secret;
      this.sign = _sign;
      this.account = _account;
    }
  }

  private class AccessoryChangeContext
  {
    public Transform OldAccessory { get; set; }

    public Transform ModelSlot { get; set; }

    public string AccessoryName { get; set; }

    public CharacterFrameComponent FrameColorComponent { get; set; }

    public CommonEntityObject OldAccessoryEntity { get; set; }

    public LODGroup LodGroup { get; set; }

    public int SlotIndex { get; set; }

    public FrameSuitSht FrameSuitSht { get; set; }

    public int AccShtID { get; set; }

    public int ResID { get; set; }

    public AccessoryLoadGroupFlag GroupFlag { get; set; }
  }

  private class PetChangeContext
  {
    public Transform PetObj { get; set; }

    public Transform ModelSlot { get; set; }

    public Transform DroppingAbsord { get; set; }

    public PetSht PetSht { get; set; }

    public PetAppearanceSht PetAppearanceSht { get; set; }

    public LODGroup LODGroup { get; set; }

    public int ResID { get; set; }
  }
}
