// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DeleteGatewayBlockVolumesRequest : TeaModel {
        /// <summary>
        /// <para>The gateway ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-000eg44nmxbsfwb***</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The index ID. You can call the DescribeGatewayBlockVolumes operation to obtain the index ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NFSalex-gx***</para>
        /// </summary>
        [NameInMap("IndexId")]
        [Validation(Required=false)]
        public string IndexId { get; set; }

        /// <summary>
        /// <para>Specifies whether to delete the source data. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: Deletes the data in the OSS bucket on Alibaba Cloud when the block gateway volume is deleted. Proceed with caution.</para>
        /// </description></item>
        /// <item><description><para>false: Does not delete the data in the OSS bucket on Alibaba Cloud when the block gateway volume is deleted.
        /// Default value: false.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsSourceDeletion")]
        [Validation(Required=false)]
        public bool? IsSourceDeletion { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
