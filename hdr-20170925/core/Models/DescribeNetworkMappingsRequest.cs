// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeNetworkMappingsRequest : TeaModel {
        /// <summary>
        /// <para>The vSwitch mapping ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nm-000000000001</para>
        /// </summary>
        [NameInMap("NetworkMappingId")]
        [Validation(Required=false)]
        public string NetworkMappingId { get; set; }

        /// <summary>
        /// <para>The site pair ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>s-0007l1j3pd3vpljjlpv3</para>
        /// </summary>
        [NameInMap("SitePairId")]
        [Validation(Required=false)]
        public string SitePairId { get; set; }

        /// <summary>
        /// <para>The resource mapping type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>DR: Production to disaster recovery.</description></item>
        /// <item><description>DRILL: Production to drill.</description></item>
        /// <item><description>PRODUCT: Non-cloud to Alibaba Cloud.
        /// Default value: DR.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DR</para>
        /// </summary>
        [NameInMap("SiteScopeType")]
        [Validation(Required=false)]
        public string SiteScopeType { get; set; }

        /// <summary>
        /// <para>The zone mapping ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zm-000zdtbvh5vnhdbbdhnv</para>
        /// </summary>
        [NameInMap("ZoneMappingId")]
        [Validation(Required=false)]
        public string ZoneMappingId { get; set; }

    }

}
