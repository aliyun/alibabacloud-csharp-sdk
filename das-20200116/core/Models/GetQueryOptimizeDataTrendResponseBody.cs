// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class GetQueryOptimizeDataTrendResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of detailed information.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetQueryOptimizeDataTrendResponseBodyData Data { get; set; }
        public class GetQueryOptimizeDataTrendResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The reserved parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>None</para>
            /// </summary>
            [NameInMap("Extra")]
            [Validation(Required=false)]
            public string Extra { get; set; }

            /// <summary>
            /// <para>The list of trend data.</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<GetQueryOptimizeDataTrendResponseBodyDataList> List { get; set; }
            public class GetQueryOptimizeDataTrendResponseBodyDataList : TeaModel {
                /// <summary>
                /// <para>The name of the metric. The metrics and their meanings are as follows:</para>
                /// <list type="bullet">
                /// <item><description><b>sqlExecuteCount</b>: the number of executions of slow SQL statements.</description></item>
                /// <item><description><b>sqlExecuteCountDiff</b>: the difference in the number of executions of slow SQL statements compared to the previous day.</description></item>
                /// <item><description><b>sqlCount</b>: the number of slow SQL templates.</description></item>
                /// <item><description><b>sqlCountDiff</b>: the difference in the number of slow SQL templates compared to the previous day.</description></item>
                /// <item><description><b>optimizedSqlExecuteCount</b>: the number of executions of slow SQL statements recommended for optimization.</description></item>
                /// <item><description><b>optimizedSqlExecuteCountDiff</b>: the difference in the number of executions of slow SQL statements recommended for optimization compared to the previous day.</description></item>
                /// <item><description><b>optimizedSqlCount</b>: the number of slow SQL statements recommended for optimization.</description></item>
                /// <item><description><b>optimizedSqlCountDiff</b>: the difference in the number of slow SQL statements recommended for optimization compared to the previous day.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>sqlExecuteCount</para>
                /// </summary>
                [NameInMap("Kpi")]
                [Validation(Required=false)]
                public string Kpi { get; set; }

                /// <summary>
                /// <para>The data timestamp. Specify the time in the UNIX timestamp format. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1643040000000</para>
                /// </summary>
                [NameInMap("Timestamp")]
                [Validation(Required=false)]
                public long? Timestamp { get; set; }

                /// <summary>
                /// <para>The value of the metric.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public double? Value { get; set; }

            }

            /// <summary>
            /// <para>The reserved parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNo")]
            [Validation(Required=false)]
            public int? PageNo { get; set; }

            /// <summary>
            /// <para>The reserved parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of data entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

        }

        /// <summary>
        /// <para>The returned message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B6D17591-B48B-4D31-9CD6-9B9796B2****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request was successful.</description></item>
        /// <item><description><b>false</b>: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public string Success { get; set; }

    }

}
