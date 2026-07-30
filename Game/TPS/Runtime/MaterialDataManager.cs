// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MaterialDataManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class MaterialDataManager : BattleSingletonBase<MaterialDataManager>
{
  public static readonly string RimStrength = "_RimStrength";
  public static readonly string RimMin = "_RimMin";
  public static readonly string RimMax = "_RimMax";
  public static readonly string RimColor = "_RimColor";
  public static readonly string RimMCColor = "_RimMCColor";
  public static readonly string IceVal = "_IceVal";
  public static readonly string DissolveKey = "_DISSOLVE_ON";
  public static readonly string DissolveDefKey = "_DISSOLVEDEF_ON";
  public static readonly string DissolveInvKey = "_DISSOLVEINV_ON";
  public static readonly string FootID = "_FootPos";
  public static readonly string HeadPosID = "_HeadPos";
  public static readonly string DissolveTexID = "_DissolveTex";
  public static readonly string DissTexXID = "_DissTex_ScrollX";
  public static readonly string DissTexYID = "_DissTex_ScrollY";
  public static readonly string DissolveColorID = "_DissolveColor";
  public static readonly string DissolveSmoothID = "_DissolveSmooth";
  public static readonly string DissolveEdgeID = "_DissolveEdgeWidth";
  public static readonly string NoiseScaleID = "_NoiseScale";
  public static readonly string DissolveClipID = "_DissolveClip";
  private string path = "Assets/ABResources/Data/Scriptables/MaterialPropertyDatabase/MaterialPropertyDatabase.asset";
  private MaterialPropertyDatabase _staticDatabase;
  private Dictionary<int, MaterialPropertyOrinValue> _materialDic;
  private Dictionary<int, string> _materialNameCache = new Dictionary<int, string>();

  private string GetCachedMaterialName(int sourceMaterialID, Material material)
  {
    string cachedMaterialName1;
    if (this._materialNameCache.TryGetValue(sourceMaterialID, out cachedMaterialName1))
      return cachedMaterialName1;
    if (!((Object) material != (Object) null))
      return (string) null;
    string cachedMaterialName2 = material.name;
    if (!string.IsNullOrEmpty(cachedMaterialName2))
    {
      if (cachedMaterialName2.EndsWith(" (Instance)"))
        cachedMaterialName2 = cachedMaterialName2.Substring(0, cachedMaterialName2.Length - 11);
      else if (cachedMaterialName2.EndsWith("(Instance)"))
        cachedMaterialName2 = cachedMaterialName2.Substring(0, cachedMaterialName2.Length - 10);
      if (cachedMaterialName2.EndsWith(" (Clone)"))
        cachedMaterialName2 = cachedMaterialName2.Substring(0, cachedMaterialName2.Length - 8);
      else if (cachedMaterialName2.EndsWith("(Clone)"))
        cachedMaterialName2 = cachedMaterialName2.Substring(0, cachedMaterialName2.Length - 7);
      cachedMaterialName2 = cachedMaterialName2.Trim();
    }
    this._materialNameCache[sourceMaterialID] = cachedMaterialName2;
    return cachedMaterialName2;
  }

  public override void Init()
  {
    base.Init();
    this._materialDic = IDictionaryPool<int, MaterialPropertyOrinValue>.Get();
    this.LoadStaticDatabase();
  }

  public override void UnInit()
  {
    base.UnInit();
    if (this._materialDic != null)
    {
      foreach (KeyValuePair<int, MaterialPropertyOrinValue> keyValuePair in this._materialDic)
      {
        int num;
        MaterialPropertyOrinValue propertyOrinValue;
        keyValuePair.Deconstruct(out num, out propertyOrinValue);
        propertyOrinValue?.UnInit();
      }
      IDictionaryPool<int, MaterialPropertyOrinValue>.Release(this._materialDic);
      this._materialDic = (Dictionary<int, MaterialPropertyOrinValue>) null;
    }
    this._materialNameCache?.Clear();
  }

  private void LoadStaticDatabase()
  {
    ResourceManager.LoadScriptObject<MaterialPropertyDatabase>(this.path, (CallBack<MaterialPropertyDatabase>) (dataGroup => this._staticDatabase = dataGroup));
  }

  protected override void OnExit()
  {
    if (this._materialDic == null)
      return;
    foreach (KeyValuePair<int, MaterialPropertyOrinValue> keyValuePair in this._materialDic)
    {
      int num;
      MaterialPropertyOrinValue propertyOrinValue;
      keyValuePair.Deconstruct(out num, out propertyOrinValue);
      propertyOrinValue?.Clean();
    }
    this._materialDic.Clear();
  }

  public void AddMaterial(Material sourceMaterial)
  {
    int instanceId = sourceMaterial.GetInstanceID();
    if (this._materialDic.ContainsKey(instanceId))
      return;
    MaterialPropertyOrinValue propertyOrinValue = new MaterialPropertyOrinValue();
    propertyOrinValue.Init(sourceMaterial);
    this._materialDic.Add(instanceId, propertyOrinValue);
  }

  public void SaveFloat(int sourceMaterialID, string nameID)
  {
    MaterialPropertyOrinValue propertyOrinValue;
    if (!this._materialDic.TryGetValue(sourceMaterialID, out propertyOrinValue))
      return;
    Material material = propertyOrinValue.GetMaterial();
    if ((Object) material != (Object) null && (Object) this._staticDatabase != (Object) null && this._staticDatabase.TryGetDefaultFloatByName(this.GetCachedMaterialName(sourceMaterialID, material), nameID, out float _))
      return;
    propertyOrinValue.SaveFloat(Shader.PropertyToID(nameID));
  }

  public void SaveColor(int sourceMaterialID, string nameID)
  {
    MaterialPropertyOrinValue propertyOrinValue;
    if (!this._materialDic.TryGetValue(sourceMaterialID, out propertyOrinValue))
      return;
    Material material = propertyOrinValue.GetMaterial();
    if ((Object) material != (Object) null && (Object) this._staticDatabase != (Object) null && this._staticDatabase.TryGetDefaultColorByName(this.GetCachedMaterialName(sourceMaterialID, material), nameID, out Color _))
      return;
    propertyOrinValue.SaveColor(Shader.PropertyToID(nameID));
  }

  public void SaveInt(int sourceMaterialID, string nameID)
  {
    MaterialPropertyOrinValue propertyOrinValue;
    if (!this._materialDic.TryGetValue(sourceMaterialID, out propertyOrinValue))
      return;
    Material material = propertyOrinValue.GetMaterial();
    if ((Object) material != (Object) null && (Object) this._staticDatabase != (Object) null && this._staticDatabase.TryGetDefaultColorByName(this.GetCachedMaterialName(sourceMaterialID, material), nameID, out Color _))
      return;
    propertyOrinValue.SaveInt(Shader.PropertyToID(nameID));
  }

  public void SaveTexture(int sourceMaterialID, string nameID)
  {
    MaterialPropertyOrinValue propertyOrinValue;
    if (!this._materialDic.TryGetValue(sourceMaterialID, out propertyOrinValue))
      return;
    Material material = propertyOrinValue.GetMaterial();
    if ((Object) material != (Object) null && (Object) this._staticDatabase != (Object) null && this._staticDatabase.TryGetDefaultColorByName(this.GetCachedMaterialName(sourceMaterialID, material), nameID, out Color _))
      return;
    propertyOrinValue.SaveTexture(Shader.PropertyToID(nameID));
  }

  public Color GetColor(int sourceMaterialID, string nameID)
  {
    MaterialPropertyOrinValue propertyOrinValue;
    if (this._materialDic.TryGetValue(sourceMaterialID, out propertyOrinValue))
    {
      Material material = propertyOrinValue.GetMaterial();
      Color color;
      return (Object) material != (Object) null && (Object) this._staticDatabase != (Object) null && this._staticDatabase.TryGetDefaultColorByName(this.GetCachedMaterialName(sourceMaterialID, material), nameID, out color) ? color : propertyOrinValue.GetColor(Shader.PropertyToID(nameID));
    }
    Debug.LogWarning((object) $"[MaterialDataManager] 材质ID:{sourceMaterialID} 的Color属性:{nameID} 在静态和动态数据中都不存在");
    return Color.white;
  }

  public float GetFloat(int sourceMaterialID, string nameID)
  {
    MaterialPropertyOrinValue propertyOrinValue;
    if (!this._materialDic.TryGetValue(sourceMaterialID, out propertyOrinValue))
      return 0.0f;
    Material material = propertyOrinValue.GetMaterial();
    float num;
    return (Object) material != (Object) null && (Object) this._staticDatabase != (Object) null && this._staticDatabase.TryGetDefaultFloatByName(this.GetCachedMaterialName(sourceMaterialID, material), nameID, out num) ? num : propertyOrinValue.GetFloat(Shader.PropertyToID(nameID));
  }

  public Texture GetTexture(int sourceMaterialID, int nameID)
  {
    MaterialPropertyOrinValue propertyOrinValue;
    return !this._materialDic.TryGetValue(sourceMaterialID, out propertyOrinValue) ? (Texture) null : propertyOrinValue.GetTexture(nameID);
  }

  public void ResetMatProperty(int sourceMaterialID, Material targetMaterial)
  {
    MaterialPropertyOrinValue propertyOrinValue;
    if (!this._materialDic.TryGetValue(sourceMaterialID, out propertyOrinValue))
      return;
    propertyOrinValue.ResetMatProperty(targetMaterial);
  }
}
