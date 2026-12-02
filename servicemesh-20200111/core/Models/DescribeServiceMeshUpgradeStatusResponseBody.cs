// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeServiceMeshUpgradeStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11fd0027-c27e-41bb-a565-75583054****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The details of the upgrade status.</para>
        /// </summary>
        [NameInMap("UpgradeDetail")]
        [Validation(Required=false)]
        public DescribeServiceMeshUpgradeStatusResponseBodyUpgradeDetail UpgradeDetail { get; set; }
        public class DescribeServiceMeshUpgradeStatusResponseBodyUpgradeDetail : TeaModel {
            /// <summary>
            /// <para>The number of gateways that are upgraded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("FinishedGatewaysNum")]
            [Validation(Required=false)]
            public long? FinishedGatewaysNum { get; set; }

            /// <summary>
            /// <para>The status records of the ASM gateways.</para>
            /// </summary>
            [NameInMap("GatewayStatusRecord")]
            [Validation(Required=false)]
            public Dictionary<string, UpgradeDetailGatewayStatusRecordValue> GatewayStatusRecord { get; set; }

            /// <summary>
            /// <para>The status of the ASM instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>running: The instance is running.</para>
            /// </description></item>
            /// <item><description><para><c>upgrading</c>: The instance is being upgraded.</para>
            /// </description></item>
            /// <item><description><para><c>upgrading_failed</c>: The upgrade failed.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>running</para>
            /// </summary>
            [NameInMap("MeshStatus")]
            [Validation(Required=false)]
            public string MeshStatus { get; set; }

            /// <summary>
            /// <para>The total number of gateways.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("TotalGatewaysNum")]
            [Validation(Required=false)]
            public long? TotalGatewaysNum { get; set; }

        }

    }

}
