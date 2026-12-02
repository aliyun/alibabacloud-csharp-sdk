// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class CreateNetworkMappingRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the production site infrastructure. Used for non-cloud disaster recovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>is-000ycsaug4umgcaacgmu</para>
        /// </summary>
        [NameInMap("PrimaryInfrastructureId")]
        [Validation(Required=false)]
        public string PrimaryInfrastructureId { get; set; }

        /// <summary>
        /// <para>The ID of the production site vSwitch.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1fzplnv9tjfhp3nd9</para>
        /// </summary>
        [NameInMap("PrimaryNetworkId")]
        [Validation(Required=false)]
        public string PrimaryNetworkId { get; set; }

        /// <summary>
        /// <para>The ID of the disaster recovery site infrastructure. Used for non-cloud disaster recovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>is-0005jzh1nb1tnjhhjnt1</para>
        /// </summary>
        [NameInMap("SecondaryInfrastructureId")]
        [Validation(Required=false)]
        public string SecondaryInfrastructureId { get; set; }

        /// <summary>
        /// <para>The ID of the disaster recovery site vSwitch.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-j6cqa0wy6k4uqs0eyok</para>
        /// </summary>
        [NameInMap("SecondaryNetworkId")]
        [Validation(Required=false)]
        public string SecondaryNetworkId { get; set; }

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
        /// <para>The resource mapping type. Valid values: DR: from production to disaster recovery; DRILL: from production to drill; PRODUCT: from non-cloud to Alibaba Cloud. Default value: DR.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DR</para>
        /// </summary>
        [NameInMap("SiteScopeType")]
        [Validation(Required=false)]
        public string SiteScopeType { get; set; }

        /// <summary>
        /// <para>The ID of the zone mapping to which the network mapping belongs. A vSwitch mapping must belong to an existing zone mapping.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zm-000zdtbvh5vnhdbbdhnv</para>
        /// </summary>
        [NameInMap("ZoneMappingId")]
        [Validation(Required=false)]
        public string ZoneMappingId { get; set; }

    }

}
