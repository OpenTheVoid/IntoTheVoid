// Decompiled with JetBrains decompiler
// Type: Protos.SocialMediaShareResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SocialMediaShareResponse : 
  IMessage<SocialMediaShareResponse>,
  IMessage,
  IEquatable<SocialMediaShareResponse>,
  IDeepCloneable<SocialMediaShareResponse>
{
  private static readonly MessageParser<SocialMediaShareResponse> _parser = new MessageParser<SocialMediaShareResponse>((Func<SocialMediaShareResponse>) (() => new SocialMediaShareResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SharedSocialMediaFieldNumber = 1;
  private SocialMediaItem sharedSocialMedia_;

  [DebuggerNonUserCode]
  public static MessageParser<SocialMediaShareResponse> Parser => SocialMediaShareResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[19];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SocialMediaShareResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SocialMediaShareResponse()
  {
  }

  [DebuggerNonUserCode]
  public SocialMediaShareResponse(SocialMediaShareResponse other)
    : this()
  {
    this.sharedSocialMedia_ = other.sharedSocialMedia_ != null ? other.sharedSocialMedia_.Clone() : (SocialMediaItem) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SocialMediaShareResponse Clone() => new SocialMediaShareResponse(this);

  [DebuggerNonUserCode]
  public SocialMediaItem SharedSocialMedia
  {
    get => this.sharedSocialMedia_;
    set => this.sharedSocialMedia_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SocialMediaShareResponse);

  [DebuggerNonUserCode]
  public bool Equals(SocialMediaShareResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.SharedSocialMedia, (object) other.SharedSocialMedia) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.sharedSocialMedia_ != null)
      hashCode ^= this.SharedSocialMedia.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.sharedSocialMedia_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.SharedSocialMedia);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.sharedSocialMedia_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.SharedSocialMedia);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SocialMediaShareResponse other)
  {
    if (other == null)
      return;
    if (other.sharedSocialMedia_ != null)
    {
      if (this.sharedSocialMedia_ == null)
        this.SharedSocialMedia = new SocialMediaItem();
      this.SharedSocialMedia.MergeFrom(other.SharedSocialMedia);
    }
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
      {
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      }
      else
      {
        if (this.sharedSocialMedia_ == null)
          this.SharedSocialMedia = new SocialMediaItem();
        input.ReadMessage((IMessage) this.SharedSocialMedia);
      }
    }
  }
}
