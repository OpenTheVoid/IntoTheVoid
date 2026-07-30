// Decompiled with JetBrains decompiler
// Type: Ink.CharacterSet
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;

#nullable disable
namespace Ink;

public class CharacterSet : HashSet<char>
{
  public static CharacterSet FromRange(char start, char end)
  {
    return new CharacterSet().AddRange(start, end);
  }

  public CharacterSet()
  {
  }

  public CharacterSet(string str) => this.AddCharacters(str);

  public CharacterSet(CharacterSet charSetToCopy)
  {
    this.AddCharacters((IEnumerable<char>) charSetToCopy);
  }

  public CharacterSet AddRange(char start, char end)
  {
    for (char ch = start; (int) ch <= (int) end; ++ch)
      this.Add(ch);
    return this;
  }

  public CharacterSet AddCharacters(IEnumerable<char> chars)
  {
    foreach (char ch in chars)
      this.Add(ch);
    return this;
  }

  public CharacterSet AddCharacters(string chars)
  {
    foreach (char ch in chars)
      this.Add(ch);
    return this;
  }
}
