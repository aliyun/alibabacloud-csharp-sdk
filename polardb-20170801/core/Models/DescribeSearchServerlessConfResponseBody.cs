// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class DescribeSearchServerlessConfResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the PolarDB primary cluster to which the Search cluster belongs. This corresponds to the DBClusterId parameter in the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pc-bp10gr51qasnl****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The ID of the Search cluster queried through the association with the PolarDB primary cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>psc-2zeibw6eox3m****</para>
        /// </summary>
        [NameInMap("DBSearchClusterId")]
        [Validation(Required=false)]
        public string DBSearchClusterId { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used to locate the request. This is not a background task ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5E71541A-6007-4DCC-A38A-F872C31FEB45</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The upper limit of additional elastic PCUs per node, in PCUs. This value does not include defined specifications. If the feature is enabled, this value indicates the current saved upper limit of additional elastic PCUs. If the feature is disabled, this value indicates the maximum allowed additional elastic PCUs for the instance, which serves as a reference for enabling the feature. A non-zero value does not indicate that the feature is enabled. Use TraditionalScaleMaxThreshold to validate the upper limit setting during modification.</para>
        /// 
        /// <b>Example:</b>
        /// <para>16</para>
        /// </summary>
        [NameInMap("ScaleMax")]
        [Validation(Required=false)]
        public string ScaleMax { get; set; }

        /// <summary>
        /// <para>The lower limit of additional elastic PCUs per node, in PCUs. This value does not include defined specifications. If the feature is enabled, this value indicates the current saved lower limit of additional elastic PCUs. If the feature is disabled, this value is 0. You cannot determine whether the feature is enabled based solely on this value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("ScaleMin")]
        [Validation(Required=false)]
        public string ScaleMin { get; set; }

        /// <summary>
        /// <para>The current saved CPU scale-up threshold of Search, in percentage. This field may not be returned if the feature is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80</para>
        /// </summary>
        [NameInMap("ServerlessRuleCpuEnlargeThreshold")]
        [Validation(Required=false)]
        public int? ServerlessRuleCpuEnlargeThreshold { get; set; }

        /// <summary>
        /// <para>The current saved CPU scale-down threshold of Search, in percentage. This field may not be returned if the feature is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("ServerlessRuleCpuShrinkThreshold")]
        [Validation(Required=false)]
        public int? ServerlessRuleCpuShrinkThreshold { get; set; }

        /// <summary>
        /// <para>The current saved elastic sensitivity of Search. Valid values: normal: Standard. flexible: Sensitive. This field may not be returned if the feature is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>normal</para>
        /// </summary>
        [NameInMap("ServerlessRuleMode")]
        [Validation(Required=false)]
        public string ServerlessRuleMode { get; set; }

        /// <summary>
        /// <para>The enabling status of Search Serverless. A value of 1 indicates that the feature is enabled. A value of 0 indicates that the feature is disabled or not enabled. This field does not indicate the current PCU usage or the execution status of background tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Switchs")]
        [Validation(Required=false)]
        public string Switchs { get; set; }

        /// <summary>
        /// <para>The maximum allowed additional elastic PCUs for the current instance, in PCUs. This value does not include defined specifications. This value is returned regardless of whether the feature is enabled or disabled. It is used to validate ScaleMax and does not represent the current configuration value or actual usage. The value is dynamically determined based on global configurations, customer UID policies, and instance configurations. Instance configurations have the highest priority.</para>
        /// 
        /// <b>Example:</b>
        /// <para>28</para>
        /// </summary>
        [NameInMap("TraditionalScaleMaxThreshold")]
        [Validation(Required=false)]
        public string TraditionalScaleMaxThreshold { get; set; }

    }

}
