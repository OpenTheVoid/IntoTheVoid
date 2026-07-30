// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DynamicParamsPool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Editor;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class DynamicParamsPool
{
  private static DynamicParamsPoolBase _poolBase;
  public static int MAX_CACHE_SIZE = 20000;

  public static void Clear() => DynamicParamsPool._poolBase?.Clear();

  public static string GetDynParamsName(int id)
  {
    return DynamicParamsPool._poolBase?.GetDynParamsName(id);
  }

  public static void ReleaseEntityParams(int uid)
  {
    if (DynamicParamsPool._poolBase == null || uid <= 0 || !(DynamicParamsPool._poolBase is RuntimeParamsPool poolBase))
      return;
    poolBase.ReleaseEntityParams(uid);
  }

  public static void ChangePool(int index)
  {
  }

  public static void InitPoolBase()
  {
    if (DynamicParamsPool._poolBase != null)
      return;
    DynamicParamsPool._poolBase = (DynamicParamsPoolBase) new RuntimeParamsPool();
  }

  public static void InitAllDynVars()
  {
    DynamicParamsPool.InitEntityDynVars();
    DynamicParamsPool.InitBuffDynVars();
    DynamicParamsPool.InitSkillDynVars();
  }

  private static void InitEntityDynVars()
  {
    if (!Application.isPlaying)
      return;
    DynamicParamsPool.InitPoolBase();
    List<EntitySht> list = Singleton<ExcelDataLoader>.GetInstance().GetList<EntitySht>();
    for (int index = 0; index < list.Count; ++index)
      DynamicParamsPool.LoadVariableData($"Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/EntityDynVar/EntityDynVar_{list[index].ID}.asset");
  }

  private static void InitBuffDynVars()
  {
    if (!Application.isPlaying)
      return;
    List<BuffSht> list = Singleton<ExcelDataLoader>.GetInstance().GetList<BuffSht>();
    for (int index = 0; index < list.Count; ++index)
      DynamicParamsPool.LoadVariableData($"Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/BuffDynVar/BuffDynVar_{list[index].ID}.asset");
  }

  private static void InitSkillDynVars()
  {
    if (!Application.isPlaying)
      return;
    List<AllSkillSht> list1 = Singleton<ExcelDataLoader>.GetInstance().GetList<AllSkillSht>();
    for (int index = 0; index < list1.Count; ++index)
      DynamicParamsPool.LoadVariableData($"Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/SkillDynVar/SkillDynVar_{list1[index].ID}.asset");
    List<WeaponSht> list2 = Singleton<ExcelDataLoader>.GetInstance().GetList<WeaponSht>();
    for (int index = 0; index < list2.Count; ++index)
      DynamicParamsPool.LoadVariableData($"Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/SkillDynVar/SkillDynVar_{list2[index].ID}.asset");
  }

  public static void LoadVariableDataByID(int excelID)
  {
    if (!Application.isPlaying)
      return;
    List<AllSkillSht> list1 = Singleton<ExcelDataLoader>.GetInstance().GetList<AllSkillSht>();
    for (int index = 0; index < list1.Count; ++index)
    {
      int id = list1[index].ID;
      if (excelID == id)
      {
        DynamicParamsPool.LoadVariableData($"Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/SkillDynVar/SkillDynVar_{id}.asset");
        return;
      }
    }
    List<WeaponSht> list2 = Singleton<ExcelDataLoader>.GetInstance().GetList<WeaponSht>();
    for (int index = 0; index < list2.Count; ++index)
    {
      int id = list2[index].ID;
      if (excelID == id)
      {
        DynamicParamsPool.LoadVariableData($"Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/SkillDynVar/SkillDynVar_{id}.asset");
        return;
      }
    }
    List<BuffSht> list3 = Singleton<ExcelDataLoader>.GetInstance().GetList<BuffSht>();
    for (int index = 0; index < list3.Count; ++index)
    {
      int id = list3[index].ID;
      if (excelID == id)
      {
        DynamicParamsPool.LoadVariableData($"Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/BuffDynVar/BuffDynVar_{id}.asset");
        return;
      }
    }
    List<EntitySht> list4 = Singleton<ExcelDataLoader>.GetInstance().GetList<EntitySht>();
    for (int index = 0; index < list4.Count; ++index)
    {
      int id = list4[index].ID;
      if (excelID == id)
      {
        DynamicParamsPool.LoadVariableData($"Assets/ABResources/Data/Scriptables/VariableData/DynamicVariables/EntityDynVar/EntityDynVar_{id}.asset");
        break;
      }
    }
  }

  private static void LoadVariableData(string path)
  {
    ResourceManager.LoadAsset<VariableData>(path, new CallBack<VariableData>(DynamicParamsPool.LoadDynVars), logWarning: false);
  }

  public static void LoadDynVars(VariableData varData)
  {
    DynamicParamsPool.InitPoolBase();
    if ((Object) varData == (Object) null || varData.ParamsDict == null)
      return;
    DynamicParamsPool._poolBase.LoadDynVars(varData);
  }

  public static void SetParams<T>(int excelID, int hashKey, int uid, T @params)
  {
    DynamicParamsPool._poolBase.SetParams<T>(excelID, hashKey, uid, @params);
  }

  public static T GetParams<T>(int excelID, int hashKey, int uid)
  {
    return DynamicParamsPool._poolBase.GetParams<T>(excelID, hashKey, uid);
  }

  public static string LogParams(int excelID, int uid)
  {
    return DynamicParamsPool._poolBase.LogParams(excelID, uid);
  }
}
