// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListFileDetectCustomRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The data details.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListFileDetectCustomRuleResponseBodyData> Data { get; set; }
        public class ListFileDetectCustomRuleResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The selected asset scope. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>all_bucket</b>: all buckets</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>all_bucket</para>
            /// </summary>
            [NameInMap("AssetSelectionFlag")]
            [Validation(Required=false)]
            public string AssetSelectionFlag { get; set; }

            /// <summary>
            /// <para>The list of buckets to which the rule applies.</para>
            /// </summary>
            [NameInMap("BucketList")]
            [Validation(Required=false)]
            public List<string> BucketList { get; set; }

            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Custom defense configuration</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The name of the threat tag.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WebShell</para>
            /// </summary>
            [NameInMap("EventName")]
            [Validation(Required=false)]
            public string EventName { get; set; }

            /// <summary>
            /// <para>The time when the rule was last modified. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1731290400000</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public long? GmtModified { get; set; }

            /// <summary>
            /// <para>The rule IDs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8199</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The remark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Core business directory detection rule</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            /// <summary>
            /// <para>The risk level. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>high</b>: high risk</para>
            /// </description></item>
            /// <item><description><para><b>medium</b>: medium risk</para>
            /// </description></item>
            /// <item><description><para><b>low</b>: low risk</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>medium</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

            /// <summary>
            /// <para>The rule content.</para>
            /// </summary>
            [NameInMap("RuleContent")]
            [Validation(Required=false)]
            public List<ListFileDetectCustomRuleResponseBodyDataRuleContent> RuleContent { get; set; }
            public class ListFileDetectCustomRuleResponseBodyDataRuleContent : TeaModel {
                /// <summary>
                /// <para>The type of the matching item. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>MD5</b>: file MD5 hash</para>
                /// </description></item>
                /// <item><description><para><b>SHA256</b>: file SHA-256 hash</para>
                /// </description></item>
                /// <item><description><para><b>PATH</b>: file path</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PATH</para>
                /// </summary>
                [NameInMap("ItemType")]
                [Validation(Required=false)]
                public string ItemType { get; set; }

                /// <summary>
                /// <para>The value of the matching item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>wei</para>
                /// </summary>
                [NameInMap("ItemValue")]
                [Validation(Required=false)]
                public string ItemValue { get; set; }

                /// <summary>
                /// <para>The matching operator. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>str_equal</b>: string equal</para>
                /// </description></item>
                /// <item><description><para><b>str_not_equal</b>: string not equal</para>
                /// </description></item>
                /// <item><description><para><b>contains</b>: contains</para>
                /// </description></item>
                /// <item><description><para><b>not_contains</b>: not contains</para>
                /// </description></item>
                /// <item><description><para><b>regex</b>: regular expression match</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>str_equal</para>
                /// </summary>
                [NameInMap("Operator")]
                [Validation(Required=false)]
                public string Operator { get; set; }

            }

            /// <summary>
            /// <para>The product type for which the rule takes effect. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>OSS</b>: Object Storage Service (OSS)</description></item>
            /// <item><description><b>NAS</b>: File Storage NAS
            /// This parameter may be empty for historical rules.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>OSS</para>
            /// </summary>
            [NameInMap("Source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The rule status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>0</b>: disabled</para>
            /// </description></item>
            /// <item><description><para><b>1</b>: enabled</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

        }

        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public ListFileDetectCustomRuleResponseBodyPageInfo PageInfo { get; set; }
        public class ListFileDetectCustomRuleResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The number of entries returned on the current page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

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
            /// <para>The maximum number of entries returned per page during paging in a paged query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>52870893-48A7-5A9E-9E05-6253E5B6****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
