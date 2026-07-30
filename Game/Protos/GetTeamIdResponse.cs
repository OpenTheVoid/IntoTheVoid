// Decompiled with JetBrains decompiler
// Type: Protos.GetTeamIdResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetTeamIdResponse : 
  IMessage<GetTeamIdResponse>,
  IMessage,
  IEquatable<GetTeamIdResponse>,
  IDeepCloneable<GetTeamIdResponse>
{
  private static readonly MessageParser<GetTeamIdResponse> _parser = new MessageParser<GetTeamIdResponse>((Func<GetTeamIdResponse>) (() => new GetTeamIdResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TeamIdFieldNumber = 1;
  private long teamId_;
  public const int UIDFieldNumber = 2;
  private string uID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<GetTeamIdResponse> Parser => GetTeamIdResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => TeamReflection.Descriptor.MessageTypes[3];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetTeamIdResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetTeamIdResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetTeamIdResponse(GetTeamIdResponse other)
    : this()
  {
    this.teamId_ = other.teamId_;
    this.uID_ = other.uID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetTeamIdResponse Clone() => new GetTeamIdResponse(this);

  [DebuggerNonUserCode]
  public long TeamId
  {
    get => this.teamId_;
    set => this.teamId_ = value;
  }

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetTeamIdResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetTeamIdResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.TeamId == other.TeamId && !(this.UID != other.UID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.TeamId != 0L)
      hashCode ^= this.TeamId.GetHashCode();
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.TeamId != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.TeamId);
    }
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.UID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.TeamId != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.TeamId);
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetTeamIdResponse other)
  {
    if (other == null)
      return;
    if (other.TeamId != 0L)
      this.TeamId = other.TeamId;
    if (other.UID.Length != 0)
      this.UID = other.UID;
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
        case 8:
          this.TeamId = input.ReadInt64();
          continue;
        case 18:
          this.UID = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
