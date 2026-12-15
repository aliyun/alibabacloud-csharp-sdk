// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeAuditLogSchemaResponseBody : TeaModel {
        /// <summary>
        /// <para>The summary of the service field policy and the current data lake capability version. Re-obtain this value after it changes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("CapabilityVersion")]
        [Validation(Required=false)]
        public string CapabilityVersion { get; set; }

        /// <summary>
        /// <para>The list of audit fields.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Name&quot;:&quot;account&quot;,&quot;Type&quot;:&quot;string&quot;}]</para>
        /// </summary>
        [NameInMap("Columns")]
        [Validation(Required=false)]
        public List<DescribeAuditLogSchemaResponseBodyColumns> Columns { get; set; }
        public class DescribeAuditLogSchemaResponseBodyColumns : TeaModel {
            /// <summary>
            /// <para>The historical aggregation capability marker. For grouping, refer to Groupable. For aggregate functions, refer to the SupportedAggregateFunctions of the column.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Aggregatable")]
            [Validation(Required=false)]
            public bool? Aggregatable { get; set; }

            /// <summary>
            /// <para>The description of the field meaning.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Indicates whether the column can be used as a filter field. This is also subject to the limits of SupportedOperators.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Filterable")]
            [Validation(Required=false)]
            public bool? Filterable { get; set; }

            /// <summary>
            /// <para>Indicates whether the column can be used as a grouping dimension. You cannot infer this from Aggregatable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Groupable")]
            [Validation(Required=false)]
            public bool? Groupable { get; set; }

            /// <summary>
            /// <para>The maximum number of UTF-8 bytes for a single text keyword.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("MaxKeywordBytes")]
            [Validation(Required=false)]
            public int? MaxKeywordBytes { get; set; }

            /// <summary>
            /// <para>The field name. Use the original name returned by the current schema when querying.</para>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>Indicates whether the column allows null values. Missing values cannot be forcibly converted to zero or empty strings.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Nullable")]
            [Validation(Required=false)]
            public bool? Nullable { get; set; }

            /// <summary>
            /// <para>Indicates whether detail selection and export are allowed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Selectable")]
            [Validation(Required=false)]
            public bool? Selectable { get; set; }

            /// <summary>
            /// <para>Indicates whether the field contains sensitive content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Sensitive")]
            [Validation(Required=false)]
            public bool? Sensitive { get; set; }

            /// <summary>
            /// <para>Indicates whether the column can be used as an OrderBy field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Sortable")]
            [Validation(Required=false)]
            public bool? Sortable { get; set; }

            /// <summary>
            /// <para>The aggregate functions allowed for the field. You cannot infer this from the global function list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example&quot;]</para>
            /// </summary>
            [NameInMap("SupportedAggregateFunctions")]
            [Validation(Required=false)]
            public List<string> SupportedAggregateFunctions { get; set; }

            /// <summary>
            /// <para>The filter operators supported by the field. You cannot use arbitrary operators just because the field is readable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;EQ&quot;]</para>
            /// </summary>
            [NameInMap("SupportedOperators")]
            [Validation(Required=false)]
            public List<string> SupportedOperators { get; set; }

            /// <summary>
            /// <para>The text match semantics.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("TextMatchMode")]
            [Validation(Required=false)]
            public string TextMatchMode { get; set; }

            /// <summary>
            /// <para>The logical type of the field. Process numeric, Boolean, time, and null values based on the type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>string</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The logical table name for SQL analysis details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("LogicalTable")]
        [Validation(Required=false)]
        public string LogicalTable { get; set; }

        /// <summary>
        /// <para>The maximum number of aggregate measures.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxAggregateMeasures")]
        [Validation(Required=false)]
        public int? MaxAggregateMeasures { get; set; }

        /// <summary>
        /// <para>The maximum number of aggregate result rows.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxAggregateRows")]
        [Validation(Required=false)]
        public int? MaxAggregateRows { get; set; }

        /// <summary>
        /// <para>The maximum depth of the filter tree.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxFilterDepth")]
        [Validation(Required=false)]
        public int? MaxFilterDepth { get; set; }

        /// <summary>
        /// <para>The maximum number of nodes in the filter tree.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxFilterNodes")]
        [Validation(Required=false)]
        public int? MaxFilterNodes { get; set; }

        /// <summary>
        /// <para>The maximum total number of filter values in the IN list for the entire request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxInValues")]
        [Validation(Required=false)]
        public int? MaxInValues { get; set; }

        /// <summary>
        /// <para>The maximum page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxPageSize")]
        [Validation(Required=false)]
        public int? MaxPageSize { get; set; }

        /// <summary>
        /// <para>The maximum query time span in days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxQueryRangeDays")]
        [Validation(Required=false)]
        public int? MaxQueryRangeDays { get; set; }

        /// <summary>
        /// <para>The maximum query time span in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxQueryRangeSeconds")]
        [Validation(Required=false)]
        public long? MaxQueryRangeSeconds { get; set; }

        /// <summary>
        /// <para>The node attribution time and historical unknown semantics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("NodeQuerySemantics")]
        [Validation(Required=false)]
        public string NodeQuerySemantics { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-0000-0000-000000000000</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The schema version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>schema-version-from-response</para>
        /// </summary>
        [NameInMap("SchemaVersion")]
        [Validation(Required=false)]
        public string SchemaVersion { get; set; }

        /// <summary>
        /// <para>The list of supported aggregate functions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;example&quot;]</para>
        /// </summary>
        [NameInMap("SupportedAggregateFunctions")]
        [Validation(Required=false)]
        public List<string> SupportedAggregateFunctions { get; set; }

        /// <summary>
        /// <para>The aggregate functions that allow an attached filter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;example&quot;]</para>
        /// </summary>
        [NameInMap("SupportedFilteredAggregateFunctions")]
        [Validation(Required=false)]
        public List<string> SupportedFilteredAggregateFunctions { get; set; }

        /// <summary>
        /// <para>The list of supported time bucket granularities.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;example&quot;]</para>
        /// </summary>
        [NameInMap("SupportedTimeBuckets")]
        [Validation(Required=false)]
        public List<string> SupportedTimeBuckets { get; set; }

        /// <summary>
        /// <para>Indicates whether dry-run query estimation is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SupportsDryRun")]
        [Validation(Required=false)]
        public bool? SupportsDryRun { get; set; }

        /// <summary>
        /// <para>Indicates whether the source fields required for MySQL cluster NodeId queries are available. This applies only to QueryAuditLogs and AggregateAuditLogs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SupportsNodeId")]
        [Validation(Required=false)]
        public bool? SupportsNodeId { get; set; }

    }

}
