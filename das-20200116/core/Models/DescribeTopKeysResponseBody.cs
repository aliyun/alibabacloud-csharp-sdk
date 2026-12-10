// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class DescribeTopKeysResponseBody : TeaModel {
        /// <summary>
        /// <para>The response code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The TopKey detail query result, which includes the total number of entries, pagination information, and the detail list.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeTopKeysResponseBodyData Data { get; set; }
        public class DescribeTopKeysResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The detail list, sorted in descending order of the time when the events occurred.</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<DescribeTopKeysResponseBodyDataList> List { get; set; }
            public class DescribeTopKeysResponseBodyDataList : TeaModel {
                /// <summary>
                /// <para>The number of data blocks read by the big call detail.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("BlocksRead")]
                [Validation(Required=false)]
                public long? BlocksRead { get; set; }

                /// <summary>
                /// <para>The client address of the big call detail.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.0.2.10:52341</para>
                /// </summary>
                [NameInMap("ClientAddress")]
                [Validation(Required=false)]
                public string ClientAddress { get; set; }

                /// <summary>
                /// <para>The client version of the big call detail.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2.7.0</para>
                /// </summary>
                [NameInMap("ClientVersion")]
                [Validation(Required=false)]
                public string ClientVersion { get; set; }

                /// <summary>
                /// <para>The UTC time string of the time when the event occurred. The format follows RFC 3339, such as 2026-12-06T10:13:20Z.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-06T10:13:20Z</para>
                /// </summary>
                [NameInMap("ExecuteTime")]
                [Validation(Required=false)]
                public string ExecuteTime { get; set; }

                /// <summary>
                /// <para>The request method of the big call detail.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Get</para>
                /// </summary>
                [NameInMap("Method")]
                [Validation(Required=false)]
                public string Method { get; set; }

                /// <summary>
                /// <para>The operation type of the hotkey detail.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GET</para>
                /// </summary>
                [NameInMap("Operation")]
                [Validation(Required=false)]
                public string Operation { get; set; }

                /// <summary>
                /// <para>The time when the event occurred. It is a UNIX timestamp in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1796552000000</para>
                /// </summary>
                [NameInMap("OriginTime")]
                [Validation(Required=false)]
                public long? OriginTime { get; set; }

                /// <summary>
                /// <para>The primary key-value information of the hotkey detail.</para>
                /// 
                /// <b>Example:</b>
                /// <para>userId,1001</para>
                /// </summary>
                [NameInMap("PrimaryKeys")]
                [Validation(Required=false)]
                public string PrimaryKeys { get; set; }

                /// <summary>
                /// <para>The number of accesses per second for the hotkey detail.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12.5</para>
                /// </summary>
                [NameInMap("Qps")]
                [Validation(Required=false)]
                public double? Qps { get; set; }

                /// <summary>
                /// <para>The request content of the big call detail.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Get {&quot;row&quot;:&quot;user:1001&quot;}</para>
                /// </summary>
                [NameInMap("Request")]
                [Validation(Required=false)]
                public string Request { get; set; }

                /// <summary>
                /// <para>The row primary key value of the hotkey detail. This field is not returned for big call details.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user:1001</para>
                /// </summary>
                [NameInMap("RowKey")]
                [Validation(Required=false)]
                public string RowKey { get; set; }

                /// <summary>
                /// <para>The response time of the hotkey detail, in milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3.2</para>
                /// </summary>
                [NameInMap("Rt")]
                [Validation(Required=false)]
                public double? Rt { get; set; }

                /// <summary>
                /// <para>The name of the data table, in the format of namespace.table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default.users</para>
                /// </summary>
                [NameInMap("TableName")]
                [Validation(Required=false)]
                public string TableName { get; set; }

                /// <summary>
                /// <para>The throughput of the hotkey detail, in KB/s.</para>
                /// 
                /// <b>Example:</b>
                /// <para>64.0</para>
                /// </summary>
                [NameInMap("Throughput")]
                [Validation(Required=false)]
                public double? Throughput { get; set; }

            }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNo")]
            [Validation(Required=false)]
            public int? PageNo { get; set; }

            /// <summary>
            /// <para>The number of entries returned on each page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of details that meet the filter conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>128</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

        }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID, which is used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-5678-9012-3456-7890ABCDEF12</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. The value is true if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public string Success { get; set; }

    }

}
