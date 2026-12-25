// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeGatewayTypesRequest : TeaModel {
        /// <summary>
        /// <para>The location of the gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Cloud: a cloud gateway.</description></item>
        /// <item><description>On_Premise: an on-premises gateway.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cloud</para>
        /// </summary>
        [NameInMap("GatewayLocation")]
        [Validation(Required=false)]
        public string GatewayLocation { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
