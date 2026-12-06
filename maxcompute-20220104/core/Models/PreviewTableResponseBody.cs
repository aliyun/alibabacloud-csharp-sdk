// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class PreviewTableResponseBody : TeaModel {
        /// <summary>
        /// <para>The table preview result, including the table name, column definitions, and data rows.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public PreviewTableResponseBodyData Data { get; set; }
        public class PreviewTableResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The name of the target table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_table</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The data rows returned for this preview.</para>
            /// </summary>
            [NameInMap("rows")]
            [Validation(Required=false)]
            public List<PreviewTableResponseBodyDataRows> Rows { get; set; }
            public class PreviewTableResponseBodyDataRows : TeaModel {
                /// <summary>
                /// <para>The values in the current row arranged in column order.</para>
                /// </summary>
                [NameInMap("values")]
                [Validation(Required=false)]
                public List<string> Values { get; set; }

            }

            /// <summary>
            /// <para>The column definitions returned in the order they appear in the table.</para>
            /// </summary>
            [NameInMap("tableColumnInfo")]
            [Validation(Required=false)]
            public List<PreviewTableResponseBodyDataTableColumnInfo> TableColumnInfo { get; set; }
            public class PreviewTableResponseBodyDataTableColumnInfo : TeaModel {
                /// <summary>
                /// <para>The comment of the column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>City name</para>
                /// </summary>
                [NameInMap("comment")]
                [Validation(Required=false)]
                public string Comment { get; set; }

                /// <summary>
                /// <para>The data security label of the column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The name of the column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>city</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The data type of the column.</para>
                /// 
                /// <b>Example:</b>
                /// <para>STRING</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The error code returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ILLEGAL_ARGUMENT</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>projectName cannot be empty</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code returned for an error response. An example is a parameter validation failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The ID of the request. You can use this ID to query request logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
