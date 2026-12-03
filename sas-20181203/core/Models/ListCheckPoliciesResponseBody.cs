// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListCheckPoliciesResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination information of the query result.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListCheckPoliciesResponseBodyPageInfo PageInfo { get; set; }
        public class ListCheckPoliciesResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries returned on the current page in a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public string Count { get; set; }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CurrentPage")]
            [Validation(Required=false)]
            public int? CurrentPage { get; set; }

            /// <summary>
            /// <para>The maximum number of entries returned per page in a paging query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of policies returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>69</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The list of policies.</para>
        /// </summary>
        [NameInMap("Policies")]
        [Validation(Required=false)]
        public List<ListCheckPoliciesResponseBodyPolicies> Policies { get; set; }
        public class ListCheckPoliciesResponseBodyPolicies : TeaModel {
            /// <summary>
            /// <para>The source type of the check item in Threat Detection Service. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CUSTOM</b>: User-defined.</description></item>
            /// <item><description><b>SYSTEM</b>: Predefined by Threat Detection Service.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CUSTOM</para>
            /// </summary>
            [NameInMap("CheckType")]
            [Validation(Required=false)]
            public string CheckType { get; set; }

            /// <summary>
            /// <para>The ID of the associated parent policy. The dependency hierarchy from lowest to highest is section, requirement, and standard.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100000000002</para>
            /// </summary>
            [NameInMap("DependentPolicyId")]
            [Validation(Required=false)]
            public long? DependentPolicyId { get; set; }

            /// <summary>
            /// <para>The ID of the policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100000000001</para>
            /// </summary>
            [NameInMap("PolicyId")]
            [Validation(Required=false)]
            public long? PolicyId { get; set; }

            /// <summary>
            /// <para>The name of the custom policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testPolicyName</para>
            /// </summary>
            [NameInMap("PolicyShowName")]
            [Validation(Required=false)]
            public string PolicyShowName { get; set; }

            /// <summary>
            /// <para>The policy type of the custom check item rule. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>STANDARD</b>: Standard.</description></item>
            /// <item><description><b>REQUIREMENT</b>: Requirement.</description></item>
            /// <item><description><b>SECTION</b>: Section.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>STANDARD</para>
            /// </summary>
            [NameInMap("PolicyType")]
            [Validation(Required=false)]
            public string PolicyType { get; set; }

            /// <summary>
            /// <para>The name of the associated policy category. This parameter is required when PolicyType is set to STANDARD. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>AISPM</b>: AI configuration management (AI-SPM).</description></item>
            /// <item><description><b>KISPM</b>: Kubernetes configuration management (KSPM).</description></item>
            /// <item><description><b>IDENTITY_PERMISSION</b>: Identity and permission management (CIEM).</description></item>
            /// <item><description><b>RISK</b>: Security risk.</description></item>
            /// <item><description><b>COMPLIANCE</b>: Compliance risk.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AISPM</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ADE57832-9666-511C-9A80-B87DE2E8****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
