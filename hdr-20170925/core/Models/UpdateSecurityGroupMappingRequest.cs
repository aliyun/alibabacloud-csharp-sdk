// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class UpdateSecurityGroupMappingRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to create the disaster recovery site security group by copying the production site security group.</para>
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
        /// <para>The name specified during the automatic creation of the disaster recovery site security group. If not specified, the name of the production site security group is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>newSG</para>
        /// </summary>
        [NameInMap("CreateSecurityGroupName")]
        [Validation(Required=false)]
        public string CreateSecurityGroupName { get; set; }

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
        /// <para>The ID of the production site security group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bp11lb79hvf513bp9z</para>
        /// </summary>
        [NameInMap("PrimarySecurityGroupId")]
        [Validation(Required=false)]
        public string PrimarySecurityGroupId { get; set; }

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
        /// <para>The ID of the disaster recovery site security group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-j6ccwmiks6qgcem0ka</para>
        /// </summary>
        [NameInMap("SecondarySecurityGroupId")]
        [Validation(Required=false)]
        public string SecondarySecurityGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the security group mapping.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nm-000s6m4oayoga6446ago</para>
        /// </summary>
        [NameInMap("SecurityGroupMappingId")]
        [Validation(Required=false)]
        public string SecurityGroupMappingId { get; set; }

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
