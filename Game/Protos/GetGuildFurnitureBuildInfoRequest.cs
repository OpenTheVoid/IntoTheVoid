// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildFurnitureBuildInfoRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetGuildFurnitureBuildInfoRequest : 
  IMessage<GetGuildFurnitureBuildInfoRequest>,
  IMessage,
  IEquatable<GetGuildFurnitureBuildInfoRequest>,
  IDeepCloneable<GetGuildFurnitureBuildInfoRequest>
{
  private static readonly MessageParser<GetGuildFurnitureBuildInfoRequest> _parser = new MessageParser<GetGuildFurnitureBuildInfoRequest>((Func<GetGuildFurnitureBuildInfoRequest>) (() => new GetGuildFurnitureBuildInfoRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SeqIDFieldNumber = 1;
  private long seqID_;

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildFurnitureBuildInfoRequest> Parser
  {
    get => GetGuildFurnitureBuildInfoRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[60];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildFurnitureBuildInfoRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildFurnitureBuildInfoRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildFurnitureBuildInfoRequest(GetGuildFurnitureBuildInfoRequest other)
    : this()
  {
    this.seqID_ = other.seqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildFurnitureBuildInfoRequest Clone() => new GetGuildFurnitureBuildInfoRequest(this);

  [DebuggerNonUserCode]
  public long SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as GetGuildFurnitureBuildInfoRequest);
  }

  [DebuggerNonUserCode]
  public bool Equals(GetGuildFurnitureBuildInfoRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SeqID == other.SeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SeqID != 0L)
      hashCode ^= this.SeqID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SeqID != 0L)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt64(this.SeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SeqID != 0L)
      size += 1 + CodedOutputStream.ComputeInt64Size(this.SeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildFurnitureBuildInfoRequest other)
  {
    if (other == null)
      return;
    if (other.SeqID != 0L)
      this.SeqID = other.SeqID;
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
        this.SeqID = input.ReadInt64();
    }
  }
}
