// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dds20151201.Models
{
    public class TransformDBInstanceToEcsRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable automatic payment for the order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Enables automatic payment for the order.</description></item>
        /// <item><description><b>false</b>: Requires manual payment for the order.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Default value: <b>true</b>.</para>
        /// </remarks>
        /// <remarks>
        /// <para>The migration order for a pay-as-you-go instance is a zero-amount order and automatic payment is always applied. This parameter does not take effect.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AutoPay")]
        [Validation(Required=false)]
        public bool? AutoPay { get; set; }

        /// <summary>
        /// <para>Specifies whether to use a coupon. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>default</b>: The default coupon.</description></item>
        /// <item><description><b>youhuiquan_promotion_option_id_for_blank</b>: No coupon is used.</description></item>
        /// <item><description>Other values: A custom coupon.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>youhuiquan_promotion_option_id_for_blank</para>
        /// </summary>
        [NameInMap("CouponNo")]
        [Validation(Required=false)]
        public string CouponNo { get; set; }

        /// <summary>
        /// <para>The ID of the local disk instance to be migrated.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dds-2zeb2d64cb46xxxx</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>The target cloud disk storage type after migration. Valid values: <b>cloud_essd1</b> and <b>cloud_auto</b>.</para>
        /// <remarks>
        /// <para>If this parameter is not specified, the system automatically selects a value. If instance storage capacity of the original instance is less than 40 GB, the default value is <b>cloud_essd1</b>. Otherwise, the default value is <b>cloud_auto</b>. If <b>cloud_auto</b> is selected, instance storage capacity must be at least 40 GB.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cloud_auto</para>
        /// </summary>
        [NameInMap("DBInstanceStorageType")]
        [Validation(Required=false)]
        public string DBInstanceStorageType { get; set; }

        /// <summary>
        /// <para>The effective period of the configuration change. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Immediately</b>: Default value. Takes effect immediately.</description></item>
        /// <item><description><b>MaintainTime</b>: Takes effect during the maintenance window of the instance.</description></item>
        /// <item><description><b>TimePoint</b>: Takes effect at a specified point in time.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Immediately</para>
        /// </summary>
        [NameInMap("EffectiveTime")]
        [Validation(Required=false)]
        public string EffectiveTime { get; set; }

        /// <summary>
        /// <para>The type of the configuration change. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>UPGRADE</b>: Upgrades the configuration.</description></item>
        /// <item><description><b>DOWNGRADE</b>: Downgrades the configuration.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Only pay-as-you-go instances are supported.</para>
        /// </remarks>
        /// <remarks>
        /// <para>Default value: <b>UPGRADE</b>. Cross-architecture migration is processed as an upgrade. Set this parameter to UPGRADE.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>UPGRADE</para>
        /// </summary>
        [NameInMap("OrderType")]
        [Validation(Required=false)]
        public string OrderType { get; set; }

        /// <summary>
        /// <para>Instance storage capacity of the replica set. Unit: GB.</para>
        /// <remarks>
        /// <para>If this parameter is not specified, instance storage capacity of the original instance remains unchanged. The specified value cannot be less than instance storage capacity of the original instance because downgrades are not supported. If the target storage type is <b>cloud_auto</b>, instance storage capacity must be at least 40 GB.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("Storage")]
        [Validation(Required=false)]
        public int? Storage { get; set; }

        /// <summary>
        /// <para>The target instance type for the cloud disk instance after migration. This parameter is required. The value must be a replica set instance type supported by the cloud disk architecture.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mdb.shard.2x.2xlarge.d</para>
        /// </summary>
        [NameInMap("TargetClass")]
        [Validation(Required=false)]
        public string TargetClass { get; set; }

    }

}
