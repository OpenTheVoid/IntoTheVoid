// Decompiled with JetBrains decompiler
// Type: Protos.SetProfileCharacterResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetProfileCharacterResponse : 
  IMessage<SetProfileCharacterResponse>,
  IMessage,
  IEquatable<SetProfileCharacterResponse>,
  IDeepCloneable<SetProfileCharacterResponse>
{
  private static readonly MessageParser<SetProfileCharacterResponse> _parser = new MessageParser<SetProfileCharacterResponse>((Func<SetProfileCharacterResponse>) (() => new SetProfileCharacterResponse()));
  private UnknownFieldSet _unknownFields;
  public const int ProfileCharacterFieldNumber = 1;
  private ProfileCharacter profileCharacter_;

  [DebuggerNonUserCode]
  public static MessageParser<SetProfileCharacterResponse> Parser
  {
    get => SetProfileCharacterResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[6];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetProfileCharacterResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetProfileCharacterResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetProfileCharacterResponse(SetProfileCharacterResponse other)
    : this()
  {
    this.profileCharacter_ = other.profileCharacter_ != null ? other.profileCharacter_.Clone() : (ProfileCharacter) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetProfileCharacterResponse Clone() => new SetProfileCharacterResponse(this);

  [DebuggerNonUserCode]
  public ProfileCharacter ProfileCharacter
  {
    get => this.profileCharacter_;
    set => this.profileCharacter_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetProfileCharacterResponse);

  [DebuggerNonUserCode]
  public bool Equals(SetProfileCharacterResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.ProfileCharacter, (object) other.ProfileCharacter) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.profileCharacter_ != null)
      hashCode ^= this.ProfileCharacter.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.profileCharacter_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.ProfileCharacter);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.profileCharacter_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.ProfileCharacter);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetProfileCharacterResponse other)
  {
    if (other == null)
      return;
    if (other.profileCharacter_ != null)
    {
      if (this.profileCharacter_ == null)
        this.ProfileCharacter = new ProfileCharacter();
      this.ProfileCharacter.MergeFrom(other.ProfileCharacter);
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
        if (this.profileCharacter_ == null)
          this.ProfileCharacter = new ProfileCharacter();
        input.ReadMessage((IMessage) this.ProfileCharacter);
      }
    }
  }
}
