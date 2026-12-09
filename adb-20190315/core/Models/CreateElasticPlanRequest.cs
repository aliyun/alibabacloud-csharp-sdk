// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class CreateElasticPlanRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the Data Warehouse Edition cluster.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/129857.html">DescribeDBClusters</a> operation to query the IDs of all Data Warehouse Edition clusters in the specified region.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-bp1d8lbdj22rx****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>Specifies whether the elastic plan takes effect. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b> (default): The elastic plan takes effect.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: The elastic plan does not take effect.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ElasticPlanEnable")]
        [Validation(Required=false)]
        public bool? ElasticPlanEnable { get; set; }

        /// <summary>
        /// <para>The end date of the elastic plan. Format: yyyy-MM-dd.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-12-09</para>
        /// </summary>
        [NameInMap("ElasticPlanEndDay")]
        [Validation(Required=false)]
        public string ElasticPlanEndDay { get; set; }

        /// <summary>
        /// <para>The monthly recurrence of the elastic plan. The value represents the day of the month. Separate multiple days with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1,15,25</para>
        /// </summary>
        [NameInMap("ElasticPlanMonthlyRepeat")]
        [Validation(Required=false)]
        public string ElasticPlanMonthlyRepeat { get; set; }

        /// <summary>
        /// <para>The name of the elastic plan. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>The name must be 2 to 30 characters in length.</description></item>
        /// <item><description>The name can contain uppercase letters, lowercase letters, digits, and underscores (_).</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("ElasticPlanName")]
        [Validation(Required=false)]
        public string ElasticPlanName { get; set; }

        /// <summary>
        /// <para>The number of nodes in the elastic plan.</para>
        /// <list type="bullet">
        /// <item><description><para>If ElasticPlanType is set to <b>worker</b>, you can leave this parameter empty or set it to 0.</para>
        /// </description></item>
        /// <item><description><para>If ElasticPlanType is set to <b>executorcombineworker</b> or <b>executor</b>, you must set this parameter to a value greater than 0.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("ElasticPlanNodeNum")]
        [Validation(Required=false)]
        public int? ElasticPlanNodeNum { get; set; }

        /// <summary>
        /// <para>The start date of the elastic plan. Format: yyyy-MM-dd.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-12-02</para>
        /// </summary>
        [NameInMap("ElasticPlanStartDay")]
        [Validation(Required=false)]
        public string ElasticPlanStartDay { get; set; }

        /// <summary>
        /// <para>The revert time of the elastic plan. Only time frame settings are supported. The interval between the scale-out time and the revert time cannot exceed 24 hours. Format: HH:mm:ss.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10:00:00</para>
        /// </summary>
        [NameInMap("ElasticPlanTimeEnd")]
        [Validation(Required=false)]
        public string ElasticPlanTimeEnd { get; set; }

        /// <summary>
        /// <para>The start time of the scale-out for the elastic plan. Only time frame settings are supported. Format: HH:mm:ss.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>08:00:00</para>
        /// </summary>
        [NameInMap("ElasticPlanTimeStart")]
        [Validation(Required=false)]
        public string ElasticPlanTimeStart { get; set; }

        /// <summary>
        /// <para>The resource type of the elastic plan. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>worker</b>: Independent scaling of elastic I/O resources.</description></item>
        /// <item><description><b>executor</b>: Independent scaling of compute resources.</description></item>
        /// <item><description><b>executorcombineworker</b> (default): Joint scaling of compute and elastic I/O resources at the default ratio.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>To use <b>executorcombineworker</b>, the cluster Milvus version must be 3.1.3.2 or later.</description></item>
        /// <item><description>To use <b>worker</b> or <b>executor</b>, the cluster Milvus version must be 3.1.6.1 or later, and you must submit a ticket to apply for the feature. You can use <b>worker</b> or <b>executor</b> only after the application is approved.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>worker</para>
        /// </summary>
        [NameInMap("ElasticPlanType")]
        [Validation(Required=false)]
        public string ElasticPlanType { get; set; }

        /// <summary>
        /// <para>The weekly recurrence of the elastic plan. Valid values: 0 to 6, which represent Sunday to Saturday. Separate multiple days with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1,2,3,4,5</para>
        /// </summary>
        [NameInMap("ElasticPlanWeeklyRepeat")]
        [Validation(Required=false)]
        public string ElasticPlanWeeklyRepeat { get; set; }

        /// <summary>
        /// <para>The resource specification supported for scale-out in the elastic plan. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>8 cores, 64 GB (default)</description></item>
        /// <item><description>16 cores, 64 GB</description></item>
        /// <item><description>32 cores, 64 GB</description></item>
        /// <item><description>64 cores, 128 GB</description></item>
        /// <item><description>12 cores, 96 GB</description></item>
        /// <item><description>24 cores, 96 GB</description></item>
        /// <item><description>52 cores, 86 GB</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>32 Core 64 GB</para>
        /// </summary>
        [NameInMap("ElasticPlanWorkerSpec")]
        [Validation(Required=false)]
        public string ElasticPlanWorkerSpec { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The name of the resource group.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/466685.html">DescribeDBResourceGroup</a> operation to query the name of the resource group.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>realtime</para>
        /// </summary>
        [NameInMap("ResourcePoolName")]
        [Validation(Required=false)]
        public string ResourcePoolName { get; set; }

    }

}
