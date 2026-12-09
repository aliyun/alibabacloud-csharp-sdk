// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeProtectionEntitiesRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the protection group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pg-0000000000001</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The instance ID of the production instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-000000001</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The name of the production instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>iz001</para>
        /// </summary>
        [NameInMap("InstanceName")]
        [Validation(Required=false)]
        public string InstanceName { get; set; }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The instance ID of the protected instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pi-0000000000001</para>
        /// </summary>
        [NameInMap("ProtectionInstanceId")]
        [Validation(Required=false)]
        public string ProtectionInstanceId { get; set; }

        /// <summary>
        /// <para>The instance status of the protected instances. Refer to the output.</para>
        /// 
        /// <b>Example:</b>
        /// <para>replicating</para>
        /// </summary>
        [NameInMap("Statuses")]
        [Validation(Required=false)]
        public string Statuses { get; set; }

    }

}
