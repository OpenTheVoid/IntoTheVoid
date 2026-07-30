// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.OR_Listener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Quest;

public class OR_Listener : DefaultListener
{
  public override bool CheckParams(int val1, int val2, int val3, int val4, int val5)
  {
    return this._data.Val1 == val1 || this._data.Val2 == val1 || this._data.Val3 == val1 || this._data.Val4 == val1 || this._data.Val5 == val1 || this._data.Val6 == val1;
  }
}
