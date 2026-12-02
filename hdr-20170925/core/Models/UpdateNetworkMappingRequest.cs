// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class UpdateNetworkMappingRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the disaster recovery site infrastructure. Used for non-cloud disaster recovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>is-0005jzh1nb1tnjhhjnt1</para>
        /// </summary>
        [NameInMap("DrInfrastructureId")]
        [Validation(Required=false)]
        public string DrInfrastructureId { get; set; }

        /// <summary>
        /// <para>The network mapping ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nm-000lzfxh3rh93zxxz39h</para>
        /// </summary>
        [NameInMap("NetworkMappingId")]
        [Validation(Required=false)]
        public string NetworkMappingId { get; set; }

        /// <summary>
        /// <para>The vSwitch ID of the production site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1fzplnv9tjfhp3nd9</para>
        /// </summary>
        [NameInMap("PrimaryNetworkId")]
        [Validation(Required=false)]
        public string PrimaryNetworkId { get; set; }

        /// <summary>
        /// <para>The ID of the production site infrastructure. Used for non-cloud disaster recovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>is-000ycsaug4umgcaacgmu</para>
        /// </summary>
        [NameInMap("ProductInfrastructureId")]
        [Validation(Required=false)]
        public string ProductInfrastructureId { get; set; }

        /// <summary>
        /// <para>The vSwitch ID of the disaster recovery site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-j6cqa0wy6k4uqs0eyok</para>
        /// </summary>
        [NameInMap("SecondaryNetworkId")]
        [Validation(Required=false)]
        public string SecondaryNetworkId { get; set; }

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
        /// <item><description>DR: production to disaster recovery</description></item>
        /// <item><description>DRILL: production to drill</description></item>
        /// <item><description>PRODUCT: non-cloud to Alibaba Cloud
        /// Default value: DR.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DR</para>
        /// </summary>
        [NameInMap("SiteScopeType")]
        [Validation(Required=false)]
        public string SiteScopeType { get; set; }

    }

}
