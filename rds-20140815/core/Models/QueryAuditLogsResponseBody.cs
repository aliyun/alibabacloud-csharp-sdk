// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class QueryAuditLogsResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned column definitions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Name&quot;:&quot;account&quot;,&quot;Type&quot;:&quot;string&quot;}]</para>
        /// </summary>
        [NameInMap("Columns")]
        [Validation(Required=false)]
        public List<QueryAuditLogsResponseBodyColumns> Columns { get; set; }
        public class QueryAuditLogsResponseBodyColumns : TeaModel {
            /// <summary>
            /// <para>The legacy aggregation capability flag. Grouping is determined by Groupable, and aggregate functions are determined by SupportedAggregateFunctions for this column.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Aggregatable")]
            [Validation(Required=false)]
            public bool? Aggregatable { get; set; }

            /// <summary>
            /// <para>The description of the field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Indicates whether the column can be used as a filter field. This is also constrained by SupportedOperators.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Filterable")]
            [Validation(Required=false)]
            public bool? Filterable { get; set; }

            /// <summary>
            /// <para>The field name. The original name defined in the current schema is used for queries.</para>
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
            /// <para>Indicates whether the column can be used as an OrderBy field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Sortable")]
            [Validation(Required=false)]
            public bool? Sortable { get; set; }

            /// <summary>
            /// <para>The filter operators supported by this field. Not all operators can be used simply because the field is readable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;EQ&quot;]</para>
            /// </summary>
            [NameInMap("SupportedOperators")]
            [Validation(Required=false)]
            public List<string> SupportedOperators { get; set; }

            /// <summary>
            /// <para>The logical type of the field. Numerical, Boolean, time, and null values are processed based on this type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>string</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The data integrity information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Status&quot;:&quot;READY&quot;,&quot;CompleteThrough&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;LatestEventTime&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;IngestionLagSeconds&quot;:1}</para>
        /// </summary>
        [NameInMap("DataCompleteness")]
        [Validation(Required=false)]
        public QueryAuditLogsResponseBodyDataCompleteness DataCompleteness { get; set; }
        public class QueryAuditLogsResponseBodyDataCompleteness : TeaModel {
            /// <summary>
            /// <para>The committed data watermark in ISO 8601 format. If this time is earlier than the request end time, the entire window cannot be considered complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("CompleteThrough")]
            [Validation(Required=false)]
            public string CompleteThrough { get; set; }

            /// <summary>
            /// <para>The estimated data ingestion lag in seconds. A missing value indicates that the lag is unknown and is not defaulted to 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("IngestionLagSeconds")]
            [Validation(Required=false)]
            public long? IngestionLagSeconds { get; set; }

            /// <summary>
            /// <para>The time of the latest event in the currently visible data, in ISO 8601 format. This value may be null.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("LatestEventTime")]
            [Validation(Required=false)]
            public string LatestEventTime { get; set; }

            /// <summary>
            /// <para>The current data completeness status. Combine this with CompleteThrough to determine window coverage. The status alone does not guarantee end-to-end zero data loss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether the result is from a dry run.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The estimated number of bytes to scan. This is returned only during a dry run.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("EstimatedScannedBytes")]
        [Validation(Required=false)]
        public long? EstimatedScannedBytes { get; set; }

        /// <summary>
        /// <para>The maximum number of records returned for this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next page. An empty value indicates that no more data is available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-token-from-previous-response</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The query ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("QueryId")]
        [Validation(Required=false)]
        public string QueryId { get; set; }

        /// <summary>
        /// <para>The list of SQL analysis detail records. Each record uses a dynamic key-value structure, and field types are defined by the corresponding columns in Columns.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{}]</para>
        /// </summary>
        [NameInMap("Records")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Records { get; set; }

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
        /// <para>The snapshot ID used for the detail pagination chain in this request. Subsequent pages use the same snapshot ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("SnapshotId")]
        [Validation(Required=false)]
        public string SnapshotId { get; set; }

        /// <summary>
        /// <para>The query statistics information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ScannedBytes&quot;:1,&quot;ScannedRows&quot;:1,&quot;ReturnedRows&quot;:1,&quot;ElapsedMillis&quot;:1}</para>
        /// </summary>
        [NameInMap("Statistics")]
        [Validation(Required=false)]
        public QueryAuditLogsResponseBodyStatistics Statistics { get; set; }
        public class QueryAuditLogsResponseBodyStatistics : TeaModel {
            /// <summary>
            /// <para>The query duration reported by the service for this request, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ElapsedMillis")]
            [Validation(Required=false)]
            public long? ElapsedMillis { get; set; }

            /// <summary>
            /// <para>The number of rows returned in this response. This is not the total number of rows for the entire query or instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ReturnedRows")]
            [Validation(Required=false)]
            public long? ReturnedRows { get; set; }

            /// <summary>
            /// <para>The number of bytes scanned in this query. This value does not equal the number of bytes returned or downloaded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ScannedBytes")]
            [Validation(Required=false)]
            public long? ScannedBytes { get; set; }

            /// <summary>
            /// <para>The number of rows scanned in this query. This value does not equal the number of rows returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ScannedRows")]
            [Validation(Required=false)]
            public long? ScannedRows { get; set; }

        }

        /// <summary>
        /// <para>Indicates whether the results are truncated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Truncated")]
        [Validation(Required=false)]
        public bool? Truncated { get; set; }

        /// <summary>
        /// <para>The list of warnings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;example&quot;]</para>
        /// </summary>
        [NameInMap("Warnings")]
        [Validation(Required=false)]
        public List<string> Warnings { get; set; }

    }

}
