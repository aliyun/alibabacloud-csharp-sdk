// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Starrocks20221019.Models
{
    public class ModifyDiskNumberRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to automatically pay for all products specified in the Products parameter.</para>
        /// <list type="bullet">
        /// <item><description>true: Automatic payment.</description></item>
        /// <item><description>false: No automatic payment.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("AutoPay")]
        [Validation(Required=false)]
        public bool? AutoPay { get; set; }

        /// <summary>
        /// <para>The disk role to be adjusted for a dual-disk KV compute group. DATA indicates a data cloud disk, and WAL indicates a write-ahead log disk. Omit this parameter for a single-disk compute group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DATA</para>
        /// </summary>
        [NameInMap("DiskRole")]
        [Validation(Required=false)]
        public string DiskRole { get; set; }

        /// <summary>
        /// <para>Specifies whether to restart in fast restart mode. Default value: false.</para>
        /// <list type="bullet">
        /// <item><description>true: Restarts the compute nodes in fast restart mode. The compute nodes are restarted in multiple batches. Nodes within a batch are restarted in parallel, and batches are executed sequentially.</description></item>
        /// <item><description>false: Restarts the compute nodes in rolling restart mode.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("FastMode")]
        [Validation(Required=false)]
        public bool? FastMode { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-b25e21e24388****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The compute group ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ng-3d5ce6454354****</para>
        /// </summary>
        [NameInMap("NodeGroupId")]
        [Validation(Required=false)]
        public string NodeGroupId { get; set; }

        /// <summary>
        /// <para>The coupon ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>youhuiquan_promotion_option_id_for_blank</para>
        /// </summary>
        [NameInMap("PromotionOptionNo")]
        [Validation(Required=false)]
        public string PromotionOptionNo { get; set; }

        /// <summary>
        /// <para>The target number of disks.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("Target")]
        [Validation(Required=false)]
        public int? Target { get; set; }

    }

}
