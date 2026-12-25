// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class ExpandCacheDiskRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-000eg44nmxbsfwbvq***</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The internal device name of the cache disk. You can call the DescribeGatewayCaches operation to query the internal device name of the cache disk.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/dev/vdb</para>
        /// </summary>
        [NameInMap("LocalFilePath")]
        [Validation(Required=false)]
        public string LocalFilePath { get; set; }

        /// <summary>
        /// <para>The capacity of the cache disk after it is scaled out. Unit: GB. The following requirements must be met:</para>
        /// <list type="bullet">
        /// <item><description>The capacity of the cache disk after it is scaled out cannot be smaller than the original capacity. You cannot scale in a cache disk.</description></item>
        /// <item><description>The maximum capacity of a cache disk for a Basic gateway is 4 TB. The maximum capacity of a cache disk for a Medium gateway is 8 TB. The maximum capacity of a cache disk for an Enhanced or Performance gateway is 32 TB.</description></item>
        /// <item><description>The minimum capacity of a cache disk for a file gateway is 40 GB. The minimum capacity of a cache disk for an iSCSI gateway is 20 GB.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>101</para>
        /// </summary>
        [NameInMap("NewSizeInGB")]
        [Validation(Required=false)]
        public int? NewSizeInGB { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
