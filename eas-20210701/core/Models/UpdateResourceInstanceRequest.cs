// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eas20210701.Models
{
    public class UpdateResourceInstanceRequest : TeaModel {
        /// <summary>
        /// <para>Updates the scheduling behavior of machine instances in a dedicated resource group. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Uncordon: Allows services to be scheduled to this instance.</description></item>
        /// <item><description>Cordon: Prevents services from being scheduled to this instance.</description></item>
        /// <item><description>Drain: Evicts service instances that are already scheduled to this instance.</description></item>
        /// <item><description>ResizeDisk: Expands the system cloud disk.</description></item>
        /// <item><description>UpgradeDiskPerformanceLevel: Upgrades the performance level (PL) of the system cloud disk.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cordon</para>
        /// </summary>
        [NameInMap("Action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>The performance level (PL) of the system cloud disk after the upgrade. This parameter takes effect only when Action is set to UpgradeDiskPerformanceLevel.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PL2</para>
        /// </summary>
        [NameInMap("NewDiskPerformanceLevel")]
        [Validation(Required=false)]
        public string NewDiskPerformanceLevel { get; set; }

        /// <summary>
        /// <para>The size of the system cloud disk after expansion. Unit: GiB. This parameter takes effect only when Action is set to ResizeDisk.</para>
        /// 
        /// <b>Example:</b>
        /// <para>500</para>
        /// </summary>
        [NameInMap("NewDiskSize")]
        [Validation(Required=false)]
        public string NewDiskSize { get; set; }

        /// <summary>
        /// <para>The reason for the operation. This parameter takes effect only when Action is set to Cordon or Drain.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Node maintenance</para>
        /// </summary>
        [NameInMap("Reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

    }

}
