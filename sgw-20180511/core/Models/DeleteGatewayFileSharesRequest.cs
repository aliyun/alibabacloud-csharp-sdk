// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DeleteGatewayFileSharesRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to force delete the file share. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: Force deletes the file share even if data synchronization is incomplete. Use this option with caution.</para>
        /// </description></item>
        /// <item><description><para>false (default): Does not delete the file share if data synchronization is incomplete.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Force")]
        [Validation(Required=false)]
        public bool? Force { get; set; }

        /// <summary>
        /// <para>The ID of the gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-000eg44nmxbsfwbv****</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The ID of the file share. You can call the DescribeGatewayFileShares operation to query the IDs of file shares.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NFSalex***</para>
        /// </summary>
        [NameInMap("IndexId")]
        [Validation(Required=false)]
        public string IndexId { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
