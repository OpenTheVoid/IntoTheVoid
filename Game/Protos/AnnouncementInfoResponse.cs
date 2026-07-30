// Decompiled with JetBrains decompiler
// Type: Protos.AnnouncementInfoResponse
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

public sealed class AnnouncementInfoResponse : 
  IMessage<AnnouncementInfoResponse>,
  IMessage,
  IEquatable<AnnouncementInfoResponse>,
  IDeepCloneable<AnnouncementInfoResponse>
{
  private static readonly MessageParser<AnnouncementInfoResponse> _parser = new MessageParser<AnnouncementInfoResponse>((Func<AnnouncementInfoResponse>) (() => new AnnouncementInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AnnouncementsFieldNumber = 1;
  private static readonly FieldCodec<Announcement> _repeated_announcements_codec = FieldCodec.ForMessage<Announcement>(10U, Announcement.Parser);
  private readonly RepeatedField<Announcement> announcements_ = new RepeatedField<Announcement>();

  [DebuggerNonUserCode]
  public static MessageParser<AnnouncementInfoResponse> Parser => AnnouncementInfoResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[178];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AnnouncementInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public AnnouncementInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public AnnouncementInfoResponse(AnnouncementInfoResponse other)
    : this()
  {
    this.announcements_ = other.announcements_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AnnouncementInfoResponse Clone() => new AnnouncementInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<Announcement> Announcements => this.announcements_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AnnouncementInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(AnnouncementInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.announcements_.Equals(other.announcements_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.announcements_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.announcements_.WriteTo(output, AnnouncementInfoResponse._repeated_announcements_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.announcements_.CalculateSize(AnnouncementInfoResponse._repeated_announcements_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AnnouncementInfoResponse other)
  {
    if (other == null)
      return;
    this.announcements_.Add((IEnumerable<Announcement>) other.announcements_);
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
        this.announcements_.AddEntriesFrom(input, AnnouncementInfoResponse._repeated_announcements_codec);
    }
  }
}
