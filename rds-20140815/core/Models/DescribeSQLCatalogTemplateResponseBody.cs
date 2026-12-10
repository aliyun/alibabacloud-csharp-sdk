// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeSQLCatalogTemplateResponseBody : TeaModel {
        /// <summary>
        /// <para>The published catalog version read in this request, which is used to interpret the version and pagination consistency of template facts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Generation")]
        [Validation(Required=false)]
        public long? Generation { get; set; }

        /// <summary>
        /// <para>The source commit watermark for the template facts in ISO 8601 format. This is not an end-to-end zero-loss proof from the source to the data lake.</para>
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
        /// <para>The version of the SQL template normalization rules. The template identifier or body may change after an upgrade.</para>
        /// 
        /// <b>Example:</b>
        /// <para>normalizer-version-from-response</para>
        /// </summary>
        [NameInMap("NormalizerVersion")]
        [Validation(Required=false)]
        public string NormalizerVersion { get; set; }

        /// <summary>
        /// <para>The ID of the request, which is used for troubleshooting. This is not an asynchronous task ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-0000-0000-000000000000</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The details of a single SQL template for the current instance. The fields are subject to the current published version and available facts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;TemplateId&quot;:&quot;t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa&quot;,&quot;TemplateSQL&quot;:&quot;SELECT id FROM example_table WHERE id = ?&quot;,&quot;TemplateSQLSHA256&quot;:&quot;example&quot;,&quot;TemplateSQLFullBytes&quot;:1,&quot;TemplateSQLStoredBytes&quot;:1,&quot;TemplateSQLTruncated&quot;:false,&quot;SQLType&quot;:&quot;SELECT&quot;,&quot;DatabaseName&quot;:&quot;example_db&quot;,&quot;TableNames&quot;:[&quot;example_table&quot;],&quot;ParameterVersion&quot;:&quot;example&quot;,&quot;ParameterHash&quot;:&quot;example&quot;,&quot;ExecutionCountTotal&quot;:1,&quot;ExecutionCount30Days&quot;:1,&quot;UsageWindowStart&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;UsageWindowEnd&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;ErrorCount30Days&quot;:1,&quot;ErrorRate30Days&quot;:&quot;example&quot;,&quot;AverageLatencyMicroseconds30Days&quot;:1,&quot;MaximumLatencyMicroseconds30Days&quot;:1,&quot;P95LatencyMicroseconds30Days&quot;:1,&quot;RowsExamined30Days&quot;:1,&quot;AffectedRows30Days&quot;:1,&quot;FirstSeenAt&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;LastSeenAt&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;AnomalyFlags&quot;:[&quot;example&quot;],&quot;AnomalyEvidence&quot;:{},&quot;SourceSnapshotId&quot;:&quot;example&quot;,&quot;SourceCompleteThrough&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;UpdatedGeneration&quot;:1,&quot;RepresentativeSQL&quot;:&quot;SELECT id FROM example_table WHERE id = 1&quot;,&quot;ExecutionCount7Days&quot;:1,&quot;ErrorCount7Days&quot;:1,&quot;ErrorRate7Days&quot;:&quot;0.0100000000&quot;,&quot;LatencySampleCount7Days&quot;:1,&quot;AverageLatencyMicroseconds7Days&quot;:1,&quot;MaximumLatencyMicroseconds7Days&quot;:1,&quot;P95LatencyMicroseconds7Days&quot;:1,&quot;P99LatencyMicroseconds7Days&quot;:1,&quot;RowsExamined7Days&quot;:1,&quot;AffectedRows7Days&quot;:1,&quot;FactsAsOf&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;CoverageStart&quot;:&quot;2026-12-01T00:00:00Z&quot;,&quot;CoverageMode&quot;:&quot;coverage-mode-from-response&quot;,&quot;CurrentTop&quot;:true,&quot;ProfileStatus&quot;:&quot;READY&quot;,&quot;ProfileTaskId&quot;:&quot;00000000-0000-0000-0000-000000000001&quot;,&quot;Profile&quot;:{},&quot;ManualProfile&quot;:{},&quot;Tags&quot;:[&quot;example&quot;],&quot;ThrottleRuleReferences&quot;:[{}],&quot;AlertRuleReferences&quot;:[{}],&quot;ProfileVersion&quot;:1,&quot;SQLDigest&quot;:&quot;aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa&quot;,&quot;CatalogAvailable&quot;:false,&quot;TableList&quot;:&quot;example_table&quot;}</para>
        /// </summary>
        [NameInMap("Template")]
        [Validation(Required=false)]
        public DescribeSQLCatalogTemplateResponseBodyTemplate Template { get; set; }
        public class DescribeSQLCatalogTemplateResponseBodyTemplate : TeaModel {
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
            /// <para>The total number of affected rows within the current 7-day window.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AffectedRows7Days")]
            [Validation(Required=false)]
            public long? AffectedRows7Days { get; set; }

            /// <summary>
            /// <para>The references to associated alert rules. A missing value or an empty list only indicates that no associated items are returned in this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{}]</para>
            /// </summary>
            [NameInMap("AlertRuleReferences")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> AlertRuleReferences { get; set; }

            /// <summary>
            /// <para>The anomaly evidence object returned on demand, which may contain sensitive SQL statements. The absence of this object does not prove that no anomalies exist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("AnomalyEvidence")]
            [Validation(Required=false)]
            public Dictionary<string, object> AnomalyEvidence { get; set; }

            /// <summary>
            /// <para>The reserved list of template anomaly flags. The absence of this list does not prove that no anomalies exist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example&quot;]</para>
            /// </summary>
            [NameInMap("AnomalyFlags")]
            [Validation(Required=false)]
            public List<string> AnomalyFlags { get; set; }

            /// <summary>
            /// <para>The reserved field for the 30-day average time to execute the template, in microseconds. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AverageLatencyMicroseconds30Days")]
            [Validation(Required=false)]
            public long? AverageLatencyMicroseconds30Days { get; set; }

            /// <summary>
            /// <para>The average time to execute the template within the current 7-day window, in microseconds. This can be empty when no duration samples are available.</para>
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
            /// <para>The fact coverage mode identifier, which is used to interpret the current data coverage. This does not equate to end-to-end integrity certification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>coverage-mode-from-response</para>
            /// </summary>
            [NameInMap("CoverageMode")]
            [Validation(Required=false)]
            public string CoverageMode { get; set; }

            /// <summary>
            /// <para>The earliest time actually covered by the current facts. Do not pad previously uncovered time with zeros.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("CoverageStart")]
            [Validation(Required=false)]
            public string CoverageStart { get; set; }

            /// <summary>
            /// <para>Indicates whether the template belongs to the top set maintained by the current service. This is not a ranking of all templates in the entire instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CurrentTop")]
            [Validation(Required=false)]
            public bool? CurrentTop { get; set; }

            /// <summary>
            /// <para>The name of the primary database. The request uses equality filtering. If the returned value is empty, do not substitute it with another database.</para>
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
            /// <para>The number of erroneous SQL executions within the current 7-day fact window.</para>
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
            /// <para>The ratio of the error count to the number of times the database will execute the template, represented as a decimal character string, not a percentage. Multiply by 100 to display as a percentage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.0100000000</para>
            /// </summary>
            [NameInMap("ErrorRate7Days")]
            [Validation(Required=false)]
            public string ErrorRate7Days { get; set; }

            /// <summary>
            /// <para>The reserved field for the 30-day count of times the database will execute the template. The current standard catalog relies on the 7-day field and does not treat a missing value as 0.</para>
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
            /// <para>The reserved field for the cumulative count of times the database will execute the template. The current standard catalog does not guarantee the return of cumulative values.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ExecutionCountTotal")]
            [Validation(Required=false)]
            public long? ExecutionCountTotal { get; set; }

            /// <summary>
            /// <para>The statistical cutoff time for the current template facts, in ISO 8601 format. A missing value indicates that the statistical watermark is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("FactsAsOf")]
            [Validation(Required=false)]
            public string FactsAsOf { get; set; }

            /// <summary>
            /// <para>The time when the catalog first observed this template, in ISO 8601 format. This is not guaranteed to be the historical first execution time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("FirstSeenAt")]
            [Validation(Required=false)]
            public string FirstSeenAt { get; set; }

            /// <summary>
            /// <para>The time when the catalog last observed this template, in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T00:00:00Z</para>
            /// </summary>
            [NameInMap("LastSeenAt")]
            [Validation(Required=false)]
            public string LastSeenAt { get; set; }

            /// <summary>
            /// <para>The number of samples involved in latency statistics within the current 7-day window. This does not necessarily equal the total number of executions.</para>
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
            /// <para>The reserved field for the 30-day maximum time to execute the template, in microseconds. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("MaximumLatencyMicroseconds30Days")]
            [Validation(Required=false)]
            public long? MaximumLatencyMicroseconds30Days { get; set; }

            /// <summary>
            /// <para>The maximum time to execute the template within the current 7-day window, in microseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("MaximumLatencyMicroseconds7Days")]
            [Validation(Required=false)]
            public long? MaximumLatencyMicroseconds7Days { get; set; }

            /// <summary>
            /// <para>The reserved 30-day P95 latency field, in microseconds. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("P95LatencyMicroseconds30Days")]
            [Validation(Required=false)]
            public long? P95LatencyMicroseconds30Days { get; set; }

            /// <summary>
            /// <para>The reserved 7-day P95 latency field, in microseconds. This is empty when no valid percentiles are available, and is not replaced by the average or maximum value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("P95LatencyMicroseconds7Days")]
            [Validation(Required=false)]
            public long? P95LatencyMicroseconds7Days { get; set; }

            /// <summary>
            /// <para>The reserved 7-day P99 latency field, in microseconds. This is empty when no valid percentiles are available.</para>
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
            /// <para>The AI-generated profile object. This can be empty when no profile is available. The object members have a dynamic structure and cannot be treated as verified business or execution plan facts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("Profile")]
            [Validation(Required=false)]
            public Dictionary<string, object> Profile { get; set; }

            /// <summary>
            /// <para>The profile status, such as NONE, PENDING, PROCESSING, READY, or FAILED. NONE indicates that no profile is available. READY does not mean that the SQL statement has been optimized.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("ProfileStatus")]
            [Validation(Required=false)]
            public string ProfileStatus { get; set; }

            /// <summary>
            /// <para>The identifier of the currently visible profiling task. This may be empty and is not equivalent to the instance switch task ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00000000-0000-0000-0000-000000000001</para>
            /// </summary>
            [NameInMap("ProfileTaskId")]
            [Validation(Required=false)]
            public string ProfileTaskId { get; set; }

            /// <summary>
            /// <para>The current version of the profile and user edits. During modifications, use the recently read version as ExpectedProfileVersion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ProfileVersion")]
            [Validation(Required=false)]
            public long? ProfileVersion { get; set; }

            /// <summary>
            /// <para>The representative SQL sample, returned only on demand. A single sample cannot prove that all executions are identical.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT id FROM example_table WHERE id = 1</para>
            /// </summary>
            [NameInMap("RepresentativeSQL")]
            [Validation(Required=false)]
            public string RepresentativeSQL { get; set; }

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
            /// <para>The total number of rows examined within the current 7-day window, not the average number of rows examined.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RowsExamined7Days")]
            [Validation(Required=false)]
            public long? RowsExamined7Days { get; set; }

            /// <summary>
            /// <para>The available native SQL digest, which may be empty. Do not reverse-engineer this value from the TemplateId.</para>
            /// 
            /// <b>Example:</b>
            /// <para>aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
            /// </summary>
            [NameInMap("SQLDigest")]
            [Validation(Required=false)]
            public string SQLDigest { get; set; }

            /// <summary>
            /// <para>The SQL type, such as SELECT. In the standard catalog mode, this is used for equality filtering. The window mode does not accept this filter condition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT</para>
            /// </summary>
            [NameInMap("SQLType")]
            [Validation(Required=false)]
            public string SQLType { get; set; }

            /// <summary>
            /// <para>The source watermark for the current template facts, in ISO 8601 format. A missing value indicates that the watermark is unknown.</para>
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
            /// <para>The native table name text. The original value on the data lake side is retained. Completeness is not guaranteed, and the value is not split by commas.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_table</para>
            /// </summary>
            [NameInMap("TableList")]
            [Validation(Required=false)]
            public string TableList { get; set; }

            /// <summary>
            /// <para>The list of table names referenced by historical SQL statements. This does not prove that the tables currently exist, nor is it a complete list of tables in the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example_table&quot;]</para>
            /// </summary>
            [NameInMap("TableNames")]
            [Validation(Required=false)]
            public List<string> TableNames { get; set; }

            /// <summary>
            /// <para>The list of user tags. This must be provided during modifications. A maximum of 20 tags are allowed. Each tag must be 1 to 64 UTF-8 bytes in length after leading and trailing whitespaces are removed. Pass an empty array to clear the tags.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example&quot;]</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<string> Tags { get; set; }

            /// <summary>
            /// <para>The SQL template identifier, in the format of t2_ followed by 64 lowercase hexadecimal characters. Obtain this value from the template list of the current instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>t2_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa</para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

            /// <summary>
            /// <para>The parameterized SQL template body. This is returned only when IncludeSQL is explicitly enabled in the allowed request mode. It may contain business-sensitive information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT id FROM example_table WHERE id = ?</para>
            /// </summary>
            [NameInMap("TemplateSQL")]
            [Validation(Required=false)]
            public string TemplateSQL { get; set; }

            /// <summary>
            /// <para>The reserved field for the UTF-8 byte count of the full template body. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TemplateSQLFullBytes")]
            [Validation(Required=false)]
            public long? TemplateSQLFullBytes { get; set; }

            /// <summary>
            /// <para>The reserved template body digest field. The current implementation may not return this field. Do not fabricate this value on the client side.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example</para>
            /// </summary>
            [NameInMap("TemplateSQLSHA256")]
            [Validation(Required=false)]
            public string TemplateSQLSHA256 { get; set; }

            /// <summary>
            /// <para>The reserved field for the UTF-8 byte count of the stored template body. The current implementation may not return this field.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TemplateSQLStoredBytes")]
            [Validation(Required=false)]
            public long? TemplateSQLStoredBytes { get; set; }

            /// <summary>
            /// <para>The reserved truncation flag for the template body. The absence of this field does not equate to false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("TemplateSQLTruncated")]
            [Validation(Required=false)]
            public bool? TemplateSQLTruncated { get; set; }

            /// <summary>
            /// <para>The references to associated SQL throttling rules. The dynamic object is not an authorization or parameter for creating throttling rules.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{}]</para>
            /// </summary>
            [NameInMap("ThrottleRuleReferences")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> ThrottleRuleReferences { get; set; }

            /// <summary>
            /// <para>The reserved template update version field. The current implementation may not return this field. Do not infer that the template has not been updated based on its absence.</para>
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

        }

    }

}
