// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class UpdateGatewayBlockVolumeRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable Challenge-Handshake Authentication Protocol (CHAP) authentication for the iSCSI volume. Inbound CHAP is supported. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>false (default): CHAP authentication is disabled.</description></item>
        /// <item><description>true: CHAP authentication is enabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ChapEnabled")]
        [Validation(Required=false)]
        public bool? ChapEnabled { get; set; }

        /// <summary>
        /// <para>The password for inbound CHAP authentication when CHAP authentication is enabled for the iSCSI volume. The password must be 12 to 16 characters in length and can contain letters, digits, and the following special characters: !, @, #, $, %, ^, &amp;, and *.</para>
        /// <remarks>
        /// <para>This parameter is invalid when CHAP authentication is disabled.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ChapInPassword</para>
        /// </summary>
        [NameInMap("ChapInPassword")]
        [Validation(Required=false)]
        public string ChapInPassword { get; set; }

        /// <summary>
        /// <para>The username for inbound CHAP authentication when CHAP authentication is enabled for the iSCSI volume. The username must be 1 to 32 characters in length and can contain letters and digits.</para>
        /// <remarks>
        /// <para>This parameter is invalid when CHAP authentication is disabled.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>user</para>
        /// </summary>
        [NameInMap("ChapInUser")]
        [Validation(Required=false)]
        public string ChapInUser { get; set; }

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
        /// <para>The index ID. You can call the DescribeGatewayBlockVolumes operation to query the index ID.</para>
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

        /// <summary>
        /// <para>The size of the block volume. Unit: GB. Valid values: 1 to 262144. Default value: 100.</para>
        /// <remarks>
        /// <para>This parameter is invalid when recovery is enabled.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Size")]
        [Validation(Required=false)]
        public long? Size { get; set; }

    }

}
