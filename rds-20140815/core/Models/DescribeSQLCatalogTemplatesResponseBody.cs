// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeSQLCatalogTemplatesResponseBody : TeaModel {
        /// <summary>
        /// <para>The data watermark and completeness status for this read operation. This only describes the visible commit range and does not prove zero data loss at the source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Status&quot;:&quot;READY&quot;,&quot;CompleteThrough&quot;:&quot;2026-12-01T00:00:00Z&quot;}</para>
        /// </summary>
        [NameInMap("DataCompleteness")]
        [Validation(Required=false)]
        public DescribeSQLCatalogTemplatesResponseBodyDataCompleteness DataCompleteness { get; set; }
        public class DescribeSQLCatalogTemplatesResponseBodyDataCompleteness : TeaModel {
            /// <summary>
            /// <para>The submitted data watermark in ISO 8601 format. The entire window cannot be considered complete if this time is earlier than the request end time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("CompleteThrough")]
            [Validation(Required=false)]
            public string CompleteThrough { get; set; }

            /// <summary>
            /// <para>The current data completeness status. Use this in conjunction with CompleteThrough to determine window coverage. The status itself does not prove end-to-end zero data loss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The catalog release version for this read operation, used to interpret the version and pagination consistency of template facts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Generation")]
        [Validation(Required=false)]
        public long? Generation { get; set; }

        /// <summary>
        /// <para>The source commit watermark for template facts in ISO 8601 format. This is not a proof of end-to-end zero data loss from the source to the data lake.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("LatestSourceCompleteThrough")]
        [Validation(Required=false)]
        public string LatestSourceCompleteThrough { get; set; }

        /// <summary>
        /// <para>The source snapshot identifier corresponding to the currently published template facts. This cannot be parsed by the client.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example</para>
        /// </summary>
        [NameInMap("LatestSourceSnapshotId")]
        [Validation(Required=false)]
        public string LatestSourceSnapshotId { get; set; }

        /// <summary>
        /// <para>The opaque cursor for the next page. When fetching the next page, keep all other parameters identical and only replace this value. An empty value indicates that the read view is fully consumed. If the cursor expires, restart the query from the first page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-token-from-previous-response</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The SQL template normalization rule version. Template identifiers or text may change after an upgrade.</para>
        /// 
        /// <b>Example:</b>
        /// <para>normalizer-version-from-response</para>
        /// </summary>
        [NameInMap("NormalizerVersion")]
        [Validation(Required=false)]
        public string NormalizerVersion { get; set; }

        /// <summary>
        /// <para>The request ID used for troubleshooting. This is not an asynchronous task ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-0000-0000-000000000000</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The statistics mode. ROLLING_7_DAYS represents the catalog fact window, and QUERY_RANGE represents the user-specified time window. Metrics from different modes must not be mixed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ROLLING_7_DAYS</para>
        /// </summary>
        [NameInMap("StatisticsWindow")]
        [Validation(Required=false)]
        public string StatisticsWindow { get; set; }

        /// <summary>
        /// <para>The SQL template profile list. The list does not return template text or anomaly evidence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;TemplateId&quot;:&quot;t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa&quot;,&quot;TemplateSQLSHA256&quot;:&quot;example&quot;,&quot;TemplateSQLFullBytes&quot;:1,&quot;TemplateSQLStoredBytes&quot;:1,&quot;TemplateSQLTruncated&quot;:false,&quot;SQLType&quot;:&quot;SELECT&quot;,&quot;DatabaseName&quot;:&quot;example_db&quot;,&quot;TableNames&quot;:[&quot;example_table&quot;],&quot;ParameterVersion&quot;:&quot;example&quot;,&quot;ParameterHash&quot;:&quot;example&quot;,&quot;ExecutionCountTotal&quot;:1,&quot;ExecutionCount30Days&quot;:1,&quot;UsageWindowStart&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;UsageWindowEnd&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;ErrorCount30Days&quot;:1,&quot;ErrorRate30Days&quot;:&quot;example&quot;,&quot;AverageLatencyMicroseconds30Days&quot;:1,&quot;MaximumLatencyMicroseconds30Days&quot;:1,&quot;P95LatencyMicroseconds30Days&quot;:1,&quot;RowsExamined30Days&quot;:1,&quot;AffectedRows30Days&quot;:1,&quot;FirstSeenAt&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;LastSeenAt&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;AnomalyFlags&quot;:[&quot;example&quot;],&quot;SourceSnapshotId&quot;:&quot;example&quot;,&quot;SourceCompleteThrough&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;UpdatedGeneration&quot;:1,&quot;ExecutionCount7Days&quot;:1,&quot;ErrorCount7Days&quot;:1,&quot;ErrorRate7Days&quot;:&quot;0.0100000000&quot;,&quot;LatencySampleCount7Days&quot;:1,&quot;AverageLatencyMicroseconds7Days&quot;:1,&quot;MaximumLatencyMicroseconds7Days&quot;:1,&quot;P95LatencyMicroseconds7Days&quot;:1,&quot;P99LatencyMicroseconds7Days&quot;:1,&quot;RowsExamined7Days&quot;:1,&quot;AffectedRows7Days&quot;:1,&quot;FactsAsOf&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;CoverageStart&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;CoverageMode&quot;:&quot;coverage-mode-from-response&quot;,&quot;CurrentTop&quot;:true,&quot;ProfileStatus&quot;:&quot;READY&quot;,&quot;ProfileTaskId&quot;:&quot;00000000-0000-0000-0000-000000000001&quot;,&quot;Profile&quot;:{},&quot;ManualProfile&quot;:{},&quot;Tags&quot;:[&quot;example&quot;],&quot;ThrottleRuleReferences&quot;:[{}],&quot;AlertRuleReferences&quot;:[{}],&quot;ProfileVersion&quot;:1,&quot;SQLDigest&quot;:&quot;aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa&quot;,&quot;TemplateSQL&quot;:&quot;SELECT id FROM example_table WHERE id = ?&quot;,&quot;CatalogAvailable&quot;:false,&quot;WindowMetrics&quot;:{&quot;ExecutionCount&quot;:1,&quot;ErrorCount&quot;:1,&quot;AverageLatencyMicroseconds&quot;:1,&quot;MaximumLatencyMicroseconds&quot;:1,&quot;RowsExamined&quot;:1},&quot;TableList&quot;:&quot;example_table&quot;}]</para>
        /// </summary>
        [NameInMap("Templates")]
        [Validation(Required=false)]
        public List<DescribeSQLCatalogTemplatesResponseBodyTemplates> Templates { get; set; }
        public class DescribeSQLCatalogTemplatesResponseBodyTemplates : TeaModel {
            /// <summary>
            /// <para>The reserved 30-day total affected rows field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AffectedRows30Days")]
            [Validation(Required=false)]
            public long? AffectedRows30Days { get; set; }

            /// <summary>
            /// <para>The total number of affected rows in the current 7-day window.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AffectedRows7Days")]
            [Validation(Required=false)]
            public long? AffectedRows7Days { get; set; }

            /// <summary>
            /// <para>The references to associated alert rules. The absence of this field or an empty list only indicates that no associated items are returned in this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{}]</para>
            /// </summary>
            [NameInMap("AlertRuleReferences")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> AlertRuleReferences { get; set; }

            /// <summary>
            /// <para>The reserved list of template anomaly flags. The absence of this list does not prove that there are no anomalies.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example&quot;]</para>
            /// </summary>
            [NameInMap("AnomalyFlags")]
            [Validation(Required=false)]
            public List<string> AnomalyFlags { get; set; }

            /// <summary>
            /// <para>The reserved 30-day average execute duration field in microseconds. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AverageLatencyMicroseconds30Days")]
            [Validation(Required=false)]
            public long? AverageLatencyMicroseconds30Days { get; set; }

            /// <summary>
            /// <para>The average execute duration in the current 7-day window in microseconds. This can be empty when there are no duration samples.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AverageLatencyMicroseconds7Days")]
            [Validation(Required=false)]
            public long? AverageLatencyMicroseconds7Days { get; set; }

            /// <summary>
            /// <para>Indicates whether catalog metadata is available for the window statistics item. A value of false does not negate the window execution metrics for this item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("CatalogAvailable")]
            [Validation(Required=false)]
            public bool? CatalogAvailable { get; set; }

            /// <summary>
            /// <para>The fact coverage mode identifier used to interpret the current data coverage. This does not equate to end-to-end integrity certification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>coverage-mode-from-response</para>
            /// </summary>
            [NameInMap("CoverageMode")]
            [Validation(Required=false)]
            public string CoverageMode { get; set; }

            /// <summary>
            /// <para>The earliest time actually covered by the current facts. Uncovered time prior to this must not be padded with zeros.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("CoverageStart")]
            [Validation(Required=false)]
            public string CoverageStart { get; set; }

            /// <summary>
            /// <para>Indicates whether the template belongs to the top set maintained by the current service. This is not a ranking of all templates across the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CurrentTop")]
            [Validation(Required=false)]
            public bool? CurrentTop { get; set; }

            /// <summary>
            /// <para>The primary database name. The request uses equality filtering. If the returned value is empty, the client must not substitute it with another database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_db</para>
            /// </summary>
            [NameInMap("DatabaseName")]
            [Validation(Required=false)]
            public string DatabaseName { get; set; }

            /// <summary>
            /// <para>The reserved 30-day error count field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ErrorCount30Days")]
            [Validation(Required=false)]
            public long? ErrorCount30Days { get; set; }

            /// <summary>
            /// <para>The number of failed SQL executions within the current 7-day fact window.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ErrorCount7Days")]
            [Validation(Required=false)]
            public long? ErrorCount7Days { get; set; }

            /// <summary>
            /// <para>The reserved 30-day error rate field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("ErrorRate30Days")]
            [Validation(Required=false)]
            public string ErrorRate30Days { get; set; }

            /// <summary>
            /// <para>The decimal character string ratio of the error count to the execute count. This is not a percentage. Multiply by 100 to display as a percentage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.0100000000</para>
            /// </summary>
            [NameInMap("ErrorRate7Days")]
            [Validation(Required=false)]
            public string ErrorRate7Days { get; set; }

            /// <summary>
            /// <para>The reserved 30-day execute count field. The current standard catalog relies on the 7-day field and does not treat the absence of this field as 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ExecutionCount30Days")]
            [Validation(Required=false)]
            public long? ExecutionCount30Days { get; set; }

            /// <summary>
            /// <para>The number of SQL executions within the current 7-day fact window. For actual coverage, refer to UsageWindowStart, UsageWindowEnd, CoverageStart, and FactsAsOf.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ExecutionCount7Days")]
            [Validation(Required=false)]
            public long? ExecutionCount7Days { get; set; }

            /// <summary>
            /// <para>The reserved cumulative execute count field. The current standard catalog does not guarantee the return of cumulative values.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ExecutionCountTotal")]
            [Validation(Required=false)]
            public long? ExecutionCountTotal { get; set; }

            /// <summary>
            /// <para>The statistical cutoff time for the current template facts in ISO 8601 format. The absence of this field indicates that the statistical watermark is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("FactsAsOf")]
            [Validation(Required=false)]
            public string FactsAsOf { get; set; }

            /// <summary>
            /// <para>The time when the catalog first observed this template in ISO 8601 format. This is not guaranteed to be the historical first execution time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("FirstSeenAt")]
            [Validation(Required=false)]
            public string FirstSeenAt { get; set; }

            /// <summary>
            /// <para>The time when the catalog last observed this template in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("LastSeenAt")]
            [Validation(Required=false)]
            public string LastSeenAt { get; set; }

            /// <summary>
            /// <para>The number of samples used for duration statistics in the current 7-day window. This does not necessarily equal the total execute count.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("LatencySampleCount7Days")]
            [Validation(Required=false)]
            public long? LatencySampleCount7Days { get; set; }

            /// <summary>
            /// <para>The user-confirmed or revised profile object. Pass an empty object to clear the manual profile. Dynamic members may be JSON strings, and consumers must process them according to their value types.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("ManualProfile")]
            [Validation(Required=false)]
            public Dictionary<string, object> ManualProfile { get; set; }

            /// <summary>
            /// <para>The reserved 30-day maximum execute duration field in microseconds. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("MaximumLatencyMicroseconds30Days")]
            [Validation(Required=false)]
            public long? MaximumLatencyMicroseconds30Days { get; set; }

            /// <summary>
            /// <para>The maximum execute duration in the current 7-day window in microseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("MaximumLatencyMicroseconds7Days")]
            [Validation(Required=false)]
            public long? MaximumLatencyMicroseconds7Days { get; set; }

            /// <summary>
            /// <para>The reserved 30-day P95 latency field in microseconds. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("P95LatencyMicroseconds30Days")]
            [Validation(Required=false)]
            public long? P95LatencyMicroseconds30Days { get; set; }

            /// <summary>
            /// <para>The reserved 7-day P95 latency field in microseconds. This is empty when there is no valid percentile and is not replaced by the average or maximum value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("P95LatencyMicroseconds7Days")]
            [Validation(Required=false)]
            public long? P95LatencyMicroseconds7Days { get; set; }

            /// <summary>
            /// <para>The reserved 7-day P99 latency field in microseconds. This is empty when there is no valid percentile.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("P99LatencyMicroseconds7Days")]
            [Validation(Required=false)]
            public long? P99LatencyMicroseconds7Days { get; set; }

            /// <summary>
            /// <para>The reserved parameter profile digest field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("ParameterHash")]
            [Validation(Required=false)]
            public string ParameterHash { get; set; }

            /// <summary>
            /// <para>The reserved parameter profile version field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("ParameterVersion")]
            [Validation(Required=false)]
            public string ParameterVersion { get; set; }

            /// <summary>
            /// <para>The AI-generated profile object. This can be empty when no profile is available. Object members have a dynamic structure and must not be treated as verified business or execution plan facts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("Profile")]
            [Validation(Required=false)]
            public Dictionary<string, object> Profile { get; set; }

            /// <summary>
            /// <para>The profile status, such as NONE, PENDING, PROCESSING, READY, or FAILED. NONE indicates that no profile is available. READY does not mean that the SQL has been optimized.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("ProfileStatus")]
            [Validation(Required=false)]
            public string ProfileStatus { get; set; }

            /// <summary>
            /// <para>The identifier of the currently visible profile task. This may be empty and is not equivalent to the instance switch task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00000000-0000-0000-0000-000000000001</para>
            /// </summary>
            [NameInMap("ProfileTaskId")]
            [Validation(Required=false)]
            public string ProfileTaskId { get; set; }

            /// <summary>
            /// <para>The current version of the profile and user edits. When modifying, use the recently read version as ExpectedProfileVersion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ProfileVersion")]
            [Validation(Required=false)]
            public long? ProfileVersion { get; set; }

            /// <summary>
            /// <para>The reserved 30-day total rows examined field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RowsExamined30Days")]
            [Validation(Required=false)]
            public long? RowsExamined30Days { get; set; }

            /// <summary>
            /// <para>The total number of rows examined in the current 7-day window. This is not the average number of rows examined.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RowsExamined7Days")]
            [Validation(Required=false)]
            public long? RowsExamined7Days { get; set; }

            /// <summary>
            /// <para>The available native SQL digest. This may be empty and must not be reverse-engineered from the TemplateId.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
            /// </summary>
            [NameInMap("SQLDigest")]
            [Validation(Required=false)]
            public string SQLDigest { get; set; }

            /// <summary>
            /// <para>The SQL type, such as SELECT. In standard catalog mode, this is used for equality filtering. Window mode does not accept this filter condition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT</para>
            /// </summary>
            [NameInMap("SQLType")]
            [Validation(Required=false)]
            public string SQLType { get; set; }

            /// <summary>
            /// <para>The source watermark for the current template facts in ISO 8601 format. The absence of this field indicates that the watermark is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("SourceCompleteThrough")]
            [Validation(Required=false)]
            public string SourceCompleteThrough { get; set; }

            /// <summary>
            /// <para>The source snapshot identifier corresponding to the template facts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("SourceSnapshotId")]
            [Validation(Required=false)]
            public string SourceSnapshotId { get; set; }

            /// <summary>
            /// <para>The native table name text. This retains the original value from the data lake side, does not guarantee completeness, and is not split by commas.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_table</para>
            /// </summary>
            [NameInMap("TableList")]
            [Validation(Required=false)]
            public string TableList { get; set; }

            /// <summary>
            /// <para>The list of table names referenced by historical SQL statements. This does not prove that the tables currently exist, nor is it a complete list of tables for the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example_table&quot;]</para>
            /// </summary>
            [NameInMap("TableNames")]
            [Validation(Required=false)]
            public List<string> TableNames { get; set; }

            /// <summary>
            /// <para>The list of user tags. This must be provided during modifications, with a maximum of 20 tags. Each tag must be 1 to 64 UTF-8 bytes after trimming leading and trailing whitespace. Pass an empty array to clear all tags.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example&quot;]</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<string> Tags { get; set; }

            /// <summary>
            /// <para>The SQL template identifier, formatted as t2_ followed by 64 lowercase hexadecimal characters. It is obtained from the template list of the current instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

            /// <summary>
            /// <para>The parameterized SQL template text. This is returned only when IncludeSQL is explicitly enabled in an allowed request mode. It may contain business-sensitive information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT id FROM example_table WHERE id = ?</para>
            /// </summary>
            [NameInMap("TemplateSQL")]
            [Validation(Required=false)]
            public string TemplateSQL { get; set; }

            /// <summary>
            /// <para>The reserved full template text UTF-8 byte count field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TemplateSQLFullBytes")]
            [Validation(Required=false)]
            public long? TemplateSQLFullBytes { get; set; }

            /// <summary>
            /// <para>The reserved template text digest field. The current implementation may not return this field, and the client must not fabricate it.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("TemplateSQLSHA256")]
            [Validation(Required=false)]
            public string TemplateSQLSHA256 { get; set; }

            /// <summary>
            /// <para>The reserved stored template text UTF-8 byte count field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TemplateSQLStoredBytes")]
            [Validation(Required=false)]
            public long? TemplateSQLStoredBytes { get; set; }

            /// <summary>
            /// <para>The reserved template text truncation flag. The absence of this field does not equate to false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("TemplateSQLTruncated")]
            [Validation(Required=false)]
            public bool? TemplateSQLTruncated { get; set; }

            /// <summary>
            /// <para>The references to associated SQL throttling rules. Dynamic objects are not authorizations or parameters for creating throttling rules.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{}]</para>
            /// </summary>
            [NameInMap("ThrottleRuleReferences")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> ThrottleRuleReferences { get; set; }

            /// <summary>
            /// <para>The reserved template update generation field. The current implementation may not return this field. The absence of this field does not imply that the template has not been updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("UpdatedGeneration")]
            [Validation(Required=false)]
            public long? UpdatedGeneration { get; set; }

            /// <summary>
            /// <para>The end time of the template statistics fact window in ISO 8601 format. This end time is exclusive.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("UsageWindowEnd")]
            [Validation(Required=false)]
            public string UsageWindowEnd { get; set; }

            /// <summary>
            /// <para>The start time of the template statistics fact window in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("UsageWindowStart")]
            [Validation(Required=false)]
            public string UsageWindowStart { get; set; }

            /// <summary>
            /// <para>The metrics for the user-specified query time window. These are interpreted separately from the 7-day catalog fact fields.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;ExecutionCount&quot;:1,&quot;ErrorCount&quot;:1,&quot;AverageLatencyMicroseconds&quot;:1,&quot;MaximumLatencyMicroseconds&quot;:1,&quot;RowsExamined&quot;:1}</para>
            /// </summary>
            [NameInMap("WindowMetrics")]
            [Validation(Required=false)]
            public DescribeSQLCatalogTemplatesResponseBodyTemplatesWindowMetrics WindowMetrics { get; set; }
            public class DescribeSQLCatalogTemplatesResponseBodyTemplatesWindowMetrics : TeaModel {
                /// <summary>
                /// <para>The average execute duration in the specified window in microseconds. This can be a decimal value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("AverageLatencyMicroseconds")]
                [Validation(Required=false)]
                public double? AverageLatencyMicroseconds { get; set; }

                /// <summary>
                /// <para>The number of failed executions within the specified window.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ErrorCount")]
                [Validation(Required=false)]
                public long? ErrorCount { get; set; }

                /// <summary>
                /// <para>The number of executions in the current time bucket or specified window.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ExecutionCount")]
                [Validation(Required=false)]
                public long? ExecutionCount { get; set; }

                /// <summary>
                /// <para>The maximum execute duration in the specified window in microseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("MaximumLatencyMicroseconds")]
                [Validation(Required=false)]
                public long? MaximumLatencyMicroseconds { get; set; }

                /// <summary>
                /// <para>The total number of rows examined in the specified window. This is not an average value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RowsExamined")]
                [Validation(Required=false)]
                public long? RowsExamined { get; set; }

            }

        }

        /// <summary>
        /// <para>The window trend granularity. Valid values: 1m, 5m, 15m, 1h, 6h, and 1d. If omitted, the service selects a granularity that meets the data point budget.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1h</para>
        /// </summary>
        [NameInMap("TimeBucketInterval")]
        [Validation(Required=false)]
        public string TimeBucketInterval { get; set; }

        /// <summary>
        /// <para>The time buckets for template trends. The standard mode uses existing daily facts, while the window mode uses the specified time window. Missing coverage cannot be filled with zeros.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;TemplateId&quot;:&quot;t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa&quot;,&quot;BucketStart&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;ExecutionCount&quot;:1}]</para>
        /// </summary>
        [NameInMap("TrendPoints")]
        [Validation(Required=false)]
        public List<DescribeSQLCatalogTemplatesResponseBodyTrendPoints> TrendPoints { get; set; }
        public class DescribeSQLCatalogTemplatesResponseBodyTrendPoints : TeaModel {
            /// <summary>
            /// <para>The start time of the current time bucket in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("BucketStart")]
            [Validation(Required=false)]
            public string BucketStart { get; set; }

            /// <summary>
            /// <para>The number of executions in the current time bucket or specified window.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ExecutionCount")]
            [Validation(Required=false)]
            public long? ExecutionCount { get; set; }

            /// <summary>
            /// <para>The SQL template identifier, formatted as t2_ followed by 64 lowercase hexadecimal characters. It is obtained from the template list of the current instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

        }

        /// <summary>
        /// <para>The top 5 members selected by total execution count across the full window, independent of ranking metrics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;TemplateId&quot;:&quot;t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa&quot;,&quot;TemplateSQLSHA256&quot;:&quot;example&quot;,&quot;TemplateSQLFullBytes&quot;:1,&quot;TemplateSQLStoredBytes&quot;:1,&quot;TemplateSQLTruncated&quot;:false,&quot;SQLType&quot;:&quot;SELECT&quot;,&quot;DatabaseName&quot;:&quot;example_db&quot;,&quot;TableNames&quot;:[&quot;example_table&quot;],&quot;ParameterVersion&quot;:&quot;example&quot;,&quot;ParameterHash&quot;:&quot;example&quot;,&quot;ExecutionCountTotal&quot;:1,&quot;ExecutionCount30Days&quot;:1,&quot;UsageWindowStart&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;UsageWindowEnd&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;ErrorCount30Days&quot;:1,&quot;ErrorRate30Days&quot;:&quot;example&quot;,&quot;AverageLatencyMicroseconds30Days&quot;:1,&quot;MaximumLatencyMicroseconds30Days&quot;:1,&quot;P95LatencyMicroseconds30Days&quot;:1,&quot;RowsExamined30Days&quot;:1,&quot;AffectedRows30Days&quot;:1,&quot;FirstSeenAt&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;LastSeenAt&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;AnomalyFlags&quot;:[&quot;example&quot;],&quot;SourceSnapshotId&quot;:&quot;example&quot;,&quot;SourceCompleteThrough&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;UpdatedGeneration&quot;:1,&quot;ExecutionCount7Days&quot;:1,&quot;ErrorCount7Days&quot;:1,&quot;ErrorRate7Days&quot;:&quot;0.0100000000&quot;,&quot;LatencySampleCount7Days&quot;:1,&quot;AverageLatencyMicroseconds7Days&quot;:1,&quot;MaximumLatencyMicroseconds7Days&quot;:1,&quot;P95LatencyMicroseconds7Days&quot;:1,&quot;P99LatencyMicroseconds7Days&quot;:1,&quot;RowsExamined7Days&quot;:1,&quot;AffectedRows7Days&quot;:1,&quot;FactsAsOf&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;CoverageStart&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;CoverageMode&quot;:&quot;coverage-mode-from-response&quot;,&quot;CurrentTop&quot;:true,&quot;ProfileStatus&quot;:&quot;READY&quot;,&quot;ProfileTaskId&quot;:&quot;00000000-0000-0000-0000-000000000001&quot;,&quot;Profile&quot;:{},&quot;ManualProfile&quot;:{},&quot;Tags&quot;:[&quot;example&quot;],&quot;ThrottleRuleReferences&quot;:[{}],&quot;AlertRuleReferences&quot;:[{}],&quot;ProfileVersion&quot;:1,&quot;SQLDigest&quot;:&quot;aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa&quot;,&quot;CatalogAvailable&quot;:false,&quot;TemplateSQL&quot;:&quot;SELECT id FROM example_table WHERE id = ?&quot;,&quot;WindowMetrics&quot;:{&quot;ExecutionCount&quot;:1,&quot;ErrorCount&quot;:1,&quot;AverageLatencyMicroseconds&quot;:1,&quot;MaximumLatencyMicroseconds&quot;:1,&quot;RowsExamined&quot;:1}}]</para>
        /// </summary>
        [NameInMap("TrendTemplates")]
        [Validation(Required=false)]
        public List<DescribeSQLCatalogTemplatesResponseBodyTrendTemplates> TrendTemplates { get; set; }
        public class DescribeSQLCatalogTemplatesResponseBodyTrendTemplates : TeaModel {
            /// <summary>
            /// <para>The reserved 30-day total affected rows field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AffectedRows30Days")]
            [Validation(Required=false)]
            public long? AffectedRows30Days { get; set; }

            /// <summary>
            /// <para>The total number of affected rows in the current 7-day window.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AffectedRows7Days")]
            [Validation(Required=false)]
            public long? AffectedRows7Days { get; set; }

            /// <summary>
            /// <para>The references to associated alert rules. The absence of this field or an empty list only indicates that no associated items are returned in this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{}]</para>
            /// </summary>
            [NameInMap("AlertRuleReferences")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> AlertRuleReferences { get; set; }

            /// <summary>
            /// <para>The reserved list of template anomaly flags. The absence of this list does not prove that there are no anomalies.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example&quot;]</para>
            /// </summary>
            [NameInMap("AnomalyFlags")]
            [Validation(Required=false)]
            public List<string> AnomalyFlags { get; set; }

            /// <summary>
            /// <para>The reserved field for the 30-day average execute duration in microseconds. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AverageLatencyMicroseconds30Days")]
            [Validation(Required=false)]
            public long? AverageLatencyMicroseconds30Days { get; set; }

            /// <summary>
            /// <para>The average execute duration in microseconds for the current 7-day window. This field can be empty if no latency samples are available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AverageLatencyMicroseconds7Days")]
            [Validation(Required=false)]
            public long? AverageLatencyMicroseconds7Days { get; set; }

            /// <summary>
            /// <para>Indicates whether catalog metadata is available for the window statistics item. A value of false does not negate the window execution metrics for this item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("CatalogAvailable")]
            [Validation(Required=false)]
            public bool? CatalogAvailable { get; set; }

            /// <summary>
            /// <para>The fact coverage mode identifier used to interpret the current data coverage. This does not equate to end-to-end integrity certification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>coverage-mode-from-response</para>
            /// </summary>
            [NameInMap("CoverageMode")]
            [Validation(Required=false)]
            public string CoverageMode { get; set; }

            /// <summary>
            /// <para>The earliest time actually covered by the current facts. Uncovered time prior to this must not be padded with zeros.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("CoverageStart")]
            [Validation(Required=false)]
            public string CoverageStart { get; set; }

            /// <summary>
            /// <para>Indicates whether the template belongs to the top set maintained by the current service. This is not a ranking of all templates across the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CurrentTop")]
            [Validation(Required=false)]
            public bool? CurrentTop { get; set; }

            /// <summary>
            /// <para>The primary database name. The request uses equality filtering. If the returned value is empty, the client must not substitute it with another database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_db</para>
            /// </summary>
            [NameInMap("DatabaseName")]
            [Validation(Required=false)]
            public string DatabaseName { get; set; }

            /// <summary>
            /// <para>The reserved 30-day error count field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ErrorCount30Days")]
            [Validation(Required=false)]
            public long? ErrorCount30Days { get; set; }

            /// <summary>
            /// <para>The number of failed SQL executions within the current 7-day fact window.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ErrorCount7Days")]
            [Validation(Required=false)]
            public long? ErrorCount7Days { get; set; }

            /// <summary>
            /// <para>The reserved 30-day error rate field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("ErrorRate30Days")]
            [Validation(Required=false)]
            public string ErrorRate30Days { get; set; }

            /// <summary>
            /// <para>The decimal character string ratio of the error count to the execute count, not a percentage. Multiply by 100 to display as a percentage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.0100000000</para>
            /// </summary>
            [NameInMap("ErrorRate7Days")]
            [Validation(Required=false)]
            public string ErrorRate7Days { get; set; }

            /// <summary>
            /// <para>The reserved field for the 30-day execute count. The current standard catalog relies on the 7-day field and does not treat missing values as 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ExecutionCount30Days")]
            [Validation(Required=false)]
            public long? ExecutionCount30Days { get; set; }

            /// <summary>
            /// <para>The number of SQL executions within the current 7-day fact window. For actual coverage, refer to UsageWindowStart, UsageWindowEnd, CoverageStart, and FactsAsOf.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ExecutionCount7Days")]
            [Validation(Required=false)]
            public long? ExecutionCount7Days { get; set; }

            /// <summary>
            /// <para>The reserved field for the cumulative execute count. The current standard catalog does not guarantee the return of cumulative values.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ExecutionCountTotal")]
            [Validation(Required=false)]
            public long? ExecutionCountTotal { get; set; }

            /// <summary>
            /// <para>The statistical cutoff time for the current template facts in ISO 8601 format. The absence of this field indicates that the statistical watermark is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("FactsAsOf")]
            [Validation(Required=false)]
            public string FactsAsOf { get; set; }

            /// <summary>
            /// <para>The time when the catalog first observed this template in ISO 8601 format. This is not guaranteed to be the historical first execution time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("FirstSeenAt")]
            [Validation(Required=false)]
            public string FirstSeenAt { get; set; }

            /// <summary>
            /// <para>The time when the catalog last observed this template in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("LastSeenAt")]
            [Validation(Required=false)]
            public string LastSeenAt { get; set; }

            /// <summary>
            /// <para>The number of samples used for latency statistics in the current 7-day window. This value does not necessarily equal the total execute count.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("LatencySampleCount7Days")]
            [Validation(Required=false)]
            public long? LatencySampleCount7Days { get; set; }

            /// <summary>
            /// <para>The user-confirmed or revised profile object. Pass an empty object to clear the manual profile. Dynamic members may be JSON strings, and consumers must process them according to their value types.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("ManualProfile")]
            [Validation(Required=false)]
            public Dictionary<string, object> ManualProfile { get; set; }

            /// <summary>
            /// <para>The reserved field for the 30-day maximum execute duration in microseconds. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("MaximumLatencyMicroseconds30Days")]
            [Validation(Required=false)]
            public long? MaximumLatencyMicroseconds30Days { get; set; }

            /// <summary>
            /// <para>The maximum execute duration in microseconds for the current 7-day window.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("MaximumLatencyMicroseconds7Days")]
            [Validation(Required=false)]
            public long? MaximumLatencyMicroseconds7Days { get; set; }

            /// <summary>
            /// <para>The reserved 30-day P95 latency field in microseconds. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("P95LatencyMicroseconds30Days")]
            [Validation(Required=false)]
            public long? P95LatencyMicroseconds30Days { get; set; }

            /// <summary>
            /// <para>The reserved 7-day P95 latency field in microseconds. This is empty when there is no valid percentile and is not replaced by the average or maximum value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("P95LatencyMicroseconds7Days")]
            [Validation(Required=false)]
            public long? P95LatencyMicroseconds7Days { get; set; }

            /// <summary>
            /// <para>The reserved 7-day P99 latency field in microseconds. This is empty when there is no valid percentile.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("P99LatencyMicroseconds7Days")]
            [Validation(Required=false)]
            public long? P99LatencyMicroseconds7Days { get; set; }

            /// <summary>
            /// <para>The reserved parameter profile digest field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("ParameterHash")]
            [Validation(Required=false)]
            public string ParameterHash { get; set; }

            /// <summary>
            /// <para>The reserved parameter profile version field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("ParameterVersion")]
            [Validation(Required=false)]
            public string ParameterVersion { get; set; }

            /// <summary>
            /// <para>The AI-generated profile object. This can be empty when no profile is available. Object members have a dynamic structure and must not be treated as verified business or execution plan facts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("Profile")]
            [Validation(Required=false)]
            public Dictionary<string, object> Profile { get; set; }

            /// <summary>
            /// <para>The profile status, such as NONE, PENDING, PROCESSING, READY, or FAILED. NONE indicates that no profile is available. READY does not mean that the SQL has been optimized.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("ProfileStatus")]
            [Validation(Required=false)]
            public string ProfileStatus { get; set; }

            /// <summary>
            /// <para>The identifier of the currently visible profile task. This may be empty and is not equivalent to the instance switch task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00000000-0000-0000-0000-000000000001</para>
            /// </summary>
            [NameInMap("ProfileTaskId")]
            [Validation(Required=false)]
            public string ProfileTaskId { get; set; }

            /// <summary>
            /// <para>The current version of the profile and user edits. When modifying, use the recently read version as ExpectedProfileVersion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ProfileVersion")]
            [Validation(Required=false)]
            public long? ProfileVersion { get; set; }

            /// <summary>
            /// <para>The reserved 30-day total rows examined field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RowsExamined30Days")]
            [Validation(Required=false)]
            public long? RowsExamined30Days { get; set; }

            /// <summary>
            /// <para>The total number of rows examined in the current 7-day window. This is not the average number of rows examined.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RowsExamined7Days")]
            [Validation(Required=false)]
            public long? RowsExamined7Days { get; set; }

            /// <summary>
            /// <para>The available native SQL digest. This may be empty and must not be reverse-engineered from the TemplateId.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
            /// </summary>
            [NameInMap("SQLDigest")]
            [Validation(Required=false)]
            public string SQLDigest { get; set; }

            /// <summary>
            /// <para>The SQL type, such as SELECT. In standard catalog mode, this is used for equality filtering. Window mode does not accept this filter condition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT</para>
            /// </summary>
            [NameInMap("SQLType")]
            [Validation(Required=false)]
            public string SQLType { get; set; }

            /// <summary>
            /// <para>The source watermark for the current template facts in ISO 8601 format. The absence of this field indicates that the watermark is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("SourceCompleteThrough")]
            [Validation(Required=false)]
            public string SourceCompleteThrough { get; set; }

            /// <summary>
            /// <para>The source snapshot identifier corresponding to the template facts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("SourceSnapshotId")]
            [Validation(Required=false)]
            public string SourceSnapshotId { get; set; }

            /// <summary>
            /// <para>The list of table names referenced by historical SQL statements. This does not prove that the tables currently exist, nor is it a complete list of tables for the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example_table&quot;]</para>
            /// </summary>
            [NameInMap("TableNames")]
            [Validation(Required=false)]
            public List<string> TableNames { get; set; }

            /// <summary>
            /// <para>The list of user tags. This must be provided during modifications, with a maximum of 20 tags. Each tag must be 1 to 64 UTF-8 bytes after trimming leading and trailing whitespace. Pass an empty array to clear all tags.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example&quot;]</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<string> Tags { get; set; }

            /// <summary>
            /// <para>The SQL template identifier, formatted as t2_ followed by 64 lowercase hexadecimal characters. It is obtained from the template list of the current instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

            /// <summary>
            /// <para>The parameterized SQL template text. This is returned only when IncludeSQL is explicitly enabled in an allowed request mode. It may contain business-sensitive information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT id FROM example_table WHERE id = ?</para>
            /// </summary>
            [NameInMap("TemplateSQL")]
            [Validation(Required=false)]
            public string TemplateSQL { get; set; }

            /// <summary>
            /// <para>The reserved full template text UTF-8 byte count field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TemplateSQLFullBytes")]
            [Validation(Required=false)]
            public long? TemplateSQLFullBytes { get; set; }

            /// <summary>
            /// <para>The reserved template text digest field. The current implementation may not return this field, and the client must not fabricate it.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("TemplateSQLSHA256")]
            [Validation(Required=false)]
            public string TemplateSQLSHA256 { get; set; }

            /// <summary>
            /// <para>The reserved stored template text UTF-8 byte count field. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TemplateSQLStoredBytes")]
            [Validation(Required=false)]
            public long? TemplateSQLStoredBytes { get; set; }

            /// <summary>
            /// <para>The reserved template text truncation flag. The absence of this field does not equate to false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("TemplateSQLTruncated")]
            [Validation(Required=false)]
            public bool? TemplateSQLTruncated { get; set; }

            /// <summary>
            /// <para>The references to associated SQL throttling rules. Dynamic objects are not authorizations or parameters for creating throttling rules.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{}]</para>
            /// </summary>
            [NameInMap("ThrottleRuleReferences")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> ThrottleRuleReferences { get; set; }

            /// <summary>
            /// <para>The reserved template update generation field. The current implementation may not return this field. The absence of this field does not imply that the template has not been updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("UpdatedGeneration")]
            [Validation(Required=false)]
            public long? UpdatedGeneration { get; set; }

            /// <summary>
            /// <para>The end time of the template statistics fact window in ISO 8601 format. This end time is exclusive.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("UsageWindowEnd")]
            [Validation(Required=false)]
            public string UsageWindowEnd { get; set; }

            /// <summary>
            /// <para>The start time of the template statistics fact window in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("UsageWindowStart")]
            [Validation(Required=false)]
            public string UsageWindowStart { get; set; }

            /// <summary>
            /// <para>The metrics for the user-specified query time window. These are interpreted separately from the 7-day catalog fact fields.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;ExecutionCount&quot;:1,&quot;ErrorCount&quot;:1,&quot;AverageLatencyMicroseconds&quot;:1,&quot;MaximumLatencyMicroseconds&quot;:1,&quot;RowsExamined&quot;:1}</para>
            /// </summary>
            [NameInMap("WindowMetrics")]
            [Validation(Required=false)]
            public DescribeSQLCatalogTemplatesResponseBodyTrendTemplatesWindowMetrics WindowMetrics { get; set; }
            public class DescribeSQLCatalogTemplatesResponseBodyTrendTemplatesWindowMetrics : TeaModel {
                /// <summary>
                /// <para>The average execute duration in microseconds for the specified window. This value can be a decimal.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("AverageLatencyMicroseconds")]
                [Validation(Required=false)]
                public double? AverageLatencyMicroseconds { get; set; }

                /// <summary>
                /// <para>The number of failed executions within the specified window.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ErrorCount")]
                [Validation(Required=false)]
                public long? ErrorCount { get; set; }

                /// <summary>
                /// <para>The number of executions in the current time bucket or specified window.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ExecutionCount")]
                [Validation(Required=false)]
                public long? ExecutionCount { get; set; }

                /// <summary>
                /// <para>The maximum execute duration in microseconds for the specified window.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("MaximumLatencyMicroseconds")]
                [Validation(Required=false)]
                public long? MaximumLatencyMicroseconds { get; set; }

                /// <summary>
                /// <para>The total number of rows examined in the specified window. This is not an average value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RowsExamined")]
                [Validation(Required=false)]
                public long? RowsExamined { get; set; }

            }

        }

        /// <summary>
        /// <para>The end time of the current analysis window in ISO 8601 format. This end time is exclusive.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("WindowEndTime")]
        [Validation(Required=false)]
        public string WindowEndTime { get; set; }

        /// <summary>
        /// <para>The start time of the current analysis window in ISO 8601 format. This field can be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T00:00:00Z</para>
        /// </summary>
        [NameInMap("WindowStartTime")]
        [Validation(Required=false)]
        public string WindowStartTime { get; set; }

    }

}
