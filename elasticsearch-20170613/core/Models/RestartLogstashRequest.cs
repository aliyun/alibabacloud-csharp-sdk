// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class RestartLogstashRequest : TeaModel {
        /// <summary>
        /// <para>The concurrency of forced restarts. This parameter is not required for blue-green restarts because forced restarts are not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("batchCount")]
        [Validation(Required=false)]
        public double? BatchCount { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a blue-green restart. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("blueGreenDep")]
        [Validation(Required=false)]
        public bool? BlueGreenDep { get; set; }

        /// <summary>
        /// <para>The role node types to be restarted. This parameter is not supported.</para>
        /// </summary>
        [NameInMap("nodeTypes")]
        [Validation(Required=false)]
        public List<string> NodeTypes { get; set; }

        /// <summary>
        /// <para>The information about the nodes selected for restart.</para>
        /// </summary>
        [NameInMap("nodes")]
        [Validation(Required=false)]
        public List<string> Nodes { get; set; }

        /// <summary>
        /// <para>The restart type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>instance: restarts the instance.</description></item>
        /// <item><description>nodeIp: restarts a node.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>instance</para>
        /// </summary>
        [NameInMap("restartType")]
        [Validation(Required=false)]
        public string RestartType { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must ensure that it is unique among different requests. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B3FF****</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to forcibly restart the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Yes.</description></item>
        /// <item><description>false: No. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("force")]
        [Validation(Required=false)]
        public bool? Force { get; set; }

    }

}
