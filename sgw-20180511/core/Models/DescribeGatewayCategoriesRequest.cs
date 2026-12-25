// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeGatewayCategoriesRequest : TeaModel {
        /// <summary>
        /// <remarks>
        /// <para>Notice: </para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is required.</description></item>
        /// </list>
        /// </notice>
        /// 
        /// <para>The location of the gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Cloud: an online gateway.</description></item>
        /// <item><description>On_Premise: an on-premises gateway.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>On_Premise</para>
        /// </summary>
        [NameInMap("GatewayLocation")]
        [Validation(Required=false)]
        public string GatewayLocation { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
