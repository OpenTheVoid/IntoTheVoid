// Decompiled with JetBrains decompiler
// Type: Protos.ProfileResponse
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

public sealed class ProfileResponse : 
  IMessage<ProfileResponse>,
  IMessage,
  IEquatable<ProfileResponse>,
  IDeepCloneable<ProfileResponse>
{
  private static readonly MessageParser<ProfileResponse> _parser = new MessageParser<ProfileResponse>((Func<ProfileResponse>) (() => new ProfileResponse()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int DataFieldNumber = 2;
  private static readonly MapField<string, string>.Codec _map_data_codec = new MapField<string, string>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForString(18U, ""), 18U);
  private readonly MapField<string, string> data_ = new MapField<string, string>();

  [DebuggerNonUserCode]
  public static MessageParser<ProfileResponse> Parser => ProfileResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[2];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ProfileResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ProfileResponse()
  {
  }

  [DebuggerNonUserCode]
  public ProfileResponse(ProfileResponse other)
    : this()
  {
    this.uID_ = other.uID_;
    this.data_ = other.data_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ProfileResponse Clone() => new ProfileResponse(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public MapField<string, string> Data => this.data_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ProfileResponse);

  [DebuggerNonUserCode]
  public bool Equals(ProfileResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.Data.Equals(other.Data) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.UID.Length != 0)
      num ^= this.UID.GetHashCode();
    int hashCode = num ^ this.Data.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.UID);
    }
    this.data_.WriteTo(output, ProfileResponse._map_data_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.UID.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    int size = num + this.data_.CalculateSize(ProfileResponse._map_data_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ProfileResponse other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    this.data_.Add((IDictionary<string, string>) other.data_);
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
          this.UID = input.ReadString();
          continue;
        case 18:
          this.data_.AddEntriesFrom(input, ProfileResponse._map_data_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
