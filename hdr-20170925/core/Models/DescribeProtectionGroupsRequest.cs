// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeProtectionGroupsRequest : TeaModel {
        /// <summary>
        /// <para>Filters protection groups by replication direction. You can specify multiple values separated by commas or use a JSON array string. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>FORWARD: Forward replication from production to disaster recovery.</description></item>
        /// <item><description>REVERSED: Reverse replication from disaster recovery to production.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FORWARD,REVERSED</para>
        /// </summary>
        [NameInMap("Directions")]
        [Validation(Required=false)]
        public string Directions { get; set; }

        /// <summary>
        /// <para>The ID of the protection group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pg-0006k0i2oc2uokiikou2</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The name of the protection group. The name must be 2 to 128 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PG-hkg-example</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The page number of the current page in a paging query. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The Settings of the number of entries per page in a paging query. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the peer cloud site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>uniq</para>
        /// </summary>
        [NameInMap("RemoteCloudId")]
        [Validation(Required=false)]
        public string RemoteCloudId { get; set; }

        /// <summary>
        /// <para>Filters protection groups by replication technology type. You can specify multiple values separated by commas or use a JSON array string. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>hdr_ebs: Cloud disk asynchronous replication.</description></item>
        /// <item><description>hdr_cdp: Continuous replication.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>hdr_ebs,hdr_cdp</para>
        /// </summary>
        [NameInMap("ReplicationTypes")]
        [Validation(Required=false)]
        public string ReplicationTypes { get; set; }

        /// <summary>
        /// <para>The site pair ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>s-0007l1j3pd3vpljjlpv3</para>
        /// </summary>
        [NameInMap("SitePairId")]
        [Validation(Required=false)]
        public string SitePairId { get; set; }

        /// <summary>
        /// <para>Filters protection groups by disaster recovery type. You can specify multiple values separated by commas or use a JSON array string. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zone2zone: Cross-zone disaster recovery.</description></item>
        /// <item><description>cloud2cloud: Cross-region disaster recovery.</description></item>
        /// <item><description>cross2cloud: Cross-cloud disaster recovery.</description></item>
        /// <item><description>onpremise2cloud: On-premises to Alibaba Cloud.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zone2zone,cloud2cloud</para>
        /// </summary>
        [NameInMap("SitePairTypes")]
        [Validation(Required=false)]
        public string SitePairTypes { get; set; }

        /// <summary>
        /// <para>Filters protection groups by status. You can specify multiple values separated by commas or use a JSON array string. For more information about valid values, see the description of the Status field for protection groups.</para>
        /// 
        /// <b>Example:</b>
        /// <para>replicating,failovered</para>
        /// </summary>
        [NameInMap("Statuses")]
        [Validation(Required=false)]
        public string Statuses { get; set; }

    }

}
