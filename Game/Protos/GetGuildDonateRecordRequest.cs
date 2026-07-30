// Decompiled with JetBrains decompiler
// Type: Protos.GetGuildDonateRecordRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GetGuildDonateRecordRequest : 
  IMessage<GetGuildDonateRecordRequest>,
  IMessage,
  IEquatable<GetGuildDonateRecordRequest>,
  IDeepCloneable<GetGuildDonateRecordRequest>
{
  private static readonly MessageParser<GetGuildDonateRecordRequest> _parser = new MessageParser<GetGuildDonateRecordRequest>((Func<GetGuildDonateRecordRequest>) (() => new GetGuildDonateRecordRequest()));
  private UnknownFieldSet _unknownFields;
  public const int TargetUIDFieldNumber = 1;
  private string targetUID_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<GetGuildDonateRecordRequest> Parser
  {
    get => GetGuildDonateRecordRequest._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GuildReflection.Descriptor.MessageTypes[31 /*0x1F*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetGuildDonateRecordRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetGuildDonateRecordRequest()
  {
  }

  [DebuggerNonUserCode]
  public GetGuildDonateRecordRequest(GetGuildDonateRecordRequest other)
    : this()
  {
    this.targetUID_ = other.targetUID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetGuildDonateRecordRequest Clone() => new GetGuildDonateRecordRequest(this);

  [DebuggerNonUserCode]
  public string TargetUID
  {
    get => this.targetUID_;
    set => this.targetUID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetGuildDonateRecordRequest);

  [DebuggerNonUserCode]
  public bool Equals(GetGuildDonateRecordRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.TargetUID != other.TargetUID) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.TargetUID.Length != 0)
      hashCode ^= this.TargetUID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.TargetUID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.TargetUID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.TargetUID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.TargetUID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetGuildDonateRecordRequest other)
  {
    if (other == null)
      return;
    if (other.TargetUID.Length != 0)
      this.TargetUID = other.TargetUID;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.TargetUID = input.ReadString();
    }
  }
}
