// Decompiled with JetBrains decompiler
// Type: BestHTTP.Extensions.HeaderValue
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.Extensions;

public sealed class HeaderValue
{
  public string Key { get; set; }

  public string Value { get; set; }

  public List<HeaderValue> Options { get; set; }

  public bool HasValue => !string.IsNullOrEmpty(this.Value);

  public HeaderValue()
  {
  }

  public HeaderValue(string key) => this.Key = key;

  public void Parse(string headerStr, ref int pos)
  {
    this.ParseImplementation(headerStr, ref pos, true);
  }

  public bool TryGetOption(string key, out HeaderValue option)
  {
    option = (HeaderValue) null;
    if (this.Options == null || this.Options.Count == 0)
      return false;
    for (int index = 0; index < this.Options.Count; ++index)
    {
      if (string.Equals(this.Options[index].Key, key, StringComparison.OrdinalIgnoreCase))
      {
        option = this.Options[index];
        return true;
      }
    }
    return false;
  }

  private void ParseImplementation(string headerStr, ref int pos, bool isOptionIsAnOption)
  {
    this.Key = headerStr.Read(ref pos, (Func<char, bool>) (ch => ch != ';' && ch != '=' && ch != ','));
    char? nullable1 = headerStr.Peek(pos - 1);
    char? nullable2 = nullable1;
    int? nullable3 = nullable2.HasValue ? new int?((int) (nullable2 ?? default)) : new int?();
    int num1 = 61;
    bool flag1 = (nullable3 ?? default) == num1 & nullable3.HasValue;
    int num2;
    if (isOptionIsAnOption)
    {
      nullable2 = nullable1;
      int? nullable4 = nullable2.HasValue ? new int?((int) (nullable2 ?? default)) : new int?();
      int num3 = 59;
      num2 = (nullable4 ?? default) == num3 & nullable4.HasValue ? 1 : 0;
    }
    else
      num2 = 0;
    int num4;
    for (bool flag2 = num2 != 0; nullable1.HasValue & flag1 | flag2; flag2 = num4 != 0)
    {
      if (flag1)
        this.Value = headerStr.ReadPossibleQuotedText(ref pos);
      else if (flag2)
      {
        HeaderValue headerValue = new HeaderValue();
        headerValue.ParseImplementation(headerStr, ref pos, false);
        if (this.Options == null)
          this.Options = new List<HeaderValue>();
        this.Options.Add(headerValue);
      }
      if (!isOptionIsAnOption)
        break;
      nullable1 = headerStr.Peek(pos - 1);
      nullable2 = nullable1;
      int? nullable5 = nullable2.HasValue ? new int?((int) (nullable2 ?? default)) : new int?();
      int num5 = 61;
      flag1 = (nullable5 ?? default) == num5 & nullable5.HasValue;
      if (isOptionIsAnOption)
      {
        nullable2 = nullable1;
        int? nullable6 = nullable2.HasValue ? new int?((int) (nullable2 ?? default)) : new int?();
        int num6 = 59;
        num4 = (nullable6 ?? default) == num6 & nullable6.HasValue ? 1 : 0;
      }
      else
        num4 = 0;
    }
  }

  public override string ToString()
  {
    return !string.IsNullOrEmpty(this.Value) ? this.Key + (object) '=' + this.Value : this.Key;
  }
}
