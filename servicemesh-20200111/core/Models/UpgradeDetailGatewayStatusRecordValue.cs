// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class UpgradeDetailGatewayStatusRecordValue : TeaModel {
        /// <summary>
        /// <para>The upgrade status of the ASM gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>upgrading</c>: The gateway is being upgraded.</para>
        /// </description></item>
        /// <item><description><para><c>pending</c>: The upgrade is pending.</para>
        /// </description></item>
        /// <item><description><para><c>finished</c>: The upgrade is complete.</para>
        /// </description></item>
        /// <item><description><para><c>notStart</c>: The upgrade has not started.</para>
        /// </description></item>
        /// <item><description><para><c>failed</c>: The upgrade failed.</para>
        /// </description></item>
        /// <item><description><para><c>unknown</c>: The status is unknown.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>upgrading</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The additional status information about the ASM gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The version of the ASM gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.9.7</para>
        /// </summary>
        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
