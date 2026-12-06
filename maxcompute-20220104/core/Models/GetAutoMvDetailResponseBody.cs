// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetAutoMvDetailResponseBody : TeaModel {
        /// <summary>
        /// <para>The latest details of the specified automatic materialized view.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetAutoMvDetailResponseBodyData Data { get; set; }
        public class GetAutoMvDetailResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The time when the view was created, represented as a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1764547200</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The date of the detail statistics, in the yyyyMMdd format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20260101</para>
            /// </summary>
            [NameInMap("date")]
            [Validation(Required=false)]
            public string Date { get; set; }

            /// <summary>
            /// <para>The name of the automatic materialized view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mv_sales_daily</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The owner of the automatic materialized view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_owner</para>
            /// </summary>
            [NameInMap("owner")]
            [Validation(Required=false)]
            public string Owner { get; set; }

            /// <summary>
            /// <para>The query statement that defines the automatic materialized view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT sales_date, SUM(amount) AS amount FROM sales GROUP BY sales_date</para>
            /// </summary>
            [NameInMap("query")]
            [Validation(Required=false)]
            public string Query { get; set; }

            /// <summary>
            /// <para>The number of rows recorded in the view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("rowCount")]
            [Validation(Required=false)]
            public long? RowCount { get; set; }

            /// <summary>
            /// <para>The amount of storage occupied by the view. For the unit, see unit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("size")]
            [Validation(Required=false)]
            public double? Size { get; set; }

            /// <summary>
            /// <para>The unit of the storage occupied by the view.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GB</para>
            /// </summary>
            [NameInMap("unit")]
            [Validation(Required=false)]
            public string Unit { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidArgument</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the API request. Provide this identifier when troubleshooting call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
