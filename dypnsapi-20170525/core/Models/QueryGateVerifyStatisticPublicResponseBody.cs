// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dypnsapi20170525.Models
{
    public class QueryGateVerifyStatisticPublicResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>OK: The request succeeded.</para>
        /// </description></item>
        /// <item><description><para>Other error codes: For more information, see <a href="https://help.aliyun.com/document_detail/85198.html">Server API error codes</a>.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The data that includes the total call volume, successful calls, failed calls, and unknown calls within the specified date range, along with daily usage statistics.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public QueryGateVerifyStatisticPublicResponseBodyData Data { get; set; }
        public class QueryGateVerifyStatisticPublicResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The daily call details.</para>
            /// </summary>
            [NameInMap("DayStatistic")]
            [Validation(Required=false)]
            public List<QueryGateVerifyStatisticPublicResponseBodyDataDayStatistic> DayStatistic { get; set; }
            public class QueryGateVerifyStatisticPublicResponseBodyDataDayStatistic : TeaModel {
                /// <summary>
                /// <para>The date, accurate to the day. The format is YYYYMMDD, such as 20220103.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20220103</para>
                /// </summary>
                [NameInMap("StatisticDateStr")]
                [Validation(Required=false)]
                public string StatisticDateStr { get; set; }

                /// <summary>
                /// <para>The number of failed calls on the date.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("TotalFail")]
                [Validation(Required=false)]
                public long? TotalFail { get; set; }

                /// <summary>
                /// <para>The number of successful calls on the date.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("TotalSuccess")]
                [Validation(Required=false)]
                public long? TotalSuccess { get; set; }

                /// <summary>
                /// <para>The number of unknown calls on the date.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("TotalUnknown")]
                [Validation(Required=false)]
                public long? TotalUnknown { get; set; }

            }

            /// <summary>
            /// <para>The total number of calls within the date range.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

            /// <summary>
            /// <para>The number of failed calls within the date range.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("TotalFail")]
            [Validation(Required=false)]
            public long? TotalFail { get; set; }

            /// <summary>
            /// <para>The number of successful calls within the date range.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("TotalSuccess")]
            [Validation(Required=false)]
            public long? TotalSuccess { get; set; }

            /// <summary>
            /// <para>The number of unknown calls within the date range.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("TotalUnknown")]
            [Validation(Required=false)]
            public long? TotalUnknown { get; set; }

        }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The request succeeded</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8906582E-6722</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
