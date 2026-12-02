// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeServiceMeshAdditionalStatusRequest : TeaModel {
        /// <summary>
        /// <para>The check mode of the service mesh. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>normal</c>: Checks the status of only the API Server load balancing, Pilot load balancing, audit logs, and Logtail installation on the data plane.</para>
        /// </description></item>
        /// <item><description><para>full: Checks the items in <c>normal</c> mode and the status of control plane logs, access logs, the service mesh security group, and the API Server EIP.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>full</para>
        /// </summary>
        [NameInMap("CheckMode")]
        [Validation(Required=false)]
        public string CheckMode { get; set; }

        /// <summary>
        /// <para>The ID of the ASM instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ca04bc38979214bf2882be79d39b4****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

    }

}
