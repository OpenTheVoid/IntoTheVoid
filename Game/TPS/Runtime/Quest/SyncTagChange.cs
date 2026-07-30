// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.SyncTagChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class SyncTagChange : ActionTagBase
{
  private string tag;

  protected override void InitCondition()
  {
    this.tag = Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(this._stepActionSht.QuestTagID)?.QuestTag ?? string.Empty;
  }

  protected override void Register()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<string>("QuestSyncTag", new Action<string>(this.Check));
  }

  protected override void UnRegister()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<string>("QuestSyncTag", new Action<string>(this.Check));
  }

  private void Check(string obj)
  {
    if (this.tag == string.Empty || !(this.tag == obj))
      return;
    this._TagEventFinish();
  }
}
