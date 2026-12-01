// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class CreateSecurityGroupMappingRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to create the security group for the disaster recovery site by copying the security group from the production site.</para>
        /// </summary>
        [NameInMap("AutoCreateSecurityGroup")]
        [Validation(Required=false)]
        public bool? AutoCreateSecurityGroup { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically synchronize security group rules. If set to true, changes to the rules at the production site are automatically synchronized to the disaster recovery site. Only synchronization from the production site to the disaster recovery site is supported.</para>
        /// </summary>
        [NameInMap("AutoSyncRule")]
        [Validation(Required=false)]
        public bool? AutoSyncRule { get; set; }

        /// <summary>
        /// <para>The name specified during the automatic creation of the security group for the disaster recovery site. If not specified, the name of the production site security group is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>newSG</para>
        /// </summary>
        [NameInMap("CreateSecurityGroupName")]
        [Validation(Required=false)]
        public string CreateSecurityGroupName { get; set; }

        /// <summary>
        /// <para>The infrastructure ID of the production site. Used for non-cloud disaster recovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>is-000ycsaug4umgcaacgmu</para>
        /// </summary>
        [NameInMap("PrimaryInfrastructureId")]
        [Validation(Required=false)]
        public string PrimaryInfrastructureId { get; set; }

        /// <summary>
        /// <para>The security group ID of the production site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bp11lb79hvf513bp9z</para>
        /// </summary>
        [NameInMap("PrimarySecurityGroupId")]
        [Validation(Required=false)]
        public string PrimarySecurityGroupId { get; set; }

        /// <summary>
        /// <para>The infrastructure ID of the disaster recovery site. Used for non-cloud disaster recovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>is-0005jzh1nb1tnjhhjnt1</para>
        /// </summary>
        [NameInMap("SecondaryInfrastructureId")]
        [Validation(Required=false)]
        public string SecondaryInfrastructureId { get; set; }

        /// <summary>
        /// <para>The security group ID of the disaster recovery site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-j6ccwmiks6qgcem0ka</para>
        /// </summary>
        [NameInMap("SecondarySecurityGroupId")]
        [Validation(Required=false)]
        public string SecondarySecurityGroupId { get; set; }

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
        /// <para>PRODUCT: non-cloud to aliyun, DR: product site on aliyun, also disaster site, DRILL</para>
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
