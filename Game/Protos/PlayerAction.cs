// Decompiled with JetBrains decompiler
// Type: Protos.PlayerAction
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

public sealed class PlayerAction : 
  IMessage<PlayerAction>,
  IMessage,
  IEquatable<PlayerAction>,
  IDeepCloneable<PlayerAction>
{
  private static readonly MessageParser<PlayerAction> _parser = new MessageParser<PlayerAction>((Func<PlayerAction>) (() => new PlayerAction()));
  private UnknownFieldSet _unknownFields;
  public const int PlayerIdFieldNumber = 1;
  private string playerId_ = "";
  public const int RoomIdFieldNumber = 2;
  private string roomId_ = "";
  public const int ActionTimestampFieldNumber = 3;
  private long actionTimestamp_;
  public const int ActionTypeFieldNumber = 4;
  private string actionType_ = "";
  public const int FoobarFieldNumber = 5;
  private static readonly FieldCodec<SubPlayerAction> _repeated_foobar_codec = FieldCodec.ForMessage<SubPlayerAction>(42U, SubPlayerAction.Parser);
  private readonly RepeatedField<SubPlayerAction> foobar_ = new RepeatedField<SubPlayerAction>();

  [DebuggerNonUserCode]
  public static MessageParser<PlayerAction> Parser => PlayerAction._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[4];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlayerAction.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlayerAction()
  {
  }

  [DebuggerNonUserCode]
  public PlayerAction(PlayerAction other)
    : this()
  {
    this.playerId_ = other.playerId_;
    this.roomId_ = other.roomId_;
    this.actionTimestamp_ = other.actionTimestamp_;
    this.actionType_ = other.actionType_;
    this.foobar_ = other.foobar_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlayerAction Clone() => new PlayerAction(this);

  [DebuggerNonUserCode]
  public string PlayerId
  {
    get => this.playerId_;
    set => this.playerId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string RoomId
  {
    get => this.roomId_;
    set => this.roomId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public long ActionTimestamp
  {
    get => this.actionTimestamp_;
    set => this.actionTimestamp_ = value;
  }

  [DebuggerNonUserCode]
  public string ActionType
  {
    get => this.actionType_;
    set => this.actionType_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public RepeatedField<SubPlayerAction> Foobar => this.foobar_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PlayerAction);

  [DebuggerNonUserCode]
  public bool Equals(PlayerAction other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.PlayerId != other.PlayerId) && !(this.RoomId != other.RoomId) && this.ActionTimestamp == other.ActionTimestamp && !(this.ActionType != other.ActionType) && this.foobar_.Equals(other.foobar_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.PlayerId.Length != 0)
      num ^= this.PlayerId.GetHashCode();
    if (this.RoomId.Length != 0)
      num ^= this.RoomId.GetHashCode();
    if (this.ActionTimestamp != 0L)
      num ^= this.ActionTimestamp.GetHashCode();
    if (this.ActionType.Length != 0)
      num ^= this.ActionType.GetHashCode();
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
    if (this.PlayerId.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.PlayerId);
    }
    if (this.RoomId.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.RoomId);
    }
    if (this.ActionTimestamp != 0L)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt64(this.ActionTimestamp);
    }
    if (this.ActionType.Length != 0)
    {
      output.WriteRawTag((byte) 34);
      output.WriteString(this.ActionType);
    }
    this.foobar_.WriteTo(output, PlayerAction._repeated_foobar_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.PlayerId.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.PlayerId);
    if (this.RoomId.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.RoomId);
    if (this.ActionTimestamp != 0L)
      num += 1 + CodedOutputStream.ComputeInt64Size(this.ActionTimestamp);
    if (this.ActionType.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.ActionType);
    int size = num + this.foobar_.CalculateSize(PlayerAction._repeated_foobar_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlayerAction other)
  {
    if (other == null)
      return;
    if (other.PlayerId.Length != 0)
      this.PlayerId = other.PlayerId;
    if (other.RoomId.Length != 0)
      this.RoomId = other.RoomId;
    if (other.ActionTimestamp != 0L)
      this.ActionTimestamp = other.ActionTimestamp;
    if (other.ActionType.Length != 0)
      this.ActionType = other.ActionType;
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
          this.PlayerId = input.ReadString();
          continue;
        case 18:
          this.RoomId = input.ReadString();
          continue;
        case 24:
          this.ActionTimestamp = input.ReadInt64();
          continue;
        case 34:
          this.ActionType = input.ReadString();
          continue;
        case 42:
          this.foobar_.AddEntriesFrom(input, PlayerAction._repeated_foobar_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
