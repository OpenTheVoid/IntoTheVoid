// Decompiled with JetBrains decompiler
// Type: CharacterFrameColorMgr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class CharacterFrameColorMgr : Singleton<CharacterFrameColorMgr>
{
  private SkinColorAsset m_skinAsset;
  private AdvanceSkinColorAsset m_advanceSkinAsset;
  private PetSkinColorAsset m_petSkinColorAsset;
  private CharacterUIConfigAsset m_charaUIConfigAsset;
  public const string SkinColorAssetPath = "Assets/ABResources/Data/Scriptables/SkinColorConfig/SkinColorAsset.asset";
  private const string AdvanceSkinColorAssetPath = "Assets/ABResources/Data/Scriptables/SkinColorConfig/AdvanceSkinColorAsset.asset";
  private const string PetSkinColorAssetPath = "Assets/ABResources/Data/Scriptables/SkinColorConfig/PetSkinColorAsset.asset";
  private const string CharacterUIConfigSht = "Assets/ABResources/Data/Scriptables/SkinColorConfig/CharacterUIConfigAsset.asset";
  public static readonly Dictionary<int, string> Area2PropertyDict = new Dictionary<int, string>()
  {
    {
      1,
      "_ColorA"
    },
    {
      2,
      "_ColorB"
    },
    {
      3,
      "_ColorC"
    },
    {
      4,
      "_ColorD"
    },
    {
      5,
      "_ColorE"
    },
    {
      6,
      "_ColorF"
    },
    {
      7,
      "_ColorG"
    },
    {
      8,
      "_ColorH"
    },
    {
      9,
      "_ColorI"
    },
    {
      10,
      "_ColorJ"
    }
  };
  public static string[] AdvanceColorCodes = new string[10]
  {
    "A",
    "B",
    "C",
    "D",
    "E",
    "F",
    "G",
    "H",
    "I",
    "J"
  };
  private Dictionary<string, Color> skinColorDict;
  private Dictionary<int, ColorPartConfig> skinAdvColorDict;

  private SkinColorAsset skinAsset
  {
    get
    {
      if ((bool) (Object) this.m_skinAsset)
        return this.m_skinAsset;
      this.m_skinAsset = ResourceManager.LoadAssetSync<SkinColorAsset>("Assets/ABResources/Data/Scriptables/SkinColorConfig/SkinColorAsset.asset");
      return this.m_skinAsset;
    }
  }

  private AdvanceSkinColorAsset advanceSkinAsset
  {
    get
    {
      if ((bool) (Object) this.m_advanceSkinAsset)
        return this.m_advanceSkinAsset;
      this.m_advanceSkinAsset = ResourceManager.LoadAssetSync<AdvanceSkinColorAsset>("Assets/ABResources/Data/Scriptables/SkinColorConfig/AdvanceSkinColorAsset.asset");
      return this.m_advanceSkinAsset;
    }
  }

  private PetSkinColorAsset petSkinColorAsset
  {
    get
    {
      if ((bool) (Object) this.m_petSkinColorAsset)
        return this.m_petSkinColorAsset;
      this.m_petSkinColorAsset = ResourceManager.LoadAssetSync<PetSkinColorAsset>("Assets/ABResources/Data/Scriptables/SkinColorConfig/PetSkinColorAsset.asset");
      return this.m_petSkinColorAsset;
    }
  }

  public CharacterUIConfigAsset charaUIConfigAsset
  {
    get
    {
      if ((bool) (Object) this.m_charaUIConfigAsset)
        return this.m_charaUIConfigAsset;
      this.m_charaUIConfigAsset = ResourceManager.LoadAssetSync<CharacterUIConfigAsset>("Assets/ABResources/Data/Scriptables/SkinColorConfig/CharacterUIConfigAsset.asset");
      return this.m_charaUIConfigAsset;
    }
  }

  public override void UnInit()
  {
    base.UnInit();
    if ((bool) (Object) this.m_skinAsset)
    {
      ResourceManager.UnloadAsset((object) this.m_skinAsset);
      this.m_skinAsset = (SkinColorAsset) null;
    }
    if ((bool) (Object) this.m_advanceSkinAsset)
    {
      ResourceManager.UnloadAsset((object) this.m_advanceSkinAsset);
      this.m_advanceSkinAsset = (AdvanceSkinColorAsset) null;
    }
    if (!(bool) (Object) this.m_charaUIConfigAsset)
      return;
    ResourceManager.UnloadAsset((object) this.m_charaUIConfigAsset);
    this.m_charaUIConfigAsset = (CharacterUIConfigAsset) null;
  }

  public Color GetSKinDefaultColor(int id, string proName)
  {
    if ((Object) this.skinAsset == (Object) null)
      return Color.clear;
    string color = this.skinAsset.GetColor(id, proName);
    return string.IsNullOrEmpty(color) ? Color.clear : LuaCSharpBridgeUtil.TryParseHtmlString(color);
  }

  public Color GetCommonAccessoryDefaultColor(
    AccessoryType accessoryType,
    int commonFrameShtID,
    string proName)
  {
    if ((Object) Singleton<CharacterManager>.instance.commonAccConfigAsset == (Object) null)
      return Color.clear;
    FrameCommonAccessorySht commonAccessorySht = Singleton<ExcelDataLoader>.instance.Get<FrameCommonAccessorySht>(commonFrameShtID);
    if (commonAccessorySht == null)
      return Color.clear;
    CommonAccessoryConfigAsset.ColorData colorDataFast = Singleton<CharacterManager>.instance.commonAccConfigAsset.GetColorDataFast(accessoryType, commonAccessorySht.ResID, proName);
    return colorDataFast == null ? Color.clear : LuaCSharpBridgeUtil.TryParseHtmlString(colorDataFast.colorHex);
  }

  public ColorPartConfig GetAdvanceSKinDefaultColor(int id)
  {
    return (Object) this.advanceSkinAsset == (Object) null ? (ColorPartConfig) null : this.advanceSkinAsset.GetConfigById(id);
  }

  public bool SetPetColor(int index, Material mat)
  {
    if ((Object) this.petSkinColorAsset == (Object) null || (Object) mat == (Object) null)
      return false;
    this.petSkinColorAsset.ApplyToMaterial(index, mat);
    return true;
  }

  public bool SetPetColor(int index, MaterialPropertyBlock mat)
  {
    if ((Object) this.petSkinColorAsset == (Object) null || mat == null)
      return false;
    this.petSkinColorAsset.ApplyToMaterial(index, mat);
    return true;
  }

  public bool SetPetEmissionColor(int index, MaterialPropertyBlock mat)
  {
    if ((Object) this.petSkinColorAsset == (Object) null || mat == null)
      return false;
    this.petSkinColorAsset.ApplyEmissionToMaterial(index, mat);
    return true;
  }

  public Color GetPetParticleColor(int index)
  {
    return (Object) this.petSkinColorAsset == (Object) null ? Color.clear : this.petSkinColorAsset.GetParticleColor(index);
  }

  public CharacterFrameComponent AddDynamicFraneComponent(
    string resPath,
    GameObject entityObj,
    int frameID,
    int frameSeqID,
    int suitID,
    bool useExcelColor)
  {
    if (resPath.StringIsNull() || !(bool) (Object) entityObj)
      return (CharacterFrameComponent) null;
    Transform childByName = entityObj.transform.FindChildByName("ModelSlot");
    if (!(bool) (Object) childByName)
    {
      LogManager.LogError($"Dont Find ModelSlot AssetPath={resPath} ObjName={entityObj.name}");
      return (CharacterFrameComponent) null;
    }
    CharacterFrameComponent characterFrameComponent = childByName.gameObject.SafeAddComponent<CharacterFrameComponent>();
    characterFrameComponent.frameID = frameID;
    characterFrameComponent.frameSeqID = frameSeqID;
    characterFrameComponent.frameSuitID = suitID;
    characterFrameComponent.useExcelColor = useExcelColor;
    if (characterFrameComponent.init)
      return characterFrameComponent;
    characterFrameComponent.Init();
    return characterFrameComponent;
  }

  public bool Area2Property(int areaID, out string proName)
  {
    CharacterFrameColorMgr.Area2PropertyDict.TryGetValue(areaID, out proName);
    return !string.IsNullOrEmpty(proName);
  }

  public Dictionary<string, Color> GetSkinRenderGroupAreaColor(SkinRendererGroup rendererGroup)
  {
    if (rendererGroup == null)
      return (Dictionary<string, Color>) null;
    if (this.skinColorDict == null)
      this.skinColorDict = new Dictionary<string, Color>();
    this.skinColorDict.Clear();
    lock (this.skinColorDict)
    {
      foreach (KeyValuePair<int, string> keyValuePair in CharacterFrameColorMgr.Area2PropertyDict)
      {
        Color color;
        if (rendererGroup.TryGetMatPropertyColor(keyValuePair.Value, out color))
          this.skinColorDict[keyValuePair.Value] = color;
      }
      return this.skinColorDict;
    }
  }

  public void CopyAdvColor(SkinRendererGroup targetGroup, SkinRendererGroup oriGroup)
  {
    if (oriGroup == null || targetGroup == null)
      return;
    if (this.skinAdvColorDict == null)
      this.skinAdvColorDict = new Dictionary<int, ColorPartConfig>();
    this.skinAdvColorDict.Clear();
    lock (this.skinAdvColorDict)
    {
      string channelName;
      string channelSubName;
      string colorNormalName;
      string colorOffsetName;
      string colorAName;
      string colorBName;
      string colorCName;
      string blendName;
      int channelVal;
      int channelSubVal;
      int channelBlendVal;
      float colorNormalVal;
      float colorOffsetVal;
      Color colorA;
      Color colorB;
      Color colorC;
      for (int areaID = 1; areaID <= 7 && CharacterFrameColorMgr.GetAreaAdvancePropertyNames(areaID, out channelName, out channelSubName, out colorNormalName, out colorOffsetName, out colorAName, out colorBName, out colorCName, out blendName) && oriGroup.TryGetMatAdvPropertyColor(areaID, out channelVal, out channelSubVal, out channelBlendVal, out colorNormalVal, out colorOffsetVal, out colorA, out colorB, out colorC); ++areaID)
      {
        targetGroup.ChangeMatProperty(channelName, channelVal);
        targetGroup.ChangeMatProperty(channelSubName, channelSubVal);
        targetGroup.ChangeMatProperty(blendName, channelBlendVal);
        targetGroup.ChangeMatProperty(colorNormalName, colorNormalVal);
        targetGroup.ChangeMatProperty(colorOffsetName, colorOffsetVal);
        targetGroup.ChangeMatProperty(colorAName, colorA);
        targetGroup.ChangeMatProperty(colorBName, colorB);
        targetGroup.ChangeMatProperty(colorCName, colorC);
      }
    }
  }

  public static string GetAdvanceChannelNameByAreaID(int areaID)
  {
    return GameFramework.Utility.Text.Format<int>("_Channel{0}", areaID);
  }

  public static string GetAdvanceBlendNameByAreaID(int areaID)
  {
    return GameFramework.Utility.Text.Format<int>("_Channel{0}Blend", areaID);
  }

  public static string GetAdvanceChannelSubNameByAreaID(int areaID)
  {
    return GameFramework.Utility.Text.Format<int>("_Channel{0}{0}", areaID);
  }

  public static string GetAdvanceColorNormalNameByAreaID(int areaID)
  {
    if (areaID <= CharacterFrameColorMgr.AdvanceColorCodes.Length)
      return GameFramework.Utility.Text.Format<string>("_Color{0}Normal", CharacterFrameColorMgr.AdvanceColorCodes[areaID - 1]);
    LogManager.LogError($"GetAdvanceColorNormalNameByAreaID {areaID} error");
    return string.Empty;
  }

  public static string GetAdvanceColorOffsetNameByAreaID(int areaID)
  {
    if (areaID <= CharacterFrameColorMgr.AdvanceColorCodes.Length)
      return GameFramework.Utility.Text.Format<string>("_Color{0}MidColorOffset", CharacterFrameColorMgr.AdvanceColorCodes[areaID - 1]);
    LogManager.LogError($"GetAdvanceColorOffsetNameByAreaID {areaID} error");
    return string.Empty;
  }

  public static string GetAdvanceColoNameByAreaID(int areaID, int colorSubID)
  {
    if (areaID <= CharacterFrameColorMgr.AdvanceColorCodes.Length && colorSubID <= CharacterFrameColorMgr.AdvanceColorCodes.Length)
      return GameFramework.Utility.Text.Format<string, string>("_Color{0}{1}", CharacterFrameColorMgr.AdvanceColorCodes[areaID - 1], CharacterFrameColorMgr.AdvanceColorCodes[colorSubID - 1]);
    LogManager.LogError($"GetAdvanceColoNameByAreaID:{areaID} error,subID:{colorSubID}");
    return string.Empty;
  }

  public static bool GetAreaAdvancePropertyNames(
    int areaID,
    out string channelName,
    out string channelSubName,
    out string colorNormalName,
    out string colorOffsetName,
    out string colorAName,
    out string colorBName,
    out string colorCName,
    out string blendName)
  {
    channelName = channelSubName = colorNormalName = colorOffsetName = colorAName = colorBName = colorCName = blendName = string.Empty;
    if (areaID >= CharacterFrameColorMgr.AdvanceColorCodes.Length)
    {
      LogManager.LogError($"GetAreaAdvancePropertyNames {areaID} error");
      return false;
    }
    channelName = CharacterFrameColorMgr.GetAdvanceChannelNameByAreaID(areaID);
    channelSubName = CharacterFrameColorMgr.GetAdvanceChannelSubNameByAreaID(areaID);
    colorNormalName = CharacterFrameColorMgr.GetAdvanceColorNormalNameByAreaID(areaID);
    colorOffsetName = CharacterFrameColorMgr.GetAdvanceColorOffsetNameByAreaID(areaID);
    blendName = CharacterFrameColorMgr.GetAdvanceBlendNameByAreaID(areaID);
    colorAName = CharacterFrameColorMgr.GetAdvanceColoNameByAreaID(areaID, 1);
    colorBName = CharacterFrameColorMgr.GetAdvanceColoNameByAreaID(areaID, 2);
    colorCName = CharacterFrameColorMgr.GetAdvanceColoNameByAreaID(areaID, 3);
    return true;
  }

  public static ColorPartConfig GetAdvanceColorPartConfig(int itemID)
  {
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(itemID);
    if (itemSht == null)
    {
      LogManager.LogError($" cant find itemSht itemID={itemID}");
      return (ColorPartConfig) null;
    }
    if (!itemSht.Value.IntArrayIsEmpty())
      return Singleton<CharacterFrameColorMgr>.instance.GetAdvanceSKinDefaultColor(itemSht.Value[0]);
    LogManager.LogError($"itemSht itemID={itemID} 的高级染色物品 Value有问题");
    return (ColorPartConfig) null;
  }
}
