// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class ShrinkNodeRequest : TeaModel {
        /// <summary>
        /// <para>The request body.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public List<ShrinkNodeRequestBody> Body { get; set; }
        public class ShrinkNodeRequestBody : TeaModel {
            /// <summary>
            /// <para>The IP address of the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.xx.xx</para>
            /// </summary>
            [NameInMap("host")]
            [Validation(Required=false)]
            public string Host { get; set; }

            /// <summary>
            /// <para>The name of the node in a cloud-native ACK cluster. You can call the <a href="https://help.aliyun.com/document_detail/183958.html">ListAllNode</a> operation to query the node name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>es-cn-pl32xxxxxxx-data-f-1</para>
            /// </summary>
            [NameInMap("hostName")]
            [Validation(Required=false)]
            public string HostName { get; set; }

            /// <summary>
            /// <para>The type of nodes to remove. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>WORKER: hot node</description></item>
            /// <item><description>WORKER_WARM: warm node</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>WORKER</para>
            /// </summary>
            [NameInMap("nodeType")]
            [Validation(Required=false)]
            public string NodeType { get; set; }

            /// <summary>
            /// <para>The access port of the node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9200</para>
            /// </summary>
            [NameInMap("port")]
            [Validation(Required=false)]
            public int? Port { get; set; }

            /// <summary>
            /// <para>The zone ID of the node. For example, cn-shanghai-c indicates Zone C in the China (Shanghai) region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai-c</para>
            /// </summary>
            [NameInMap("zoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must ensure that it is unique among different requests. The value can be up to 64 ASCII characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B3FF****</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The number of nodes to remove.</para>
        /// <remarks>
        /// <para>Notice:  This parameter applies only to instances deployed in the ACK architecture. If you specify this parameter, you cannot specify the host parameter in the body.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>Specifies whether to ignore the health status of the cluster. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Ignore the health status.</description></item>
        /// <item><description>false: Do not ignore the health status.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ignoreStatus")]
        [Validation(Required=false)]
        public bool? IgnoreStatus { get; set; }

        /// <summary>
        /// <para>The type of nodes to remove. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>WORKER: hot node</description></item>
        /// <item><description>WORKER_WARM: warm node</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WORKER</para>
        /// </summary>
        [NameInMap("nodeType")]
        [Validation(Required=false)]
        public string NodeType { get; set; }

    }

}
