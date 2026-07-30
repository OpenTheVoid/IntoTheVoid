// Decompiled with JetBrains decompiler
// Type: Protos.FrameUpdate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class FrameUpdate : 
  IMessage<FrameUpdate>,
  IMessage,
  IEquatable<FrameUpdate>,
  IDeepCloneable<FrameUpdate>
{
  private static readonly MessageParser<FrameUpdate> _parser = new MessageParser<FrameUpdate>((Func<FrameUpdate>) (() => new FrameUpdate()));
  private UnknownFieldSet _unknownFields;
  public const int RoomIdFieldNumber = 1;
  private string roomId_ = "";
  public const int GameStateFieldNumber = 2;
  private string gameState_ = "";
  public const int FoobarFieldNumber = 3;
  private static readonly FieldCodec<SubPlayerAction> _repeated_foobar_codec = FieldCodec.ForMessage<SubPlayerAction>(26U, SubPlayerAction.Parser);
  private readonly RepeatedField<SubPlayerAction> foobar_ = new RepeatedField<SubPlayerAction>();

  [DebuggerNonUserCode]
  public static MessageParser<FrameUpdate> Parser => FrameUpdate._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[5];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FrameUpdate.Descriptor;
  }

  [DebuggerNonUserCode]
  public FrameUpdate()
  {
  }

  [DebuggerNonUserCode]
  public FrameUpdate(FrameUpdate other)
    : this()
  {
    this.roomId_ = other.roomId_;
    this.gameState_ = other.gameState_;
    this.foobar_ = other.foobar_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FrameUpdate Clone() => new FrameUpdate(this);

  [DebuggerNonUserCode]
  public string RoomId
  {
    get => this.roomId_;
    set => this.roomId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string GameState
  {
    get => this.gameState_;
    set => this.gameState_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public RepeatedField<SubPlayerAction> Foobar => this.foobar_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FrameUpdate);

  [DebuggerNonUserCode]
  public bool Equals(FrameUpdate other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.RoomId != other.RoomId) && !(this.GameState != other.GameState) && this.foobar_.Equals(other.foobar_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.RoomId.Length != 0)
      num ^= this.RoomId.GetHashCode();
    if (this.GameState.Length != 0)
      num ^= this.GameState.GetHashCode();
    int hashCode = num ^ this.foobar_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.RoomId.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.RoomId);
    }
    if (this.GameState.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.GameState);
    }
    this.foobar_.WriteTo(output, FrameUpdate._repeated_foobar_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.RoomId.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.RoomId);
    if (this.GameState.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.GameState);
    int size = num + this.foobar_.CalculateSize(FrameUpdate._repeated_foobar_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FrameUpdate other)
  {
    if (other == null)
      return;
    if (other.RoomId.Length != 0)
      this.RoomId = other.RoomId;
    if (other.GameState.Length != 0)
      this.GameState = other.GameState;
    this.foobar_.Add((IEnumerable<SubPlayerAction>) other.foobar_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 10:
          this.RoomId = input.ReadString();
          continue;
        case 18:
          this.GameState = input.ReadString();
          continue;
        case 26:
          this.foobar_.AddEntriesFrom(input, FrameUpdate._repeated_foobar_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
