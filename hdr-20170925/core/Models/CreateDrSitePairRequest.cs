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
        /// <para>The ID of the production cloud.</para>
        /// 
        /// <b>Example:</b>
        /// <para>uniq</para>
        /// </summary>
        [NameInMap("PrimarySiteCloudId")]
        [Validation(Required=false)]
        public string PrimarySiteCloudId { get; set; }

        /// <summary>
        /// <para>The name of the production site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Product</para>
        /// </summary>
        [NameInMap("PrimarySiteName")]
        [Validation(Required=false)]
        public string PrimarySiteName { get; set; }

        /// <summary>
        /// <para>The region of the production site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("PrimarySiteRegionId")]
        [Validation(Required=false)]
        public string PrimarySiteRegionId { get; set; }

        /// <summary>
        /// <para>on_premise, cloud</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud</para>
        /// </summary>
        [NameInMap("PrimarySiteType")]
        [Validation(Required=false)]
        public string PrimarySiteType { get; set; }

        /// <summary>
        /// <para>The VPC ID of the production site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1yi846esc2y08m6ws</para>
        /// </summary>
        [NameInMap("PrimarySiteVpcId")]
        [Validation(Required=false)]
        public string PrimarySiteVpcId { get; set; }

        /// <summary>
        /// <para>The zone ID of the production site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-h</para>
        /// </summary>
        [NameInMap("PrimarySiteZoneId")]
        [Validation(Required=false)]
        public string PrimarySiteZoneId { get; set; }

        /// <summary>
        /// <para>hdr_cdp: CDP with agent, hdr_ebs: base on ebs block replication</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hdr_ebs</para>
        /// </summary>
        [NameInMap("ReplicationType")]
        [Validation(Required=false)]
        public string ReplicationType { get; set; }

        /// <summary>
        /// <para>The ID of the disaster recovery cloud.</para>
        /// 
        /// <b>Example:</b>
        /// <para>uniq</para>
        /// </summary>
        [NameInMap("SecondarySiteCloudId")]
        [Validation(Required=false)]
        public string SecondarySiteCloudId { get; set; }

        /// <summary>
        /// <para>The name of the disaster recovery site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DR</para>
        /// </summary>
        [NameInMap("SecondarySiteName")]
        [Validation(Required=false)]
        public string SecondarySiteName { get; set; }

        /// <summary>
        /// <para>The region of the disaster recovery site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("SecondarySiteRegionId")]
        [Validation(Required=false)]
        public string SecondarySiteRegionId { get; set; }

        /// <summary>
        /// <para>on_premise, cloud</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud</para>
        /// </summary>
        [NameInMap("SecondarySiteType")]
        [Validation(Required=false)]
        public string SecondarySiteType { get; set; }

        /// <summary>
        /// <para>The VPC ID of the disaster recovery site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-j6c9tjfhp3nd9bjxh73</para>
        /// </summary>
        [NameInMap("SecondarySiteVpcId")]
        [Validation(Required=false)]
        public string SecondarySiteVpcId { get; set; }

        /// <summary>
        /// <para>The zone ID of the disaster recovery site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai-b</para>
        /// </summary>
        [NameInMap("SecondarySiteZoneId")]
        [Validation(Required=false)]
        public string SecondarySiteZoneId { get; set; }

        /// <summary>
        /// <para>onpremise2cloud: non-cloud to aliyun, cloud2cloud: means region2region actually, but i18n key is already released, just follow., cross2cloud, zone2zone</para>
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
