// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.CharaWFData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;
using XLua;

#nullable disable
namespace UI.ThreeDimensional;

[LuaCallCSharp(GenFlag.No)]
public struct CharaWFData(
  int frameID,
  int frameSeq,
  int weaponID,
  int suitID,
  CharaAccessoryData accessory,
  bool useExcelColor = false,
  bool uesSuitConfig = false) : I3DOtherLoadInfo, IEquatable<CharaWFData>
{
  public int weaponShtID = weaponID;
  public int frameShtID = frameID;
  public int frameSeqID = frameSeq;
  public int frameSuitShtID = suitID;
  public CharaAccessoryData accessoryData = accessory;
  public bool isSet2ExcelColor = useExcelColor;
  public bool isSet2SuitConfig = uesSuitConfig;

  public bool existAccessory => this.accessoryData.existAccessory;

  public bool Equals(CharaWFData other)
  {
    return this.weaponShtID == other.weaponShtID && this.frameShtID == other.frameShtID && this.frameSeqID == other.frameSeqID && this.frameSuitShtID == other.frameSuitShtID && this.isSet2ExcelColor == other.isSet2ExcelColor && this.isSet2SuitConfig == other.isSet2SuitConfig && this.accessoryData.accessory1ShtID == other.accessoryData.accessory1ShtID && this.accessoryData.accessory2ShtID == other.accessoryData.accessory2ShtID && this.accessoryData.accessory3ShtID == other.accessoryData.accessory3ShtID && this.accessoryData.accessory4ShtID == other.accessoryData.accessory4ShtID && this.accessoryData.accessory5ShtID == other.accessoryData.accessory5ShtID && this.accessoryData.accessory6ShtID == other.accessoryData.accessory6ShtID && this.accessoryData.accessory7ShtID == other.accessoryData.accessory7ShtID && this.accessoryData.accessory8ShtID == other.accessoryData.accessory8ShtID && this.accessoryData.helmetShtID == other.accessoryData.helmetShtID && this.accessoryData.tailShtID == other.accessoryData.tailShtID && this.accessoryData.cloakShtID == other.accessoryData.cloakShtID && this.accessoryData.circletShtID == other.accessoryData.circletShtID && this.accessoryData.afterimageShtID == other.accessoryData.afterimageShtID && this.accessoryData.suspensionShtID == other.accessoryData.suspensionShtID && this.accessoryData.phantomShtID == other.accessoryData.phantomShtID && this.accessoryData.wingShtID == other.accessoryData.wingShtID;
  }

  public override bool Equals(object obj) => obj is CharaWFData other && this.Equals(other);

  public override int GetHashCode()
  {
    HashCode hashCode = new HashCode();
    hashCode.Add<int>(this.weaponShtID);
    hashCode.Add<int>(this.frameShtID);
    hashCode.Add<int>(this.frameSeqID);
    hashCode.Add<int>(this.frameSuitShtID);
    hashCode.Add<int>(this.accessoryData.accessory1ShtID);
    hashCode.Add<int>(this.accessoryData.accessory2ShtID);
    hashCode.Add<int>(this.accessoryData.accessory3ShtID);
    hashCode.Add<int>(this.accessoryData.accessory4ShtID);
    hashCode.Add<int>(this.accessoryData.accessory5ShtID);
    hashCode.Add<int>(this.accessoryData.accessory6ShtID);
    hashCode.Add<int>(this.accessoryData.accessory7ShtID);
    hashCode.Add<int>(this.accessoryData.accessory8ShtID);
    hashCode.Add<int>(this.accessoryData.helmetShtID);
    hashCode.Add<int>(this.accessoryData.tailShtID);
    hashCode.Add<int>(this.accessoryData.cloakShtID);
    hashCode.Add<int>(this.accessoryData.circletShtID);
    hashCode.Add<int>(this.accessoryData.afterimageShtID);
    hashCode.Add<int>(this.accessoryData.suspensionShtID);
    hashCode.Add<int>(this.accessoryData.phantomShtID);
    hashCode.Add<int>(this.accessoryData.wingShtID);
    hashCode.Add<bool>(this.isSet2ExcelColor);
    hashCode.Add<bool>(this.isSet2SuitConfig);
    return hashCode.ToHashCode();
  }

  public static bool operator ==(CharaWFData left, CharaWFData right) => left.Equals(right);

  public static bool operator !=(CharaWFData left, CharaWFData right) => !left.Equals(right);

  public bool IsEmpty()
  {
    return this.weaponShtID == 0 && this.frameShtID == 0 && this.frameSeqID == 0 && this.frameSuitShtID == 0 && !this.isSet2ExcelColor && !this.isSet2SuitConfig && this.accessoryData.IsEmpty();
  }

  public void WrapAccessory(
    Transform roleObj,
    ref List<int> accessoryList,
    ref List<int> indexList)
  {
    FrameSuitSht frameSuitSht = Singleton<ExcelDataLoader>.GetInstance().Get<FrameSuitSht>(this.frameSuitShtID);
    if (frameSuitSht == null)
    {
      LogManager.LogError($"Dont Find frameSuitSht by ID={this.frameSuitShtID}");
    }
    else
    {
      FrameUISht frameUISht = Singleton<ExcelDataLoader>.instance.Get<FrameUISht>(frameSuitSht.FrameUIID);
      if (frameUISht == null)
      {
        LogManager.LogError($"Dont Find FrameUISht by ID={frameSuitSht.FrameUIID}");
      }
      else
      {
        IDictionaryPool<int, FrameAccessorySht>.Get();
        Dictionary<int, FrameAccessorySht> accessory = AttributeCalculateUtility.GetAccessory(frameUISht);
        int[] array = IArrayPool<int>.Get(9);
        array[1] = this.accessoryData.accessory1ShtID;
        array[2] = this.accessoryData.accessory2ShtID;
        array[3] = this.accessoryData.accessory3ShtID;
        array[4] = this.accessoryData.accessory4ShtID;
        array[5] = this.accessoryData.accessory5ShtID;
        array[6] = this.accessoryData.accessory6ShtID;
        array[7] = this.accessoryData.accessory7ShtID;
        array[8] = this.accessoryData.accessory8ShtID;
        for (int index1 = 1; index1 <= 8; ++index1)
        {
          int index2 = index1;
          if (array[index1] > 0)
          {
            accessoryList.Add(array[index2]);
            indexList.Add(index2);
          }
          else if (!Singleton<CharacterManager>.instance.ExistsOriAccessory(roleObj, index2))
            this.AddOriginalAccessory(accessory, index2, ref accessoryList, ref indexList);
        }
        IArrayPool<int>.Release(array);
        IDictionaryPool<int, FrameAccessorySht>.Release(accessory);
      }
    }
  }

  private void AddOriginalAccessory(
    Dictionary<int, FrameAccessorySht> oriAccessories,
    int index,
    ref List<int> accessoryList,
    ref List<int> indexList)
  {
    FrameAccessorySht frameAccessorySht;
    if (oriAccessories == null || !oriAccessories.TryGetValue(index, out frameAccessorySht))
      return;
    accessoryList.Add(frameAccessorySht.ID);
    indexList.Add(index);
  }
}
