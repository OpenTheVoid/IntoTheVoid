// Decompiled with JetBrains decompiler
// Type: Ink.Runtime.ControlCommand
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Ink.Runtime;

public class ControlCommand : Object
{
  public ControlCommand.CommandType commandType { get; protected set; }

  public ControlCommand(ControlCommand.CommandType commandType) => this.commandType = commandType;

  public ControlCommand()
    : this(ControlCommand.CommandType.NotSet)
  {
  }

  public override Object Copy() => (Object) new ControlCommand(this.commandType);

  public static ControlCommand EvalStart()
  {
    return new ControlCommand(ControlCommand.CommandType.EvalStart);
  }

  public static ControlCommand EvalOutput()
  {
    return new ControlCommand(ControlCommand.CommandType.EvalOutput);
  }

  public static ControlCommand EvalEnd() => new ControlCommand(ControlCommand.CommandType.EvalEnd);

  public static ControlCommand Duplicate()
  {
    return new ControlCommand(ControlCommand.CommandType.Duplicate);
  }

  public static ControlCommand PopEvaluatedValue()
  {
    return new ControlCommand(ControlCommand.CommandType.PopEvaluatedValue);
  }

  public static ControlCommand PopFunction()
  {
    return new ControlCommand(ControlCommand.CommandType.PopFunction);
  }

  public static ControlCommand PopTunnel()
  {
    return new ControlCommand(ControlCommand.CommandType.PopTunnel);
  }

  public static ControlCommand BeginString()
  {
    return new ControlCommand(ControlCommand.CommandType.BeginString);
  }

  public static ControlCommand EndString()
  {
    return new ControlCommand(ControlCommand.CommandType.EndString);
  }

  public static ControlCommand NoOp() => new ControlCommand(ControlCommand.CommandType.NoOp);

  public static ControlCommand ChoiceCount()
  {
    return new ControlCommand(ControlCommand.CommandType.ChoiceCount);
  }

  public static ControlCommand Turns() => new ControlCommand(ControlCommand.CommandType.Turns);

  public static ControlCommand TurnsSince()
  {
    return new ControlCommand(ControlCommand.CommandType.TurnsSince);
  }

  public static ControlCommand ReadCount()
  {
    return new ControlCommand(ControlCommand.CommandType.ReadCount);
  }

  public static ControlCommand Random() => new ControlCommand(ControlCommand.CommandType.Random);

  public static ControlCommand SeedRandom()
  {
    return new ControlCommand(ControlCommand.CommandType.SeedRandom);
  }

  public static ControlCommand VisitIndex()
  {
    return new ControlCommand(ControlCommand.CommandType.VisitIndex);
  }

  public static ControlCommand SequenceShuffleIndex()
  {
    return new ControlCommand(ControlCommand.CommandType.SequenceShuffleIndex);
  }

  public static ControlCommand StartThread()
  {
    return new ControlCommand(ControlCommand.CommandType.StartThread);
  }

  public static ControlCommand Done() => new ControlCommand(ControlCommand.CommandType.Done);

  public static ControlCommand End() => new ControlCommand(ControlCommand.CommandType.End);

  public static ControlCommand ListFromInt()
  {
    return new ControlCommand(ControlCommand.CommandType.ListFromInt);
  }

  public static ControlCommand ListRange()
  {
    return new ControlCommand(ControlCommand.CommandType.ListRange);
  }

  public static ControlCommand ListRandom()
  {
    return new ControlCommand(ControlCommand.CommandType.ListRandom);
  }

  public override string ToString() => this.commandType.ToString();

  public enum CommandType
  {
    NotSet = -1, // 0xFFFFFFFF
    EvalStart = 0,
    EvalOutput = 1,
    EvalEnd = 2,
    Duplicate = 3,
    PopEvaluatedValue = 4,
    PopFunction = 5,
    PopTunnel = 6,
    BeginString = 7,
    EndString = 8,
    NoOp = 9,
    ChoiceCount = 10, // 0x0000000A
    Turns = 11, // 0x0000000B
    TurnsSince = 12, // 0x0000000C
    ReadCount = 13, // 0x0000000D
    Random = 14, // 0x0000000E
    SeedRandom = 15, // 0x0000000F
    VisitIndex = 16, // 0x00000010
    SequenceShuffleIndex = 17, // 0x00000011
    StartThread = 18, // 0x00000012
    Done = 19, // 0x00000013
    End = 20, // 0x00000014
    ListFromInt = 21, // 0x00000015
    ListRange = 22, // 0x00000016
    ListRandom = 23, // 0x00000017
    TOTAL_VALUES = 24, // 0x00000018
  }
}
