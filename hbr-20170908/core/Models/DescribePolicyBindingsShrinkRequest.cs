// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class DescribePolicyBindingsShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of data source IDs.</para>
        /// </summary>
        [NameInMap("DataSourceIds")]
        [Validation(Required=false)]
        public string DataSourceIdsShrink { get; set; }

        /// <summary>
        /// <para>The query filters.</para>
        /// </summary>
        [NameInMap("Filters")]
        [Validation(Required=false)]
        public List<DescribePolicyBindingsShrinkRequestFilters> Filters { get; set; }
        public class DescribePolicyBindingsShrinkRequestFilters : TeaModel {
            /// <summary>
            /// <para>The key in the query filter. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>PolicyId</b>: The backup policy ID.</description></item>
            /// <item><description><b>DataSourceId</b>: The ECS instance ID.</description></item>
            /// <item><description><b>DataSourceType</b>: The data source type.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>DataSourceType</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The matching method. Default value: IN. This parameter specifies the matching operator for the key and value in the filter. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>EQUAL</b>: Equal to.</description></item>
            /// <item><description><b>NOT_EQUAL</b>: Not equal to.</description></item>
            /// <item><description><b>GREATER_THAN</b>: Greater than.</description></item>
            /// <item><description><b>GREATER_THAN_OR_EQUAL</b>: Greater than or equal to.</description></item>
            /// <item><description><b>LESS_THAN</b>: Less than.</description></item>
            /// <item><description><b>LESS_THAN_OR_EQUAL</b>: Less than or equal to.</description></item>
            /// <item><description><b>BETWEEN</b>: Within a range. The value is a JSON array in the <c>[lower_bound,upper_bound]</c> format.</description></item>
            /// <item><description><b>IN</b>: In a set. The value is an array.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>IN</para>
            /// </summary>
            [NameInMap("Operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

            /// <summary>
            /// <para>The values to be matched in the query filter.</para>
            /// </summary>
            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<string> Values { get; set; }

        }

        /// <summary>
        /// <para>The number of results returned per query. Valid values: 10 to 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page of policy and data source bindings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The policy ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>po-000************hky</para>
        /// </summary>
        [NameInMap("PolicyId")]
        [Validation(Required=false)]
        public string PolicyId { get; set; }

        /// <summary>
        /// <para>The data source type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>UDM_ECS</b>: ECS instance backup.</description></item>
        /// <item><description><b>OSS</b>: OSS backup.</description></item>
        /// <item><description><b>NAS</b>: Alibaba Cloud NAS backup.</description></item>
        /// <item><description><b>COMMON_NAS</b>: On-premises NAS backup.</description></item>
        /// <item><description><b>ECS_FILE</b>: ECS File Backup Standard Edition.</description></item>
        /// <item><description><b>File</b>: On-premises file backup.</description></item>
        /// <item><description><b>COMMON_FILE_SYSTEM</b>: CPFS backup.</description></item>
        /// <item><description><b>OTS</b>: Tablestore backup.</description></item>
        /// <item><description><b>CPFS</b>: Agentless CPFS backup.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>UDM_ECS</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

    }

}
