// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class AggregateAuditLogsRequest : TeaModel {
        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ra-supabase-7kox9010itfcn1</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only validation and scan volume estimation without actual execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The end time of the query in ISO 8601 format.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-07-21T00:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The filter conditions. A single condition supports all operators. AND, OR, and NOT support one level of scalar subconditions. Split complex expressions into multiple structured QueryAuditLogs or AggregateAuditLogs requests.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;,&quot;Filters&quot;:[{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;}],&quot;Values&quot;:[&quot;example_user&quot;]}</para>
        /// </summary>
        [NameInMap("Filter")]
        [Validation(Required=false)]
        public AggregateAuditLogsRequestFilter Filter { get; set; }
        public class AggregateAuditLogsRequestFilter : TeaModel {
            /// <summary>
            /// <para>The name of the filter field. This field is not used for logical operators.</para>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
            /// </summary>
            [NameInMap("Field")]
            [Validation(Required=false)]
            public string Field { get; set; }

            /// <summary>
            /// <para>The list of sub-filter conditions used for AND, OR, and NOT operators. Subconditions support scalar operators and do not nest Values or Filters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;}]</para>
            /// </summary>
            [NameInMap("Filters")]
            [Validation(Required=false)]
            public List<AggregateAuditLogsRequestFilterFilters> Filters { get; set; }
            public class AggregateAuditLogsRequestFilterFilters : TeaModel {
                /// <summary>
                /// <para>The field name allowed by the current schema. This field is not used for logical Filter operators.</para>
                /// 
                /// <b>Example:</b>
                /// <para>account</para>
                /// </summary>
                [NameInMap("Field")]
                [Validation(Required=false)]
                public string Field { get; set; }

                /// <summary>
                /// <para>The filter operator. Use the SupportedOperators of the field in the current schema. Logical conditions support only one level of scalar subconditions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>EQ</para>
                /// </summary>
                [NameInMap("Operator")]
                [Validation(Required=false)]
                public string Operator { get; set; }

                /// <summary>
                /// <para>The value used for single-value filtering, encoded as a string based on the field type. This is not used for IN, NOT_IN, or BETWEEN.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_user</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The operator. Valid values: EQ, NE, GT, GTE, LT, LTE, IN, NOT_IN, LIKE, PREFIX, IS_NULL, IS_NOT_NULL, BETWEEN, AND, OR, and NOT.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EQ</para>
            /// </summary>
            [NameInMap("Operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

            /// <summary>
            /// <para>The filter value used for single-value operators.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_user</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

            /// <summary>
            /// <para>The list of filter values used for IN, NOT_IN, and BETWEEN operators.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example_user&quot;]</para>
            /// </summary>
            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<string> Values { get; set; }

        }

        /// <summary>
        /// <para>The list of dimensions for aggregation grouping.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;account&quot;]</para>
        /// </summary>
        [NameInMap("GroupBy")]
        [Validation(Required=false)]
        public List<string> GroupBy { get; set; }

        /// <summary>
        /// <para>The maximum number of aggregation results to return.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Limit")]
        [Validation(Required=false)]
        public int? Limit { get; set; }

        /// <summary>
        /// <para>The list of measure definitions for aggregation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Function&quot;:&quot;COUNT&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Alias&quot;:&quot;execution_count&quot;,&quot;Percentile&quot;:95,&quot;Filter&quot;:{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;,&quot;Filters&quot;:[{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;}],&quot;Values&quot;:[&quot;example_user&quot;]}}]</para>
        /// </summary>
        [NameInMap("Measures")]
        [Validation(Required=false)]
        public List<AggregateAuditLogsRequestMeasures> Measures { get; set; }
        public class AggregateAuditLogsRequestMeasures : TeaModel {
            /// <summary>
            /// <para>The alias for the result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>execution_count</para>
            /// </summary>
            [NameInMap("Alias")]
            [Validation(Required=false)]
            public string Alias { get; set; }

            /// <summary>
            /// <para>The field to aggregate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
            /// </summary>
            [NameInMap("Field")]
            [Validation(Required=false)]
            public string Field { get; set; }

            /// <summary>
            /// <para>The filter condition for the current measure. In the first phase, only COUNT is supported, which is used to calculate the total number of executions and the number of errors simultaneously within the same group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;,&quot;Filters&quot;:[{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;}],&quot;Values&quot;:[&quot;example_user&quot;]}</para>
            /// </summary>
            [NameInMap("Filter")]
            [Validation(Required=false)]
            public AggregateAuditLogsRequestMeasuresFilter Filter { get; set; }
            public class AggregateAuditLogsRequestMeasuresFilter : TeaModel {
                /// <summary>
                /// <para>The name of the filter field. This field is not used for logical operators.</para>
                /// 
                /// <b>Example:</b>
                /// <para>account</para>
                /// </summary>
                [NameInMap("Field")]
                [Validation(Required=false)]
                public string Field { get; set; }

                /// <summary>
                /// <para>The list of sub-filter conditions used for AND, OR, and NOT operators. Subconditions support scalar operators and do not nest Values or Filters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;Operator&quot;:&quot;EQ&quot;,&quot;Field&quot;:&quot;account&quot;,&quot;Value&quot;:&quot;example_user&quot;}]</para>
                /// </summary>
                [NameInMap("Filters")]
                [Validation(Required=false)]
                public List<AggregateAuditLogsRequestMeasuresFilterFilters> Filters { get; set; }
                public class AggregateAuditLogsRequestMeasuresFilterFilters : TeaModel {
                    /// <summary>
                    /// <para>The field name allowed by the current schema. This field is not used for logical Filter operators.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>account</para>
                    /// </summary>
                    [NameInMap("Field")]
                    [Validation(Required=false)]
                    public string Field { get; set; }

                    /// <summary>
                    /// <para>The filter operator. Use the SupportedOperators of the field in the current schema. Logical conditions support only one level of scalar subconditions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>EQ</para>
                    /// </summary>
                    [NameInMap("Operator")]
                    [Validation(Required=false)]
                    public string Operator { get; set; }

                    /// <summary>
                    /// <para>The value used for single-value filtering, encoded as a string based on the field type. This is not used for IN, NOT_IN, or BETWEEN.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example_user</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>The operator. Valid values: EQ, NE, GT, GTE, LT, LTE, IN, NOT_IN, LIKE, PREFIX, IS_NULL, IS_NOT_NULL, BETWEEN, AND, OR, and NOT.</para>
                /// 
                /// <b>Example:</b>
                /// <para>EQ</para>
                /// </summary>
                [NameInMap("Operator")]
                [Validation(Required=false)]
                public string Operator { get; set; }

                /// <summary>
                /// <para>The filter value used for single-value operators.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example_user</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

                /// <summary>
                /// <para>The list of filter values used for IN, NOT_IN, and BETWEEN operators.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;example_user&quot;]</para>
                /// </summary>
                [NameInMap("Values")]
                [Validation(Required=false)]
                public List<string> Values { get; set; }

            }

            /// <summary>
            /// <para>The aggregation functions, such as count, sum, avg, max, min, and percentile.</para>
            /// 
            /// <b>Example:</b>
            /// <para>COUNT</para>
            /// </summary>
            [NameInMap("Function")]
            [Validation(Required=false)]
            public string Function { get; set; }

            /// <summary>
            /// <para>The percentile value used for the percentile function. The value must be greater than 0 and less than 100. For example, 95 indicates P95.</para>
            /// 
            /// <b>Example:</b>
            /// <para>95</para>
            /// </summary>
            [NameInMap("Percentile")]
            [Validation(Required=false)]
            public double? Percentile { get; set; }

        }

        /// <summary>
        /// <para>The cursor for the next page. This token is bound to the fixed snapshot selected in the initial request, along with its filter, group by, measure, and order by conditions. These conditions must remain unchanged during pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-token-from-previous-response</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The client-facing node of the MySQL cluster, such as rn-xxx. Filters events within filtered query time window based on the host and port of the current node, without tracing historical node ownership. If omitted, filtered query remains at the instance level.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rn-example</para>
        /// </summary>
        [NameInMap("NodeId")]
        [Validation(Required=false)]
        public string NodeId { get; set; }

        /// <summary>
        /// <para>The list of sorting rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Field&quot;:&quot;account&quot;,&quot;Direction&quot;:&quot;DESC&quot;}]</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public List<AggregateAuditLogsRequestOrderBy> OrderBy { get; set; }
        public class AggregateAuditLogsRequestOrderBy : TeaModel {
            /// <summary>
            /// <para>The sort direction. Valid values: asc and desc.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DESC</para>
            /// </summary>
            [NameInMap("Direction")]
            [Validation(Required=false)]
            public string Direction { get; set; }

            /// <summary>
            /// <para>The field to sort by.</para>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
            /// </summary>
            [NameInMap("Field")]
            [Validation(Required=false)]
            public string Field { get; set; }

        }

        /// <summary>
        /// <para>The ID of the region where the instance resides. The request uses the ApsaraDB RDS endpoint of this region.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>Specifies whether to read only committed and stable data. Set this parameter to true for tasks that require complete pagination, such as directory building.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RequireCommitted")]
        [Validation(Required=false)]
        public bool? RequireCommitted { get; set; }

        /// <summary>
        /// <para>The start time of the query in ISO 8601 format.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-07-20T00:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The configuration for time bucket aggregation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Field&quot;:&quot;account&quot;,&quot;Interval&quot;:&quot;1h&quot;,&quot;Alias&quot;:&quot;execution_count&quot;}</para>
        /// </summary>
        [NameInMap("TimeBucket")]
        [Validation(Required=false)]
        public AggregateAuditLogsRequestTimeBucket TimeBucket { get; set; }
        public class AggregateAuditLogsRequestTimeBucket : TeaModel {
            /// <summary>
            /// <para>The alias for the time bucket result. Default value: time_bucket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>execution_count</para>
            /// </summary>
            [NameInMap("Alias")]
            [Validation(Required=false)]
            public string Alias { get; set; }

            /// <summary>
            /// <para>The time bucket field. Default value: event_time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
            /// </summary>
            [NameInMap("Field")]
            [Validation(Required=false)]
            public string Field { get; set; }

            /// <summary>
            /// <para>The time bucket interval. Valid values: 1m, 5m, 15m, 1h, 6h, and 1d.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1h</para>
            /// </summary>
            [NameInMap("Interval")]
            [Validation(Required=false)]
            public string Interval { get; set; }

        }

    }

}
