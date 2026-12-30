// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class CreateElasticPlanRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable <b>proportional elastic scaling for Elastic IO Units (EIUs)</b>.
        /// Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enables the feature. After this feature is enabled, storage resources scale along with compute resources. You cannot specify the target specifications or cron expression.</description></item>
        /// <item><description>false: Disables the feature.<remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is required when Type is set to WORKER. Do not specify this parameter when Type is set to EXECUTOR.</description></item>
        /// <item><description>Each cluster supports only one storage elastic plan with proportional elastic scaling for EIUs enabled. After you enable this type of elastic plan, you cannot enable other storage elastic plans.</description></item>
        /// </list>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AutoScale")]
        [Validation(Required=false)]
        public bool? AutoScale { get; set; }

        /// <summary>
        /// <para>The cron expression that specifies the scaling cycle and scaling time of the elastic plan.</para>
        /// <remarks>
        /// <para>This parameter is required when the Type parameter is set to EXECUTOR.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0 20 14 * * ?</para>
        /// </summary>
        [NameInMap("CronExpression")]
        [Validation(Required=false)]
        public string CronExpression { get; set; }

        /// <summary>
        /// <para>The cluster ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/454250.html">DescribeDBClusters</a> operation to query the cluster ID.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>amv-wz9509beptiz****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The name of the elastic plan.</para>
        /// <remarks>
        /// <para>The name must be 2 to 30 characters in length. It must start with a letter and can contain only letters, digits, and underscores (_).</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("ElasticPlanName")]
        [Validation(Required=false)]
        public string ElasticPlanName { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the elastic plan immediately after it is created.
        /// Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enables the elastic plan immediately.</description></item>
        /// <item><description>false: Does not enable the elastic plan.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>The end time.</para>
        /// <remarks>
        /// <para>Specify the time in the yyyy-MM-ddTHH:mm:ssZ format.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2025-01-01T12:01:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The name of the resource group.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If you want to create an elastic plan for an Interactive resource group (that is, an elastic plan for compute resources), you must specify the resource group name. If you want to create an elastic plan for Elastic IO Units (EIUs), you do not need to specify the resource group name.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>You can call the <a href="https://help.aliyun.com/document_detail/459446.html">DescribeDBResourceGroup</a> operation to query the resource group name of a specified cluster.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("ResourceGroupName")]
        [Validation(Required=false)]
        public string ResourceGroupName { get; set; }

        /// <summary>
        /// <para>The start time.</para>
        /// <remarks>
        /// <para>Specify the time in the yyyy-MM-ddTHH:mm:ssZ format.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2022-01-01T12:01:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The target specifications.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is required unless the elastic resource type is <b>Elastic IO Unit (EIU) elastic plan</b> and <b>proportional default scaling for EIUs</b> is enabled.</description></item>
        /// <item><description>You can call the <a href="https://help.aliyun.com/document_detail/601278.html">DescribeElasticPlanSpecifications</a> operation to query the supported scaling specifications for elastic plans.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>32ACU</para>
        /// </summary>
        [NameInMap("TargetSize")]
        [Validation(Required=false)]
        public string TargetSize { get; set; }

        /// <summary>
        /// <para>The type of the elastic plan.
        /// Valid values:</para>
        /// <list type="bullet">
        /// <item><description>EXECUTOR: Interactive resource group, which indicates compute resources.</description></item>
        /// <item><description>WORKER: Elastic IO Units (EIUs).</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EXECUTOR</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
