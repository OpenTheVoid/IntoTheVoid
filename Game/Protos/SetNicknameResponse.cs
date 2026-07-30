// Decompiled with JetBrains decompiler
// Type: Protos.SetNicknameResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetNicknameResponse : 
  IMessage<SetNicknameResponse>,
  IMessage,
  IEquatable<SetNicknameResponse>,
  IDeepCloneable<SetNicknameResponse>
{
  private static readonly MessageParser<SetNicknameResponse> _parser = new MessageParser<SetNicknameResponse>((Func<SetNicknameResponse>) (() => new SetNicknameResponse()));
  private UnknownFieldSet _unknownFields;
  public const int NicknameFieldNumber = 1;
  private string nickname_ = "";
  public const int ItemFieldNumber = 2;
  private BackPackItem item_;

  [DebuggerNonUserCode]
  public static MessageParser<SetNicknameResponse> Parser => SetNicknameResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[10];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetNicknameResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetNicknameResponse()
  {
  }

  [DebuggerNonUserCode]
  public SetNicknameResponse(SetNicknameResponse other)
    : this()
  {
    this.nickname_ = other.nickname_;
    this.item_ = other.item_ != null ? other.item_.Clone() : (BackPackItem) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetNicknameResponse Clone() => new SetNicknameResponse(this);

  [DebuggerNonUserCode]
  public string Nickname
  {
    get => this.nickname_;
    set => this.nickname_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public BackPackItem Item
  {
    get => this.item_;
    set => this.item_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetNicknameResponse);

  [DebuggerNonUserCode]
  public bool Equals(SetNicknameResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Nickname != other.Nickname) && object.Equals((object) this.Item, (object) other.Item) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Nickname.Length != 0)
      hashCode ^= this.Nickname.GetHashCode();
    if (this.item_ != null)
      hashCode ^= this.Item.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Nickname.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Nickname);
    }
    if (this.item_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.Item);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Nickname.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Nickname);
    if (this.item_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Item);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetNicknameResponse other)
  {
    if (other == null)
      return;
    if (other.Nickname.Length != 0)
      this.Nickname = other.Nickname;
    if (other.item_ != null)
    {
      if (this.item_ == null)
        this.Item = new BackPackItem();
      this.Item.MergeFrom(other.Item);
    }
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
          this.Nickname = input.ReadString();
          continue;
        case 18:
          if (this.item_ == null)
            this.Item = new BackPackItem();
          input.ReadMessage((IMessage) this.Item);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
