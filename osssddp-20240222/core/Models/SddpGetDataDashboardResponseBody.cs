// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpGetDataDashboardResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of dashboard data items. Each item is identified by ItemKey, and Content contains the corresponding JSON string.</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public List<SddpGetDataDashboardResponseBodyContent> Content { get; set; }
        public class SddpGetDataDashboardResponseBodyContent : TeaModel {
            /// <summary>
            /// <para>The JSON string of the dashboard item. After parsing, use the ItemKey of the same record to select the following structures.</para>
            /// <table>
            /// <thead>
            /// <tr>
            /// <th>ItemKey</th>
            /// <th>Parsed structure and fields</th>
            /// </tr>
            /// </thead>
            /// <tbody><tr>
            /// <td><c>assetCount</c></td>
            /// <td>object. The root key is oss. oss.totalCount and oss.sensitiveCount represent the number of objects. oss.riskCountList is an array of risk levels containing id, name, and count. oss.tagCountList is an array of model tags containing id and count.</td>
            /// </tr>
            /// <tr>
            /// <td><c>assetTopRule</c></td>
            /// <td>array. The id of each element is the rule ID, name is the rule name, and count is the number of hits.</td>
            /// </tr>
            /// <tr>
            /// <td><c>assetTopSensitiveRule</c></td>
            /// <td>array. The elements are the same as assetTopRule, but the scope is sensitive rules.</td>
            /// </tr>
            /// <tr>
            /// <td><c>assetTopFileCategory</c></td>
            /// <td>array. The id of each element is the file category code, name is the category name, and count is the number of objects in the category.</td>
            /// </tr>
            /// <tr>
            /// <td><c>assetCountTrend</c></td>
            /// <td>array. The date of each element is the UNIX timestamp in milliseconds corresponding to 00:00:00 UTC+8 on the current day. value.totalCount and value.sensitiveCount are the number of objects and the number of sensitive objects, respectively.</td>
            /// </tr>
            /// <tr>
            /// <td><c>usageStatistics</c></td>
            /// <td>object. The root key available is a boolean. If it is true, the dates and usage for the current month and the previous full month are also returned. <c>current</c> and <c>previous</c> contain the number of text recognition bytes textDetectSize, the number of AI text calls aiTextUsed, and the number of AI image calls aiImageUsed.</td>
            /// </tr>
            /// </tbody></table>
            /// <para><b>assetCount</b></para>
            /// <pre><code class="language-json">{
            ///   &quot;oss&quot;: {
            ///     &quot;totalCount&quot;: 30,
            ///     &quot;sensitiveCount&quot;: 8,
            ///     &quot;riskCountList&quot;: [
            ///       {
            ///         &quot;id&quot;: 3,
            ///         &quot;name&quot;: &quot;S2&quot;,
            ///         &quot;count&quot;: 8
            ///       }
            ///     ],
            ///     &quot;tagCountList&quot;: [
            ///       {
            ///         &quot;id&quot;: 101,
            ///         &quot;count&quot;: 8
            ///       }
            ///     ]
            ///   }
            /// }
            /// </c></pre>
            /// <para><b>assetTopRule and assetTopSensitiveRule</b></para>
            /// <pre><code class="language-json">[
            ///   {
            ///     &quot;id&quot;: 2601,
            ///     &quot;name&quot;: &quot;Email address&quot;,
            ///     &quot;count&quot;: 42
            ///   }
            /// ]
            /// </c></pre>
            /// <para><b>assetTopFileCategory</b></para>
            /// <pre><code class="language-json">[
            ///   {
            ///     &quot;id&quot;: 3,
            ///     &quot;name&quot;: &quot;PDF&quot;,
            ///     &quot;count&quot;: 12
            ///   }
            /// ]
            /// </c></pre>
            /// <para><b>assetCountTrend</b></para>
            /// <pre><code class="language-json">[
            ///   {
            ///     &quot;date&quot;: 1797523200000,
            ///     &quot;value&quot;: {
            ///       &quot;totalCount&quot;: 30,
            ///       &quot;sensitiveCount&quot;: 8
            ///     }
            ///   }
            /// ]
            /// </c></pre>
            /// <para><b>usageStatistics</b></para>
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
            /// <td>Specifies whether usage data is obtained. If the value is false, only this flag is returned. You can query again later.</td>
            /// </tr>
            /// <tr>
            /// <td><c>currentStartDate</c> and <c>currentEndDate</c></td>
            /// <td>string</td>
            /// <td>The first day of the current month and the day of the query.</td>
            /// </tr>
            /// <tr>
            /// <td><c>previousStartDate</c> and <c>previousEndDate</c></td>
            /// <td>string</td>
            /// <td>The first and last dates of the previous full calendar month.</td>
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
            /// <td>The AI text recognition usage, in API calls.</td>
            /// </tr>
            /// <tr>
            /// <td><c>current.aiImageUsed</c> and <c>previous.aiImageUsed</c></td>
            /// <td>integer</td>
            /// <td>The AI image recognition usage, in API calls.</td>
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
            /// <para>{&quot;oss&quot;:{&quot;totalCount&quot;:30,&quot;sensitiveCount&quot;:8,&quot;riskCountList&quot;:[{&quot;id&quot;:3,&quot;name&quot;:&quot;S2&quot;,&quot;count&quot;:8}],&quot;tagCountList&quot;:[{&quot;id&quot;:101,&quot;count&quot;:8}]}}</para>
            /// </summary>
            [NameInMap("Content")]
            [Validation(Required=false)]
            public string Content { get; set; }

            /// <summary>
            /// <para>The identifier of the dashboard data item. Select the parsing method for Content based on this field.</para>
            /// <list type="bullet">
            /// <item><description><c>assetCount</c>: Displays the total number of objects, the number of sensitive objects, risk distribution, and tag distribution.</description></item>
            /// <item><description><c>assetTopRule</c>: Displays the most frequently matched recognition rules.</description></item>
            /// <item><description><c>assetTopSensitiveRule</c>: Displays the most frequently matched sensitive rules.</description></item>
            /// <item><description><c>assetTopFileCategory</c>: Displays the file categories with the most objects.</description></item>
            /// <item><description><c>assetCountTrend</c>: Displays the trends of the total number of objects and the number of sensitive objects.</description></item>
            /// <item><description><c>usageStatistics</c>: Compares the cumulative recognition usage of the current month with that of the previous full calendar month.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>assetCount</para>
            /// </summary>
            [NameInMap("ItemKey")]
            [Validation(Required=false)]
            public string ItemKey { get; set; }

        }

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
        /// <para>The status of the asynchronous query. Processing indicates that the query is in progress. Completed indicates that the results are ready.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Completed</para>
        /// </summary>
        [NameInMap("SyncStatus")]
        [Validation(Required=false)]
        public string SyncStatus { get; set; }

    }

}
