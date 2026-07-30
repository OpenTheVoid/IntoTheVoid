// Decompiled with JetBrains decompiler
// Type: Protos.PlayerStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PlayerStatus : 
  IMessage<PlayerStatus>,
  IMessage,
  IEquatable<PlayerStatus>,
  IDeepCloneable<PlayerStatus>
{
  private static readonly MessageParser<PlayerStatus> _parser = new MessageParser<PlayerStatus>((Func<PlayerStatus>) (() => new PlayerStatus()));
  private UnknownFieldSet _unknownFields;
  public const int PlayerIdFieldNumber = 1;
  private string playerId_ = "";
  public const int PositionFieldNumber = 2;
  private Position position_;

  [DebuggerNonUserCode]
  public static MessageParser<PlayerStatus> Parser => PlayerStatus._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[2];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlayerStatus.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlayerStatus()
  {
  }

  [DebuggerNonUserCode]
  public PlayerStatus(PlayerStatus other)
    : this()
  {
    this.playerId_ = other.playerId_;
    this.position_ = other.position_ != null ? other.position_.Clone() : (Position) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlayerStatus Clone() => new PlayerStatus(this);

  [DebuggerNonUserCode]
  public string PlayerId
  {
    get => this.playerId_;
    set => this.playerId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public Position Position
  {
    get => this.position_;
    set => this.position_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PlayerStatus);

  [DebuggerNonUserCode]
  public bool Equals(PlayerStatus other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.PlayerId != other.PlayerId) && object.Equals((object) this.Position, (object) other.Position) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PlayerId.Length != 0)
      hashCode ^= this.PlayerId.GetHashCode();
    if (this.position_ != null)
      hashCode ^= this.Position.GetHashCode();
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
    if (this.position_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Position);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.PlayerId.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.PlayerId);
    if (this.position_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Position);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlayerStatus other)
  {
    if (other == null)
      return;
    if (other.PlayerId.Length != 0)
      this.PlayerId = other.PlayerId;
    if (other.position_ != null)
    {
      if (this.position_ == null)
        this.Position = new Position();
      this.Position.MergeFrom(other.Position);
    }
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
          if (this.position_ == null)
            this.Position = new Position();
          input.ReadMessage((IMessage) this.Position);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
