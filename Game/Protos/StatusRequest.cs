// Decompiled with JetBrains decompiler
// Type: Protos.StatusRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class StatusRequest : 
  IMessage<StatusRequest>,
  IMessage,
  IEquatable<StatusRequest>,
  IDeepCloneable<StatusRequest>
{
  private static readonly MessageParser<StatusRequest> _parser = new MessageParser<StatusRequest>((Func<StatusRequest>) (() => new StatusRequest()));
  private UnknownFieldSet _unknownFields;
  public const int PlayerIdFieldNumber = 1;
  private string playerId_ = "";
  public const int RoomIdFieldNumber = 2;
  private string roomId_ = "";
  public const int StatusFieldNumber = 3;
  private PlayerStatus status_;

  [DebuggerNonUserCode]
  public static MessageParser<StatusRequest> Parser => StatusRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[0];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StatusRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public StatusRequest()
  {
  }

  [DebuggerNonUserCode]
  public StatusRequest(StatusRequest other)
    : this()
  {
    this.playerId_ = other.playerId_;
    this.roomId_ = other.roomId_;
    this.status_ = other.status_ != null ? other.status_.Clone() : (PlayerStatus) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StatusRequest Clone() => new StatusRequest(this);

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
  public PlayerStatus Status
  {
    get => this.status_;
    set => this.status_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StatusRequest);

  [DebuggerNonUserCode]
  public bool Equals(StatusRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.PlayerId != other.PlayerId) && !(this.RoomId != other.RoomId) && object.Equals((object) this.Status, (object) other.Status) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.PlayerId.Length != 0)
      hashCode ^= this.PlayerId.GetHashCode();
    if (this.RoomId.Length != 0)
      hashCode ^= this.RoomId.GetHashCode();
    if (this.status_ != null)
      hashCode ^= this.Status.GetHashCode();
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
    if (this.status_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.Status);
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
    if (this.RoomId.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.RoomId);
    if (this.status_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Status);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StatusRequest other)
  {
    if (other == null)
      return;
    if (other.PlayerId.Length != 0)
      this.PlayerId = other.PlayerId;
    if (other.RoomId.Length != 0)
      this.RoomId = other.RoomId;
    if (other.status_ != null)
    {
      if (this.status_ == null)
        this.Status = new PlayerStatus();
      this.Status.MergeFrom(other.Status);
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
          this.RoomId = input.ReadString();
          continue;
        case 26:
          if (this.status_ == null)
            this.Status = new PlayerStatus();
          input.ReadMessage((IMessage) this.Status);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
