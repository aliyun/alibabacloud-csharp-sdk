// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210220.Models
{
    public class FindIdpListByLoginIdentifierResponseBody : TeaModel {
        /// <summary>
        /// <para>The identity provider information.</para>
        /// </summary>
        [NameInMap("IdpInfos")]
        [Validation(Required=false)]
        public List<FindIdpListByLoginIdentifierResponseBodyIdpInfos> IdpInfos { get; set; }
        public class FindIdpListByLoginIdentifierResponseBodyIdpInfos : TeaModel {
            /// <summary>
            /// <para>The account type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>simple</para>
            /// </summary>
            [NameInMap("AccountType")]
            [Validation(Required=false)]
            public string AccountType { get; set; }

            /// <summary>
            /// <para>The cookies that the client needs to write to the application to implement in-app single sign-on by using cookies.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("Cookies")]
            [Validation(Required=false)]
            public string Cookies { get; set; }

            /// <summary>
            /// <para>The configuration ID of the identity provider to which the user belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>idp-hlyexfvwert9m8****</para>
            /// </summary>
            [NameInMap("IdpId")]
            [Validation(Required=false)]
            public string IdpId { get; set; }

            /// <summary>
            /// <para>The name of the user identity provider.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DingTalk</para>
            /// </summary>
            [NameInMap("IdpName")]
            [Validation(Required=false)]
            public string IdpName { get; set; }

            /// <summary>
            /// <para>The English name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wy-simple</para>
            /// </summary>
            [NameInMap("IdpNameEN")]
            [Validation(Required=false)]
            public string IdpNameEN { get; set; }

            /// <summary>
            /// <para>The resource provider to which the application belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DingTalk</para>
            /// </summary>
            [NameInMap("IdpProvider")]
            [Validation(Required=false)]
            public string IdpProvider { get; set; }

            /// <summary>
            /// <para>Specifies whether to redirect to the browser for logon.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("JumpSwitch")]
            [Validation(Required=false)]
            public string JumpSwitch { get; set; }

            /// <summary>
            /// <para>The SSO protocol type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SAML</para>
            /// </summary>
            [NameInMap("SsoProtocol")]
            [Validation(Required=false)]
            public string SsoProtocol { get; set; }

            /// <summary>
            /// <para>The SSO service URL.</para>
            /// </summary>
            [NameInMap("SsoServiceUrl")]
            [Validation(Required=false)]
            public string SsoServiceUrl { get; set; }

        }

        /// <summary>
        /// <para>The queried office network information.</para>
        /// </summary>
        [NameInMap("OfficeSiteInfo")]
        [Validation(Required=false)]
        public FindIdpListByLoginIdentifierResponseBodyOfficeSiteInfo OfficeSiteInfo { get; set; }
        public class FindIdpListByLoginIdentifierResponseBodyOfficeSiteInfo : TeaModel {
            /// <summary>
            /// <para>The allowed network connectivity for the client.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INTERNET</para>
            /// </summary>
            [NameInMap("AccessType")]
            [Validation(Required=false)]
            public string AccessType { get; set; }

            /// <summary>
            /// <para>The office network ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai+dir-448204****</para>
            /// </summary>
            [NameInMap("OfficeSiteId")]
            [Validation(Required=false)]
            public string OfficeSiteId { get; set; }

            /// <summary>
            /// <para>Specifies whether to prefer VPC access.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("PreferVpcAccess")]
            [Validation(Required=false)]
            public bool? PreferVpcAccess { get; set; }

            /// <summary>
            /// <para>The BID of the account to which the office network belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>26842</para>
            /// </summary>
            [NameInMap("ProviderId")]
            [Validation(Required=false)]
            public string ProviderId { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The SSO service URL.</para>
            /// </summary>
            [NameInMap("SsoServiceUrl")]
            [Validation(Required=false)]
            public string SsoServiceUrl { get; set; }

            /// <summary>
            /// <para>The VPC access address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>db.example.com</para>
            /// </summary>
            [NameInMap("VpcAccessAddress")]
            [Validation(Required=false)]
            public string VpcAccessAddress { get; set; }

        }

        /// <summary>
        /// <para>The central service request URL, used for service high availability scenarios.</para>
        /// </summary>
        [NameInMap("PopRegionConfig")]
        [Validation(Required=false)]
        public Dictionary<string, string> PopRegionConfig { get; set; }

        /// <summary>
        /// <para>The site to which the account belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn_hangzhou</para>
        /// </summary>
        [NameInMap("ProfileRegion")]
        [Validation(Required=false)]
        public string ProfileRegion { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AD2D0761-1FE5-549D-B169-D3F8D19C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The enterprise identifier information.</para>
        /// </summary>
        [NameInMap("TenantAliasInfo")]
        [Validation(Required=false)]
        public FindIdpListByLoginIdentifierResponseBodyTenantAliasInfo TenantAliasInfo { get; set; }
        public class FindIdpListByLoginIdentifierResponseBodyTenantAliasInfo : TeaModel {
            /// <summary>
            /// <para>The allowed network connectivity for the client.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INTERNET</para>
            /// </summary>
            [NameInMap("AccessType")]
            [Validation(Required=false)]
            public string AccessType { get; set; }

            /// <summary>
            /// <para>Specifies whether to use ciphertext parameters for logon.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("IsLoginByCipherParam")]
            [Validation(Required=false)]
            public string IsLoginByCipherParam { get; set; }

            /// <summary>
            /// <para>Specifies whether to prefer VPC access.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("PreferVpcAccess")]
            [Validation(Required=false)]
            public bool? PreferVpcAccess { get; set; }

            /// <summary>
            /// <para>The enterprise identifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Or09****</para>
            /// </summary>
            [NameInMap("TenantAlias")]
            [Validation(Required=false)]
            public string TenantAlias { get; set; }

            /// <summary>
            /// <para>The VPC access address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>client.example.com</para>
            /// </summary>
            [NameInMap("VpcAccessAddress")]
            [Validation(Required=false)]
            public string VpcAccessAddress { get; set; }

        }

    }

}
