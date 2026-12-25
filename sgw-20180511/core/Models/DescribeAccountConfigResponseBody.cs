// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeAccountConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code. A value of 200 indicates success, and other status codes indicate errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsSupportClientSideEncryption")]
        [Validation(Required=false)]
        public bool? IsSupportClientSideEncryption { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b>.</para>
        /// </summary>
        [NameInMap("IsSupportElasticGatewayBeta")]
        [Validation(Required=false)]
        public bool? IsSupportElasticGatewayBeta { get; set; }

        /// <summary>
        /// <para>Indicates whether the account supports gateway log monitoring. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Supported.</description></item>
        /// <item><description>false: Not supported.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsSupportGatewayLogging")]
        [Validation(Required=false)]
        public bool? IsSupportGatewayLogging { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsSupportServerSideEncryption")]
        [Validation(Required=false)]
        public bool? IsSupportServerSideEncryption { get; set; }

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
        /// <para>ADBBF2E5-3B01-54D3-B2CA-F09EBD48****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The request result. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The request succeeded.</description></item>
        /// <item><description>false: The request failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
