// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeGatewayClassesResponseBody : TeaModel {
        /// <summary>
        /// <para>The gateway editions. The gateway specifications are separated by commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Basic: the Basic edition</description></item>
        /// <item><description>Standard: the Standard edition</description></item>
        /// <item><description>Enhanced: the Enhanced edition</description></item>
        /// <item><description>Advanced: the Performance Optimized edition</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Basic,Standard,Enhanced,Advanced</para>
        /// </summary>
        [NameInMap("Classes")]
        [Validation(Required=false)]
        public string Classes { get; set; }

        /// <summary>
        /// <para>The status code. The status code 200 indicates that the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The description of the request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EC3D33E5-0F6B-4D1B-9B35-59A71EB3FA50</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
