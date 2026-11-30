// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class ModifyControlStrategyRequest : TeaModel {
        /// <summary>
        /// <para>The list of security alert rules.</para>
        /// </summary>
        [NameInMap("ControlStrategyList")]
        [Validation(Required=false)]
        public List<ModifyControlStrategyRequestControlStrategyList> ControlStrategyList { get; set; }
        public class ModifyControlStrategyRequestControlStrategyList : TeaModel {
            /// <summary>
            /// <para>The name of the API operation, which is the same as <b>ProductCode</b>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ID_PRO</para>
            /// </summary>
            [NameInMap("ApiName")]
            [Validation(Required=false)]
            public string ApiName { get; set; }

            /// <summary>
            /// <para>The rule configuration type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>QPS</b>: The QPS is greater than the threshold.</description></item>
            /// <item><description><b>SUCCESS_RATE_5_MIN</b>: The success rate in the last 5 minutes is less than the threshold.</description></item>
            /// <item><description><b>RESP_TIME_5_MIN</b>: The average response time in the last 5 minutes is greater than the threshold.</description></item>
            /// <item><description><b>AMOUNT_RISE</b>: The period-over-period increase in call volume is greater than the threshold.</description></item>
            /// <item><description><b>AMOUNT_FALL</b>: The period-over-period decrease in call volume is less than the threshold.</description></item>
            /// <item><description><b>PASSED_RATE_1_HOUR</b>: The verification consistency rate in the last hour is less than the threshold.</description></item>
            /// <item><description><b>PARAM_ERROR_RATE_1_HOUR</b>: The parameter error rate in the last hour is greater than the threshold.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS_RATE_5_MIN</para>
            /// </summary>
            [NameInMap("BizType")]
            [Validation(Required=false)]
            public string BizType { get; set; }

            /// <summary>
            /// <para>The ID of the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>38</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public long? Id { get; set; }

            /// <summary>
            /// <para>The status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>disabled</b>: Disabled.</description></item>
            /// <item><description><b>normal</b>: Enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The alert threshold of the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.9</para>
            /// </summary>
            [NameInMap("Threshold")]
            [Validation(Required=false)]
            public double? Threshold { get; set; }

        }

        /// <summary>
        /// <para>The product type. Currently, only <b>ANT_CLOUD_AUTH</b> (Financial-grade ID Verification) is supported. All other types are retired.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ANT_CLOUD_AUTH</para>
        /// </summary>
        [NameInMap("ProductType")]
        [Validation(Required=false)]
        public string ProductType { get; set; }

        /// <summary>
        /// <para>The region ID of the Smart Access Gateway instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
