// Decompiled with JetBrains decompiler
// Type: Protos.FriendSettingInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class FriendSettingInfo : 
  IMessage<FriendSettingInfo>,
  IMessage,
  IEquatable<FriendSettingInfo>,
  IDeepCloneable<FriendSettingInfo>
{
  private static readonly MessageParser<FriendSettingInfo> _parser = new MessageParser<FriendSettingInfo>((Func<FriendSettingInfo>) (() => new FriendSettingInfo()));
  private UnknownFieldSet _unknownFields;
  public const int InviteSettingFieldNumber = 1;
  private TeamInviteSetting inviteSetting_;
  public const int JoinSettingFieldNumber = 2;
  private TeamJoinSetting joinSetting_;
  public const int AskSettingFieldNumber = 3;
  private FriendForbidAsk askSetting_;

  [DebuggerNonUserCode]
  public static MessageParser<FriendSettingInfo> Parser => FriendSettingInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[209];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => FriendSettingInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public FriendSettingInfo()
  {
  }

  [DebuggerNonUserCode]
  public FriendSettingInfo(FriendSettingInfo other)
    : this()
  {
    this.inviteSetting_ = other.inviteSetting_;
    this.joinSetting_ = other.joinSetting_;
    this.askSetting_ = other.askSetting_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public FriendSettingInfo Clone() => new FriendSettingInfo(this);

  [DebuggerNonUserCode]
  public TeamInviteSetting InviteSetting
  {
    get => this.inviteSetting_;
    set => this.inviteSetting_ = value;
  }

  [DebuggerNonUserCode]
  public TeamJoinSetting JoinSetting
  {
    get => this.joinSetting_;
    set => this.joinSetting_ = value;
  }

  [DebuggerNonUserCode]
  public FriendForbidAsk AskSetting
  {
    get => this.askSetting_;
    set => this.askSetting_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as FriendSettingInfo);

  [DebuggerNonUserCode]
  public bool Equals(FriendSettingInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.InviteSetting == other.InviteSetting && this.JoinSetting == other.JoinSetting && this.AskSetting == other.AskSetting && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.InviteSetting != TeamInviteSetting.AllInvitePass)
      hashCode ^= this.InviteSetting.GetHashCode();
    if (this.JoinSetting != TeamJoinSetting.AllJoinPass)
      hashCode ^= this.JoinSetting.GetHashCode();
    if (this.AskSetting != FriendForbidAsk.Close)
      hashCode ^= this.AskSetting.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.InviteSetting != TeamInviteSetting.AllInvitePass)
    {
      output.WriteRawTag((byte) 8);
      output.WriteEnum((int) this.InviteSetting);
    }
    if (this.JoinSetting != TeamJoinSetting.AllJoinPass)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.JoinSetting);
    }
    if (this.AskSetting != FriendForbidAsk.Close)
    {
      output.WriteRawTag((byte) 24);
      output.WriteEnum((int) this.AskSetting);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.InviteSetting != TeamInviteSetting.AllInvitePass)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.InviteSetting);
    if (this.JoinSetting != TeamJoinSetting.AllJoinPass)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.JoinSetting);
    if (this.AskSetting != FriendForbidAsk.Close)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.AskSetting);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(FriendSettingInfo other)
  {
    if (other == null)
      return;
    if (other.InviteSetting != TeamInviteSetting.AllInvitePass)
      this.InviteSetting = other.InviteSetting;
    if (other.JoinSetting != TeamJoinSetting.AllJoinPass)
      this.JoinSetting = other.JoinSetting;
    if (other.AskSetting != FriendForbidAsk.Close)
      this.AskSetting = other.AskSetting;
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
        case 8:
          this.InviteSetting = (TeamInviteSetting) input.ReadEnum();
          continue;
        case 16 /*0x10*/:
          this.JoinSetting = (TeamJoinSetting) input.ReadEnum();
          continue;
        case 24:
          this.AskSetting = (FriendForbidAsk) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
