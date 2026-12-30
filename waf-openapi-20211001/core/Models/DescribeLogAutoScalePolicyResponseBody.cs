// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20211001.Models
{
    public class DescribeLogAutoScalePolicyResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether automatic capacity expansion for logs is enabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: enabled.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: disabled.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ExpandEnabled")]
        [Validation(Required=false)]
        public bool? ExpandEnabled { get; set; }

        /// <summary>
        /// <para>The maximum capacity for automatic log expansion. Unit: TB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("ExpandMaxCapacityTB")]
        [Validation(Required=false)]
        public double? ExpandMaxCapacityTB { get; set; }

        /// <summary>
        /// <para>The log capacity increment for each expansion. Unit: TB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.1</para>
        /// </summary>
        [NameInMap("ExpandStepTB")]
        [Validation(Required=false)]
        public double? ExpandStepTB { get; set; }

        /// <summary>
        /// <para>The log usage threshold that triggers capacity expansion. Unit: percentage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>95</para>
        /// </summary>
        [NameInMap("ExpandThresholdPercent")]
        [Validation(Required=false)]
        public int? ExpandThresholdPercent { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0C4ADFD4-5B7D-591D-A607-A45C*****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
