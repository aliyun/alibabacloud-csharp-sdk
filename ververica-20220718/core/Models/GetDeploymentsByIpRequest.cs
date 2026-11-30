// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class GetDeploymentsByIpRequest : TeaModel {
        /// <summary>
        /// <para>The destination IP address, which is used to match the destination write address of the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10.100.2.200</para>
        /// </summary>
        [NameInMap("dstIp")]
        [Validation(Required=false)]
        public string DstIp { get; set; }

        /// <summary>
        /// <para>The destination port, which is used together with dstIp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9092</para>
        /// </summary>
        [NameInMap("dstPort")]
        [Validation(Required=false)]
        public string DstPort { get; set; }

        /// <summary>
        /// <para>Specifies whether to ignore the job summary information in the response and return only the deployment job information to improve performance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ignoreJobSummary")]
        [Validation(Required=false)]
        public bool? IgnoreJobSummary { get; set; }

        /// <summary>
        /// <para>Specifies whether to ignore the resource configuration information to reduce the response size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ignoreResourceSetting")]
        [Validation(Required=false)]
        public bool? IgnoreResourceSetting { get; set; }

        /// <summary>
        /// <para>The source IP address, which is used to match the input source address of the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.1.100</para>
        /// </summary>
        [NameInMap("srcIp")]
        [Validation(Required=false)]
        public string SrcIp { get; set; }

        /// <summary>
        /// <para>The source port, which is used together with srcIp for an exact match of the connection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>54321</para>
        /// </summary>
        [NameInMap("srcPort")]
        [Validation(Required=false)]
        public string SrcPort { get; set; }

    }

}
