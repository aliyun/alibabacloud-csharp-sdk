// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeGatewaySMBSecurityStrategyResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code. A status code of 200 indicates that the request is successful.</para>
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
        /// <para>395B1136-982E-4F95-BDCE-7323FFEF499E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The security level. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ClientNegotiated: Client negotiation.</description></item>
        /// <item><description>EnforceSigning: Enforced signing.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ClientNegotiated</para>
        /// </summary>
        [NameInMap("SecurityStrategy")]
        [Validation(Required=false)]
        public string SecurityStrategy { get; set; }

        /// <summary>
        /// <para>The SMB encryption level. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ClientNegotiated: Client negotiation.</description></item>
        /// <item><description>EnforceEncryption: Enforced encryption (AES-128-CCM).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ClientNegotiated</para>
        /// </summary>
        [NameInMap("SmbEncryptStrategy")]
        [Validation(Required=false)]
        public string SmbEncryptStrategy { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: Successful.</para>
        /// </description></item>
        /// <item><description><para>false: Failed.</para>
        /// </description></item>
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
