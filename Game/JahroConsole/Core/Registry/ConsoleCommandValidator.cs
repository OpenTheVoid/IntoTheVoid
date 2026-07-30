// Decompiled with JetBrains decompiler
// Type: JahroConsole.Core.Registry.ConsoleCommandValidator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace JahroConsole.Core.Registry;

public static class ConsoleCommandValidator
{
  public static string SplitInput(string input, out string[] parameters)
  {
    List<string> commandsNames = ConsoleCommandsRegistry.Holder.GetCommandsNames();
    string str1 = input.Trim();
    foreach (string str2 in commandsNames)
    {
      if (input.StartsWith(str2) && (str1.Length == str2.Length || str1.Substring(str2.Length, 1) == " "))
      {
        int num = str1.IndexOf(str2) + str2.Length;
        string[] strArray = str1.Substring(num).Trim().Split(' ', StringSplitOptions.None);
        List<string> stringList = new List<string>();
        foreach (string str3 in strArray)
        {
          if (!string.IsNullOrEmpty(str3))
            stringList.Add(str3);
        }
        parameters = stringList.ToArray();
        stringList.Clear();
        return str1.Substring(0, num);
      }
    }
    string[] strArray1 = str1.Split(' ', StringSplitOptions.None);
    string str4 = strArray1[0];
    parameters = new string[strArray1.Length - 1];
    for (int index = 1; index <= parameters.Length; ++index)
      parameters[index - 1] = strArray1[index];
    return str4;
  }
}
