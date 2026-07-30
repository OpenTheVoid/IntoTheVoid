// Decompiled with JetBrains decompiler
// Type: RuntimeCollectPreloadDataCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
[Serializable]
public struct RuntimeCollectPreloadDataCount
{
  [HideInInspector]
  public int Id;
  [HideInInspector]
  public int CollectCount;
  public int ManualSetCount;
  public bool isBlack;
  public bool isCommonEntity;

  private bool ShouldShowCommonEntityCheck()
  {
    return Singleton<ExcelDataLoader>.instance.Get<EntitySht>(this.Id) != null;
  }

  private string GetResName()
  {
    if (this.Id < 0)
      return this.Id.ToString();
    if (this.Id > 30000000)
    {
      ResourceSht resourceSht = Singleton<ExcelDataLoader>.instance.Get<ResourceSht>(this.Id);
      if (resourceSht != null)
        return resourceSht.Name;
    }
    EntitySht entitySht = Singleton<ExcelDataLoader>.instance.Get<EntitySht>(this.Id);
    if (entitySht != null)
      return entitySht.Name;
    BuffSht buffSht = Singleton<ExcelDataLoader>.instance.Get<BuffSht>(this.Id);
    return buffSht != null ? buffSht.NAME : this.Id.ToString();
  }

  private string GetIdLabelHelper() => $"{this.Id} {this.GetResName()}";

  private string GetIdLabel()
  {
    this.GetResName();
    return this.GetIdLabelHelper();
  }

  private string GetManualSetCountLabel()
  {
    return $"{this.GetIdLabelHelper()}    收集到的数量：{this.CollectCount}        ";
  }
}
