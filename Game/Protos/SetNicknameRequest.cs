// Decompiled with JetBrains decompiler
// Type: Protos.SetNicknameRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SetNicknameRequest : 
  IMessage<SetNicknameRequest>,
  IMessage,
  IEquatable<SetNicknameRequest>,
  IDeepCloneable<SetNicknameRequest>
{
  private static readonly MessageParser<SetNicknameRequest> _parser = new MessageParser<SetNicknameRequest>((Func<SetNicknameRequest>) (() => new SetNicknameRequest()));
  private UnknownFieldSet _unknownFields;
  public const int NicknameFieldNumber = 1;
  private string nickname_ = "";
  public const int NeedItemFieldNumber = 2;
  private bool needItem_;

  [DebuggerNonUserCode]
  public static MessageParser<SetNicknameRequest> Parser => SetNicknameRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ProfileReflection.Descriptor.MessageTypes[9];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SetNicknameRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SetNicknameRequest()
  {
  }

  [DebuggerNonUserCode]
  public SetNicknameRequest(SetNicknameRequest other)
    : this()
  {
    this.nickname_ = other.nickname_;
    this.needItem_ = other.needItem_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SetNicknameRequest Clone() => new SetNicknameRequest(this);

  [DebuggerNonUserCode]
  public string Nickname
  {
    get => this.nickname_;
    set => this.nickname_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public bool NeedItem
  {
    get => this.needItem_;
    set => this.needItem_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SetNicknameRequest);

  [DebuggerNonUserCode]
  public bool Equals(SetNicknameRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Nickname != other.Nickname) && this.NeedItem == other.NeedItem && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Nickname.Length != 0)
      hashCode ^= this.Nickname.GetHashCode();
    if (this.NeedItem)
      hashCode ^= this.NeedItem.GetHashCode();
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
    if (this.NeedItem)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteBool(this.NeedItem);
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
    if (this.NeedItem)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SetNicknameRequest other)
  {
    if (other == null)
      return;
    if (other.Nickname.Length != 0)
      this.Nickname = other.Nickname;
    if (other.NeedItem)
      this.NeedItem = other.NeedItem;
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
        case 16 /*0x10*/:
          this.NeedItem = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
