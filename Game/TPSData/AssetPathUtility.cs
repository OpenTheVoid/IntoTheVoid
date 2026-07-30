// Decompiled with JetBrains decompiler
// Type: TPSData.AssetPathUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPSData;

public static class AssetPathUtility
{
  private static Dictionary<int, string> ResourceFullPath = new Dictionary<int, string>();
  private static Dictionary<string, string> ResourceFullPathByName = new Dictionary<string, string>();
  private static Dictionary<int, string> EffectScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> BuffScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> EntityScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> SkillScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> EntityDynamicParamsScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> SkillDynamicParamsScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> CharacterScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> WeaponScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> FrameScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> InteractiveScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> AlliedScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> EnemyScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<string, string> SpriteFullPath = new Dictionary<string, string>();
  private static Dictionary<int, string> CinemaChineFullPath = new Dictionary<int, string>();
  private static Dictionary<string, string> ScriptableObjectFullPath = new Dictionary<string, string>();
  private static Dictionary<int, string> VolumeScriptableObjectFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> ClipFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> FootEffectFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> FallEffectFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> SurfaceFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> EntityGroupFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> CameraShakeFullPath = new Dictionary<int, string>();
  private static Dictionary<string, string> MaterialAssetFullPath = new Dictionary<string, string>();
  private static Dictionary<string, string> VFXMaterialAssetFullPath = new Dictionary<string, string>();
  private static Dictionary<int, string> OneTouchDrawScriptableFullPath = new Dictionary<int, string>();
  private static Dictionary<int, string> LockPickingScriptableFullPath = new Dictionary<int, string>();

  public static string GetEffectScriptablePath(int resID)
  {
    string effectScriptablePath;
    if (AssetPathUtility.EffectScriptableFullPath.TryGetValue(resID, out effectScriptablePath))
      return effectScriptablePath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/ResData/Res{0}", resID.ToString()));
    AssetPathUtility.EffectScriptableFullPath[resID] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetBuffScriptablePath(int buffID)
  {
    string buffScriptablePath;
    if (AssetPathUtility.BuffScriptableFullPath.TryGetValue(buffID, out buffScriptablePath))
      return buffScriptablePath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/BuffData/Buff_{0}", buffID.ToString()));
    AssetPathUtility.BuffScriptableFullPath[buffID] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetEntityScriptablePath(int entityID)
  {
    string entityScriptablePath;
    if (AssetPathUtility.EntityScriptableFullPath.TryGetValue(entityID, out entityScriptablePath))
      return entityScriptablePath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/EntityData/Entity_{0}", entityID.ToString()));
    AssetPathUtility.EntityScriptableFullPath[entityID] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetSkillScriptablePath(int skillID)
  {
    string skillScriptablePath;
    if (AssetPathUtility.SkillScriptableFullPath.TryGetValue(skillID, out skillScriptablePath))
      return skillScriptablePath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/SkillData/Skill_{0}", skillID.ToString()));
    AssetPathUtility.SkillScriptableFullPath[skillID] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetEntityParamsPath(int id)
  {
    string entityParamsPath1;
    if (AssetPathUtility.EntityDynamicParamsScriptableFullPath.TryGetValue(id, out entityParamsPath1))
      return entityParamsPath1;
    string entityParamsPath2 = GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/EntityDynVar/EntityDynVar_{0}.asset", id);
    AssetPathUtility.EntityDynamicParamsScriptableFullPath[id] = entityParamsPath2;
    return entityParamsPath2;
  }

  public static string GetSkillParamsPath(int id)
  {
    string skillParamsPath1;
    if (AssetPathUtility.SkillDynamicParamsScriptableFullPath.TryGetValue(id, out skillParamsPath1))
      return skillParamsPath1;
    string skillParamsPath2 = GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/SkillDynVar/SkillDynVar_{0}.asset", id);
    AssetPathUtility.SkillDynamicParamsScriptableFullPath[id] = skillParamsPath2;
    return skillParamsPath2;
  }

  public static string GetCharacterAssetPath(int characterID)
  {
    string characterAssetPath;
    if (AssetPathUtility.CharacterScriptableFullPath.TryGetValue(characterID, out characterAssetPath))
      return characterAssetPath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/CharacterData/Char{0}", characterID.ToString()));
    AssetPathUtility.CharacterScriptableFullPath[characterID] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetWeaponAssetPath(int weaponID)
  {
    string weaponAssetPath;
    if (AssetPathUtility.WeaponScriptableFullPath.TryGetValue(weaponID, out weaponAssetPath))
      return weaponAssetPath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/WeaponData/Weapon{0}", weaponID.ToString()));
    AssetPathUtility.WeaponScriptableFullPath[weaponID] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetFrameAssetPath(int frameID)
  {
    string frameAssetPath;
    if (AssetPathUtility.FrameScriptableFullPath.TryGetValue(frameID, out frameAssetPath))
      return frameAssetPath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/FrameData/Frame{0}", frameID.ToString()));
    AssetPathUtility.FrameScriptableFullPath[frameID] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetInteractiveAssetPath(int interID)
  {
    string interactiveAssetPath;
    if (AssetPathUtility.InteractiveScriptableFullPath.TryGetValue(interID, out interactiveAssetPath))
      return interactiveAssetPath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/InteractionData/Interaction{0}", interID.ToString()));
    AssetPathUtility.InteractiveScriptableFullPath[interID] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetAlliedAssetPath(int alliedID)
  {
    string alliedAssetPath;
    if (AssetPathUtility.AlliedScriptableFullPath.TryGetValue(alliedID, out alliedAssetPath))
      return alliedAssetPath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/AlliedData/Allied{0}", alliedID.ToString()));
    AssetPathUtility.AlliedScriptableFullPath[alliedID] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetEnemyAssetPath(int enemyID)
  {
    string enemyAssetPath;
    if (AssetPathUtility.EnemyScriptableFullPath.TryGetValue(enemyID, out enemyAssetPath))
      return enemyAssetPath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/EnemyData/Enm{0}", enemyID.ToString()));
    AssetPathUtility.EnemyScriptableFullPath[enemyID] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetCinemaChineAssetPath(int cinemaChineID)
  {
    string cinemaChineAssetPath;
    if (AssetPathUtility.CinemaChineFullPath.TryGetValue(cinemaChineID, out cinemaChineAssetPath))
      return cinemaChineAssetPath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/CinemachineAsset/CinemachineAsset{0}", cinemaChineID.ToString()));
    AssetPathUtility.CinemaChineFullPath[cinemaChineID] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetSpriteAsset(string assetName)
  {
    string spriteAsset1;
    if (AssetPathUtility.SpriteFullPath.TryGetValue(assetName, out spriteAsset1))
      return spriteAsset1;
    string spriteAsset2 = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.png", assetName);
    AssetPathUtility.SpriteFullPath[assetName] = spriteAsset2;
    return spriteAsset2;
  }

  public static string GetJpgAsset(string assetName)
  {
    string jpgAsset1;
    if (AssetPathUtility.SpriteFullPath.TryGetValue(assetName, out jpgAsset1))
      return jpgAsset1;
    string jpgAsset2 = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.jpg", assetName);
    AssetPathUtility.SpriteFullPath[assetName] = jpgAsset2;
    return jpgAsset2;
  }

  public static string GetTextureAsset(string assetName)
  {
    string textureAsset1;
    if (AssetPathUtility.SpriteFullPath.TryGetValue(assetName, out textureAsset1))
      return textureAsset1;
    string textureAsset2 = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.tga", assetName);
    AssetPathUtility.SpriteFullPath[assetName] = textureAsset2;
    return textureAsset2;
  }

  public static string GetScriptableObjectAsset(string assetName)
  {
    string scriptableObjectAsset1;
    if (AssetPathUtility.ScriptableObjectFullPath.TryGetValue(assetName, out scriptableObjectAsset1))
      return scriptableObjectAsset1;
    string scriptableObjectAsset2 = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.asset", assetName);
    AssetPathUtility.ScriptableObjectFullPath[assetName] = scriptableObjectAsset2;
    return scriptableObjectAsset2;
  }

  public static string GetVolumeScriptableObjectAsset(int resID)
  {
    string scriptableObjectAsset1;
    if (AssetPathUtility.VolumeScriptableObjectFullPath.TryGetValue(resID, out scriptableObjectAsset1))
      return scriptableObjectAsset1;
    string scriptableObjectAsset2 = GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/Scriptables/VolumeAsset/Volume{0}.asset", resID);
    AssetPathUtility.VolumeScriptableObjectFullPath[resID] = scriptableObjectAsset2;
    return scriptableObjectAsset2;
  }

  public static string GetEntityFullPath(EntitySht entitySht)
  {
    if (entitySht.Prefab == 0)
    {
      LogManager.LogError($"@策划 [GetEntityAsset]  ---> 实体未配置预设体资源路径 ID: {entitySht.ID}");
      return string.Empty;
    }
    int prefab = entitySht.Prefab;
    string empty = string.Empty;
    if (ResourceSheetMananger.GetPath(prefab, ref empty))
      return AssetPathUtility.GetResFullPath(prefab, empty);
    LogManager.LogError($"@策划 [GetEntityAsset]  ---> entitySht ID: {entitySht.ID} entitySht.Prefab.Value:{entitySht.Prefab}");
    return string.Empty;
  }

  public static string GetResFullPath(string assetName)
  {
    string resFullPath;
    if (AssetPathUtility.ResourceFullPathByName.TryGetValue(assetName, out resFullPath))
      return resFullPath;
    string originalPath = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.prefab", assetName);
    if (Application.isPlaying)
      originalPath = GameEntry.Resource.ResPathProvider.GetRelResourcePath(originalPath);
    AssetPathUtility.ResourceFullPathByName[assetName] = originalPath;
    return originalPath;
  }

  public static string GetResFullPath(int resID)
  {
    string empty = string.Empty;
    if (ResourceSheetMananger.GetPath(resID, ref empty))
      return AssetPathUtility.GetResFullPath(resID, empty);
    LogManager.LogError($"@策划 [GetEntityAsset]  ---> entitySht.Prefab.Value:{resID}");
    return string.Empty;
  }

  public static string GetResFullPath(int resID, string assetName)
  {
    string resFullPath;
    if (AssetPathUtility.ResourceFullPath.TryGetValue(resID, out resFullPath))
      return resFullPath;
    string originalPath = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.prefab", assetName);
    if (Application.isPlaying)
      originalPath = GameEntry.Resource.ResPathProvider.GetRelResourcePath(originalPath);
    AssetPathUtility.ResourceFullPath[resID] = originalPath;
    return AssetPathUtility.ResourceFullPath[resID];
  }

  public static string GetAssetFullPath(int resID)
  {
    string assetFullPath;
    if (AssetPathUtility.ResourceFullPath.TryGetValue(resID, out assetFullPath))
      return assetFullPath;
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    AssetPathUtility.ResourceFullPath[resID] = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.asset", empty);
    return AssetPathUtility.ResourceFullPath[resID];
  }

  public static string GetTextFullPath(int resID)
  {
    string textFullPath;
    if (AssetPathUtility.ResourceFullPath.TryGetValue(resID, out textFullPath))
      return textFullPath;
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    AssetPathUtility.ResourceFullPath[resID] = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.json", empty);
    return AssetPathUtility.ResourceFullPath[resID];
  }

  public static string GetAnimatorControllerFullPath(int resID)
  {
    string str;
    if (AssetPathUtility.ResourceFullPath.TryGetValue(resID, out str))
      return GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.controller", str);
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    AssetPathUtility.ResourceFullPath[resID] = empty;
    return GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.controller", empty);
  }

  public static string GetAnimatorJsonFullPath(int resID)
  {
    string str;
    if (AssetPathUtility.ResourceFullPath.TryGetValue(resID, out str))
      return GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}__Export.json", str);
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    AssetPathUtility.ResourceFullPath[resID] = empty;
    return GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}__Export.json", empty);
  }

  public static string GetCameraAnimatorJsonFullPath(int resID)
  {
    string str;
    if (AssetPathUtility.ResourceFullPath.TryGetValue(resID, out str))
      return GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}_Camera__Export.json", str);
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    AssetPathUtility.ResourceFullPath[resID] = empty;
    return GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}_Camera__Export.json", empty);
  }

  public static string GetAnimatorClipFullPath(int resID)
  {
    string str;
    if (AssetPathUtility.ResourceFullPath.TryGetValue(resID, out str))
      return GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.anim", str);
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    AssetPathUtility.ResourceFullPath[resID] = empty;
    return GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.anim", empty);
  }

  public static string GetTimelineFullPath(int resID)
  {
    string timelineFullPath;
    if (AssetPathUtility.ResourceFullPath.TryGetValue(resID, out timelineFullPath))
      return timelineFullPath;
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(resID, ref empty);
    AssetPathUtility.ResourceFullPath[resID] = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.playable", empty);
    return AssetPathUtility.ResourceFullPath[resID];
  }

  public static string GetClipFullPath(int ownID, System.Type type)
  {
    string clipFullPath1;
    if (AssetPathUtility.ClipFullPath.TryGetValue(ownID, out clipFullPath1))
      return clipFullPath1;
    string clipFullPath2 = string.Empty;
    if (type == typeof (CharacterSht))
      clipFullPath2 = GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/VisualData/VisualGraphs/Characters/RuntimeData/Visual_{0}.asset", ownID);
    else if (type == typeof (EnemySht))
      clipFullPath2 = GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/VisualData/VisualGraphs/Enemies/RuntimeData/Visual_{0}.asset", ownID);
    else if (type == typeof (InteractionSht))
      clipFullPath2 = GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/VisualData/VisualGraphs/InteractiveUnit/RuntimeData/Visual_{0}.asset", ownID);
    else if (type == typeof (AlliedSht))
      clipFullPath2 = GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/VisualData/VisualGraphs/Allied/RuntimeData/Visual_{0}.asset", ownID);
    AssetPathUtility.ClipFullPath[ownID] = clipFullPath2;
    return clipFullPath2;
  }

  public static string GetIllegalWordAsset(string assetName)
  {
    return GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}", assetName);
  }

  public static string GetMaterialAsset(string assetName)
  {
    string materialAsset1;
    if (AssetPathUtility.MaterialAssetFullPath.TryGetValue(assetName, out materialAsset1))
      return materialAsset1;
    string materialAsset2 = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.mat", assetName);
    AssetPathUtility.MaterialAssetFullPath[assetName] = materialAsset2;
    return materialAsset2;
  }

  public static string GetVFXMaterialAsset(string assetName)
  {
    string vfxMaterialAsset1;
    if (AssetPathUtility.VFXMaterialAssetFullPath.TryGetValue(assetName, out vfxMaterialAsset1))
      return vfxMaterialAsset1;
    string vfxMaterialAsset2 = GameFramework.Utility.Text.Format<string>("Assets/ABResources/{0}.mat", assetName);
    AssetPathUtility.VFXMaterialAssetFullPath[assetName] = vfxMaterialAsset2;
    return vfxMaterialAsset2;
  }

  public static string GetFootEffectFullPath(int characterID)
  {
    string footEffectFullPath1;
    if (AssetPathUtility.FootEffectFullPath.TryGetValue(characterID, out footEffectFullPath1))
      return footEffectFullPath1;
    string footEffectFullPath2 = GameFramework.Utility.Text.Format<string>("Assets/ABResources/Data/Scriptables/CharacterData/Char{0}.asset", characterID.ToString());
    AssetPathUtility.FootEffectFullPath[characterID] = footEffectFullPath2;
    return footEffectFullPath2;
  }

  public static string GetFallEffectFullPath(int characterID)
  {
    string fallEffectFullPath1;
    if (AssetPathUtility.FallEffectFullPath.TryGetValue(characterID, out fallEffectFullPath1))
      return fallEffectFullPath1;
    string fallEffectFullPath2 = GameFramework.Utility.Text.Format<string>("Assets/ABResources/Data/Scriptables/CharacterData/Char{0}.asset", characterID.ToString());
    AssetPathUtility.FallEffectFullPath[characterID] = fallEffectFullPath2;
    return fallEffectFullPath2;
  }

  public static string GetSurfaceIDFullPath(int surfaceID)
  {
    string surfaceIdFullPath1;
    if (AssetPathUtility.SurfaceFullPath.TryGetValue(surfaceID, out surfaceIdFullPath1))
      return surfaceIdFullPath1;
    string surfaceIdFullPath2 = GameFramework.Utility.Text.Format<string>("Assets/ABResources/Data/Scriptables/SurfaceData/Surface{0}.asset", surfaceID.ToString());
    AssetPathUtility.SurfaceFullPath[surfaceID] = surfaceIdFullPath2;
    return surfaceIdFullPath2;
  }

  public static string GetEntityGroupFullPath(int excelID)
  {
    string entityGroupFullPath1;
    if (AssetPathUtility.EntityGroupFullPath.TryGetValue(excelID, out entityGroupFullPath1))
      return entityGroupFullPath1;
    string entityGroupFullPath2 = GameFramework.Utility.Text.Format<int>("[Entity]{0}", excelID);
    AssetPathUtility.EntityGroupFullPath[excelID] = entityGroupFullPath2;
    return entityGroupFullPath2;
  }

  public static string GetCameraShakeFullPath(int resID)
  {
    string cameraShakeFullPath1;
    if (AssetPathUtility.CameraShakeFullPath.TryGetValue(resID, out cameraShakeFullPath1) && cameraShakeFullPath1 != null)
      return cameraShakeFullPath1;
    string cameraShakeFullPath2 = GameFramework.Utility.Text.Format<int>("Assets/ABResources/Data/Scriptables/CameraShake/CameraShake{0}.asset", resID);
    AssetPathUtility.CameraShakeFullPath[resID] = cameraShakeFullPath2;
    return cameraShakeFullPath2;
  }

  public static string GetOneTouchDrawAssetPath(int id)
  {
    string touchDrawAssetPath;
    if (AssetPathUtility.OneTouchDrawScriptableFullPath.TryGetValue(id, out touchDrawAssetPath))
      return touchDrawAssetPath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/OneTouchDrawData/OneTouch{0}", id.ToString()));
    AssetPathUtility.OneTouchDrawScriptableFullPath[id] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetLockPickingAssetPath(int id)
  {
    string pickingAssetPath;
    if (AssetPathUtility.LockPickingScriptableFullPath.TryGetValue(id, out pickingAssetPath))
      return pickingAssetPath;
    string scriptableObjectAsset = AssetPathUtility.GetScriptableObjectAsset (GameFramework.Utility.Text.Format<string>("Data/Scriptables/LockPickingData/LockPicking{0}", id.ToString()));
    AssetPathUtility.LockPickingScriptableFullPath[id] = scriptableObjectAsset;
    return scriptableObjectAsset;
  }

  public static string GetShowCharacterSkeletonPath(string modelResPath)
  {
    int length = modelResPath.LastIndexOf("Show", StringComparison.Ordinal);
    if (length < 0)
      length = modelResPath.LastIndexOf("_", StringComparison.Ordinal);
    if (length >= 0)
      return modelResPath.Substring(0, length) + "_ShowSkeleton";
    LogManager.LogError("Split ResPath Error resPath=" + modelResPath);
    return "";
  }

  public static bool TryGetVideoAssetPath(int resID, out string fullPath)
  {
    fullPath = string.Empty;
    string empty = string.Empty;
    if (ResourceSheetMananger.GetPath(resID, ref empty))
      return AssetPathUtility.TryGetVideoAssetPath(empty, out fullPath);
    LogManager.LogError($"[TryGetVideoAssetPath] Error resID={resID} assetName={empty}");
    return false;
  }

  public static bool TryGetVideoAssetPath(string assetName, out string fullPath)
  {
    fullPath = string.Empty;
    if (string.IsNullOrEmpty(assetName))
      return false;
    fullPath = "Assets/ABResources/" + assetName;
    return true;
  }

  public static string GetWindowAsset(string windowName, bool usePcConfig)
  {
    string originalPath = GameFramework.Utility.Text.Format<string>("Assets/ABResources/UI/Windows/{0}/{0}.prefab", windowName);
    if (usePcConfig)
      originalPath = GameEntry.Resource.ResPathProvider.GetRelResourcePath(originalPath);
    return originalPath;
  }
}
