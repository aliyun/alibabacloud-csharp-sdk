// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateOutboundInternetAddressRequest : TeaModel {
        /// <summary>
        /// <para>The JSON request body. The oldAddressList parameter specifies the list of addresses before the update, which can be obtained by calling ListOutboundInternetAddress. The newAddressList parameter specifies the list of addresses after the update. Addresses can include ports.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;oldAddressList&quot;:[],&quot;newAddressList&quot;:[&quot;data.example.com:443&quot;]}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

    }

}
