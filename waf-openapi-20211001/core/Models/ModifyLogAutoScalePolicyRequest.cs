// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20211001.Models
{
    public class ModifyLogAutoScalePolicyRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable automatic scaling for log storage capacity. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: enables automatic scaling.</description></item>
        /// <item><description><b>false</b>: disables automatic scaling.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ExpandEnabled")]
        [Validation(Required=false)]
        public bool? ExpandEnabled { get; set; }

        /// <summary>
        /// <para>The maximum log storage capacity for automatic scaling. Unit: TB. Valid values: 0.1 to 500. The value can be rounded to one decimal place. This parameter is required when <b>ExpandEnabled</b> is set to <b>true</b>.</para>
        /// <remarks>
        /// <para>Automatic scaling stops when the capacity of the Logstore reaches or exceeds the specified upper limit.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("ExpandMaxCapacityTB")]
        [Validation(Required=false)]
        public double? ExpandMaxCapacityTB { get; set; }

        /// <summary>
        /// <para>The log storage capacity increment for each scaling event. Unit: TB. Valid values: 0.1 to 10. The value can be rounded to one decimal place. This parameter is required when <b>ExpandEnabled</b> is set to <b>true</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.1</para>
        /// </summary>
        [NameInMap("ExpandStepTB")]
        [Validation(Required=false)]
        public double? ExpandStepTB { get; set; }

        /// <summary>
        /// <para>The log usage threshold that triggers automatic scaling. Unit: percentage. Valid values: 50 to 95. This parameter is required when <b>ExpandEnabled</b> is set to <b>true</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>70</para>
        /// </summary>
        [NameInMap("ExpandThresholdPercent")]
        [Validation(Required=false)]
        public int? ExpandThresholdPercent { get; set; }

        /// <summary>
        /// <para>Instance ID of the WAF instance.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/433756.html">DescribeInstance</a> operation to query instance ID of the WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf_v3prepaid_public_cn-***</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The region where the WAF instance resides. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>cn-hangzhou</b>: the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>ap-southeast-1</b>: outside the Chinese mainland.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-dyrdyz****</para>
        /// </summary>
        [NameInMap("ResourceManagerResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceManagerResourceGroupId { get; set; }

    }

}
