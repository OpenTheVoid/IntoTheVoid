// Decompiled with JetBrains decompiler
// Type: CommonGetModLinkValueComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System.Collections.Generic;
using TPS.DesData;
using TPS.Lua;
using TPS.RunTime;
using TPS.RunTime.Attributes;
using TPSData;

#nullable disable
public class CommonGetModLinkValueComponent : CommonComponentBase
{
  public SharedPBeUnit inputUnit;
  public SharedPInt allValueID;
  public SharedPFloat R_Val1;
  public SharedPFloat R_Val2;
  public SharedPFloat R_Val3;
  public SharedPFloat R_Val4;
  public SharedPFloat R_Val5;
  public SharedPFloat R_Val6;
  public SharedPFloat R_Val7;
  public SharedPFloat R_Val8;
  public SharedPFloat R_Val9;
  public SharedPFloat R_Val10;
  public SharedPFloat R_Val11;
  public SharedPFloat R_Val12;
  public SharedPFloat R_Val13;
  public SharedPFloat R_Val14;
  public SharedPFloat R_Val15;
  public SharedPFloat R_ModLv;

  public override void EditorInit()
  {
    this.allValueID = SharedPInt.Acquire();
    this.R_Val1 = SharedPFloat.Acquire();
    this.R_Val2 = SharedPFloat.Acquire();
    this.R_Val3 = SharedPFloat.Acquire();
    this.R_Val4 = SharedPFloat.Acquire();
    this.R_Val5 = SharedPFloat.Acquire();
    this.R_Val6 = SharedPFloat.Acquire();
    this.R_Val7 = SharedPFloat.Acquire();
    this.R_Val8 = SharedPFloat.Acquire();
    this.R_Val9 = SharedPFloat.Acquire();
    this.R_Val10 = SharedPFloat.Acquire();
    this.R_Val11 = SharedPFloat.Acquire();
    this.R_Val12 = SharedPFloat.Acquire();
    this.R_Val13 = SharedPFloat.Acquire();
    this.R_Val14 = SharedPFloat.Acquire();
    this.R_Val15 = SharedPFloat.Acquire();
    this.R_ModLv = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.inputUnit?.SafeSetReferenceID(uid);
    this.allValueID?.SafeSetReferenceID(uid);
    this.R_Val1?.SafeSetReferenceID(uid);
    this.R_Val2?.SafeSetReferenceID(uid);
    this.R_Val3?.SafeSetReferenceID(uid);
    this.R_Val4?.SafeSetReferenceID(uid);
    this.R_Val5?.SafeSetReferenceID(uid);
    this.R_Val6?.SafeSetReferenceID(uid);
    this.R_Val7?.SafeSetReferenceID(uid);
    this.R_Val8?.SafeSetReferenceID(uid);
    this.R_Val9?.SafeSetReferenceID(uid);
    this.R_Val10?.SafeSetReferenceID(uid);
    this.R_Val11?.SafeSetReferenceID(uid);
    this.R_Val12?.SafeSetReferenceID(uid);
    this.R_Val13?.SafeSetReferenceID(uid);
    this.R_Val14?.SafeSetReferenceID(uid);
    this.R_Val15?.SafeSetReferenceID(uid);
    this.R_ModLv?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetModLinkValueComponent linkValueComponent = ReferencePool.Acquire<CommonGetModLinkValueComponent>();
    linkValueComponent.inputUnit = this.inputUnit?.Copy();
    linkValueComponent.allValueID = this.allValueID?.Copy();
    linkValueComponent.R_Val1 = this.R_Val1?.Copy();
    linkValueComponent.R_Val2 = this.R_Val2?.Copy();
    linkValueComponent.R_Val3 = this.R_Val3?.Copy();
    linkValueComponent.R_Val4 = this.R_Val4?.Copy();
    linkValueComponent.R_Val5 = this.R_Val5?.Copy();
    linkValueComponent.R_Val6 = this.R_Val6?.Copy();
    linkValueComponent.R_Val7 = this.R_Val7?.Copy();
    linkValueComponent.R_Val8 = this.R_Val8?.Copy();
    linkValueComponent.R_Val9 = this.R_Val9?.Copy();
    linkValueComponent.R_Val10 = this.R_Val10?.Copy();
    linkValueComponent.R_Val11 = this.R_Val11?.Copy();
    linkValueComponent.R_Val12 = this.R_Val12?.Copy();
    linkValueComponent.R_Val13 = this.R_Val13?.Copy();
    linkValueComponent.R_Val14 = this.R_Val14?.Copy();
    linkValueComponent.R_Val15 = this.R_Val15?.Copy();
    linkValueComponent.R_ModLv = this.R_ModLv?.Copy();
    return (IComponent) linkValueComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit inputUnit = this.inputUnit;
    if (inputUnit != null)
      ((IReference) inputUnit).Release();
    SharedPInt allValueId = this.allValueID;
    if (allValueId != null)
      ((IReference) allValueId).Release();
    SharedPFloat rVal1 = this.R_Val1;
    if (rVal1 != null)
      ((IReference) rVal1).Release();
    SharedPFloat rVal2 = this.R_Val2;
    if (rVal2 != null)
      ((IReference) rVal2).Release();
    SharedPFloat rVal3 = this.R_Val3;
    if (rVal3 != null)
      ((IReference) rVal3).Release();
    SharedPFloat rVal4 = this.R_Val4;
    if (rVal4 != null)
      ((IReference) rVal4).Release();
    SharedPFloat rVal5 = this.R_Val5;
    if (rVal5 != null)
      ((IReference) rVal5).Release();
    SharedPFloat rVal6 = this.R_Val6;
    if (rVal6 != null)
      ((IReference) rVal6).Release();
    SharedPFloat rVal7 = this.R_Val7;
    if (rVal7 != null)
      ((IReference) rVal7).Release();
    SharedPFloat rVal8 = this.R_Val8;
    if (rVal8 != null)
      ((IReference) rVal8).Release();
    SharedPFloat rVal9 = this.R_Val9;
    if (rVal9 != null)
      ((IReference) rVal9).Release();
    SharedPFloat rVal10 = this.R_Val10;
    if (rVal10 != null)
      ((IReference) rVal10).Release();
    SharedPFloat rVal11 = this.R_Val11;
    if (rVal11 != null)
      ((IReference) rVal11).Release();
    SharedPFloat rVal12 = this.R_Val12;
    if (rVal12 != null)
      ((IReference) rVal12).Release();
    SharedPFloat rVal13 = this.R_Val13;
    if (rVal13 != null)
      ((IReference) rVal13).Release();
    SharedPFloat rVal14 = this.R_Val14;
    if (rVal14 != null)
      ((IReference) rVal14).Release();
    SharedPFloat rVal15 = this.R_Val15;
    if (rVal15 != null)
      ((IReference) rVal15).Release();
    SharedPFloat rModLv = this.R_ModLv;
    if (rModLv == null)
      return;
    ((IReference) rModLv).Release();
  }

  public override bool OnEnter()
  {
    BeUnit caster = this.inputUnit?.GetValue();
    int key = 0;
    if (this.allValueID != null)
      key = this.allValueID.GetValue();
    if (caster == null)
      caster = this.Caster;
    FriendCampUnitType friendCampType = caster.BeUnitToFriendCampType();
    ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter(caster);
    if (friendCampType == FriendCampUnitType.Null)
      return false;
    if (key == 0)
    {
      int modID = 0;
      if (RoomManagerDemo.IsInMultiplayerGameOrWaiting() && caster is PlayerUnit playerUnit)
      {
        if (!playerUnit.buff2ModDic.TryGetValue(this.OwnerExcelID, out modID))
        {
          LogManager.LogError($"@策划 {this.Self?.ExcelID} [联机] 此BUFF不是由程序ModBUFF创建无法获取ID");
          return false;
        }
      }
      else if (!Singleton<LevelManager>.instance.GetModByBuff(this.OwnerExcelID, out modID, friendCampType))
      {
        LogManager.LogError($"@策划 {this.Self?.ExcelID} 此BUFF不是由程序ModBUFF创建无法获取ID");
        return false;
      }
      key = modID;
      if (key == 0)
      {
        LogManager.LogError($"@策划 {this.Self?.ExcelID} ModID=0");
        return false;
      }
    }
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(key);
    if (allValueSht == null)
    {
      LogManager.LogError($"@策划 allValueSht = null! checkID : {key}");
      return false;
    }
    Dictionary<int, float> dictionary = new Dictionary<int, float>()
    {
      {
        1,
        allValueSht.Val_1
      },
      {
        2,
        allValueSht.Val_2
      },
      {
        3,
        allValueSht.Val_3
      },
      {
        4,
        allValueSht.Val_4
      },
      {
        5,
        allValueSht.Val_5
      },
      {
        6,
        allValueSht.Val_6
      },
      {
        7,
        allValueSht.Val_7
      },
      {
        8,
        allValueSht.Val_8
      },
      {
        9,
        allValueSht.Val_9
      },
      {
        10,
        allValueSht.Val_10
      },
      {
        11,
        allValueSht.Val_11
      },
      {
        12,
        allValueSht.Val_12
      },
      {
        13,
        allValueSht.Val_13
      },
      {
        14,
        allValueSht.Val_14
      },
      {
        15,
        allValueSht.Val_15
      }
    };
    Dictionary<int, float> modCalculateData = this.GetModCalculateData(caster, allValueSht.ID, itemDataByCharacter, friendCampType);
    // ISSUE: explicit non-virtual call
    if (modCalculateData != null && (modCalculateData.Count) > 0)
    {
      foreach (KeyValuePair<int, float> keyValuePair in modCalculateData)
        dictionary[keyValuePair.Key] = keyValuePair.Value;
    }
    this.R_Val1?.SetValue(dictionary[1]);
    this.R_Val2?.SetValue(dictionary[2]);
    this.R_Val3?.SetValue(dictionary[3]);
    this.R_Val4?.SetValue(dictionary[4]);
    this.R_Val5?.SetValue(dictionary[5]);
    this.R_Val6?.SetValue(dictionary[6]);
    this.R_Val7?.SetValue(dictionary[7]);
    this.R_Val8?.SetValue(dictionary[8]);
    this.R_Val9?.SetValue(dictionary[9]);
    this.R_Val10?.SetValue(dictionary[10]);
    this.R_Val11?.SetValue(dictionary[11]);
    this.R_Val12?.SetValue(dictionary[12]);
    this.R_Val13?.SetValue(dictionary[13]);
    this.R_Val14?.SetValue(dictionary[14]);
    this.R_Val15?.SetValue(dictionary[15]);
    return base.OnEnter();
  }

  private Dictionary<int, float> GetModCalculateData(
    BeUnit beUnit,
    int modID,
    ItemData itemData,
    FriendCampUnitType unitType)
  {
    int beUnitFindId = beUnit.GetBeUnitFindID();
    (bool, int) valueTuple = Singleton<LevelManager>.instance.GetCacheModLv(modID, beUnitFindId, unitType);
    if (RoomManagerDemo.IsInMultiplayerGameOrWaiting() && beUnit.IsNetworkedPlayer())
      valueTuple = Singleton<LevelManager>.instance.GetNetworkedCacheModLv(Singleton<RoomManagerDemo>.instance.GetNetworkedId(beUnit), modID);
    int modLv = valueTuple.Item2;
    if (modLv <= 0)
      return (Dictionary<int, float>) null;
    this.R_ModLv?.SetValue((float) modLv);
    Dictionary<int, float> calDict;
    ValueDesData.ModValueToDict(itemData, unitType, modID, modLv, out calDict);
    return calDict;
  }
}
