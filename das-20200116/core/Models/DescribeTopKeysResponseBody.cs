// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class DescribeTopKeysResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeTopKeysResponseBodyData Data { get; set; }
        public class DescribeTopKeysResponseBodyData : TeaModel {
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<DescribeTopKeysResponseBodyDataList> List { get; set; }
            public class DescribeTopKeysResponseBodyDataList : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>4</para>
                /// </summary>
                [NameInMap("BlocksRead")]
                [Validation(Required=false)]
                public long? BlocksRead { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>192.0.2.10:52341</para>
                /// </summary>
                [NameInMap("ClientAddress")]
                [Validation(Required=false)]
                public string ClientAddress { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>2.7.0</para>
                /// </summary>
                [NameInMap("ClientVersion")]
                [Validation(Required=false)]
                public string ClientVersion { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>2026-12-06T10:13:20Z</para>
                /// </summary>
                [NameInMap("ExecuteTime")]
                [Validation(Required=false)]
                public string ExecuteTime { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>Get</para>
                /// </summary>
                [NameInMap("Method")]
                [Validation(Required=false)]
                public string Method { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>GET</para>
                /// </summary>
                [NameInMap("Operation")]
                [Validation(Required=false)]
                public string Operation { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>1796552000000</para>
                /// </summary>
                [NameInMap("OriginTime")]
                [Validation(Required=false)]
                public long? OriginTime { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>userId,1001</para>
                /// </summary>
                [NameInMap("PrimaryKeys")]
                [Validation(Required=false)]
                public string PrimaryKeys { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>12.5</para>
                /// </summary>
                [NameInMap("Qps")]
                [Validation(Required=false)]
                public double? Qps { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>Get {&quot;row&quot;:&quot;user:1001&quot;}</para>
                /// </summary>
                [NameInMap("Request")]
                [Validation(Required=false)]
                public string Request { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>user:1001</para>
                /// </summary>
                [NameInMap("RowKey")]
                [Validation(Required=false)]
                public string RowKey { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>3.2</para>
                /// </summary>
                [NameInMap("Rt")]
                [Validation(Required=false)]
                public double? Rt { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>default.users</para>
                /// </summary>
                [NameInMap("TableName")]
                [Validation(Required=false)]
                public string TableName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>64.0</para>
                /// </summary>
                [NameInMap("Throughput")]
                [Validation(Required=false)]
                public double? Throughput { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNo")]
            [Validation(Required=false)]
            public int? PageNo { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>128</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>Successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>A1B2C3D4-5678-9012-3456-7890ABCDEF12</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public string Success { get; set; }

    }

}
