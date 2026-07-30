// Decompiled with JetBrains decompiler
// Type: TPS.GameCheat.Runtime.CheatCommandManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole;
using JahroConsole.Core.Registry;

#nullable disable
namespace TPS.GameCheat.Runtime;

[JahroCommand("命令")]
public class CheatCommandManager
{
  private static CheatCommandManager _instance;
  private RecordCommandData _recordCommandData;

  public static CheatCommandManager Instance
  {
    get
    {
      if (CheatCommandManager._instance == null)
        CheatCommandManager._instance = new CheatCommandManager();
      return CheatCommandManager._instance;
    }
  }

  private static string Path => "Assets/ABResources/Data/Scriptables/GlobalConfigData/";

  public void Execute(string input, ICommandParameter parameter)
  {
    string[] parameters;
    ConsoleCommandsRegistry.InvokeCommand(ConsoleCommandValidator.SplitInput(input + parameter.Parameter, out parameters), parameters);
  }

  public void Execute(string input)
  {
    ConsoleCommandsRegistry.InvokeCommand(input, (string[]) null);
  }

  public void OnDestroy() => CheatCommandManager._instance = (CheatCommandManager) null;
}
