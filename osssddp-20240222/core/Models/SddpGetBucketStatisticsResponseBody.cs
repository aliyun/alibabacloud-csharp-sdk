// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpGetBucketStatisticsResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the request, which can be used to query call records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The top five recognition rules sorted in descending order of the total number of hits.</para>
        /// </summary>
        [NameInMap("RuleList")]
        [Validation(Required=false)]
        public List<SddpGetBucketStatisticsResponseBodyRuleList> RuleList { get; set; }
        public class SddpGetBucketStatisticsResponseBodyRuleList : TeaModel {
            /// <summary>
            /// <para>The total number of hits of the rule across all recognized objects in the bucket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>42</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public long? Count { get; set; }

            /// <summary>
            /// <para>The ID of the recognition rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2601</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The name of the recognition rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Email address</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>The number of objects in the bucket, counted by model tags and sensitive data recognition results.</para>
        /// </summary>
        [NameInMap("Stat")]
        [Validation(Required=false)]
        public SddpGetBucketStatisticsResponseBodyStat Stat { get; set; }
        public class SddpGetBucketStatisticsResponseBodyStat : TeaModel {
            /// <summary>
            /// <para>The tag statistics of objects by model label. A single object can hit multiple labels.</para>
            /// </summary>
            [NameInMap("ModelTagStat")]
            [Validation(Required=false)]
            public List<SddpGetBucketStatisticsResponseBodyStatModelTagStat> ModelTagStat { get; set; }
            public class SddpGetBucketStatisticsResponseBodyStatModelTagStat : TeaModel {
                /// <summary>
                /// <para>The number of distinct objects that hit the tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8</para>
                /// </summary>
                [NameInMap("Count")]
                [Validation(Required=false)]
                public long? Count { get; set; }

                /// <summary>
                /// <para>The ID of the model tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>101</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The name of the model tag. Available only when the name is included in the response.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sensitive data</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The number of recognized objects and sensitive objects in the bucket.</para>
            /// </summary>
            [NameInMap("SensitiveIdentifyStat")]
            [Validation(Required=false)]
            public SddpGetBucketStatisticsResponseBodyStatSensitiveIdentifyStat SensitiveIdentifyStat { get; set; }
            public class SddpGetBucketStatisticsResponseBodyStatSensitiveIdentifyStat : TeaModel {
                /// <summary>
                /// <para>The number of recognized objects included in the statistics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("IdentifiedCount")]
                [Validation(Required=false)]
                public long? IdentifiedCount { get; set; }

                /// <summary>
                /// <para>The number of objects that hit at least one piece of sensitive data.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8</para>
                /// </summary>
                [NameInMap("SensitiveCount")]
                [Validation(Required=false)]
                public long? SensitiveCount { get; set; }

                /// <summary>
                /// <para>The total number of objects included in the recognition result statistics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("Total")]
                [Validation(Required=false)]
                public long? Total { get; set; }

            }

        }

        /// <summary>
        /// <para>The status of the asynchronous query. Processing indicates that the query is in progress, and Completed indicates that the results are ready.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Completed</para>
        /// </summary>
        [NameInMap("SyncStatus")]
        [Validation(Required=false)]
        public string SyncStatus { get; set; }

        /// <summary>
        /// <para>The OSS recognition usage of the bucket, returned as a JSON object string. You can use it to compare the cumulative usage of the current month with that of the previous full calendar month.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Key</th>
        /// <th>JSON type</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>available</c></td>
        /// <td>boolean</td>
        /// <td>Specifies whether the usage data is obtained. If the value is false, only this flag is returned. You can query the data later.</td>
        /// </tr>
        /// <tr>
        /// <td><c>currentStartDate</c> and <c>currentEndDate</c></td>
        /// <td>string</td>
        /// <td>The first day of the current month and the day of the query.</td>
        /// </tr>
        /// <tr>
        /// <td><c>previousStartDate</c> and <c>previousEndDate</c></td>
        /// <td>string</td>
        /// <td>The first and last days of the previous full calendar month.</td>
        /// </tr>
        /// <tr>
        /// <td><c>current</c> and <c>previous</c></td>
        /// <td>object</td>
        /// <td>The cumulative usage of the current month and the usage of the previous full month.</td>
        /// </tr>
        /// <tr>
        /// <td><c>current.textDetectSize</c> and <c>previous.textDetectSize</c></td>
        /// <td>integer</td>
        /// <td>The amount of data for text recognition, in bytes.</td>
        /// </tr>
        /// <tr>
        /// <td><c>current.aiTextUsed</c> and <c>previous.aiTextUsed</c></td>
        /// <td>integer</td>
        /// <td>The AI text recognition usage, in the number of calls.</td>
        /// </tr>
        /// <tr>
        /// <td><c>current.aiImageUsed</c> and <c>previous.aiImageUsed</c></td>
        /// <td>integer</td>
        /// <td>The AI image recognition usage, in the number of calls.</td>
        /// </tr>
        /// </tbody></table>
        /// <para>The four date fields use the <c>YYYY-MM-DD</c> format in UTC+8. The following example shows the response when available is true.</para>
        /// <pre><code class="language-json">{
        ///   &quot;available&quot;: true,
        ///   &quot;currentStartDate&quot;: &quot;2026-12-01&quot;,
        ///   &quot;currentEndDate&quot;: &quot;2026-12-18&quot;,
        ///   &quot;previousStartDate&quot;: &quot;2026-11-01&quot;,
        ///   &quot;previousEndDate&quot;: &quot;2026-11-30&quot;,
        ///   &quot;current&quot;: {
        ///     &quot;textDetectSize&quot;: 1048576,
        ///     &quot;aiTextUsed&quot;: 12,
        ///     &quot;aiImageUsed&quot;: 3
        ///   },
        ///   &quot;previous&quot;: {
        ///     &quot;textDetectSize&quot;: 2097152,
        ///     &quot;aiTextUsed&quot;: 28,
        ///     &quot;aiImageUsed&quot;: 7
        ///   }
        /// }
        /// </c></pre>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;available&quot;:true,&quot;currentStartDate&quot;:&quot;2026-12-01&quot;,&quot;currentEndDate&quot;:&quot;2026-12-18&quot;,&quot;previousStartDate&quot;:&quot;2026-11-01&quot;,&quot;previousEndDate&quot;:&quot;2026-11-30&quot;,&quot;current&quot;:{&quot;textDetectSize&quot;:1048576,&quot;aiTextUsed&quot;:12,&quot;aiImageUsed&quot;:3},&quot;previous&quot;:{&quot;textDetectSize&quot;:2097152,&quot;aiTextUsed&quot;:28,&quot;aiImageUsed&quot;:7}}</para>
        /// </summary>
        [NameInMap("UsageStatistics")]
        [Validation(Required=false)]
        public string UsageStatistics { get; set; }

    }

}
