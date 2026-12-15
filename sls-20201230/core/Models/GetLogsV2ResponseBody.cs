// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetLogsV2ResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{
        ///     &quot;remote_addr&quot;: &quot;198.51.XXX.XXX&quot;,
        ///     &quot;pv&quot;: &quot;1&quot;,
        ///     &quot;<b>source</b>&quot;: &quot;&quot;,
        ///     &quot;<b>time</b>&quot;: &quot;1649902984&quot;
        /// }]</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<Dictionary<string, string>> Data { get; set; }

        /// <summary>
        /// <para>The metadata of the response data.</para>
        /// </summary>
        [NameInMap("meta")]
        [Validation(Required=false)]
        public GetLogsV2ResponseBodyMeta Meta { get; set; }
        public class GetLogsV2ResponseBodyMeta : TeaModel {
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
            /// <para>The column types.</para>
            /// </summary>
            [NameInMap("columnTypes")]
            [Validation(Required=false)]
            public List<string> ColumnTypes { get; set; }

            /// <summary>
            /// <para>The number of log lines returned by this query request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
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
            /// <para>All keys in the query result.</para>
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
            /// <para>The query mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: Standard query, including SQL queries.</description></item>
            /// <item><description>1: Phrase query.</description></item>
            /// <item><description>2: Scan.</description></item>
            /// <item><description>3: Scan SQL.</description></item>
            /// </list>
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
            public GetLogsV2ResponseBodyMetaPhraseQueryInfo PhraseQueryInfo { get; set; }
            public class GetLogsV2ResponseBodyMetaPhraseQueryInfo : TeaModel {
                /// <summary>
                /// <para>The start offset after index filtering for the current scan result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("beginOffset")]
                [Validation(Required=false)]
                public long? BeginOffset { get; set; }

                /// <summary>
                /// <para>The end offset after index filtering for the current scan result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("endOffset")]
                [Validation(Required=false)]
                public long? EndOffset { get; set; }

                /// <summary>
                /// <para>The end time after index filtering for the current scan result.</para>
                /// <para>The time is a UNIX timestamp in milliseconds representing the number of milliseconds that have elapsed since 00:00:00 UTC on January 1, 1970.</para>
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
            /// <para>The volume of logs processed by the query.</para>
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
            /// <para>Indicates whether the query result is complete. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Complete: The query is complete and the returned result is complete.</description></item>
            /// <item><description>Incomplete: The query is complete but the returned result is incomplete. You must repeat the request to obtain the complete result.</description></item>
            /// </list>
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
            /// <para>All terms in the query statement.</para>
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
