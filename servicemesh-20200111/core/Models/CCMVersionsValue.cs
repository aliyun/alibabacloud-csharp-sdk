// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class CCMVersionsValue : TeaModel {
        /// <summary>
        /// <para>The cause of the query failure. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>time_out</c>: Timeout.</para>
        /// </description></item>
        /// <item><description><para><c>failed</c>: Failure.</para>
        /// </description></item>
        /// <item><description><para><c>Empty string</c>: Normal.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>time_out</para>
        /// </summary>
        [NameInMap("QueryState")]
        [Validation(Required=false)]
        public string QueryState { get; set; }

        /// <summary>
        /// <para>The CCM version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v2.0.1</para>
        /// </summary>
        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

        /// <summary>
        /// <para>Indicates whether graceful shutdown of CLB is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("SLBGracefulDrainSupported")]
        [Validation(Required=false)]
        public bool? SLBGracefulDrainSupported { get; set; }

        /// <summary>
        /// <para>The data plane cluster instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cfbb81b9b51a44b299349xxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The additional information when the query fails. This parameter is empty when the query succeeds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>timeout error</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>Indicates whether graceful shutdown of CLB is supported.</para>
        /// </summary>
        [NameInMap("SLBGracefulDrainSupport")]
        [Validation(Required=false)]
        [Obsolete]
        public bool? SLBGracefulDrainSupport { get; set; }

    }

}
