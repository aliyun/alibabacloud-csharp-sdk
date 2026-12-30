// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class ListEgressProxyRuleGroupsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of egress proxy rule groups.</para>
        /// </summary>
        [NameInMap("EgressProxyRuleGroups")]
        [Validation(Required=false)]
        public List<ListEgressProxyRuleGroupsResponseBodyEgressProxyRuleGroups> EgressProxyRuleGroups { get; set; }
        public class ListEgressProxyRuleGroupsResponseBodyEgressProxyRuleGroups : TeaModel {
            /// <summary>
            /// <para>The time when the egress proxy rule group was created. The time is displayed in UTC in the yyyy-MM-ddTHH:mm:ssZ format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-08-06T03:18:12Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the egress proxy rule group. The description must be 2 to 256 characters in length, and can contain Chinese characters, letters, digits, hyphens (-), forward slashes (/), periods (.), and underscores (_).</para>
            /// 
            /// <b>Example:</b>
            /// <para>testEpg</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the egress IP pool associated with the egress proxy rule group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eppool-2ze06f6a9a2067ae****</para>
            /// </summary>
            [NameInMap("EgressProxyIpPoolId")]
            [Validation(Required=false)]
            public string EgressProxyIpPoolId { get; set; }

            /// <summary>
            /// <para>The ID of the egress proxy rule group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eprg-uf60966a9633667c****</para>
            /// </summary>
            [NameInMap("EgressProxyRuleGroupId")]
            [Validation(Required=false)]
            public string EgressProxyRuleGroupId { get; set; }

            /// <summary>
            /// <para>The name of the egress proxy rule group. The name must be 2 to 128 characters in length, and must start with a letter or a Chinese character. It can contain digits, periods (.), underscores (_), and hyphens (-).</para>
            /// 
            /// <b>Example:</b>
            /// <para>testEpg</para>
            /// </summary>
            [NameInMap("EgressProxyRuleGroupName")]
            [Validation(Required=false)]
            public string EgressProxyRuleGroupName { get; set; }

            /// <summary>
            /// <para>The forwarding policy. This field is not returned when the forwarding mode is Direct and no upstream proxy is associated.</para>
            /// </summary>
            [NameInMap("ForwardPolicy")]
            [Validation(Required=false)]
            public ListEgressProxyRuleGroupsResponseBodyEgressProxyRuleGroupsForwardPolicy ForwardPolicy { get; set; }
            public class ListEgressProxyRuleGroupsResponseBodyEgressProxyRuleGroupsForwardPolicy : TeaModel {
                /// <summary>
                /// <para>The forwarding mode. Valid values: Direct (direct forwarding) and UpstreamProxy (forwarding through an upstream proxy).</para>
                /// 
                /// <b>Example:</b>
                /// <para>Direct</para>
                /// </summary>
                [NameInMap("Mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>The list of associated upstream proxies.</para>
                /// </summary>
                [NameInMap("UpstreamProxies")]
                [Validation(Required=false)]
                public List<ListEgressProxyRuleGroupsResponseBodyEgressProxyRuleGroupsForwardPolicyUpstreamProxies> UpstreamProxies { get; set; }
                public class ListEgressProxyRuleGroupsResponseBodyEgressProxyRuleGroupsForwardPolicyUpstreamProxies : TeaModel {
                    /// <summary>
                    /// <para>The ID of the upstream proxy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>epus-bp1ab2cd3ef4gh****</para>
                    /// </summary>
                    [NameInMap("EgressProxyUpstreamId")]
                    [Validation(Required=false)]
                    public string EgressProxyUpstreamId { get; set; }

                }

            }

            /// <summary>
            /// <para>The ID of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-acfmwj4y6s7***</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The status of the egress proxy rule group. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Provisioning</b>: being created</para>
            /// </description></item>
            /// <item><description><para><b>Available</b>: available</para>
            /// </description></item>
            /// <item><description><para><b>Configuring</b>: being modified</para>
            /// </description></item>
            /// <item><description><para><b>Attaching</b>: being associated</para>
            /// </description></item>
            /// <item><description><para><b>Detaching</b>: being disassociated</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Available</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The list of tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<ListEgressProxyRuleGroupsResponseBodyEgressProxyRuleGroupsTags> Tags { get; set; }
            public class ListEgressProxyRuleGroupsResponseBodyEgressProxyRuleGroupsTags : TeaModel {
                /// <summary>
                /// <para>The tag key. The key can be up to 128 characters in length. It cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>testKey</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value. The value can be up to 256 characters in length and cannot contain <c>http://</c> or <c>https://</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>testValue</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

        }

        /// <summary>
        /// <para>The maximum number of entries returned for this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If NextToken is empty, no next query is required.</description></item>
        /// <item><description>If NextToken has a value, the value is the token used to start the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A05AB5-5BED-56ED-8EE9-304FBC2F8537</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of egress proxy rule groups that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
