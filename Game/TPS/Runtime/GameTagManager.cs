// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameTagManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System.Collections.Generic;
using Unity.Mathematics;

#nullable disable
namespace TPS.RunTime;

public class GameTagManager : Singleton<GameTagManager>
{
  public Dictionary<int, Dictionary<int, int>> enemyDead;
  public static readonly Dictionary<string, string> GlobalTAG = new Dictionary<string, string>();
  public static readonly Dictionary<BeUnit, Dictionary<string, string>> BeUnitTAG = new Dictionary<BeUnit, Dictionary<string, string>>();
  public static readonly Dictionary<string, int> QuestTAG = new Dictionary<string, int>();

  public static string GetUnitTag(BeUnit beUnit, string tag)
  {
    if (!GameTagManager.BeUnitTAG.ContainsKey(beUnit))
      return (string) null;
    return !GameTagManager.BeUnitTAG[beUnit].ContainsKey(tag) ? (string) null : GameTagManager.BeUnitTAG[beUnit][tag];
  }

  public static void SetUnitTag(BeUnit beUnit, string tag, string tagValue)
  {
    if (!GameTagManager.BeUnitTAG.ContainsKey(beUnit))
      GameTagManager.BeUnitTAG.Add(beUnit, new Dictionary<string, string>());
    if (!GameTagManager.BeUnitTAG[beUnit].ContainsKey(tag))
      GameTagManager.BeUnitTAG[beUnit].Add(tag, tagValue);
    GameTagManager.BeUnitTAG[beUnit][tag] = tagValue;
  }

  public static int GetQuestTag(string questTag)
  {
    return math.max(GameEntry.Lua.GetTagValue(questTag, StatActionType.ActionTypeNormal), CollectionExtensions.GetValueOrDefault<string, int>((IReadOnlyDictionary<string, int>) GameTagManager.QuestTAG, questTag, 0));
  }

  public static void QuestAddTagValue(string questTag, int tagValue)
  {
    if (GameTagManager.QuestTAG.TryAdd(questTag, tagValue))
      return;
    GameTagManager.QuestTAG[questTag] = GameTagManager.QuestTAG[questTag] + tagValue;
  }

  public static void QuestSetTag(string questTag, int tagValue)
  {
    GameTagManager.QuestTAG[questTag] = tagValue;
  }

  public static bool CheckQuestTagValue(
    GameTagManager.TagCheck cond,
    string questTag,
    string result)
  {
    int num = int.Parse(result);
    int questTag1 = GameTagManager.GetQuestTag(questTag);
    switch (cond)
    {
      case GameTagManager.TagCheck.Equal:
        return questTag1 == num;
      case GameTagManager.TagCheck.NotEqual:
        return questTag1 != num;
      case GameTagManager.TagCheck.Greater:
        return questTag1 > num;
      case GameTagManager.TagCheck.NotLess:
        return questTag1 >= num;
      case GameTagManager.TagCheck.Less:
        return questTag1 < num;
      case GameTagManager.TagCheck.NotGreater:
        return questTag1 <= num;
      case GameTagManager.TagCheck.Probability:
        return int.Parse(questTag) >= num;
      default:
        LogManager.LogError($"未实现类型: {cond}");
        return false;
    }
  }

  public override void Init() => this.enemyDead = new Dictionary<int, Dictionary<int, int>>();

  public void SetTag()
  {
  }

  public void SetEnemyTag(int enemyID)
  {
    int mapId = GlobalConfig.instance.mapId;
    Dictionary<int, int> dictionary;
    if (this.enemyDead.TryGetValue(mapId, out dictionary))
    {
      int num = 0;
      if (dictionary.TryGetValue(enemyID, out num))
      {
        ++num;
        this.enemyDead[mapId][enemyID] = num;
      }
      else
        this.enemyDead[mapId].Add(enemyID, 1);
    }
    else
      this.enemyDead.Add(mapId, new Dictionary<int, int>()
      {
        {
          enemyID,
          1
        }
      });
  }

  public int GetEnemyTag(int enemyID)
  {
    Dictionary<int, int> dictionary;
    if (this.enemyDead.TryGetValue(GlobalConfig.instance.mapId, out dictionary))
    {
      int enemyTag = 0;
      if (dictionary.TryGetValue(enemyID, out enemyTag))
        return enemyTag;
    }
    return 0;
  }

  public static void Clear() => GameTagManager.QuestTAG.Clear();

  public enum TagCheck
  {
    Equal,
    NotEqual,
    Greater,
    NotLess,
    Less,
    NotGreater,
    Probability,
    EndlessContinue,
  }
}
