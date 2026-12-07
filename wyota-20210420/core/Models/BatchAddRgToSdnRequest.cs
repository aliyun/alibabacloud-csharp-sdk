// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class BatchAddRgToSdnRequest : TeaModel {
        /// <summary>
        /// <para>The workspace ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou+dir-363353****</para>
        /// </summary>
        [NameInMap("OfficeSiteId")]
        [Validation(Required=false)]
        public string OfficeSiteId { get; set; }

        /// <summary>
        /// <para>The region of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("OfficeSiteRegion")]
        [Validation(Required=false)]
        public string OfficeSiteRegion { get; set; }

        /// <summary>
        /// <para>The list of resource group IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;rg-cyo0il2pzge1***&quot;]</para>
        /// </summary>
        [NameInMap("ResourceGroupIdJsonList")]
        [Validation(Required=false)]
        public string ResourceGroupIdJsonList { get; set; }

        /// <summary>
        /// <para>The list of resource group names.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;Test resource group&quot;]</para>
        /// </summary>
        [NameInMap("ResourceGroupNameJsonList")]
        [Validation(Required=false)]
        public string ResourceGroupNameJsonList { get; set; }

    }

}
