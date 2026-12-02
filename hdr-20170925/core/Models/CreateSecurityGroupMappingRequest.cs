// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class CreateSecurityGroupMappingRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to create a secondary site security group by copying the primary site security group.</para>
        /// </summary>
        [NameInMap("AutoCreateSecurityGroup")]
        [Validation(Required=false)]
        public bool? AutoCreateSecurityGroup { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically synchronize security group rules. If set to true, changes to the primary site rules are automatically synchronized to the secondary site. Only synchronization from the primary site to the secondary site is supported.</para>
        /// </summary>
        [NameInMap("AutoSyncRule")]
        [Validation(Required=false)]
        public bool? AutoSyncRule { get; set; }

        /// <summary>
        /// <para>The name specified for automatic creation of the secondary site security group. If not specified, the name of the primary site security group is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>newSG</para>
        /// </summary>
        [NameInMap("CreateSecurityGroupName")]
        [Validation(Required=false)]
        public string CreateSecurityGroupName { get; set; }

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
        /// <para>The ID of the primary site security group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bp11lb79hvf513bp9z</para>
        /// </summary>
        [NameInMap("PrimarySecurityGroupId")]
        [Validation(Required=false)]
        public string PrimarySecurityGroupId { get; set; }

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
        /// <para>The ID of the secondary site security group.</para>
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
        /// <para>The resource mapping type. Valid values: DR for primary to secondary, DRILL for primary to drill, and PRODUCT for non-cloud to Alibaba Cloud. Default value: DR.</para>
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
