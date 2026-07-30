// Decompiled with JetBrains decompiler
// Type: Protos.SocialMediaSharedInfoResponse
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

public sealed class SocialMediaSharedInfoResponse : 
  IMessage<SocialMediaSharedInfoResponse>,
  IMessage,
  IEquatable<SocialMediaSharedInfoResponse>,
  IDeepCloneable<SocialMediaSharedInfoResponse>
{
  private static readonly MessageParser<SocialMediaSharedInfoResponse> _parser = new MessageParser<SocialMediaSharedInfoResponse>((Func<SocialMediaSharedInfoResponse>) (() => new SocialMediaSharedInfoResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SharedSocialMediasFieldNumber = 1;
  private static readonly FieldCodec<SocialMediaItem> _repeated_sharedSocialMedias_codec = FieldCodec.ForMessage<SocialMediaItem>(10U, SocialMediaItem.Parser);
  private readonly RepeatedField<SocialMediaItem> sharedSocialMedias_ = new RepeatedField<SocialMediaItem>();

  [DebuggerNonUserCode]
  public static MessageParser<SocialMediaSharedInfoResponse> Parser
  {
    get => SocialMediaSharedInfoResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[17];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SocialMediaSharedInfoResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SocialMediaSharedInfoResponse()
  {
  }

  [DebuggerNonUserCode]
  public SocialMediaSharedInfoResponse(SocialMediaSharedInfoResponse other)
    : this()
  {
    this.sharedSocialMedias_ = other.sharedSocialMedias_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SocialMediaSharedInfoResponse Clone() => new SocialMediaSharedInfoResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<SocialMediaItem> SharedSocialMedias => this.sharedSocialMedias_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SocialMediaSharedInfoResponse);

  [DebuggerNonUserCode]
  public bool Equals(SocialMediaSharedInfoResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.sharedSocialMedias_.Equals(other.sharedSocialMedias_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.sharedSocialMedias_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    this.sharedSocialMedias_.WriteTo(output, SocialMediaSharedInfoResponse._repeated_sharedSocialMedias_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0 + this.sharedSocialMedias_.CalculateSize(SocialMediaSharedInfoResponse._repeated_sharedSocialMedias_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SocialMediaSharedInfoResponse other)
  {
    if (other == null)
      return;
    this.sharedSocialMedias_.Add((IEnumerable<SocialMediaItem>) other.sharedSocialMedias_);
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
        this.sharedSocialMedias_.AddEntriesFrom(input, SocialMediaSharedInfoResponse._repeated_sharedSocialMedias_codec);
    }
  }
}
