// Decompiled with JetBrains decompiler
// Type: ToolGood.Words.internals.IntDictionary
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace ToolGood.Words.internals;

public struct IntDictionary
{
  private ushort[] _keys;
  private int[] _values;
  private int last;

  public IntDictionary(ushort[] keys, int[] values)
  {
    this._keys = keys;
    this._values = values;
    this.last = keys.Length - 1;
  }

  public IntDictionary(Dictionary<ushort, int> dict)
  {
    ushort[] array = dict.Select<KeyValuePair<ushort, int>, ushort>((Func<KeyValuePair<ushort, int>, ushort>) (q => q.Key)).OrderBy<ushort, ushort>((Func<ushort, ushort>) (q => q)).ToArray<ushort>();
    int[] numArray = new int[array.Length];
    for (int index = 0; index < array.Length; ++index)
      numArray[index] = dict[array[index]];
    this._keys = array;
    this._values = numArray;
    this.last = array.Length - 1;
  }

  public ushort[] Keys => this._keys;

  public int[] Values => this._values;

  public bool TryGetValue(ushort key, out int value)
  {
    if (this.last == -1)
    {
      value = 0;
      return false;
    }
    if ((int) this._keys[0] == (int) key)
    {
      value = this._values[0];
      return true;
    }
    if (this.last == 0 || (int) this._keys[0] > (int) key)
    {
      value = 0;
      return false;
    }
    if ((int) this._keys[this.last] == (int) key)
    {
      value = this._values[this.last];
      return true;
    }
    if ((int) this._keys[this.last] < (int) key)
    {
      value = 0;
      return false;
    }
    int num1 = 1;
    int num2 = this.last - 1;
    while (num1 <= num2)
    {
      int index = num1 + num2 >> 1;
      int num3 = (int) this._keys[index] - (int) key;
      if (num3 == 0)
      {
        value = this._values[index];
        return true;
      }
      if (num3 > 0)
        num2 = index - 1;
      else
        num1 = index + 1;
    }
    value = 0;
    return false;
  }
}
