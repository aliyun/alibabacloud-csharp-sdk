// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeSitePairSecurityGroupMappingsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the security group mapping.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nm-000000000001</para>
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
        /// <para>The resource mapping type. Valid values: DR: production to disaster recovery, DRILL: production to drill, and PRODUCT: non-cloud to Alibaba Cloud. Default value: DR.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DR</para>
        /// </summary>
        [NameInMap("SiteScopeType")]
        [Validation(Required=false)]
        public string SiteScopeType { get; set; }

    }

}
