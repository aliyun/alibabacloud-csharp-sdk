// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeBinarySecurityPoliciesResponseBody : TeaModel {
        /// <summary>
        /// <para>The security policy information.</para>
        /// </summary>
        [NameInMap("BinarySecurityPolicies")]
        [Validation(Required=false)]
        public List<DescribeBinarySecurityPoliciesResponseBodyBinarySecurityPolicies> BinarySecurityPolicies { get; set; }
        public class DescribeBinarySecurityPoliciesResponseBodyBinarySecurityPolicies : TeaModel {
            /// <summary>
            /// <para>The cluster information.</para>
            /// </summary>
            [NameInMap("Clusters")]
            [Validation(Required=false)]
            public List<DescribeBinarySecurityPoliciesResponseBodyBinarySecurityPoliciesClusters> Clusters { get; set; }
            public class DescribeBinarySecurityPoliciesResponseBodyBinarySecurityPoliciesClusters : TeaModel {
                /// <summary>
                /// <para>The cluster ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c316702acdf5f45e1a9dc7fc52f21****</para>
                /// </summary>
                [NameInMap("ClusterId")]
                [Validation(Required=false)]
                public string ClusterId { get; set; }

                /// <summary>
                /// <para>The namespaces.</para>
                /// </summary>
                [NameInMap("Namespaces")]
                [Validation(Required=false)]
                public List<string> Namespaces { get; set; }

            }

            /// <summary>
            /// <para>The policy name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>logtail</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The policy content in JSON format. Valid keys:</para>
            /// <list type="bullet">
            /// <item><description><b>policyMode</b>: the policy type. Default value: requireAttestor.</description></item>
            /// <item><description><b>requiredAttestors</b>: the required attestors.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;PolicyMode&quot;:&quot;requireAttestor&quot;,&quot;RequiredAttestors&quot;:[&quot;test-xcs-04-11-hhht&quot;]}</para>
            /// </summary>
            [NameInMap("Policy")]
            [Validation(Required=false)]
            public Dictionary<string, object> Policy { get; set; }

            /// <summary>
            /// <para>The remark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The policy status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>enabled</b>: Enabled.</description></item>
            /// <item><description><b>disabled</b>: Disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>enabled</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public DescribeBinarySecurityPoliciesResponseBodyPageInfo PageInfo { get; set; }
        public class DescribeBinarySecurityPoliciesResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The total number of entries returned in a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The page number of the current page returned in a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The maximum number of entries per page returned in a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries returned in a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>218</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1EE7B150-D67E-53FD-A52D-3E8E669A****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
