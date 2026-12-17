// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class AddPipelineRequest : TeaModel {
        /// <summary>
        /// <para>The name of the MPS queue. The maximum length is 128 bytes.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-pipeline</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The MNS notification configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Topic&quot;:&quot;mts-topic-1&quot;}</para>
        /// </summary>
        [NameInMap("NotifyConfig")]
        [Validation(Required=false)]
        public string NotifyConfig { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AliyunMTSDefaultRole</para>
        /// </summary>
        [NameInMap("Role")]
        [Validation(Required=false)]
        public string Role { get; set; }

        /// <summary>
        /// <para>The type of the MPS queue. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Boost</b>: Boost transcoding.</description></item>
        /// <item><description><b>Standard</b>: Standard MPS queue.</description></item>
        /// <item><description><b>NarrowBandHDV2</b>: Narrowband HD 2.0.</description></item>
        /// <item><description><b>AIVideoCover</b>: Intelligent snapshot.</description></item>
        /// <item><description><b>AIVideoTag</b>: Video tagging (supported in the China (Shanghai), China (Beijing), and China (Hangzhou) regions).</description></item>
        /// </list>
        /// <para>Default value: <b>Standard</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Standard</para>
        /// </summary>
        [NameInMap("Speed")]
        [Validation(Required=false)]
        public string Speed { get; set; }

        /// <summary>
        /// <para>The level of the MPS queue. Valid values: <b>[1,3]</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SpeedLevel")]
        [Validation(Required=false)]
        public long? SpeedLevel { get; set; }

    }

}
