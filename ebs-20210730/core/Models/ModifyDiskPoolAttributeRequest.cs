// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ebs20210730.Models
{
    public class ModifyDiskPoolAttributeRequest : TeaModel {
        /// <summary>
        /// <para>The client token that uniquely identifies the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-42665544****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The ID of the disk pool.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dp-xxxx</para>
        /// </summary>
        [NameInMap("DiskPoolId")]
        [Validation(Required=false)]
        public string DiskPoolId { get; set; }

        /// <summary>
        /// <para>The name of the disk pool.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("DiskPoolName")]
        [Validation(Required=false)]
        public string DiskPoolName { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic capacity expansion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableAutoExpand")]
        [Validation(Required=false)]
        public bool? EnableAutoExpand { get; set; }

        /// <summary>
        /// <para>The expansion step for automatic capacity expansion. The expanded capacity equals the total capacity of the disk pool multiplied by the expansion step. Valid values: 0.1 to 1, which indicates 10% to 100%.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.1</para>
        /// </summary>
        [NameInMap("ExpandTargetThreshold")]
        [Validation(Required=false)]
        public double? ExpandTargetThreshold { get; set; }

        /// <summary>
        /// <para>The percentage of remaining capacity in the disk pool that triggers automatic expansion. When the remaining capacity percentage is less than or equal to this threshold, automatic expansion is triggered. Valid values: 0.1 to 0.5, which indicates 10% to 50%.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.2</para>
        /// </summary>
        [NameInMap("ExpandTriggerFreeThreshold")]
        [Validation(Required=false)]
        public double? ExpandTriggerFreeThreshold { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
