// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListStatPeriodsResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. If the request fails, check Message together with this code to troubleshoot parameter, permission, or business validation errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The paginated results returned based on the filtering conditions, including TotalCount and Items on the current page.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListStatPeriodsResponseBodyData Data { get; set; }
        public class ListStatPeriodsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of statistical periods on the current page. An empty array is returned if no matching records are found or the last page is exceeded.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<ListStatPeriodsResponseBodyDataItems> Items { get; set; }
            public class ListStatPeriodsResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>The code of the associated calendar. This can be empty if no calendar is associated. You only need to pass StatPeriodId when creating a derived metric.</para>
                /// 
                /// <b>Example:</b>
                /// <para>trade_calendar</para>
                /// </summary>
                [NameInMap("CalendarCode")]
                [Validation(Required=false)]
                public string CalendarCode { get; set; }

                /// <summary>
                /// <para>The name of the associated calendar. This can be empty if no calendar is associated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Trading calendar</para>
                /// </summary>
                [NameInMap("CalendarName")]
                [Validation(Required=false)]
                public string CalendarName { get; set; }

                /// <summary>
                /// <para>The business description of the statistical period.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Last 1 day</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The Chinese name of the statistical period.</para>
                /// 
                /// <b>Example:</b>
                /// <para>最近1天</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The English name of the statistical period.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1d</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The end boundary defined for the statistical period. Read this together with PeriodStart and PeriodType.</para>
                /// 
                /// <b>Example:</b>
                /// <para>&quot;${bizdate}&quot;</para>
                /// </summary>
                [NameInMap("PeriodEnd")]
                [Validation(Required=false)]
                public string PeriodEnd { get; set; }

                /// <summary>
                /// <para>The start boundary defined for the statistical period. Read this together with PeriodEnd and PeriodType.</para>
                /// 
                /// <b>Example:</b>
                /// <para>&quot;${bizdate}&quot;</para>
                /// </summary>
                [NameInMap("PeriodStart")]
                [Validation(Required=false)]
                public string PeriodStart { get; set; }

                /// <summary>
                /// <para>The time granularity of the statistical period. Valid values: DAY (day), HOUR (hour), and MINUTE (minute).</para>
                /// 
                /// <b>Example:</b>
                /// <para>DAY</para>
                /// </summary>
                [NameInMap("PeriodType")]
                [Validation(Required=false)]
                public string PeriodType { get; set; }

                /// <summary>
                /// <para>The statistical period ID. Use the same StatPeriodId in GetDerivedIndexOptions and BatchCreateDerivedIndexes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>120024</para>
                /// </summary>
                [NameInMap("StatPeriodId")]
                [Validation(Required=false)]
                public long? StatPeriodId { get; set; }

            }

            /// <summary>
            /// <para>The total number of entries that meet the filtering conditions. You can stop pagination when the number of retrieved entries reaches this value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>13</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code of the request. The business success depends on Success and the specific operation result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result message of the request. If the request fails, check Code and RequestId together with this message to locate the issue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The tracking ID of the request. Provide this value when troubleshooting API errors. Do not use it as a model ID or an asynchronous query credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. If the value is false, check Code and Message. If the value is true, read Data.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
