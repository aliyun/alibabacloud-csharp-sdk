// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class DescribeAdviceServiceEnabledResponseBody : TeaModel {
        /// <summary>
        /// <para>The message about the call result. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Success</b>: The request is successful. </description></item>
        /// <item><description>Other values: The specific error message returned when an exception occurs.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[Advisor] Advisor feature is not available for instance: am-2ze0vp0j6t3to****</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E031AABF-BD56-5966-A063-4283EF18DB45</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the advice service is enabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>True</b>: Enabled. </description></item>
        /// <item><description><b>False</b>: Disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>False</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public bool? Result { get; set; }

    }

}
