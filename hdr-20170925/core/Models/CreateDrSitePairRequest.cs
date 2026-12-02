// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class CreateDrSitePairRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to automatically create a VPC. This feature is not yet available.</para>
        /// </summary>
        [NameInMap("AutoCreateDrVpc")]
        [Validation(Required=false)]
        public bool? AutoCreateDrVpc { get; set; }

        /// <summary>
        /// <para>The ID of the primary cloud.</para>
        /// 
        /// <b>Example:</b>
        /// <para>uniq</para>
        /// </summary>
        [NameInMap("PrimarySiteCloudId")]
        [Validation(Required=false)]
        public string PrimarySiteCloudId { get; set; }

        /// <summary>
        /// <para>The name of the primary site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Product</para>
        /// </summary>
        [NameInMap("PrimarySiteName")]
        [Validation(Required=false)]
        public string PrimarySiteName { get; set; }

        /// <summary>
        /// <para>The region of the primary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("PrimarySiteRegionId")]
        [Validation(Required=false)]
        public string PrimarySiteRegionId { get; set; }

        /// <summary>
        /// <para>The type of the primary site. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cloud: Cloud.</description></item>
        /// <item><description>on_premise: On-premises data center.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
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
        /// <para>vpc-bp1yi846esc2y08m6ws</para>
        /// </summary>
        [NameInMap("PrimarySiteVpcId")]
        [Validation(Required=false)]
        public string PrimarySiteVpcId { get; set; }

        /// <summary>
        /// <para>The zone ID of the primary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-h</para>
        /// </summary>
        [NameInMap("PrimarySiteZoneId")]
        [Validation(Required=false)]
        public string PrimarySiteZoneId { get; set; }

        /// <summary>
        /// <para>The replication technology type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>hdr_ebs: Cloud disk asynchronous replication disaster recovery.</description></item>
        /// <item><description>hdr_cdp: Continuous replication disaster recovery.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hdr_ebs</para>
        /// </summary>
        [NameInMap("ReplicationType")]
        [Validation(Required=false)]
        public string ReplicationType { get; set; }

        /// <summary>
        /// <para>The ID of the secondary cloud.</para>
        /// 
        /// <b>Example:</b>
        /// <para>uniq</para>
        /// </summary>
        [NameInMap("SecondarySiteCloudId")]
        [Validation(Required=false)]
        public string SecondarySiteCloudId { get; set; }

        /// <summary>
        /// <para>The name of the secondary site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DR</para>
        /// </summary>
        [NameInMap("SecondarySiteName")]
        [Validation(Required=false)]
        public string SecondarySiteName { get; set; }

        /// <summary>
        /// <para>The region of the secondary site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("SecondarySiteRegionId")]
        [Validation(Required=false)]
        public string SecondarySiteRegionId { get; set; }

        /// <summary>
        /// <para>The type of the secondary site. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>cloud: Cloud.</description></item>
        /// <item><description>on_premise: On-premises data center.</description></item>
        /// </list>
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
        /// <para>vpc-j6c9tjfhp3nd9bjxh73</para>
        /// </summary>
        [NameInMap("SecondarySiteVpcId")]
        [Validation(Required=false)]
        public string SecondarySiteVpcId { get; set; }

        /// <summary>
        /// <para>The zone ID of the secondary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai-b</para>
        /// </summary>
        [NameInMap("SecondarySiteZoneId")]
        [Validation(Required=false)]
        public string SecondarySiteZoneId { get; set; }

        /// <summary>
        /// <para>The disaster recovery type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zone2zone: Cross-zone disaster recovery.</description></item>
        /// <item><description>cloud2cloud: Cross-region disaster recovery.</description></item>
        /// <item><description>cross2cloud: Cross-cloud disaster recovery.</description></item>
        /// <item><description>onpremise2cloud: On-premises to Alibaba Cloud disaster recovery.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zone2zone</para>
        /// </summary>
        [NameInMap("SitePairType")]
        [Validation(Required=false)]
        public string SitePairType { get; set; }

    }

}
