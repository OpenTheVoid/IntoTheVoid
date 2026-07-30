// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.GuildGeneratorLevelListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Quest;

public class GuildGeneratorLevelListener : InitialCheckListener
{
  protected override bool CheckInitialCondition(out (int, int, int, int, int) pars)
  {
    pars= default;
    if (Singleton<GuildSceneManager>.instance.GetGuildGeneratorLevel() < this._data.Val1)
      return false;
    pars = (this._data.Val1, 0, 0, 0, 0);
    return true;
  }
}
