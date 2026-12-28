// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudfw20171207.Models
{
    public class ListTlsInspectRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>850A84D6-0DE4-4797-A1E8-******EEB1</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of TLS inspection rules.</para>
        /// </summary>
        [NameInMap("TlsInspectRules")]
        [Validation(Required=false)]
        public List<ListTlsInspectRulesResponseBodyTlsInspectRules> TlsInspectRules { get; set; }
        public class ListTlsInspectRulesResponseBodyTlsInspectRules : TeaModel {
            /// <summary>
            /// <para>The AliUid of the Cloud Firewall account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1575311******</para>
            /// </summary>
            [NameInMap("AliUid")]
            [Validation(Required=false)]
            public long? AliUid { get; set; }

            /// <summary>
            /// <para>The list of firewall instances associated with the policy.</para>
            /// </summary>
            [NameInMap("AssociationFirewalls")]
            [Validation(Required=false)]
            public List<ListTlsInspectRulesResponseBodyTlsInspectRulesAssociationFirewalls> AssociationFirewalls { get; set; }
            public class ListTlsInspectRulesResponseBodyTlsInspectRulesAssociationFirewalls : TeaModel {
                /// <summary>
                /// <para>The ID of the asset. The asset ID is empty for the Internet Border firewall.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Empty</para>
                /// </summary>
                [NameInMap("AssetId")]
                [Validation(Required=false)]
                public string AssetId { get; set; }

                /// <summary>
                /// <para>The type of the Cloud Firewall. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>internet</b>: the Internet Border firewall.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>internet</para>
                /// </summary>
                [NameInMap("FirewallType")]
                [Validation(Required=false)]
                public string FirewallType { get; set; }

            }

            /// <summary>
            /// <para>The ID of the CA certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4734D988-2312-117D-8856-5*****CAB9</para>
            /// </summary>
            [NameInMap("CaCertId")]
            [Validation(Required=false)]
            public string CaCertId { get; set; }

            /// <summary>
            /// <para>The server certificate verification mode of the policy. Valid values: enable (enables verification) and disable (disables verification).</para>
            /// 
            /// <b>Example:</b>
            /// <para>enable</para>
            /// </summary>
            [NameInMap("CertVerifyMode")]
            [Validation(Required=false)]
            public string CertVerifyMode { get; set; }

            /// <summary>
            /// <para>The matching mode for the custom domain name list. Valid values: exclusion (excludes the domain names in the list and performs TLS offloading only for the remaining domain names) and inclusion (performs TLS offloading only for the domain names in the list). An empty list does not exclude any custom domain names in exclusion mode, and does not offload any domain names in inclusion mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>exclusion</para>
            /// </summary>
            [NameInMap("DomainMatchMode")]
            [Validation(Required=false)]
            public string DomainMatchMode { get; set; }

            /// <summary>
            /// <para>The list of custom domain names configured for the policy. The domain names are included or excluded based on DomainMatchMode. A maximum of 1,000 domain names can be configured. An empty list indicates that no custom domain names are configured.</para>
            /// </summary>
            [NameInMap("Domains")]
            [Validation(Required=false)]
            public List<string> Domains { get; set; }

            /// <summary>
            /// <para>The handling method of the policy for TLS connections that use Encrypted Client Hello (ECH). Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>block</b>: Blocks the connection.</description></item>
            /// <item><description><b>bypass</b>: Allows the connection and skips TLS inspection.
            /// When InspectMode is set to offload, only block is supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>block</para>
            /// </summary>
            [NameInMap("EchAction")]
            [Validation(Required=false)]
            public string EchAction { get; set; }

            /// <summary>
            /// <para>Specifies whether to add built-in domain names to the TLS offloading exclusion list. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Excludes built-in domain names.</description></item>
            /// <item><description><b>false</b>: Does not automatically exclude built-in domain names.
            /// This parameter takes effect only when DomainMatchMode is set to exclusion.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("ExcludeBuiltInDomains")]
            [Validation(Required=false)]
            public bool? ExcludeBuiltInDomains { get; set; }

            /// <summary>
            /// <para>The bypass validity period after a TLS handshake failure, in seconds. Valid values: 0 to 3153600000. When HandshakeFailPolicy is set to businessFirst, this value must be greater than 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3600</para>
            /// </summary>
            [NameInMap("HandshakeFailBypassTtl")]
            [Validation(Required=false)]
            public long? HandshakeFailBypassTtl { get; set; }

            /// <summary>
            /// <para>The handling method for TLS handshake failures of the policy. Valid values: securityFirst (prioritizes security and disconnects the session) and businessFirst (prioritizes business and skips TLS offloading for subsequent requests within the bypass validity period).</para>
            /// 
            /// <b>Example:</b>
            /// <para>businessFirst</para>
            /// </summary>
            [NameInMap("HandshakeFailPolicy")]
            [Validation(Required=false)]
            public string HandshakeFailPolicy { get; set; }

            /// <summary>
            /// <para>The TLS inspection mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>offload</b>: TLS offload decryption inspection.</description></item>
            /// <item><description><b>certOnly</b>: Certificate inspection only. Service traffic is not decrypted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>offload</para>
            /// </summary>
            [NameInMap("InspectMode")]
            [Validation(Required=false)]
            public string InspectMode { get; set; }

            /// <summary>
            /// <para>The timestamp when the policy was modified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>17550***59</para>
            /// </summary>
            [NameInMap("ModifyTime")]
            [Validation(Required=false)]
            public long? ModifyTime { get; set; }

            /// <summary>
            /// <para>The firewall product to which the TLS inspection policy belongs. Valid values: cfw (Cloud Firewall) and afw (Agent Firewall).</para>
            /// 
            /// <b>Example:</b>
            /// <para>cfw</para>
            /// </summary>
            [NameInMap("Product")]
            [Validation(Required=false)]
            public string Product { get; set; }

            /// <summary>
            /// <para>The verification mode for the consistency between the SNI and the server certificate of the policy. Valid values: disable (disables verification), enable (returns the SAN information in the certificate to the client when inconsistent), and strict (disconnects the session when inconsistent). The strict mode requires CertVerifyMode to be set to enable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>strict</para>
            /// </summary>
            [NameInMap("SniVerifyMode")]
            [Validation(Required=false)]
            public string SniVerifyMode { get; set; }

            /// <summary>
            /// <para>The list of source IP addresses for all TLS inspection scopes under the current policy.</para>
            /// </summary>
            [NameInMap("Source")]
            [Validation(Required=false)]
            public List<string> Source { get; set; }

            /// <summary>
            /// <para>The number of TLS inspection policy specifications consumed by the current policy. This value is the sum of the specifications consumed by each scope in the policy. The number of specifications consumed by a single scope = Number of source addresses (IP addresses) × Number of destination addresses (CIDR blocks) × Number of source port ranges × Number of destination port ranges.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SpreadCnt")]
            [Validation(Required=false)]
            public long? SpreadCnt { get; set; }

            /// <summary>
            /// <para>The description of the TLS inspection policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Description1</para>
            /// </summary>
            [NameInMap("TlsInspectRuleDescription")]
            [Validation(Required=false)]
            public string TlsInspectRuleDescription { get; set; }

            /// <summary>
            /// <para>The ID of the TLS inspection policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tir-ed0db721f9******b262</para>
            /// </summary>
            [NameInMap("TlsInspectRuleId")]
            [Validation(Required=false)]
            public string TlsInspectRuleId { get; set; }

            /// <summary>
            /// <para>The Policy Name of the TLS inspection policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Name1</para>
            /// </summary>
            [NameInMap("TlsInspectRuleName")]
            [Validation(Required=false)]
            public string TlsInspectRuleName { get; set; }

            /// <summary>
            /// <para>The status of the policy. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>enabled</b>: Enabled.</description></item>
            /// <item><description><b>disabled</b>: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>enabled</para>
            /// </summary>
            [NameInMap("TlsInspectRuleStatus")]
            [Validation(Required=false)]
            public string TlsInspectRuleStatus { get; set; }

        }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
