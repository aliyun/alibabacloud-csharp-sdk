// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetMmsNetworkBandwidthResponseBody : TeaModel {
        /// <summary>
        /// <para>The NetworkLink bandwidth query results.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetMmsNetworkBandwidthResponseBodyData Data { get; set; }
        public class GetMmsNetworkBandwidthResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The per-minute inbound and outbound bandwidth details.</para>
            /// </summary>
            [NameInMap("detail")]
            [Validation(Required=false)]
            public List<GetMmsNetworkBandwidthResponseBodyDataDetail> Detail { get; set; }
            public class GetMmsNetworkBandwidthResponseBodyDataDetail : TeaModel {
                /// <summary>
                /// <para>The inbound bandwidth, in bit/s.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2000000</para>
                /// </summary>
                [NameInMap("in")]
                [Validation(Required=false)]
                public double? In { get; set; }

                /// <summary>
                /// <para>The outbound bandwidth, in bit/s.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000000</para>
                /// </summary>
                [NameInMap("out")]
                [Validation(Required=false)]
                public double? Out { get; set; }

                /// <summary>
                /// <para>The timestamp of the data point, specified as a UNIX timestamp in seconds. Adjacent data points are 60 seconds apart.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1744272600</para>
                /// </summary>
                [NameInMap("time")]
                [Validation(Required=false)]
                public long? Time { get; set; }

            }

            /// <summary>
            /// <para>The average inbound bandwidth within the query range, in bit/s.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000000</para>
            /// </summary>
            [NameInMap("inAvg")]
            [Validation(Required=false)]
            public string InAvg { get; set; }

            /// <summary>
            /// <para>The effective maximum bandwidth of the NetworkLink, in bit/s. This field may not be returned when the upstream maximum bandwidth query is unavailable.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000000000</para>
            /// </summary>
            [NameInMap("maxBandwidth")]
            [Validation(Required=false)]
            public double? MaxBandwidth { get; set; }

            /// <summary>
            /// <para>The queried NetworkLink.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-uf6k8qhqykigh8xv1qbe8:cn-shanghai</para>
            /// </summary>
            [NameInMap("networklink")]
            [Validation(Required=false)]
            public string Networklink { get; set; }

            /// <summary>
            /// <para>The average outbound bandwidth within the query range, in bit/s.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000000</para>
            /// </summary>
            [NameInMap("outAvg")]
            [Validation(Required=false)]
            public string OutAvg { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
