// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.StateNotIncludeInteractorListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;

#nullable disable
namespace TPS.RunTime.Quest;

public class StateNotIncludeInteractorListener : InitialCheckListener
{
  protected override bool CheckInitialCondition(out (int, int, int, int, int) pars)
  {
    pars= default;
    int val1 = this._data.Val1;
    bool flag = false;
    NPCStateData npcStateData;
    if (Singleton<NPCStateDataService>.instance.interactionAllMap.TryGetValue(val1, out npcStateData))
      flag = npcStateData.StateIDList.Count > 0;
    if (flag)
      return false;
    pars.Item1 = this._data.Val1;
    return true;
  }
}
