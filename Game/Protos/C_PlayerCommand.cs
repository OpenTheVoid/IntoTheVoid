// Decompiled with JetBrains decompiler
// Type: Protos.C_PlayerCommand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class C_PlayerCommand : 
  IMessage<C_PlayerCommand>,
  IMessage,
  IEquatable<C_PlayerCommand>,
  IDeepCloneable<C_PlayerCommand>
{
  private static readonly MessageParser<C_PlayerCommand> _parser = new MessageParser<C_PlayerCommand>((Func<C_PlayerCommand>) (() => new C_PlayerCommand()));
  private UnknownFieldSet _unknownFields;
  public const int CmdFieldNumber = 1;
  private C_PlayerCommand.Types.Command cmd_;

  [DebuggerNonUserCode]
  public static MessageParser<C_PlayerCommand> Parser => C_PlayerCommand._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[31 /*0x1F*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => C_PlayerCommand.Descriptor;
  }

  [DebuggerNonUserCode]
  public C_PlayerCommand()
  {
  }

  [DebuggerNonUserCode]
  public C_PlayerCommand(C_PlayerCommand other)
    : this()
  {
    this.cmd_ = other.cmd_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public C_PlayerCommand Clone() => new C_PlayerCommand(this);

  [DebuggerNonUserCode]
  public C_PlayerCommand.Types.Command Cmd
  {
    get => this.cmd_;
    set => this.cmd_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as C_PlayerCommand);

  [DebuggerNonUserCode]
  public bool Equals(C_PlayerCommand other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.Cmd == other.Cmd && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Cmd != C_PlayerCommand.Types.Command.None)
      hashCode ^= this.Cmd.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Cmd != C_PlayerCommand.Types.Command.None)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.Cmd);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Cmd != C_PlayerCommand.Types.Command.None)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.Cmd);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(C_PlayerCommand other)
  {
    if (other == null)
      return;
    if (other.Cmd != C_PlayerCommand.Types.Command.None)
      this.Cmd = other.Cmd;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.Cmd = (C_PlayerCommand.Types.Command) input.ReadEnum();
    }
  }

  [DebuggerNonUserCode]
  public static class Types
  {
    public enum Command
    {
      [OriginalName("none")] None,
      [OriginalName("ready")] Ready,
      [OriginalName("settle")] Settle,
    }
  }
}
