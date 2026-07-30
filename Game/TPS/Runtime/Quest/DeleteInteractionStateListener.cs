// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.DeleteInteractionStateListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;

#nullable disable
namespace TPS.RunTime.Quest;

public class DeleteInteractionStateListener : InitialCheckListener
{
  protected override bool CheckInitialCondition(out (int, int, int, int, int) pars)
  {
    pars= default;
    int val1 = this._data.Val1;
    int val2 = this._data.Val2;
    bool flag = false;
    NPCStateData npcStateData;
    if (Singleton<NPCStateDataService>.instance.interactionAllMap.TryGetValue(val1, out npcStateData) && npcStateData.StateIDList.Contains(val2))
      flag = true;
    if (flag)
      return false;
    pars.Item1 = this._data.Val1;
    pars.Item2 = this._data.Val2;
    return true;
  }
}
