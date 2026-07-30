// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.TrackIconGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class TrackIconGroup : MiniMapIconGroupBase
{
  private List<int> _destroyList;

  public override void Init()
  {
    base.Init();
    this._destroyList = new List<int>();
  }

  public override void UnInit()
  {
    base.UnInit();
    this._destroyList?.Clear();
    this._destroyList = (List<int>) null;
  }

  public override void Clean()
  {
    base.Clean();
    this._destroyList?.Clear();
  }

  public override int UpdateIcons(float scale, int count, Vector2 yRange)
  {
    Dictionary<int, List<int>> trackDataList = Singleton<TrackManager>.instance?.QuestData?.trackDataList;
    if (trackDataList == null || trackDataList.Count == 0)
    {
      if (this.iconDic != null && this.iconDic.Count > 0)
      {
        foreach (IconObject reference in this.iconDic.Values)
        {
          if (reference != null)
            ((IReference) reference).Release();
        }
        this.iconDic.Clear();
      }
      return count;
    }
    if (!this.CacheCharacter())
      return 0;
    this._destroyList.Clear();
    foreach (KeyValuePair<int, IconObject> keyValuePair in this.iconDic)
    {
      int num;
      IconObject iconObject1;
      keyValuePair.Deconstruct(out num, out iconObject1);
      int uid = num;
      IconObject iconObject2 = iconObject1;
      InteractiveUnit unit = Singleton<InteractiveManager>.GetInstance().GetUnit(uid);
      if (unit == null || unit.Invalid())
      {
        this._destroyList.Add(uid);
      }
      else
      {
        bool visible = this.ShowCond((BeUnit) unit, yRange);
        iconObject2.SetVisible(visible);
        if (visible)
        {
          float offsetAngle = this.root.eulerAngles.z - this.iconContent.eulerAngles.z;
          iconObject2.UpdatePos(this._cachedCharacterPos, scale, this.maxWidth, this.maxHeight, offsetAngle);
        }
      }
    }
    foreach (KeyValuePair<int, List<int>> keyValuePair in trackDataList)
    {
      InteractiveUnit unitByLevelId = Singleton<InteractiveManager>.instance.GetUnitByLevelID(keyValuePair.Key);
      if (unitByLevelId != null && !unitByLevelId.Invalid() && this.ShowCond((BeUnit) unitByLevelId, yRange) && !this.iconDic.ContainsKey(unitByLevelId.UID))
      {
        string path = "";
        if (ResourceSheetMananger.GetPath(61288982, ref path))
        {
          QuestType trackQuestType = Singleton<TrackManager>.instance.QuestData.GetTrackQuestType(keyValuePair.Value);
          IconObject iconObject;
          if (this.iconDic.TryGetValue(unitByLevelId.UID, out iconObject))
          {
            iconObject.ChangeIcon(TrackIconGroup.GetIconID(trackQuestType));
          }
          else
          {
            if (count < 1)
              return 0;
            --count;
            iconObject = (IconObject) ReferencePool.Acquire<TrackingIconObject>();
            iconObject.Init((BeUnit) unitByLevelId, 61288982, this.iconContent);
            iconObject.ChangeIcon(TrackIconGroup.GetIconID(trackQuestType));
            this.iconDic.Add(unitByLevelId.UID, iconObject);
            float offsetAngle = this.root.eulerAngles.z - this.iconContent.eulerAngles.z;
            iconObject.UpdatePos(this._cachedCharacterPos, scale, this.maxWidth, this.maxHeight, offsetAngle);
          }
        }
      }
    }
    foreach (int destroy in this._destroyList)
    {
      if (count < 1)
        return 0;
      --count;
      ((IReference) this.iconDic[destroy]).Release();
      this.iconDic.Remove(destroy);
    }
    return count;
  }

  private static int GetIconID(QuestType type)
  {
    int iconId;
    switch (type)
    {
      case QuestType.Main:
        iconId = 61288102;
        break;
      case QuestType.SpecialSide:
        iconId = 61288103;
        break;
      default:
        iconId = 61288104;
        break;
    }
    return iconId;
  }

  protected override bool ShowCond(BeUnit beUnit, Vector2 yRange)
  {
    BeObject beObject = beUnit.beObject;
    return beObject.Available && ((double) beObject.transform.position.y < (double) yRange.x ? 1 : ((double) beObject.transform.position.y >= (double) yRange.y ? 1 : 0)) == 0 && (double) (this._cachedCharacterPos - beObject.transform.position).sqrMagnitude <= 2500.0;
  }
}
