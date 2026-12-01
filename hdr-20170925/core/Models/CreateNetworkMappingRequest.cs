// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class CreateNetworkMappingRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the primary site infrastructure. Used for non-cloud disaster recovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>is-000ycsaug4umgcaacgmu</para>
        /// </summary>
        [NameInMap("PrimaryInfrastructureId")]
        [Validation(Required=false)]
        public string PrimaryInfrastructureId { get; set; }

        /// <summary>
        /// <para>The ID of the vSwitch at the primary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1fzplnv9tjfhp3nd9</para>
        /// </summary>
        [NameInMap("PrimaryNetworkId")]
        [Validation(Required=false)]
        public string PrimaryNetworkId { get; set; }

        /// <summary>
        /// <para>The ID of the secondary site infrastructure. Used for non-cloud disaster recovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>is-0005jzh1nb1tnjhhjnt1</para>
        /// </summary>
        [NameInMap("SecondaryInfrastructureId")]
        [Validation(Required=false)]
        public string SecondaryInfrastructureId { get; set; }

        /// <summary>
        /// <para>The ID of the vSwitch at the secondary site.</para>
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
        /// <para>PRODUCT: non-cloud to aliyun, DR: product site on aliyun, also disaster site, DRILL</para>
        /// 
        /// <b>Example:</b>
        /// <para>DR</para>
        /// </summary>
        [NameInMap("SiteScopeType")]
        [Validation(Required=false)]
        public string SiteScopeType { get; set; }

        /// <summary>
        /// <para>VSWITCH and SECURITY_GROUP</para>
        /// 
        /// <b>Example:</b>
        /// <para>zm-000zdtbvh5vnhdbbdhnv</para>
        /// </summary>
        [NameInMap("ZoneMappingId")]
        [Validation(Required=false)]
        public string ZoneMappingId { get; set; }

    }

}
