// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetMediaConnectFlowOutputResponseBody : TeaModel {
        /// <summary>
        /// <para>The response body.</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public GetMediaConnectFlowOutputResponseBodyContent Content { get; set; }
        public class GetMediaConnectFlowOutputResponseBodyContent : TeaModel {
            /// <summary>
            /// <para>The IP address whitelist in CIDR format. Multiple CIDR blocks are separated by commas (,).</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.211.0.0/17</para>
            /// </summary>
            [NameInMap("Cidrs")]
            [Validation(Required=false)]
            public string Cidrs { get; set; }

            /// <summary>
            /// <para>The time when the flow was created. The time follows the ISO 8601 standard in UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-07-18T01:29:24Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>Indicates whether the output is disabled. Valid values: yes and no.</para>
            /// 
            /// <b>Example:</b>
            /// <para>no</para>
            /// </summary>
            [NameInMap("Forbid")]
            [Validation(Required=false)]
            public string Forbid { get; set; }

            /// <summary>
            /// <para>The name of the output.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AliTestInput</para>
            /// </summary>
            [NameInMap("OutputName")]
            [Validation(Required=false)]
            public string OutputName { get; set; }

            /// <summary>
            /// <para>The output protocol.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SRT-PULL</para>
            /// </summary>
            [NameInMap("OutputProtocol")]
            [Validation(Required=false)]
            public string OutputProtocol { get; set; }

            /// <summary>
            /// <para>The output URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para>srt://1.2.3.4:1025</para>
            /// </summary>
            [NameInMap("OutputUrl")]
            [Validation(Required=false)]
            public string OutputUrl { get; set; }

            /// <summary>
            /// <para>The peer Flow instance ID. This parameter is required when the output type is Flow.</para>
            /// 
            /// <b>Example:</b>
            /// <para>805fbdd0-575e-4146-b35d-ec7f63937b20</para>
            /// </summary>
            [NameInMap("PairFlowId")]
            [Validation(Required=false)]
            public string PairFlowId { get; set; }

            /// <summary>
            /// <para>The input name of the peer flow. This parameter is required when the output type is Flow.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AliTestInput</para>
            /// </summary>
            [NameInMap("PairInputName")]
            [Validation(Required=false)]
            public string PairInputName { get; set; }

            /// <summary>
            /// <para>The maximum number of players.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("PlayerLimit")]
            [Validation(Required=false)]
            public int? PlayerLimit { get; set; }

            /// <summary>
            /// <para>The SRT latency in milliseconds. This parameter is required only when the input type is SRT-Listener or SRT-Caller.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("SrtLatency")]
            [Validation(Required=false)]
            public int? SrtLatency { get; set; }

            /// <summary>
            /// <para>The SRT encryption passphrase. This parameter is required only when the input type is SRT-Listener or SRT-Caller.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FICUBPX4Q77DYHRF</para>
            /// </summary>
            [NameInMap("SrtPassphrase")]
            [Validation(Required=false)]
            public string SrtPassphrase { get; set; }

            /// <summary>
            /// <para>The SRT encryption key length. This parameter is required only when the input type is SRT-Listener or SRT-Caller.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32</para>
            /// </summary>
            [NameInMap("SrtPbkeyLen")]
            [Validation(Required=false)]
            public int? SrtPbkeyLen { get; set; }

        }

        /// <summary>
        /// <para>The description of the API call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0DB23DCE-0D69-598B-AA7C-7268D55E2F89</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The returned error code. A value of 0 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("RetCode")]
        [Validation(Required=false)]
        public int? RetCode { get; set; }

    }

}
