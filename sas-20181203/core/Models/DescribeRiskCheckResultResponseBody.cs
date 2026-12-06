// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeRiskCheckResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of data entries displayed on the current page during a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The page number of the current page during a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The list of check items.</para>
        /// </summary>
        [NameInMap("List")]
        [Validation(Required=false)]
        public List<DescribeRiskCheckResultResponseBodyList> List { get; set; }
        public class DescribeRiskCheckResultResponseBodyList : TeaModel {
            /// <summary>
            /// <para>The number of affected assets.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AffectedCount")]
            [Validation(Required=false)]
            public int? AffectedCount { get; set; }

            /// <summary>
            /// <para>The timestamp of the latest check, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1639429164000</para>
            /// </summary>
            [NameInMap("CheckTime")]
            [Validation(Required=false)]
            public long? CheckTime { get; set; }

            /// <summary>
            /// <para>The ID of the check item. For more information about the risk check items corresponding to the IDs, see the risk check item table after the response parameters in this topic.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ItemId")]
            [Validation(Required=false)]
            public long? ItemId { get; set; }

            /// <summary>
            /// <para>The estimated remaining execution time, in seconds. The value is 0 if the task is not in the running or waiting state.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("RemainingTime")]
            [Validation(Required=false)]
            public int? RemainingTime { get; set; }

            /// <summary>
            /// <para>Specifies whether the check item supports the fix feature. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>enabled</b>: Supported</description></item>
            /// <item><description><b>disabled</b>: Not supported</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>disabled</para>
            /// </summary>
            [NameInMap("RepairStatus")]
            [Validation(Required=false)]
            public string RepairStatus { get; set; }

            /// <summary>
            /// <para>The affected asset type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ECS</para>
            /// </summary>
            [NameInMap("RiskAssertType")]
            [Validation(Required=false)]
            public string RiskAssertType { get; set; }

            /// <summary>
            /// <para>The details of the check item.</para>
            /// </summary>
            [NameInMap("RiskItemResources")]
            [Validation(Required=false)]
            public List<DescribeRiskCheckResultResponseBodyListRiskItemResources> RiskItemResources { get; set; }
            public class DescribeRiskCheckResultResponseBodyListRiskItemResources : TeaModel {
                /// <summary>
                /// <para>The details of the check result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{   &quot;type&quot;: &quot;link&quot;,   &quot;value&quot;: &quot;Multi-factor authentication is not enabled. Risks exist.\n&quot;,   &quot;url&quot;: &quot;https://***.aliyun.com/#/secure\n&quot; }</para>
                /// </summary>
                [NameInMap("ContentResource")]
                [Validation(Required=false)]
                public Dictionary<string, object> ContentResource { get; set; }

                /// <summary>
                /// <para>The title of the detail. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>bestPractice</b>: Check description</description></item>
                /// <item><description><b>influence</b>: Threat impact</description></item>
                /// <item><description><b>suggestion</b>: Solution</description></item>
                /// <item><description><b>helpResource</b>: Help resource</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>bestPractice</para>
                /// </summary>
                [NameInMap("ResourceName")]
                [Validation(Required=false)]
                public string ResourceName { get; set; }

            }

            /// <summary>
            /// <para>The risk level of the check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>high</b>: High</description></item>
            /// <item><description><b>medium</b>: Medium</description></item>
            /// <item><description><b>low</b>: Low</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>high</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

            /// <summary>
            /// <para>The sort order of the check result. This parameter only determines the display order of the check items.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Sort")]
            [Validation(Required=false)]
            public int? Sort { get; set; }

            /// <summary>
            /// <para>The enabling status of the check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>enabled</b>: The edition of the service that you use supports the check item.</description></item>
            /// <item><description><b>disable</b>: The edition of the service that you use does not support the check item.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>enabled</para>
            /// </summary>
            [NameInMap("StartStatus")]
            [Validation(Required=false)]
            public string StartStatus { get; set; }

            /// <summary>
            /// <para>The check status of the check item. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>pass</b>: Passed  </description></item>
            /// <item><description><b>failed</b>: Failed </description></item>
            /// <item><description><b>running</b>: Running  </description></item>
            /// <item><description><b>waiting</b>: Waiting </description></item>
            /// <item><description><b>ignored</b>: Ignored  </description></item>
            /// <item><description><b>falsePositive</b>: Marked as false positive</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>pass</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The ID of the check task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>15384933</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public long? TaskId { get; set; }

            /// <summary>
            /// <para>The name of the check item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RDS - Whitelist Configuration</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

            /// <summary>
            /// <para>The type of the check item. Valid values:
            /// &lt;props=&quot;china&quot;&gt;</para>
            /// <list type="bullet">
            /// <item><description>Identity authentication and permissions</description></item>
            /// <item><description>Network access control</description></item>
            /// <item><description>Log audit</description></item>
            /// <item><description>Data security</description></item>
            /// <item><description>Monitoring and alerting</description></item>
            /// <item><description>Basic security protection</description></item>
            /// </list>
            /// <para>&lt;props=&quot;intl&quot;&gt;</para>
            /// <list type="bullet">
            /// <item><description>Identity and permissions</description></item>
            /// <item><description>Network access control</description></item>
            /// <item><description>Log audit</description></item>
            /// <item><description>Data security</description></item>
            /// <item><description>Monitoring and alerting</description></item>
            /// <item><description>Basic security protection</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Log audit</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The total number of returned pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageCount")]
        [Validation(Required=false)]
        public int? PageCount { get; set; }

        /// <summary>
        /// <para>The number of check results displayed per page during a paged query. Default value: <b>20</b>, which indicates that 20 check results are displayed per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AD271C07-4ACE-413D-AA9B-F14FD3B7717F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of returned check results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
