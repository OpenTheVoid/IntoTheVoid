// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.ValuePars
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Quest;

public struct ValuePars
{
  public readonly int val1;
  public readonly int val2;
  public readonly int val3;
  public readonly int val4;
  public readonly int val5;
  public readonly int val6;

  public ValuePars(int _val1, int _val2, int _val3, int _val4, int _val5, int _val6)
  {
    this.val1 = _val1;
    this.val2 = _val2;
    this.val3 = _val3;
    this.val4 = _val4;
    this.val5 = _val5;
    this.val6 = _val6;
  }

  public static ValuePars Default() => new ValuePars();

  public ValuePars(int _val1)
    : this()
  {
    this.val1 = _val1;
  }

  public ValuePars(int _val1, int _val2)
    : this()
  {
    this.val1 = _val1;
    this.val2 = _val2;
  }

  public ValuePars(int _val1, int _val2, int _val3)
    : this()
  {
    this.val1 = _val1;
    this.val2 = _val2;
    this.val3 = _val3;
  }
}
