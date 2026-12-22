// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeDomainBasicConfigsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of domain configuration details.</para>
        /// </summary>
        [NameInMap("DomainConfigs")]
        [Validation(Required=false)]
        public List<DescribeDomainBasicConfigsResponseBodyDomainConfigs> DomainConfigs { get; set; }
        public class DescribeDomainBasicConfigsResponseBodyDomainConfigs : TeaModel {
            /// <summary>
            /// <para>The access mode of the domain name. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>waf-cloud-dns</b>: CNAME access.</description></item>
            /// <item><description><b>waf-cloud-native</b>: transparent access.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>waf-cloud-dns</para>
            /// </summary>
            [NameInMap("AccessType")]
            [Validation(Required=false)]
            public string AccessType { get; set; }

            /// <summary>
            /// <para>The status of the custom mitigation policy feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled.</description></item>
            /// <item><description><b>1</b>: enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AclStatus")]
            [Validation(Required=false)]
            public int? AclStatus { get; set; }

            /// <summary>
            /// <para>The mode of the HTTP flood protection feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: <b>Protection</b> mode.</description></item>
            /// <item><description><b>1</b>: <b>Protection-Emergency</b> mode.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("CcMode")]
            [Validation(Required=false)]
            public int? CcMode { get; set; }

            /// <summary>
            /// <para>The status of the HTTP flood protection feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled.</description></item>
            /// <item><description><b>1</b>: enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CcStatus")]
            [Validation(Required=false)]
            public int? CcStatus { get; set; }

            /// <summary>
            /// <para>The domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://www.aliyundoc.com">www.aliyundoc.com</a></para>
            /// </summary>
            [NameInMap("Domain")]
            [Validation(Required=false)]
            public string Domain { get; set; }

            /// <summary>
            /// <para>The source of the domain configuration. The value is fixed as <b>WAF</b>, which indicates that the domain is added through the Web Application Firewall (WAF) service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WAF</para>
            /// </summary>
            [NameInMap("Owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The status of the domain configuration. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: invalid (deleted).</description></item>
            /// <item><description><b>1</b>: valid (created).</description></item>
            /// <item><description><b>10</b>: creating.</description></item>
            /// <item><description><b>11</b>: creation failed.</description></item>
            /// <item><description><b>20</b>: deleting.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            /// <summary>
            /// <para>The version number of the current configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public long? Version { get; set; }

            /// <summary>
            /// <para>The mode of the rule protection engine feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: <b>Block</b> mode.</description></item>
            /// <item><description><b>1</b>: <b>Alert</b> mode.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("WafMode")]
            [Validation(Required=false)]
            public int? WafMode { get; set; }

            /// <summary>
            /// <para>The status of the rule protection engine feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled.</description></item>
            /// <item><description><b>1</b>: enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("WafStatus")]
            [Validation(Required=false)]
            public int? WafStatus { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D7861F61-5B61-46CE-A47C-6B19160D5EB0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of queried domain configurations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
