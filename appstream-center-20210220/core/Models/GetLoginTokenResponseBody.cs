// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210220.Models
{
    public class GetLoginTokenResponseBody : TeaModel {
        /// <summary>
        /// <para>The network connectivity type of the client.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INTERNET</para>
        /// </summary>
        [NameInMap("AccessType")]
        [Validation(Required=false)]
        public string AccessType { get; set; }

        /// <summary>
        /// <para>The account type, which can be a convenience account or an AD domain account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ad</para>
        /// </summary>
        [NameInMap("AccountType")]
        [Validation(Required=false)]
        public string AccountType { get; set; }

        /// <summary>
        /// <para>The AD office network address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>easthp***.com</para>
        /// </summary>
        [NameInMap("AdDomain")]
        [Validation(Required=false)]
        public string AdDomain { get; set; }

        /// <summary>
        /// <para>The email address of the user. It is returned along with the LoginToken after logon.</para>
        /// <list type="bullet">
        /// <item><description>If the account is a convenience account, the email address specified when the convenience account was created is returned.</description></item>
        /// <item><description>If the account is an AD domain account, the email address is returned in the following format: username@AD domain name.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>alice***@example.com</para>
        /// </summary>
        [NameInMap("Email")]
        [Validation(Required=false)]
        public string Email { get; set; }

        /// <summary>
        /// <para>The username of the convenience account or the AD username.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("EndUserId")]
        [Validation(Required=false)]
        public string EndUserId { get; set; }

        /// <summary>
        /// <para>The configuration ID of the identity source to which the user belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>idp-7ttvs4ove8bo5***</para>
        /// </summary>
        [NameInMap("IdpId")]
        [Validation(Required=false)]
        public string IdpId { get; set; }

        /// <summary>
        /// <remarks>
        /// <para>This parameter is not publicly available.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>edu</para>
        /// </summary>
        [NameInMap("Industry")]
        [Validation(Required=false)]
        public string Industry { get; set; }

        /// <summary>
        /// <para>The token used to keep the user logged on. If the logon is successful and the user enables the keep logged on option, the operation returns the <c>KeepAliveToken</c>. If the keep logged on option is not enabled, an empty value is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>006YwvYMsesWWsDBZnVB+Wq9AvJDVIqOY3YCktvtb7+KxMb3ClnNlV8+l/knhZYrXUmeP06IzkjF+IgcZ3vZKOyMprDyFHjCy1r27FRE/U7+geWCl8iQ+yF8GaCRHfJEkC2+ROs93HkT4tfHxyY1J8W7O7ZQGUC/cdCvm+cCP6FIy73IUuPuVR6PcKYXIp***</para>
        /// </summary>
        [NameInMap("KeepAliveToken")]
        [Validation(Required=false)]
        public string KeepAliveToken { get; set; }

        /// <summary>
        /// <para>The properties of the convenience account. If the account is an AD domain account, an empty value is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test:wuying</para>
        /// </summary>
        [NameInMap("Label")]
        [Validation(Required=false)]
        public string Label { get; set; }

        /// <summary>
        /// <para>The logon token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v185fdd7f6d39fa7861981639366085772e150a390a5bb7b43c4e62440d94fc392b945770e1596cebe90085ce0af4d****</para>
        /// </summary>
        [NameInMap("LoginToken")]
        [Validation(Required=false)]
        public string LoginToken { get; set; }

        /// <summary>
        /// <para>The available MFA verification types when MFA verification is triggered.</para>
        /// </summary>
        [NameInMap("MfaTypeList")]
        [Validation(Required=false)]
        public List<GetLoginTokenResponseBodyMfaTypeList> MfaTypeList { get; set; }
        public class GetLoginTokenResponseBodyMfaTypeList : TeaModel {
            /// <summary>
            /// <para>The MFA verification type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PHONE</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The value of the CurrentStage parameter after the MFA type is selected.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MFABindV1</para>
            /// </summary>
            [NameInMap("Stage")]
            [Validation(Required=false)]
            public string Stage { get; set; }

        }

        /// <summary>
        /// <para>The expected next stage. For example, if the administrator enables MFA authentication in the Wuying Workspace Enterprise Edition console, after the username and password authentication is passed (that is, after the <c>ADPassword</c> stage), this parameter returns <c>MFAVerify</c>, indicating that MFA authentication is required.</para>
        /// <remarks>
        /// <para>For more information about each authentication stage, see the metric description of the <c>CurrentStage</c> request parameter in this operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>MFABind</para>
        /// </summary>
        [NameInMap("NextStage")]
        [Validation(Required=false)]
        public string NextStage { get; set; }

        /// <summary>
        /// <para>The nickname of the user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-001</para>
        /// </summary>
        [NameInMap("NickName")]
        [Validation(Required=false)]
        public string NickName { get; set; }

        /// <summary>
        /// <para>The office network information corresponding to the AD after AD logon.</para>
        /// </summary>
        [NameInMap("OfficeSites")]
        [Validation(Required=false)]
        public List<string> OfficeSites { get; set; }

        /// <summary>
        /// <para>The password policy.</para>
        /// </summary>
        [NameInMap("PasswordStrategy")]
        [Validation(Required=false)]
        public GetLoginTokenResponseBodyPasswordStrategy PasswordStrategy { get; set; }
        public class GetLoginTokenResponseBodyPasswordStrategy : TeaModel {
            /// <summary>
            /// <para>The required password content.</para>
            /// </summary>
            [NameInMap("TenantAlternativeChars")]
            [Validation(Required=false)]
            public List<string> TenantAlternativeChars { get; set; }

            /// <summary>
            /// <para>The required password length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("TenantPasswordLength")]
            [Validation(Required=false)]
            public int? TenantPasswordLength { get; set; }

        }

        /// <summary>
        /// <para>The mobile phone number of the convenience account. If the account is an AD domain account, an empty value is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1826717****</para>
        /// </summary>
        [NameInMap("Phone")]
        [Validation(Required=false)]
        public string Phone { get; set; }

        /// <summary>
        /// <remarks>
        /// <para>This parameter is not publicly available.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("Props")]
        [Validation(Required=false)]
        public Dictionary<string, string> Props { get; set; }

        /// <summary>
        /// <para>The QR code of the secret key used to attach a virtual MFA device. Base64 encoding is used. This parameter can be empty and is used in the <c>MFABind</c> stage.</para>
        /// <remarks>
        /// <para>For more information about each authentication stage, see the metric description of the <c>CurrentStage</c> request parameter in this operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5OCLLKKOJU5HPBX66H3QCTWY******</para>
        /// </summary>
        [NameInMap("QrCodePng")]
        [Validation(Required=false)]
        public string QrCodePng { get; set; }

        /// <summary>
        /// <para>The reason for logon failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PasswordExpired</para>
        /// </summary>
        [NameInMap("Reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EEA72491-B731-53D6-83ED-209769D6****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The information related to logon risk identification. If a risk is detected, identity verification is required through the returned email address or mobile phone number.
        /// Call the <c>SendVerifyCode</c> operation to send a verification code to the returned mobile phone number or email address, and then call the <c>GetLoginToken</c> operation with the <c>CurrentStage</c> parameter set to <c>VerifyForRisk</c> to verify the identity.</para>
        /// </summary>
        [NameInMap("RiskVerifyInfo")]
        [Validation(Required=false)]
        public GetLoginTokenResponseBodyRiskVerifyInfo RiskVerifyInfo { get; set; }
        public class GetLoginTokenResponseBodyRiskVerifyInfo : TeaModel {
            /// <summary>
            /// <para>The email address used for identity verification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ppas***@aliyun.com</para>
            /// </summary>
            [NameInMap("Email")]
            [Validation(Required=false)]
            public string Email { get; set; }

            /// <summary>
            /// <para>The lock duration. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12000</para>
            /// </summary>
            [NameInMap("LastLockDuration")]
            [Validation(Required=false)]
            public long? LastLockDuration { get; set; }

            /// <summary>
            /// <para>Indicates whether the user is locked.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Locked")]
            [Validation(Required=false)]
            public bool? Locked { get; set; }

            /// <summary>
            /// <para>The mobile phone number used for identity verification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>138****1111</para>
            /// </summary>
            [NameInMap("Phone")]
            [Validation(Required=false)]
            public string Phone { get; set; }

        }

        /// <summary>
        /// <para>The secret key used to attach a virtual MFA device. This parameter is used in the <c>MFABind</c> stage.</para>
        /// <remarks>
        /// <para>For more information about each authentication stage, see the metric description of the <c>CurrentStage</c> request parameter in this operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>4JZNSDHDM3T6AZ4G2O5OWXBLLE4P****</para>
        /// </summary>
        [NameInMap("Secret")]
        [Validation(Required=false)]
        public string Secret { get; set; }

        /// <summary>
        /// <para>The session ID. This parameter is returned only when the GetLoginToken operation is called for the first time in the same session. If multiple authentications are required, this parameter must be passed in subsequent stages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cc15c91c-821b-4edd-9af2-6df66cc****</para>
        /// </summary>
        [NameInMap("SessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>The name of the enterprise identifier for logon.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Rq201***</para>
        /// </summary>
        [NameInMap("TenantAlias")]
        [Validation(Required=false)]
        public string TenantAlias { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account ID. This parameter is used for hardware terminal identification.</para>
        /// 
        /// <b>Example:</b>
        /// <para>13747924304****</para>
        /// </summary>
        [NameInMap("TenantId")]
        [Validation(Required=false)]
        public long? TenantId { get; set; }

        /// <summary>
        /// <para>The enterprise ID information. In the mobile phone number logon scenario, a single mobile phone number may be authorized to log on to multiple enterprise IDs. In this case, you must pass <c>CurrentState:PhoneVerifyTenantSelect</c> to select one of the enterprise IDs for logon.</para>
        /// </summary>
        [NameInMap("TenantInfos")]
        [Validation(Required=false)]
        public List<GetLoginTokenResponseBodyTenantInfos> TenantInfos { get; set; }
        public class GetLoginTokenResponseBodyTenantInfos : TeaModel {
            /// <summary>
            /// <para>The network connectivity type of the client.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INTERNET</para>
            /// </summary>
            [NameInMap("AccessType")]
            [Validation(Required=false)]
            public string AccessType { get; set; }

            /// <summary>
            /// <para>The enterprise ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Up830***</para>
            /// </summary>
            [NameInMap("TenantAlias")]
            [Validation(Required=false)]
            public string TenantAlias { get; set; }

        }

        /// <summary>
        /// <para>The VPC region ID. This parameter is used for private network logon.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("VpcRegionId")]
        [Validation(Required=false)]
        public string VpcRegionId { get; set; }

        /// <summary>
        /// <remarks>
        /// <para>This parameter is not publicly available.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Windowed</para>
        /// </summary>
        [NameInMap("WindowDisplayMode")]
        [Validation(Required=false)]
        public string WindowDisplayMode { get; set; }

        /// <summary>
        /// <para>The globally unique ID of the user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0aba1403b337a***</para>
        /// </summary>
        [NameInMap("WyId")]
        [Validation(Required=false)]
        public string WyId { get; set; }

    }

}
