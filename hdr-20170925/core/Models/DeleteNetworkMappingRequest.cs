// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DeleteNetworkMappingRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the network mapping.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nm-000lzfxh3rh93zxxz39h</para>
        /// </summary>
        [NameInMap("NetworkMappingId")]
        [Validation(Required=false)]
        public string NetworkMappingId { get; set; }

        /// <summary>
        /// <para>The ID of the site pair.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>s-0007l1j3pd3vpljjlpv3</para>
        /// </summary>
        [NameInMap("SitePairId")]
        [Validation(Required=false)]
        public string SitePairId { get; set; }

        /// <summary>
        /// <para>PRODUCT: non-cloud to aliyun, DR: product site on aliyun, also disaster site, DRILL</para>
        /// 
        /// <b>Example:</b>
        /// <para>DR</para>
        /// </summary>
        [NameInMap("SiteScopeType")]
        [Validation(Required=false)]
        public string SiteScopeType { get; set; }

    }

}
