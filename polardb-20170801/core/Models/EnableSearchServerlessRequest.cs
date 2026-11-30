// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class EnableSearchServerlessRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the parent PolarDB primary cluster. This ID is used to locate the associated Search cluster and is not the Search cluster ID. This operation only manages Search and does not synchronize with DB Serverless.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pc-bp10gr51qasnl****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The upper limit of additional elastic resources per Search node, in PCUs. This limit does not include the defined specifications. The value must be a non-negative number and a multiple of 0.5, not less than ScaleMin, and not greater than the TraditionalScaleMaxThreshold value returned by DescribeSearchServerlessConf. You must specify this parameter together with ScaleMin. If both are set to 0, the enabling operation is not performed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>16</para>
        /// </summary>
        [NameInMap("ScaleMax")]
        [Validation(Required=false)]
        public string ScaleMax { get; set; }

        /// <summary>
        /// <para>The lower limit of additional elastic resources per Search node, in PCUs. This limit does not include the defined specifications. The value must be a non-negative number and a multiple of 0.5, and cannot be greater than ScaleMax. You must specify this parameter together with ScaleMax. If both are set to 0, the enabling operation is not performed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("ScaleMin")]
        [Validation(Required=false)]
        public string ScaleMin { get; set; }

        /// <summary>
        /// <para>The CPU scale-up threshold, in percentage. The value must be an integer from 0 to 100. The value must be at least 30 percentage points higher than the CPU scale-down threshold. If you do not specify this parameter, the default configurations of the Search enabling flow are used, and the default value is 80. The threshold is evaluated based on the elastic rule window and does not indicate that the scale-up is completed immediately after the threshold is reached.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80</para>
        /// </summary>
        [NameInMap("ServerlessRuleCpuEnlargeThreshold")]
        [Validation(Required=false)]
        public int? ServerlessRuleCpuEnlargeThreshold { get; set; }

        /// <summary>
        /// <para>The CPU scale-down threshold, in percentage. The value must be an integer from 0 to 100. The value must be at least 30 percentage points lower than the CPU scale-up threshold. If you do not specify this parameter, the default configurations of the Search enabling flow are used, and the default value is 50. The threshold is evaluated based on the elastic rule window and does not indicate that the scale-down is completed immediately after the threshold is reached.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("ServerlessRuleCpuShrinkThreshold")]
        [Validation(Required=false)]
        public int? ServerlessRuleCpuShrinkThreshold { get; set; }

        /// <summary>
        /// <para>The elastic sensitivity of Search. Valid values: normal (standard) and flexible (sensitive). If you do not specify this parameter, the default configurations of the Search enabling flow are used. This value is saved independently of the database and is not subject to automatic synchronization with the database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>normal</para>
        /// </summary>
        [NameInMap("ServerlessRuleMode")]
        [Validation(Required=false)]
        public string ServerlessRuleMode { get; set; }

    }

}
