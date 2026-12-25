// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class AddSharesToExpressSyncRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the express synchronization group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sync-0001xv7je357xn8tr***</para>
        /// </summary>
        [NameInMap("ExpressSyncId")]
        [Validation(Required=false)]
        public string ExpressSyncId { get; set; }

        /// <summary>
        /// <para>The names of the gateway shares. You can add multiple shares. The value is in JSON format. Example: {&quot;GatewayId1&quot;:&quot;Share1,Share2&quot;,&quot;GatewayId2&quot;:&quot;Share1,Share2&quot;}.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;gw-000gwgp0j3jp8cb3t***&quot;:&quot;share1,share2&quot;,&quot;gw-0001b2otnkdzte62j***&quot;:&quot;weekly&quot;}</para>
        /// </summary>
        [NameInMap("GatewayShares")]
        [Validation(Required=false)]
        public string GatewayShares { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
