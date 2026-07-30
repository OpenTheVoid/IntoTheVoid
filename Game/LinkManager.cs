// Decompiled with JetBrains decompiler
// Type: LinkManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class LinkManager : Singleton<LinkManager>
{
  public static int GetLinkBuff(int id, int index)
  {
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(id);
    if (allValueSht == null)
    {
      Debug.LogError((object) ("【AllValueSheet】 表缺少 id: " + id.ToString()));
      return 0;
    }
    if (index <= allValueSht.LinkBuff.Length)
      return allValueSht.LinkBuff[index];
    Debug.LogErrorFormat("【AllValueSheet】 表 id: [{0}]  index [{1}]超出 LinkBuff length", new object[2]
    {
      (object) id,
      (object) index
    });
    return 0;
  }

  public static int GetLinkPrefab(int id, int index)
  {
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(id);
    if (allValueSht == null)
    {
      Debug.LogError((object) ("【AllValueSheet】 表缺少 id: " + id.ToString()));
      return 0;
    }
    if (index <= allValueSht.LinkPrefab.Length)
      return allValueSht.LinkPrefab[index];
    Debug.LogErrorFormat("【AllValueSheet】 表 id: [{0}]  index [{1}]超出 LinkPrefab length", new object[2]
    {
      (object) id,
      (object) index
    });
    return 0;
  }

  public static int GetLinkPool(int id, int index)
  {
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(id);
    if (allValueSht == null)
    {
      Debug.LogError((object) ("【AllValueSheet】 表缺少 id: " + id.ToString()));
      return 0;
    }
    if (index <= allValueSht.LinkPool.Length)
      return allValueSht.LinkPool[index];
    Debug.LogErrorFormat("【AllValueSheet】 表 id: [{0}]  index [{1}]超出 LinkPool length", new object[2]
    {
      (object) id,
      (object) index
    });
    return 0;
  }

  public static int GetLinkSpawn(int id, int index)
  {
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(id);
    if (allValueSht == null)
    {
      Debug.LogError((object) ("【AllValueSheet】 表缺少 id: " + id.ToString()));
      return 0;
    }
    if (index <= allValueSht.LinkSpawner.Length)
      return allValueSht.LinkSpawner[index];
    Debug.LogErrorFormat("【AllValueSheet】 表 id: [{0}]  index [{1}]超出 LinkSpawn length", new object[2]
    {
      (object) id,
      (object) index
    });
    return 0;
  }

  public static int GetLinkEntity(int id, int index)
  {
    AllValueSht allValueSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllValueSht>(id);
    if (allValueSht == null)
    {
      Debug.LogError((object) ("【AllValueSheet】 表缺少 id: " + id.ToString()));
      return 0;
    }
    if (index <= allValueSht.LinkEntity.Length)
      return allValueSht.LinkEntity[index];
    Debug.LogErrorFormat("【AllValueSheet】 表 id: [{0}]  index [{1}]超出 LinkEntity length", new object[2]
    {
      (object) id,
      (object) index
    });
    return 0;
  }
}
