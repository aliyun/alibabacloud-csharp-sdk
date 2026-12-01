// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class CreateSitePairRequest : TeaModel {
        /// <summary>
        /// <para>The name of the primary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hangzhou Zone G</para>
        /// </summary>
        [NameInMap("PrimarySiteName")]
        [Validation(Required=false)]
        public string PrimarySiteName { get; set; }

        /// <summary>
        /// <para>The region ID of the primary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("PrimarySiteRegionId")]
        [Validation(Required=false)]
        public string PrimarySiteRegionId { get; set; }

        /// <summary>
        /// <para>The type of the primary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud</para>
        /// </summary>
        [NameInMap("PrimarySiteType")]
        [Validation(Required=false)]
        public string PrimarySiteType { get; set; }

        /// <summary>
        /// <para>The VPC ID of the primary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-uf6j3rao8wkr7hb4uopv2</para>
        /// </summary>
        [NameInMap("PrimarySiteVpcId")]
        [Validation(Required=false)]
        public string PrimarySiteVpcId { get; set; }

        /// <summary>
        /// <para>The zone ID of the primary site. This parameter is valid only when the site pair type is cross-zone disaster recovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-g</para>
        /// </summary>
        [NameInMap("PrimarySiteZoneId")]
        [Validation(Required=false)]
        public string PrimarySiteZoneId { get; set; }

        /// <summary>
        /// <para>The name of the secondary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hangzhou Zone F</para>
        /// </summary>
        [NameInMap("SecondarySiteName")]
        [Validation(Required=false)]
        public string SecondarySiteName { get; set; }

        /// <summary>
        /// <para>The region ID of the secondary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("SecondarySiteRegionId")]
        [Validation(Required=false)]
        public string SecondarySiteRegionId { get; set; }

        /// <summary>
        /// <para>The type of the secondary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud</para>
        /// </summary>
        [NameInMap("SecondarySiteType")]
        [Validation(Required=false)]
        public string SecondarySiteType { get; set; }

        /// <summary>
        /// <para>The VPC ID of the secondary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1wu55gbyqd7gh3yu3ey</para>
        /// </summary>
        [NameInMap("SecondarySiteVpcId")]
        [Validation(Required=false)]
        public string SecondarySiteVpcId { get; set; }

        /// <summary>
        /// <para>The zone ID of the secondary site. This parameter is valid only when the site pair type is cross-zone disaster recovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-i</para>
        /// </summary>
        [NameInMap("SecondarySiteZoneId")]
        [Validation(Required=false)]
        public string SecondarySiteZoneId { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>The site pair type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud2cloud</para>
        /// </summary>
        [NameInMap("SitePairType")]
        [Validation(Required=false)]
        public string SitePairType { get; set; }

    }

}
