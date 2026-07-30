// Decompiled with JetBrains decompiler
// Type: Protos.StatusResponse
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

public sealed class StatusResponse : 
  IMessage<StatusResponse>,
  IMessage,
  IEquatable<StatusResponse>,
  IDeepCloneable<StatusResponse>
{
  private static readonly MessageParser<StatusResponse> _parser = new MessageParser<StatusResponse>((Func<StatusResponse>) (() => new StatusResponse()));
  private UnknownFieldSet _unknownFields;
  public const int RoomIdFieldNumber = 1;
  private string roomId_ = "";
  public const int StatusListFieldNumber = 2;
  private static readonly FieldCodec<PlayerStatus> _repeated_statusList_codec = FieldCodec.ForMessage<PlayerStatus>(18U, PlayerStatus.Parser);
  private readonly RepeatedField<PlayerStatus> statusList_ = new RepeatedField<PlayerStatus>();

  [DebuggerNonUserCode]
  public static MessageParser<StatusResponse> Parser => StatusResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[1];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => StatusResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public StatusResponse()
  {
  }

  [DebuggerNonUserCode]
  public StatusResponse(StatusResponse other)
    : this()
  {
    this.roomId_ = other.roomId_;
    this.statusList_ = other.statusList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public StatusResponse Clone() => new StatusResponse(this);

  [DebuggerNonUserCode]
  public string RoomId
  {
    get => this.roomId_;
    set => this.roomId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public RepeatedField<PlayerStatus> StatusList => this.statusList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as StatusResponse);

  [DebuggerNonUserCode]
  public bool Equals(StatusResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.RoomId != other.RoomId) && this.statusList_.Equals(other.statusList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.RoomId.Length != 0)
      num ^= this.RoomId.GetHashCode();
    int hashCode = num ^ this.statusList_.GetHashCode();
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
    this.statusList_.WriteTo(output, StatusResponse._repeated_statusList_codec);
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
    int size = num + this.statusList_.CalculateSize(StatusResponse._repeated_statusList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(StatusResponse other)
  {
    if (other == null)
      return;
    if (other.RoomId.Length != 0)
      this.RoomId = other.RoomId;
    this.statusList_.Add((IEnumerable<PlayerStatus>) other.statusList_);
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
          this.statusList_.AddEntriesFrom(input, StatusResponse._repeated_statusList_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
