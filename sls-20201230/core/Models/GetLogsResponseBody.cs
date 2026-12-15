// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetLogsResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{
        ///     &quot;remote_addr&quot;: &quot;198.51.XXX.XXX&quot;,
        ///     &quot;status&quot;: &quot;500&quot;,
        ///     &quot;request_method&quot;: &quot;GET&quot;,
        ///     &quot;request_uri&quot;: &quot;/api/v1/users&quot;,
        ///     &quot;<b>source</b>&quot;: &quot;192.168.1.1&quot;,
        ///     &quot;<b>time</b>&quot;: &quot;1649902984&quot;,
        ///     &quot;<b>tag</b>:<b>hostname</b>&quot;: &quot;web-server-01&quot;
        /// }]</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<Dictionary<string, string>> Data { get; set; }

        /// <summary>
        /// <para>The metadata.</para>
        /// </summary>
        [NameInMap("meta")]
        [Validation(Required=false)]
        public GetLogsResponseBodyMeta Meta { get; set; }
        public class GetLogsResponseBodyMeta : TeaModel {
            /// <summary>
            /// <para>The SQL part after the vertical bar (|) in the query statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>select *</para>
            /// </summary>
            [NameInMap("aggQuery")]
            [Validation(Required=false)]
            public string AggQuery { get; set; }

            /// <summary>
            /// <para>The meta.columnTypes field provides a mapping from column names to data types (string, long, double, or json).</para>
            /// </summary>
            [NameInMap("columnTypes")]
            [Validation(Required=false)]
            public List<string> ColumnTypes { get; set; }

            /// <summary>
            /// <para>The number of log lines returned by this query request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

            /// <summary>
            /// <para>The number of CPU cores used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("cpuCores")]
            [Validation(Required=false)]
            public int? CpuCores { get; set; }

            /// <summary>
            /// <para>The core-hours consumed by Dedicated SQL.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.002</para>
            /// </summary>
            [NameInMap("cpuSec")]
            [Validation(Required=false)]
            public double? CpuSec { get; set; }

            /// <summary>
            /// <para>The time consumed by this query, in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("elapsedMillisecond")]
            [Validation(Required=false)]
            public long? ElapsedMillisecond { get; set; }

            /// <summary>
            /// <para>Indicates whether the query is an SQL query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("hasSQL")]
            [Validation(Required=false)]
            public bool? HasSQL { get; set; }

            /// <summary>
            /// <para>The highlighted content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;remote_addr&quot;:&quot;<em>198.51.XXX.XXX</em>&quot;,&quot;request_method&quot;:&quot;<em>GET</em>&quot;,&quot;status&quot;:&quot;<em>500</em>&quot;}]</para>
            /// </summary>
            [NameInMap("highlights")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Highlights { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable nanosecond-level ordering.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("isAccurate")]
            [Validation(Required=false)]
            public bool? IsAccurate { get; set; }

            /// <summary>
            /// <para>The list of result column names.</para>
            /// </summary>
            [NameInMap("keys")]
            [Validation(Required=false)]
            public List<string> Keys { get; set; }

            /// <summary>
            /// <para>The limit on the number of entries. This parameter is returned if the SQL statement does not contain a LIMIT clause.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("limited")]
            [Validation(Required=false)]
            public int? Limited { get; set; }

            /// <summary>
            /// <para>The query mode enumeration. Valid values:
            /// 0: Standard query (including SQL)
            /// 1: Phrase query
            /// 2: SCAN
            /// 3: SCAN SQL</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("mode")]
            [Validation(Required=false)]
            public int? Mode { get; set; }

            /// <summary>
            /// <para>The phrase query information.</para>
            /// </summary>
            [NameInMap("phraseQueryInfo")]
            [Validation(Required=false)]
            public GetLogsResponseBodyMetaPhraseQueryInfo PhraseQueryInfo { get; set; }
            public class GetLogsResponseBodyMetaPhraseQueryInfo : TeaModel {
                /// <summary>
                /// <para>The starting offset after index filtering for the current scan results.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("beginOffset")]
                [Validation(Required=false)]
                public long? BeginOffset { get; set; }

                /// <summary>
                /// <para>The ending offset after index filtering for the current scan results.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("endOffset")]
                [Validation(Required=false)]
                public long? EndOffset { get; set; }

                /// <summary>
                /// <para>The end time after index filtering for the current scan results.</para>
                /// <para>The time is in the UNIX timestamp format, in milliseconds. It indicates the number of milliseconds that have elapsed since 00:00:00 UTC on January 1, 1970.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1760530000000</para>
                /// </summary>
                [NameInMap("endTime")]
                [Validation(Required=false)]
                public long? EndTime { get; set; }

                /// <summary>
                /// <para>Indicates whether all logs have been scanned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("scanAll")]
                [Validation(Required=false)]
                public bool? ScanAll { get; set; }

            }

            /// <summary>
            /// <para>The volume of logs processed in the query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10000</para>
            /// </summary>
            [NameInMap("processedBytes")]
            [Validation(Required=false)]
            public long? ProcessedBytes { get; set; }

            /// <summary>
            /// <para>The number of rows processed in this query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10000</para>
            /// </summary>
            [NameInMap("processedRows")]
            [Validation(Required=false)]
            public long? ProcessedRows { get; set; }

            /// <summary>
            /// <para>Indicates whether the query results are complete.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Complete</para>
            /// </summary>
            [NameInMap("progress")]
            [Validation(Required=false)]
            public string Progress { get; set; }

            /// <summary>
            /// <para>The amount of scanned data returned during a scan, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("scanBytes")]
            [Validation(Required=false)]
            public long? ScanBytes { get; set; }

            /// <summary>
            /// <para>The observable data type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>None</para>
            /// </summary>
            [NameInMap("telementryType")]
            [Validation(Required=false)]
            public string TelementryType { get; set; }

            /// <summary>
            /// <para>The type and aggregation information of the columns.</para>
            /// </summary>
            [NameInMap("terms")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Terms { get; set; }

            /// <summary>
            /// <para>The part before the vertical bar (|) in the query statement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>status: 200 and request_method: GET</para>
            /// </summary>
            [NameInMap("whereQuery")]
            [Validation(Required=false)]
            public string WhereQuery { get; set; }

        }

    }

}
