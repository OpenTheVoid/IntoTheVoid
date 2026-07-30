// Decompiled with JetBrains decompiler
// Type: Protos.GetApplyGuildMemberListResponse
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

public sealed class GetApplyGuildMemberListResponse : 
  IMessage<GetApplyGuildMemberListResponse>,
  IMessage,
  IEquatable<GetApplyGuildMemberListResponse>,
  IDeepCloneable<GetApplyGuildMemberListResponse>
{
  private static readonly MessageParser<GetApplyGuildMemberListResponse> _parser = new MessageParser<GetApplyGuildMemberListResponse>((Func<GetApplyGuildMemberListResponse>) (() => new GetApplyGuildMemberListResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ApplyGuildMemberListFieldNumber = 2;
  private static readonly FieldCodec<ApplyGuildMember> _repeated_applyGuildMemberList_codec = FieldCodec.ForMessage<ApplyGuildMember>(18U, ApplyGuildMember.Parser);
  private readonly RepeatedField<ApplyGuildMember> applyGuildMemberList_ = new RepeatedField<ApplyGuildMember>();

  [DebuggerNonUserCode]
  public static MessageParser<GetApplyGuildMemberListResponse> Parser
  {
    get => GetApplyGuildMemberListResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[17];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetApplyGuildMemberListResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetApplyGuildMemberListResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetApplyGuildMemberListResponse(GetApplyGuildMemberListResponse other)
    : this()
  {
    this.applyGuildMemberList_ = other.applyGuildMemberList_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetApplyGuildMemberListResponse Clone() => new GetApplyGuildMemberListResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<ApplyGuildMember> ApplyGuildMemberList => this.applyGuildMemberList_;

  [DebuggerNonUserCode]
  public override bool Equals(object other)
  {
    return this.Equals(other as GetApplyGuildMemberListResponse);
  }

  [DebuggerNonUserCode]
  public bool Equals(GetApplyGuildMemberListResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.applyGuildMemberList_.Equals(other.applyGuildMemberList_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.applyGuildMemberList_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.applyGuildMemberList_.WriteTo(output, GetApplyGuildMemberListResponse._repeated_applyGuildMemberList_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.applyGuildMemberList_.CalculateSize(GetApplyGuildMemberListResponse._repeated_applyGuildMemberList_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetApplyGuildMemberListResponse other)
  {
    if (other == null)
      return;
    this.applyGuildMemberList_.Add((IEnumerable<ApplyGuildMember>) other.applyGuildMemberList_);
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 18U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.applyGuildMemberList_.AddEntriesFrom(input, GetApplyGuildMemberListResponse._repeated_applyGuildMemberList_codec);
    }
  }
}
