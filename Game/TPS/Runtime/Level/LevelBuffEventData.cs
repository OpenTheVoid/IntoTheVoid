// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelBuffEventData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.Spawner;
using TPSData;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelBuffEventData
{
  private Dictionary<int, IGetBuffTargetUtils> buffTargetUtilDict = new Dictionary<int, IGetBuffTargetUtils>()
  {
    {
      0,
      (IGetBuffTargetUtils) new TeamUtils()
    },
    {
      1,
      (IGetBuffTargetUtils) new CharacterInFightingUtils()
    },
    {
      2,
      (IGetBuffTargetUtils) new EnemyUtils()
    },
    {
      3,
      (IGetBuffTargetUtils) new ServantUtils()
    },
    {
      4,
      (IGetBuffTargetUtils) new TowertUtils()
    }
  };

  public void Init()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int>("QuestLevelBuffAdd", new Action<int, int, int>(this.ReceiveBuffAddEvent));
  }

  public void Dispose()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int>("QuestLevelBuffAdd", new Action<int, int, int>(this.ReceiveBuffAddEvent));
  }

  private void ReceiveBuffAddEvent(int val1, int val2, int val3)
  {
    if (val2 <= 0 || val3 < 0)
      return;
    PoolSht poolSht = Singleton<ExcelDataLoader>.instance.Get<PoolSht>(val2);
    if (poolSht == null)
    {
      LogManager.LogError("Cant Find PoolSht By ID={val2}");
    }
    else
    {
      Dictionary<int, int> outDic = IDictionaryPool<int, int>.Get();
      RandomPool.PoolToItems<PoolSht>(poolSht, ref outDic, val3);
      if (outDic.Count <= 0)
      {
        IDictionaryPool<int, int>.Release(outDic);
      }
      else
      {
        IGetBuffTargetUtils getBuffTargetUtils;
        this.buffTargetUtilDict.TryGetValue(val1, out getBuffTargetUtils);
        if (getBuffTargetUtils == null)
        {
          IDictionaryPool<int, int>.Release(outDic);
        }
        else
        {
          List<IBuffTarget> list = IPool<IBuffTarget>.Get();
          getBuffTargetUtils.GetBuffTargets(ref list);
          if (list.Count < 0)
          {
            IDictionaryPool<int, int>.Release(outDic);
            IPool<IBuffTarget>.Release(list);
          }
          else
          {
            foreach (KeyValuePair<int, int> keyValuePair in outDic)
            {
              KeyValuePair<int, int> kv = keyValuePair;
              list.ForEach((Action<IBuffTarget>) (x => Singleton<BuffManager>.instance.AddBuff(x, kv.Key, kv.Value)));
            }
            IDictionaryPool<int, int>.Release(outDic);
            IPool<IBuffTarget>.Release(list);
          }
        }
      }
    }
  }
}
