// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class CreateGatewayCacheDiskRequest : TeaModel {
        /// <summary>
        /// <para>The type of the cache disk. Only ESSDs are supported. Set the value to cloud_essd.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud_essd</para>
        /// </summary>
        [NameInMap("CacheDiskCategory")]
        [Validation(Required=false)]
        public string CacheDiskCategory { get; set; }

        /// <summary>
        /// <para>The capacity of the cache disk. Unit: GB. The capacity requirements for the cache disk are as follows:</para>
        /// <list type="bullet">
        /// <item><description>For a Basic Edition gateway, the cache disk capacity ranges from 40 GB to 4,096 GB.</description></item>
        /// <item><description>For a Standard Edition gateway, the cache disk capacity ranges from 40 GB to 8,192 GB.</description></item>
        /// <item><description>For an Enhanced Edition or Performance Edition gateway, the cache disk capacity ranges from 40 GB to 32,768 GB.</description></item>
        /// <item><description>If CacheDiskCategory is set to cloud_essd and PerformanceLevel is set to PL2, the minimum cache disk capacity is 461 GB.</description></item>
        /// <item><description>If CacheDiskCategory is set to cloud_essd and PerformanceLevel is set to PL3, the minimum cache disk capacity is 1,261 GB.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("CacheDiskSizeInGB")]
        [Validation(Required=false)]
        public long? CacheDiskSizeInGB { get; set; }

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
        /// <para>The performance level of the ESSD. This parameter is required when CacheDiskCategory is set to cloud_essd. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PL1</description></item>
        /// <item><description>PL2</description></item>
        /// <item><description>PL3</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PL1</para>
        /// </summary>
        [NameInMap("PerformanceLevel")]
        [Validation(Required=false)]
        public string PerformanceLevel { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
