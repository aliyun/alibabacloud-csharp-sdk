// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class QueryDomainByInstanceIdResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether auto-renewal is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AutoRenewEnabled")]
        [Validation(Required=false)]
        public string AutoRenewEnabled { get; set; }

        /// <summary>
        /// <para>The CNNIC registry privacy protection status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UN_SUPPORT</para>
        /// </summary>
        [NameInMap("CnnicPrivacyServiceStatus")]
        [Validation(Required=false)]
        public string CnnicPrivacyServiceStatus { get; set; }

        [NameInMap("DnsList")]
        [Validation(Required=false)]
        public QueryDomainByInstanceIdResponseBodyDnsList DnsList { get; set; }
        public class QueryDomainByInstanceIdResponseBodyDnsList : TeaModel {
            [NameInMap("Dns")]
            [Validation(Required=false)]
            public List<string> Dns { get; set; }

        }

        /// <summary>
        /// <para>The ID of the domain name group. You can obtain the ID by calling the <a href="https://help.aliyun.com/document_detail/69362.html">QueryDomainGroupList</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("DomainGroupId")]
        [Validation(Required=false)]
        public long? DomainGroupId { get; set; }

        /// <summary>
        /// <para>The name of the domain name group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test group</para>
        /// </summary>
        [NameInMap("DomainGroupName")]
        [Validation(Required=false)]
        public string DomainGroupName { get; set; }

        /// <summary>
        /// <para>The lifecycle status of the domain name. Possible values include REGISTRATION_GRACE_PERIOD (registration grace period), ACTIVE (normal), RENEWAL_GRACE_PERIOD (renewal grace period), REDEMPTION_PERIOD (redemption period), PENDING_DELETE (pending deletion), and EXPIRED (expired). The enumerated values may be extended. Do not rely solely on the current values to implement business logic.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACTIVE</para>
        /// </summary>
        [NameInMap("DomainLifecycleStatus")]
        [Validation(Required=false)]
        public string DomainLifecycleStatus { get; set; }

        /// <summary>
        /// <para>The queried domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>Indicates whether the domain name privacy protection service is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DomainNameProxyService")]
        [Validation(Required=false)]
        public bool? DomainNameProxyService { get; set; }

        /// <summary>
        /// <para>The naming review status of the domain name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>NONAUDIT</b>: not reviewed</description></item>
        /// <item><description><b>SUCCEED</b>: approved</description></item>
        /// <item><description><b>FAILED</b>: review failed</description></item>
        /// <item><description><b>AUDITING</b>: under review</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NONAUDIT</para>
        /// </summary>
        [NameInMap("DomainNameVerificationStatus")]
        [Validation(Required=false)]
        public string DomainNameVerificationStatus { get; set; }

        /// <summary>
        /// <para>The status of the domain name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: renewal required                                 </description></item>
        /// <item><description>2: redemption required                                 </description></item>
        /// <item><description>3: normal</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("DomainStatus")]
        [Validation(Required=false)]
        public string DomainStatus { get; set; }

        /// <summary>
        /// <para>The type of the domain name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>New gTLD                                 </description></item>
        /// <item><description>gTLD                                 </description></item>
        /// <item><description>ccTLD</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>gTLD</para>
        /// </summary>
        [NameInMap("DomainType")]
        [Validation(Required=false)]
        public string DomainType { get; set; }

        /// <summary>
        /// <para>The email address of the domain name registrant.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:username@example.com">username@example.com</a></para>
        /// </summary>
        [NameInMap("Email")]
        [Validation(Required=false)]
        public string Email { get; set; }

        /// <summary>
        /// <para>Indicates whether the domain name resolution is suspended. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>false</b>: The domain name resolution is not suspended.</description></item>
        /// <item><description><b>true</b>: The domain name resolution is suspended.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EmailVerificationClientHold")]
        [Validation(Required=false)]
        public bool? EmailVerificationClientHold { get; set; }

        /// <summary>
        /// <para>Indicates whether the email address of the domain name registrant is verified. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: The email address is not verified.</description></item>
        /// <item><description><b>1</b>: The email address is verified.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("EmailVerificationStatus")]
        [Validation(Required=false)]
        public int? EmailVerificationStatus { get; set; }

        /// <summary>
        /// <para>The difference in days between the expiration date of the domain name and the current time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>356</para>
        /// </summary>
        [NameInMap("ExpirationCurrDateDiff")]
        [Validation(Required=false)]
        public int? ExpirationCurrDateDiff { get; set; }

        /// <summary>
        /// <para>The expiration time of the queried domain name. The time format varies based on the site and the Lang parameter. For the China site, the format is yyyy-MM-dd HH:mm:ss in the default time zone of the service runtime. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd,yyyy HH:mm:ss (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2019-12-07 17:02:13</para>
        /// </summary>
        [NameInMap("ExpirationDate")]
        [Validation(Required=false)]
        public string ExpirationDate { get; set; }

        /// <summary>
        /// <para>The timestamp of the expiration time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1625111915000</para>
        /// </summary>
        [NameInMap("ExpirationDateLong")]
        [Validation(Required=false)]
        public long? ExpirationDateLong { get; set; }

        /// <summary>
        /// <para>The expiration status of the domain name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: The domain name is not expired.</description></item>
        /// <item><description><b>2</b>: The domain name is expired.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ExpirationDateStatus")]
        [Validation(Required=false)]
        public string ExpirationDateStatus { get; set; }

        /// <summary>
        /// <para>The instance ID of the domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>S20179H1BBI9test</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>Indicates whether the domain name is a premium word. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The domain name is a premium word.</description></item>
        /// <item><description><b>false</b>: The domain name is not a premium word.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Premium")]
        [Validation(Required=false)]
        public bool? Premium { get; set; }

        /// <summary>
        /// <para>The domain name privacy service status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UN_SUPPORT</para>
        /// </summary>
        [NameInMap("PrivacyServiceStatus")]
        [Validation(Required=false)]
        public string PrivacyServiceStatus { get; set; }

        /// <summary>
        /// <para>The real-name verification status of the domain name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>NONAUDIT</b>: not reviewed</description></item>
        /// <item><description><b>SUCCEED</b>: approved</description></item>
        /// <item><description><b>FAILED</b>: review failed</description></item>
        /// <item><description><b>AUDITING</b>: under review</description></item>
        /// </list>
        /// <remarks>
        /// <para>The real-name verification status is a combination of the domain name naming review status and the real-name verification status. Real-name verification is considered successful only when both the domain name naming review and the real-name verification are approved.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>NONAUDIT</para>
        /// </summary>
        [NameInMap("RealNameStatus")]
        [Validation(Required=false)]
        public string RealNameStatus { get; set; }

        /// <summary>
        /// <para>The name of the contact.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test litm</para>
        /// </summary>
        [NameInMap("RegistrantName")]
        [Validation(Required=false)]
        public string RegistrantName { get; set; }

        /// <summary>
        /// <para>The domain name registrant organization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test litm</para>
        /// </summary>
        [NameInMap("RegistrantOrganization")]
        [Validation(Required=false)]
        public string RegistrantOrganization { get; set; }

        /// <summary>
        /// <para>The type of the domain name registrant. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: individual</description></item>
        /// <item><description><b>2</b>: organization</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RegistrantType")]
        [Validation(Required=false)]
        public string RegistrantType { get; set; }

        /// <summary>
        /// <para>The modification status of the domain name registrant. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PENDING</b>: The information of the domain name registrant is being modified.</description></item>
        /// <item><description><b>NORMAL</b>: normal</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NORMAL</para>
        /// </summary>
        [NameInMap("RegistrantUpdatingStatus")]
        [Validation(Required=false)]
        public string RegistrantUpdatingStatus { get; set; }

        /// <summary>
        /// <para>The registrar.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun</para>
        /// </summary>
        [NameInMap("Registrar")]
        [Validation(Required=false)]
        public string Registrar { get; set; }

        /// <summary>
        /// <para>The registration time of the domain name. The time format varies based on the site and the Lang parameter. For the China site, the format is yyyy-MM-dd HH:mm:ss in the default time zone of the service runtime. For the international site, if Lang is set to zh, the format is yyyy-MM-dd HH:mm:ss (UTC). If Lang is set to en or other values, the format is MMM dd,yyyy HH:mm:ss (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2017-12-07 17:02:13</para>
        /// </summary>
        [NameInMap("RegistrationDate")]
        [Validation(Required=false)]
        public string RegistrationDate { get; set; }

        /// <summary>
        /// <para>The timestamp of the registration time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1625111915000</para>
        /// </summary>
        [NameInMap("RegistrationDateLong")]
        [Validation(Required=false)]
        public long? RegistrationDateLong { get; set; }

        /// <summary>
        /// <para>The remark of the domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test remark</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>23C9B3C4-9E2C-4405-A88D-BD33E459D140</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The resource group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmw6bpc6n7zai</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        [NameInMap("Tag")]
        [Validation(Required=false)]
        public QueryDomainByInstanceIdResponseBodyTag Tag { get; set; }
        public class QueryDomainByInstanceIdResponseBodyTag : TeaModel {
            [NameInMap("Tag")]
            [Validation(Required=false)]
            public List<QueryDomainByInstanceIdResponseBodyTagTag> Tag { get; set; }
            public class QueryDomainByInstanceIdResponseBodyTagTag : TeaModel {
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

        }

        /// <summary>
        /// <para>The transfer-out status of the domain name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>NORMAL</b>: normal</description></item>
        /// <item><description><b>PENDING</b>: being transferred out of Alibaba Cloud</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NORMAL</para>
        /// </summary>
        [NameInMap("TransferOutStatus")]
        [Validation(Required=false)]
        public string TransferOutStatus { get; set; }

        /// <summary>
        /// <para>The status of the lock to transfer a domain name to another Alibaba Cloud account. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>NONE_SETTING</b>: Settings not configured</description></item>
        /// <item><description><b>OPEN</b>: enabled</description></item>
        /// <item><description><b>CLOSE</b>: shutdown</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CLOSE</para>
        /// </summary>
        [NameInMap("TransferProhibitionLock")]
        [Validation(Required=false)]
        public string TransferProhibitionLock { get; set; }

        /// <summary>
        /// <para>The update prohibition lock status of the domain name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>NONE_SETTING</b>: not set</description></item>
        /// <item><description><b>OPEN</b>: enabled</description></item>
        /// <item><description><b>CLOSE</b>: disabled</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CLOSE</para>
        /// </summary>
        [NameInMap("UpdateProhibitionLock")]
        [Validation(Required=false)]
        public string UpdateProhibitionLock { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud user (Alibaba Cloud account UID).</para>
        /// 
        /// <b>Example:</b>
        /// <para>121000000****</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>The Chinese name of the contact.</para>
        /// <remarks>
        /// <para>This parameter is applicable only to the China site.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>李四</para>
        /// </summary>
        [NameInMap("ZhRegistrantName")]
        [Validation(Required=false)]
        public string ZhRegistrantName { get; set; }

        /// <summary>
        /// <para>The Chinese name of the domain name registrant.</para>
        /// <remarks>
        /// <para>This parameter is applicable only to the China site.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>李四</para>
        /// </summary>
        [NameInMap("ZhRegistrantOrganization")]
        [Validation(Required=false)]
        public string ZhRegistrantOrganization { get; set; }

    }

}
