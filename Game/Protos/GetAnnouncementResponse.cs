// Decompiled with JetBrains decompiler
// Type: Protos.GetAnnouncementResponse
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

public sealed class GetAnnouncementResponse : 
  IMessage<GetAnnouncementResponse>,
  IMessage,
  IEquatable<GetAnnouncementResponse>,
  IDeepCloneable<GetAnnouncementResponse>
{
  private static readonly MessageParser<GetAnnouncementResponse> _parser = new MessageParser<GetAnnouncementResponse>((Func<GetAnnouncementResponse>) (() => new GetAnnouncementResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AnnouncementInfosFieldNumber = 1;
  private static readonly FieldCodec<AnnouncementInfo> _repeated_announcementInfos_codec = FieldCodec.ForMessage<AnnouncementInfo>(10U, AnnouncementInfo.Parser);
  private readonly RepeatedField<AnnouncementInfo> announcementInfos_ = new RepeatedField<AnnouncementInfo>();

  [DebuggerNonUserCode]
  public static MessageParser<GetAnnouncementResponse> Parser => GetAnnouncementResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[181];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GetAnnouncementResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GetAnnouncementResponse()
  {
  }

  [DebuggerNonUserCode]
  public GetAnnouncementResponse(GetAnnouncementResponse other)
    : this()
  {
    this.announcementInfos_ = other.announcementInfos_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GetAnnouncementResponse Clone() => new GetAnnouncementResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<AnnouncementInfo> AnnouncementInfos => this.announcementInfos_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GetAnnouncementResponse);

  [DebuggerNonUserCode]
  public bool Equals(GetAnnouncementResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.announcementInfos_.Equals(other.announcementInfos_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.announcementInfos_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.announcementInfos_.WriteTo(output, GetAnnouncementResponse._repeated_announcementInfos_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.announcementInfos_.CalculateSize(GetAnnouncementResponse._repeated_announcementInfos_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GetAnnouncementResponse other)
  {
    if (other == null)
      return;
    this.announcementInfos_.Add((IEnumerable<AnnouncementInfo>) other.announcementInfos_);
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
        this.announcementInfos_.AddEntriesFrom(input, GetAnnouncementResponse._repeated_announcementInfos_codec);
    }
  }
}
