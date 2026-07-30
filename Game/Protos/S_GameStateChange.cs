// Decompiled with JetBrains decompiler
// Type: Protos.S_GameStateChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_GameStateChange : 
  IMessage<S_GameStateChange>,
  IMessage,
  IEquatable<S_GameStateChange>,
  IDeepCloneable<S_GameStateChange>
{
  private static readonly MessageParser<S_GameStateChange> _parser = new MessageParser<S_GameStateChange>((Func<S_GameStateChange>) (() => new S_GameStateChange()));
  private UnknownFieldSet _unknownFields;
  public const int StateFieldNumber = 1;
  private S_GameStateChange.Types.GameState state_;

  [DebuggerNonUserCode]
  public static MessageParser<S_GameStateChange> Parser => S_GameStateChange._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[19];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_GameStateChange.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_GameStateChange()
  {
  }

  [DebuggerNonUserCode]
  public S_GameStateChange(S_GameStateChange other)
    : this()
  {
    this.state_ = other.state_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_GameStateChange Clone() => new S_GameStateChange(this);

  [DebuggerNonUserCode]
  public S_GameStateChange.Types.GameState State
  {
    get => this.state_;
    set => this.state_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_GameStateChange);

  [DebuggerNonUserCode]
  public bool Equals(S_GameStateChange other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.State == other.State && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.State != S_GameStateChange.Types.GameState.None)
      hashCode ^= this.State.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.State != S_GameStateChange.Types.GameState.None)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.State);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.State != S_GameStateChange.Types.GameState.None)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.State);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_GameStateChange other)
  {
    if (other == null)
      return;
    if (other.State != S_GameStateChange.Types.GameState.None)
      this.State = other.State;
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
        this.State = (S_GameStateChange.Types.GameState) input.ReadEnum();
    }
  }

  [DebuggerNonUserCode]
  public static class Types
  {
    public enum GameState
    {
      [OriginalName("none")] None,
      [OriginalName("waiting")] Waiting,
      [OriginalName("start")] Start,
      [OriginalName("settle")] Settle,
      [OriginalName("fail")] Fail,
      [OriginalName("end")] End,
    }
  }
}
